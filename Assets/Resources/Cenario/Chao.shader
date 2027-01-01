// Chao: mistura grama e terra. A mascara diz onde passa a trilha.
Shader "ZombieKey/Chao"
{
    Properties
    {
        _Color ("Tom", Color) = (1,1,1,1)
        _MainTex ("Grama", 2D) = "white" {}
        _Terra ("Terra", 2D) = "white" {}
        _Mascara ("Trilha", 2D) = "black" {}
        _Lado ("Metros da mascara", Float) = 48
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.0
        #include "Relevo.cginc"
        sampler2D _MainTex;
        sampler2D _Terra;
        sampler2D _Mascara;
        fixed4 _Color;
        float _Lado;
        struct Input { float3 worldPos; float3 worldNormal; INTERNAL_DATA };

        void vert (inout appdata_full v) { EixoDaMalha(v); }

        // rgb = cor, a = quanto e terra
        half4 Solo(float2 p)
        {
            // Duas escalas giradas, para a repeticao nao aparecer
            float2 q = float2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8);
            half3 g1 = tex2D(_MainTex, p / 3.7).rgb;
            half3 g2 = tex2D(_MainTex, q / 6.1).rgb;
            half2 mapa = tex2D(_Mascara, p / _Lado + 0.5).rg; // trilha e manchas
            half3 grama = lerp(g1, g2, smoothstep(0.35, 0.65, mapa.g)) * lerp(0.8, 1.15, mapa.g);
            half3 terra = tex2D(_Terra, p / 3.1).rgb;
            // A terra entra primeiro nos pontos escuros da grama
            half m = smoothstep(0.35, 0.65, mapa.r + (0.3 - Altura(g1)) * 0.7 * (1.0 - abs(mapa.r * 2.0 - 1.0)));
            return half4(lerp(grama, terra, m), m);
        }

        float AlturaEm(float2 p)
        {
            half4 s = Solo(p);
            return Altura(s.rgb) * lerp(0.05, 0.03, s.a);
        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float2 p = IN.worldPos.xz;
            half4 s = Solo(p);
            half alto = Altura(s.rgb);

            float3 t = WorldNormalVector(IN, float3(1, 0, 0));
            float3 b = WorldNormalVector(IN, float3(0, 1, 0));
            float3 n = WorldNormalVector(IN, float3(0, 0, 1));
            float3 novo = Inclinar(normalize(n), IN.worldPos, AlturaEm(p), AlturaEm(p + ddx(p)), AlturaEm(p + ddy(p)));
            o.Normal = normalize(float3(dot(t, novo), dot(b, novo), dot(n, novo)));

            half fresta = saturate(0.4 + alto * 2.2);
            o.Albedo = s.rgb * _Color.rgb * lerp(1.0, fresta, 0.4);
            o.Metallic = 0.0;
            o.Smoothness = lerp(0.12, 0.3, s.a) * (0.5 + alto); // a terra da trilha esta umida
            o.Occlusion = fresta;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
