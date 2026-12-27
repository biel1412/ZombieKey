// Chao: mistura grama e terra. A mascara diz onde passa a trilha.
Shader "ZombieKey/Chao"
{
    Properties
    {
        _Color ("Tom", Color) = (1,1,1,1)
        _MainTex ("Grama", 2D) = "white" {}
        _Terra ("Terra", 2D) = "white" {}
        _Mascara ("Trilha", 2D) = "black" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Lambert
        #pragma target 3.0
        sampler2D _MainTex;
        sampler2D _Terra;
        sampler2D _Mascara;
        fixed4 _Color;
        struct Input { float3 worldPos; };

        void surf (Input IN, inout SurfaceOutput o)
        {
            float2 p = IN.worldPos.xz;
            // Duas escalas giradas, para a repeticao nao aparecer
            float2 q = float2(p.x * 0.8 - p.y * 0.6, p.x * 0.6 + p.y * 0.8);
            fixed3 g1 = tex2D(_MainTex, p / 3.7).rgb;
            fixed3 g2 = tex2D(_MainTex, q / 6.1).rgb;
            fixed manchas = tex2D(_Mascara, p / 48.0 + 0.5).g;
            fixed3 grama = lerp(g1, g2, smoothstep(0.35, 0.65, manchas)) * lerp(0.8, 1.15, manchas);
            fixed3 terra = tex2D(_Terra, p / 3.1).rgb;
            // A terra entra primeiro nos pontos escuros da grama
            fixed trilha = tex2D(_Mascara, p / 48.0 + 0.5).r;
            fixed altura = dot(g1, fixed3(0.3, 0.6, 0.1));
            fixed m = smoothstep(0.35, 0.65, trilha + (0.3 - altura) * 0.7 * (1.0 - abs(trilha * 2.0 - 1.0)));
            o.Albedo = lerp(grama, terra, m) * _Color.rgb;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
