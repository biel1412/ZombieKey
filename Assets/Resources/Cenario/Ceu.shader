// Ceu: enrola a imagem panoramica em volta do mapa.
Shader "ZombieKey/Ceu"
{
    Properties
    {
        _MainTex ("Panorama", 2D) = "grey" {}
        _Brilho ("Brilho", Float) = 1.25
        _Giro ("Giro", Range(0,1)) = 0
        _Nevoa ("Cor da nevoa", Color) = (0.4,0.32,0.33,1)
        _Horizonte ("Altura do horizonte na imagem", Range(0,1)) = 0.13
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Brilho, _Giro, _Horizonte;
            fixed4 _Nevoa;
            struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };

            v2f vert (appdata_base v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.dir = v.vertex.xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float3 d = normalize(i.dir);
                float alto = asin(clamp(d.y, -1.0, 1.0)) / 1.5707963;
                float u = frac(atan2(d.x, d.z) / 6.2831853 + _Giro);
                float v = alto > 0.0 ? _Horizonte + (1.0 - _Horizonte) * alto : _Horizonte * (1.0 + alto * 2.0);
                fixed4 c = tex2Dlod(_MainTex, float4(u, clamp(v, 0.01, 0.99), 0, 0));
                // Perto do chao, o ceu vira nevoa e esconde o fim do mapa
                fixed3 cor = lerp(_Nevoa.rgb, c.rgb * _Brilho, smoothstep(-0.01, 0.07, alto));
                return fixed4(cor, 1.0);
            }
            ENDCG
        }
    }
}
