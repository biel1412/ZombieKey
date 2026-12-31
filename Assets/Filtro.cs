using System.Collections.Generic;
using UnityEngine;

// Acabamento da imagem, preso na camera: sombra nos cantos, brilho em volta das luzes, contraste e cor.
// Tambem liga a sombra das lampadas mais perto do jogador. Todas de uma vez deixariam o jogo pesado.
public class Filtro : MonoBehaviour
{
    const int LampadasComSombra = 2;
    static readonly List<Light> lampadas = new List<Light>();

    Camera cam;
    Material material;
    float proximaBusca;

    public static void Ligar(Camera cam)
    {
        if (cam.GetComponent<Filtro>() == null) cam.gameObject.AddComponent<Filtro>().Preparar(cam);
        QualitySettings.shadows = ShadowQuality.All;
        QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
        QualitySettings.shadowCascades = 4;
        QualitySettings.shadowDistance = 45f;
        QualitySettings.pixelLightCount = Mathf.Max(QualitySettings.pixelLightCount, 6);
        QualitySettings.antiAliasing = 4;
    }

    void Preparar(Camera c)
    {
        cam = c;
        Shader s = Resources.Load<Shader>("Cenario/Filtro");
        if (s == null || !s.isSupported) return; // a imagem fica sem o acabamento
        material = new Material(s);
        cam.allowHDR = true;
        cam.depthTextureMode |= DepthTextureMode.Depth;
    }

    // Lampada do cenario, que pode fazer sombra quando o jogador chega perto
    public static void Registrar(Light l) { lampadas.Add(l); }

    void Update()
    {
        if (Time.time < proximaBusca) return;
        proximaBusca = Time.time + 0.3f;
        lampadas.RemoveAll(l => l == null);
        Vector3 aqui = transform.position + transform.forward * 3.5f;
        lampadas.Sort((a, b) => Distancia(a, aqui).CompareTo(Distancia(b, aqui)));
        for (int i = 0; i < lampadas.Count; i++)
        {
            bool sim = i < LampadasComSombra && Distancia(lampadas[i], aqui) < 14f;
            lampadas[i].shadows = sim ? LightShadows.Soft : LightShadows.None;
            lampadas[i].shadowStrength = 0.8f;
        }
    }

    static float Distancia(Light l, Vector3 p) { return l.isActiveAndEnabled ? Vector3.Distance(l.transform.position, p) : 999f; }

    void OnRenderImage(RenderTexture de, RenderTexture para)
    {
        if (material == null) { Graphics.Blit(de, para); return; }
        float alto = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.PI / 180f);
        material.SetVector("_Lente", new Vector4(alto * cam.aspect, alto, 0f, 0f));
        int w = Mathf.Max(1, de.width / 2), h = Mathf.Max(1, de.height / 2);

        RenderTexture sombra = Rascunho(w, h, RenderTextureFormat.ARGB32), meio = Rascunho(w, h, RenderTextureFormat.ARGB32);
        Graphics.Blit(de, sombra, material, 0);
        material.SetVector("_Direcao", new Vector4(1f / w, 0f, 0f, 0f));
        Graphics.Blit(sombra, meio, material, 1);
        material.SetVector("_Direcao", new Vector4(0f, 1f / h, 0f, 0f));
        Graphics.Blit(meio, sombra, material, 1);

        w = Mathf.Max(1, w / 2);
        h = Mathf.Max(1, h / 2);
        RenderTexture claro = Rascunho(w, h, RenderTextureFormat.DefaultHDR), borrao = Rascunho(w, h, RenderTextureFormat.DefaultHDR);
        Graphics.Blit(de, claro, material, 2);
        for (int i = 1; i <= 2; i++) // a segunda volta espalha mais
        {
            material.SetVector("_Direcao", new Vector4(i * 1.4f / w, 0f, 0f, 0f));
            Graphics.Blit(claro, borrao, material, 3);
            material.SetVector("_Direcao", new Vector4(0f, i * 1.4f / h, 0f, 0f));
            Graphics.Blit(borrao, claro, material, 3);
        }

        material.SetTexture("_Sombra", sombra);
        material.SetTexture("_Clarao", claro);
        Graphics.Blit(de, para, material, 4);
        RenderTexture.ReleaseTemporary(sombra);
        RenderTexture.ReleaseTemporary(meio);
        RenderTexture.ReleaseTemporary(claro);
        RenderTexture.ReleaseTemporary(borrao);
    }

    static RenderTexture Rascunho(int w, int h, RenderTextureFormat formato)
    {
        RenderTexture t = RenderTexture.GetTemporary(w, h, 0, formato, RenderTextureReadWrite.Linear);
        t.filterMode = FilterMode.Bilinear;
        t.wrapMode = TextureWrapMode.Clamp;
        return t;
    }
}
