// Lenha e cinza: o alfa da imagem marca as brasas, que acendem e apagam devagar.
Shader "ZombieKey/Brasa"
{
    Properties
    {
        _Color ("Tom", Color) = (1,1,1,1)
        _MainTex ("Imagem", 2D) = "white" {}
        _Brasa ("Cor da brasa", Color) = (1,0.3,0.06,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Lambert
        #pragma target 3.0
        sampler2D _MainTex;
        fixed4 _Color, _Brasa;
        struct Input { float2 uv_MainTex; float3 worldPos; };

        void surf (Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
            float pulso = 0.8 + 0.3 * sin(_Time.y * 2.3 + IN.worldPos.x * 9.0 + IN.worldPos.z * 7.0);
            o.Albedo = c.rgb * _Color.rgb;
            o.Emission = _Brasa.rgb * c.a * pulso * 1.5;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
