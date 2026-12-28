// Vidro: deixa ver o que esta atras. A transparencia vem do alfa da cor.
Shader "ZombieKey/Vidro"
{
    Properties
    {
        _Color ("Cor", Color) = (0.7,0.9,0.95,0.3)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        LOD 200
        CGPROGRAM
        #pragma surface surf BlinnPhong alpha:fade
        #pragma target 3.0
        fixed4 _Color;
        struct Input { float3 viewDir; };

        void surf (Input IN, inout SurfaceOutput o)
        {
            // Mais claro e mais opaco quando visto de lado
            half borda = pow(1.0 - saturate(dot(normalize(IN.viewDir), o.Normal)), 3.0);
            o.Albedo = _Color.rgb;
            o.Emission = _Color.rgb * borda * 0.15;
            o.Specular = 0.6;
            o.Gloss = 0.6;
            o.Alpha = saturate(_Color.a + borda * 0.35);
        }
        ENDCG
    }
    FallBack "Transparent/VertexLit"
}
