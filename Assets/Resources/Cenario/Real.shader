// Material dos personagens e do cenario: relevo, brilho e sombra nas frestas, tudo tirado da imagem.
Shader "ZombieKey/Real"
{
    Properties
    {
        _Color ("Tom", Color) = (1,1,1,1)
        _MainTex ("Imagem", 2D) = "white" {}
        _Grao ("Detalhe fino", 2D) = "grey" {}
        _Relevo ("Relevo em metros", Float) = 0.005
        _Liso ("Brilho", Range(0,1)) = 0.2
        _Fresta ("Sombra nas partes escuras", Range(0,1)) = 0.5
        _GraoEscala ("Repeticoes do detalhe", Float) = 6
        _GraoForca ("Forca do detalhe", Range(0,1)) = 0.3
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 300
        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert
        #pragma target 3.0
        #include "Relevo.cginc"
        sampler2D _MainTex, _Grao;
        fixed4 _Color;
        float _Relevo, _GraoEscala;
        half _Liso, _Fresta, _GraoForca;
        struct Input { float2 uv_MainTex; float3 worldPos; float3 worldNormal; INTERNAL_DATA };

        void vert (inout appdata_full v) { EixoDaMalha(v); }

        half Grao(float2 uv) { return Vista(tex2D(_Grao, uv * _GraoEscala).r) - 0.5; }

        float AlturaEm(float2 uv)
        {
            return (Altura(tex2D(_MainTex, uv).rgb) + Grao(uv) * _GraoForca * 0.35) * _Relevo;
        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float2 uv = IN.uv_MainTex;
            half3 c = tex2D(_MainTex, uv).rgb;
            half grao = Grao(uv);
            half alto = Altura(c);

            float3 t = WorldNormalVector(IN, float3(1, 0, 0));
            float3 b = WorldNormalVector(IN, float3(0, 1, 0));
            float3 n = WorldNormalVector(IN, float3(0, 0, 1));
            float3 novo = Inclinar(normalize(n), IN.worldPos, AlturaEm(uv), AlturaEm(uv + ddx(uv)), AlturaEm(uv + ddy(uv)));
            o.Normal = normalize(float3(dot(t, novo), dot(b, novo), dot(n, novo)));

            half fresta = lerp(1.0, saturate(0.35 + alto * 1.9), _Fresta);
            o.Albedo = saturate(c * _Color.rgb * (1.0 + grao * _GraoForca)) * lerp(1.0, fresta, 0.35);
            o.Metallic = 0.0;
            o.Smoothness = saturate(_Liso * (0.65 + alto * 0.7) + grao * _GraoForca * 0.2);
            o.Occlusion = fresta;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
