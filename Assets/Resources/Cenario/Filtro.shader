// Acabamento da imagem: sombra nos cantos, brilho em volta das luzes, contraste e cor.
Shader "ZombieKey/Filtro"
{
    Properties { _MainTex ("Imagem", 2D) = "white" {} }
    CGINCLUDE
    #include "UnityCG.cginc"
    #pragma target 3.0
    sampler2D _MainTex, _Sombra, _Clarao;
    float4 _MainTex_TexelSize;
    sampler2D_float _CameraDepthTexture;
    float4 _Lente;   // metade da largura e da altura da visao a 1 metro
    float4 _Direcao; // para que lado o borrao anda

    struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float2 uvd : TEXCOORD1; };

    v2f vert (appdata_img v)
    {
        v2f o;
        o.pos = UnityObjectToClipPos(v.vertex);
        o.uv = v.texcoord.xy;
        o.uvd = v.texcoord.xy;
        #if UNITY_UV_STARTS_AT_TOP
        if (_MainTex_TexelSize.y < 0) o.uvd.y = 1 - o.uvd.y;
        #endif
        return o;
    }

    float3 Ponto(float2 uv)
    {
        float z = LinearEyeDepth(tex2Dlod(_CameraDepthTexture, float4(uv, 0, 0)).r);
        return float3((uv * 2 - 1) * _Lente.xy * z, z);
    }

    // 0: quanto cada ponto esta escondido pelos vizinhos
    half4 fragSombra (v2f i) : SV_Target
    {
        float3 p = Ponto(i.uvd);
        if (p.z > 45) return 1;
        float3 n = normalize(cross(ddy(p), ddx(p)));
        if (dot(n, p) > 0) n = -n;
        const float raio = 0.55;
        float2 passo = min(raio / (p.z * _Lente.xy * 2), 0.12);
        float giro = frac(52.9829189 * frac(dot(i.pos.xy, float2(0.06711056, 0.00583715)))) * 6.2831853;
        float soma = 0;
        for (int k = 0; k < 12; k++)
        {
            float a = giro + k * 2.39996, r = sqrt((k + 0.5) / 12);
            float3 v = Ponto(i.uvd + float2(cos(a), sin(a)) * r * passo) - p;
            float d2 = dot(v, v);
            soma += max(0, dot(v, n) / sqrt(d2 + 0.00001) - 0.12) * saturate(1 - d2 / (raio * raio * 2));
        }
        float s = saturate(1 - soma / 12 * 2.1);
        return lerp(s, 1, saturate((p.z - 25) / 20)); // longe, a nevoa ja esconde
    }

    // 1: borrao da sombra, sem passar de um objeto para o outro
    half4 fragSombraSuave (v2f i) : SV_Target
    {
        float z = LinearEyeDepth(tex2Dlod(_CameraDepthTexture, float4(i.uvd, 0, 0)).r);
        float soma = 0, peso = 0;
        for (int k = -3; k <= 3; k++)
        {
            float2 d = _Direcao.xy * k;
            float zk = LinearEyeDepth(tex2Dlod(_CameraDepthTexture, float4(i.uvd + d, 0, 0)).r);
            float w = exp(-k * k * 0.16) * saturate(1 - abs(zk - z) / (0.08 * z + 0.05));
            soma += tex2D(_MainTex, i.uv + d).r * w;
            peso += w;
        }
        return soma / max(peso, 0.0001);
    }

    // 2: so o que e muito claro
    half4 fragClaro (v2f i) : SV_Target
    {
        half3 c = min(tex2D(_MainTex, i.uv).rgb, 4);
        half m = max(c.r, max(c.g, c.b));
        return half4(c * smoothstep(0.62, 1.15, m), 1);
    }

    // 3: borrao do clarao
    half4 fragBorrao (v2f i) : SV_Target
    {
        half3 c = 0;
        float peso = 0;
        for (int k = -5; k <= 5; k++)
        {
            float w = exp(-k * k * 0.09);
            c += tex2D(_MainTex, i.uv + _Direcao.xy * k).rgb * w;
            peso += w;
        }
        return half4(c / peso, 1);
    }

    // 4: junta tudo e acerta contraste e cor
    half4 fragFinal (v2f i) : SV_Target
    {
        half3 c = tex2D(_MainTex, i.uv).rgb;
        float2 e = abs(_MainTex_TexelSize.xy);
        half3 perto = (tex2D(_MainTex, i.uv + float2(e.x, 0)).rgb + tex2D(_MainTex, i.uv - float2(e.x, 0)).rgb
                     + tex2D(_MainTex, i.uv + float2(0, e.y)).rgb + tex2D(_MainTex, i.uv - float2(0, e.y)).rgb) * 0.25;
        c = max(0, c + clamp((c - perto) * 0.35, -0.08, 0.08)); // nitidez
        c *= lerp(0.12, 1, tex2D(_Sombra, i.uvd).r);
        c += tex2D(_Clarao, i.uvd).rgb * 0.55;
        #ifndef UNITY_COLORSPACE_GAMMA
        c = LinearToGammaSpace(c);
        #endif
        c *= 1.16;
        c = c < 0.7 ? c : 0.7 + 0.3 * (1 - exp(-(c - 0.7) / 0.3)); // o que passa de claro nao estoura
        half l = dot(c, half3(0.3, 0.59, 0.11));
        c = lerp(l.xxx, c, 0.88);
        c = lerp(c, c * c * (3 - 2 * c), 0.3);                    // contraste
        c *= lerp(half3(0.93, 0.98, 1.08), half3(1.02, 1, 0.97), smoothstep(0, 0.6, l)); // sombra fria, luz quente
        float2 q = i.uv - 0.5;
        c *= 1 - dot(q, q) * 0.55;                                 // cantos da tela mais escuros
        c = saturate(c);
        #ifndef UNITY_COLORSPACE_GAMMA
        c = GammaToLinearSpace(c);
        #endif
        return half4(c, 1);
    }
    ENDCG
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragSombra
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragSombraSuave
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragClaro
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragBorrao
            ENDCG }
        Pass { CGPROGRAM
            #pragma vertex vert
            #pragma fragment fragFinal
            ENDCG }
    }
    FallBack Off
}
