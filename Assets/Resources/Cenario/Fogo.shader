// Fogo e fumaca: a imagem tem fundo preto, que some. O fogo sobe e treme sozinho.
Shader "ZombieKey/Fogo"
{
    Properties
    {
        _Color ("Tom", Color) = (1,1,1,1)
        _MainTex ("Imagem", 2D) = "black" {}
        _Cobre ("Quanto esconde o fundo", Range(0,1)) = 0.5
        _Sobe ("Quanto sobe", Range(0,0.5)) = 0.2
        _Treme ("Quanto treme", Range(0,0.2)) = 0.04
        _Fase ("Diferenca de tempo", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            fixed4 _Color;
            float _Cobre, _Sobe, _Treme, _Fase;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord.xy;
                return o;
            }

            // A imagem desliza para cima, mais na ponta do que na base
            fixed3 Imagem(float2 uv, float passo)
            {
                uv.y -= (passo - 0.5) * _Sobe * uv.y;
                return tex2Dlod(_MainTex, float4(saturate(uv), 0, 0)).rgb;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float t = _Time.y + _Fase;
                float2 uv = i.uv;
                uv.x += (sin(uv.y * 9.0 - t * 6.5) + 0.6 * sin(uv.y * 19.0 - t * 10.3 + uv.x * 5.0)) * _Treme * uv.y;
                // Duas copias fora de compasso: enquanto uma volta ao comeco, a outra esta visivel
                float a = frac(t * 1.3), b = frac(t * 1.3 + 0.5);
                fixed3 c = lerp(Imagem(uv, a), Imagem(uv, b), abs(a * 2.0 - 1.0));
                c *= _Color.rgb * _Color.a;
                return fixed4(c, saturate(max(c.r, max(c.g, c.b))) * _Cobre);
            }
            ENDCG
        }
    }
}
