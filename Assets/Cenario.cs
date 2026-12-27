using System.Collections.Generic;
using UnityEngine;

// Monta o ambiente da fase: ceu, chao, floresta, casa, loja e enfeites.
public class Cenario
{
    public const float CasaEsq = -20f, CasaDir = -5f, CasaFrente = 14f, CasaFundo = 22f, Teto = 4f;
    public const float EscadaX = -18.3f, PortaX = -14f;
    public static readonly Vector3 PosLoja = new Vector3(-12f, Teto, 18.5f);

    // Trilha de terra: guia o jogador pela fase (x, z)
    static readonly Vector2[] Trilha =
    {
        new Vector2(9.5f, 17f), new Vector2(10.5f, 8f), new Vector2(9f, 0f), new Vector2(10f, -8f),
        new Vector2(4f, -12f), new Vector2(-4f, -11f), new Vector2(-11f, -4f), new Vector2(-12f, 4f), new Vector2(PortaX, 14f)
    };
    static readonly Vector2[] Atalho = { new Vector2(-4f, -11f), new Vector2(-12f, -13.2f), new Vector2(-18f, -14.5f) };

    static readonly Color Vermelho = Kit.Cor(0xB3262B), VermelhoEscuro = Kit.Cor(0x8E1B22), Branco = Kit.Cor(0xEDE3D0);
    static readonly Color Madeira = Kit.Cor(0x7A4E2C), MadeiraEscura = Kit.Cor(0x4F321D), Laranja = Kit.Cor(0xE0761B);
    static readonly Color Metal = Kit.Cor(0x3B3A40), LuzQuente = Kit.Cor(0xFFC46B), Pedra = Kit.Cor(0x85838A);
    static readonly Color Nevoa = Kit.Cor(0x665356);
    static readonly Color Tijolo = Kit.Cor(0x7B4339), Listra = Kit.Cor(0xA8252B);
    static readonly Color[] Verdes = { Kit.Cor(0x1F5A35), Kit.Cor(0x276B3C), Kit.Cor(0x1A4C33), Kit.Cor(0x34743A) };

    public Transform porta;
    readonly Transform raiz, fixo;
    readonly List<Transform> chamas = new List<Transform>();
    Light luzFogueira;

    public Cenario(Transform pai, Vector3[] barris)
    {
        Random.InitState(1412);
        raiz = Kit.Grupo("Cenario", pai, Vector3.zero);
        fixo = Kit.Grupo("Parte fixa", raiz, Vector3.zero);

        CeuELuz();
        Chao();
        Limites();
        Floresta();
        Casa();
        Loja();
        foreach (Vector3 b in barris) Barris(b);
        Enfeites();
        Grama();

        // Junta tudo o que nao se mexe, para o jogo rodar mais leve
        StaticBatchingUtility.Combine(fixo.gameObject);
        Random.InitState(System.Environment.TickCount);
    }

    public void Animar()
    {
        float t = Time.time;
        for (int i = 0; i < chamas.Count; i++)
        {
            float p = 1f + Mathf.Sin(t * (9f + i * 2.3f) + i) * 0.2f;
            chamas[i].localScale = new Vector3(0.45f - i * 0.1f, (0.9f - i * 0.12f) * p, 0.45f - i * 0.1f);
        }
        luzFogueira.intensity = 2.2f + Mathf.Sin(t * 11f) * 0.25f + Mathf.Sin(t * 17f) * 0.2f;
    }

    // ---------- PECAS COM TEXTURA ----------
    // Cada cor do cenario tem uma textura correspondente
    static Material Textura(Color cor)
    {
        if (cor.Equals(Vermelho)) return Pele.Mat("parede", Color.white);
        if (cor.Equals(Madeira)) return Pele.Mat("madeira", Kit.Cor(0xD8CCC0));
        if (cor.Equals(MadeiraEscura)) return Pele.Mat("madeira", Kit.Cor(0x8A7A70));
        if (cor.Equals(Branco)) return Pele.Mat("branca", Kit.Cor(0xE6DED2));
        if (cor.Equals(Laranja)) return Pele.Mat("madeira", Kit.Cor(0xFF9A48));
        if (cor.Equals(Pedra)) return Pele.Mat("pedra", Color.white);
        if (cor.Equals(Tijolo)) return Pele.Mat("pedra", Kit.Cor(0xC08070));
        return null;
    }

    static GameObject Caixa(Transform pai, Vector3 pos, Vector3 escala, Color cor, bool solido = false, float brilho = 0f)
    {
        Material m = brilho > 0f ? null : Textura(cor);
        return m == null ? Kit.Caixa(pai, pos, escala, cor, solido, brilho) : Pele.Caixa(pai, pos, escala, m, 1.7f, solido);
    }

    static GameObject Peca(PrimitiveType tipo, Transform pai, Vector3 pos, Vector3 escala, Color cor, bool solido = false, float brilho = 0f)
    {
        GameObject g = Kit.Peca(tipo, pai, pos, escala, cor, solido, brilho);
        Material m = brilho > 0f ? null : Textura(cor);
        if (m != null) g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    static GameObject Forma(Mesh malha, Transform pai, Vector3 pos, Vector3 escala, Color cor, float brilho = 0f)
    {
        GameObject g = Kit.Forma(malha, pai, pos, escala, cor, brilho);
        Material m = brilho > 0f ? null : Textura(cor);
        if (m != null) g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    static GameObject Vestir(Mesh malha, Transform pai, Vector3 pos, Vector3 escala, Material m)
    {
        GameObject g = Kit.Forma(malha, pai, pos, escala, Color.white);
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    // ---------- CEU E LUZ ----------
    void CeuELuz()
    {
        Light sol = null;
        foreach (Object o in Resources.FindObjectsOfTypeAll(typeof(Light)))
        {
            Light l = o as Light;
            if (l != null && l.gameObject.scene.IsValid() && l.type == LightType.Directional) sol = l;
        }
        if (sol == null)
        {
            sol = new GameObject("Sol").AddComponent<Light>();
            sol.type = LightType.Directional;
        }
        sol.color = Kit.Cor(0xFFB47A);
        sol.intensity = 1.15f;
        sol.shadows = LightShadows.Soft;
        sol.shadowStrength = 0.75f;
        sol.transform.rotation = Quaternion.Euler(27f, 58f, 0f);

        RenderSettings.sun = sol;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Kit.Cor(0x8A849C);
        RenderSettings.ambientEquatorColor = Kit.Cor(0x80706C);
        RenderSettings.ambientGroundColor = Kit.Cor(0x3A342E);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = Nevoa;
        RenderSettings.fogStartDistance = 14f;
        RenderSettings.fogEndDistance = 72f;
        QualitySettings.shadowDistance = 55f;

        Material panorama = Pele.Mat("ceu", Color.white, "Ceu");
        Shader ceu = Shader.Find("Skybox/Procedural");
        if (panorama != null)
        {
            panorama.SetColor("_Nevoa", Nevoa);
            panorama.SetFloat("_Giro", 0.88f); // o clarao fica do lado do sol
            RenderSettings.skybox = panorama;
        }
        else if (ceu != null)
        {
            Material m = new Material(ceu);
            m.SetFloat("_AtmosphereThickness", 1.5f);
            m.SetFloat("_SunSize", 0.06f);
            m.SetFloat("_Exposure", 1.1f);
            m.SetColor("_SkyTint", Kit.Cor(0xB08A8A));
            m.SetColor("_GroundColor", Nevoa);
            RenderSettings.skybox = m;
        }
    }

    // ---------- CHAO ----------
    static float DistanciaDaLinha(Vector2 p, Vector2[] linha)
    {
        float menor = 999f;
        for (int i = 0; i < linha.Length - 1; i++)
        {
            Vector2 a = linha[i], ab = linha[i + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            menor = Mathf.Min(menor, (p - a - ab * t).magnitude);
        }
        return menor;
    }

    static float DistanciaDaTrilha(Vector2 p)
    {
        return Mathf.Min(DistanciaDaLinha(p, Trilha), DistanciaDaLinha(p, Atalho) + 0.35f);
    }

    void Chao()
    {
        Color grama = Kit.Cor(0x5C7A3A), gramaClara = Kit.Cor(0x7C9448), gramaEscura = Kit.Cor(0x466333);
        Color terra = Kit.Cor(0x9C7A50), terraEscura = Kit.Cor(0x7E6040);
        GameObject g = Caixa(raiz, new Vector3(0f, -0.5f, 0f), new Vector3(160f, 1f, 160f), grama, true);
        g.name = "Chao";

        Material solo = Pele.Mat("grama", Kit.Cor(0xE8E2DA), "Chao");
        Texture2D barro = Pele.Imagem("terra");
        if (solo != null && barro != null)
        {
            solo.SetTexture("_Terra", barro);
            solo.SetTexture("_Mascara", Mascara());
            g.GetComponent<Renderer>().sharedMaterial = solo;
            return;
        }

        const int n = 768;
        const float lado = 48f;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2((x + 0.5f) / n - 0.5f, (y + 0.5f) / n - 0.5f) * lado;
                float grande = Mathf.PerlinNoise(p.x * 0.22f + 50f, p.y * 0.22f + 50f);
                float fino = Mathf.PerlinNoise(p.x * 2.6f + 90f, p.y * 2.6f + 90f);
                Color c = Color.Lerp(gramaEscura, gramaClara, grande * 0.65f + fino * 0.35f);
                float d = DistanciaDaTrilha(p) + (fino - 0.5f) * 0.9f;
                float naTrilha = Mathf.Clamp01((1.55f - d) / 0.45f);
                c = Color.Lerp(c, Color.Lerp(terraEscura, terra, fino * 0.6f + grande * 0.4f), naTrilha);
                float borda = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y));
                px[y * n + x] = Color.Lerp(c, grama, Mathf.Clamp01((borda - 20f) / 4f));
            }
        Texture2D t = new Texture2D(n, n);
        t.wrapMode = TextureWrapMode.Clamp;
        t.SetPixels(px);
        t.Apply();

        GameObject q = Peca(PrimitiveType.Quad, raiz, new Vector3(0f, 0.015f, 0f), new Vector3(lado, lado, 1f), Color.white);
        q.name = "Gramado";
        q.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Material m = new Material(Kit.Mat(Color.white));
        m.mainTexture = t;
        q.GetComponent<Renderer>().sharedMaterial = m;
    }

    // Vermelho = onde passa a trilha, verde = manchas grandes na grama
    static Texture2D Mascara()
    {
        const int n = 384;
        const float lado = 48f;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2((x + 0.5f) / n - 0.5f, (y + 0.5f) / n - 0.5f) * lado;
                float fino = Mathf.PerlinNoise(p.x * 1.7f + 90f, p.y * 1.7f + 90f);
                float grande = Mathf.PerlinNoise(p.x * 0.25f + 50f, p.y * 0.25f + 50f);
                float d = DistanciaDaTrilha(p) + (fino - 0.5f) * 1.1f;
                bool dentro = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) < 23f; // a borda precisa ser grama
                px[y * n + x] = new Color(dentro ? Mathf.Clamp01((1.9f - d) / 1f) : 0f, grande, 0f, 1f);
            }
        Texture2D t = new Texture2D(n, n, TextureFormat.RGBA32, false, true);
        t.wrapMode = TextureWrapMode.Clamp;
        t.SetPixels(px);
        t.Apply();
        return t;
    }

    void Grama()
    {
        for (int cor = 0; cor < 3; cor++)
        {
            List<Vector3> v = new List<Vector3>();
            List<int> tri = new List<int>();
            for (int i = 0; i < 1100; i++)
            {
                Vector2 p = new Vector2(Random.Range(-19.8f, 18f), Random.Range(-18f, 22f));
                if (DistanciaDaTrilha(p) < 1.7f) continue;
                if (p.x < CasaDir + 0.3f && p.y > CasaFrente - 0.4f) continue;
                for (int f = 0; f < 5; f++)
                {
                    float a = Random.Range(0f, Mathf.PI * 2f), alt = Random.Range(0.14f, 0.36f);
                    Vector3 b = new Vector3(p.x + Random.Range(-0.18f, 0.18f), 0f, p.y + Random.Range(-0.18f, 0.18f));
                    Vector3 lado = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.035f;
                    int k = v.Count;
                    v.Add(b - lado); v.Add(b + lado);
                    v.Add(b + new Vector3(Random.Range(-0.1f, 0.1f), alt, Random.Range(-0.1f, 0.1f)));
                    tri.Add(k); tri.Add(k + 1); tri.Add(k + 2);
                    tri.Add(k); tri.Add(k + 2); tri.Add(k + 1);
                }
            }
            Vector3[] normais = new Vector3[v.Count];
            for (int i = 0; i < normais.Length; i++) normais[i] = Vector3.up;
            Mesh m = new Mesh();
            m.vertices = v.ToArray();
            m.triangles = tri.ToArray();
            m.normals = normais;
            m.RecalculateBounds();
            Color c = cor == 0 ? Kit.Cor(0x4C6630) : cor == 1 ? Kit.Cor(0x3B5429) : Kit.Cor(0x7A7442);
            Forma(m, raiz, Vector3.zero, Vector3.one, c).name = "Capim";
        }

        Color[] flores = { Kit.Cor(0xF4EBD0), Kit.Cor(0xE9B93A), Kit.Cor(0xC76BA0) };
        for (int i = 0; i < 90; i++)
        {
            Vector2 p = new Vector2(Random.Range(-19f, 15f), Random.Range(-15f, 13f));
            if (DistanciaDaTrilha(p) < 1.9f) continue;
            float h = Random.Range(0.18f, 0.32f);
            Peca(PrimitiveType.Cylinder, fixo, new Vector3(p.x, h / 2f, p.y), new Vector3(0.02f, h / 2f, 0.02f), Verdes[1]);
            Peca(PrimitiveType.Sphere, fixo, new Vector3(p.x, h, p.y), new Vector3(0.1f, 0.06f, 0.1f), flores[i % 3]);
        }
    }

    // ---------- LIMITES E FLORESTA ----------
    void Limites()
    {
        Parede(new Vector3(-20.5f, 8f, 0f), new Vector3(1f, 30f, 50f));
        Parede(new Vector3(18.5f, 8f, 0f), new Vector3(1f, 30f, 50f));
        Parede(new Vector3(0f, 8f, 22.5f), new Vector3(50f, 30f, 1f));
        Parede(new Vector3(0f, 8f, -18.5f), new Vector3(50f, 30f, 1f));
    }

    void Parede(Vector3 pos, Vector3 tamanho)
    {
        GameObject g = Kit.Grupo("Limite do mapa", raiz, pos).gameObject;
        g.layer = Kit.CamadaJogador; // a camera e os tiros atravessam o limite
        g.AddComponent<BoxCollider>().size = tamanho;
    }

    void Floresta()
    {
        for (float z = 21f; z > -8f; z -= 2.6f) Arvore(3f, z, true);
        for (float z = 21f; z > -16f; z -= 2.6f) Arvore(17f, z, true);
        for (float x = -14f; x < 16f; x += 2.6f) Arvore(x, -17.5f, true);
        Arvore(-3f, 9f, true);
        Arvore(-1f, -5f, true);

        // Floresta ao fundo, fora do mapa
        for (int i = 0; i < 130; i++)
        {
            float a = Random.Range(0f, Mathf.PI * 2f), r = Random.Range(27f, 46f);
            float x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r + 2f;
            if (x > -22.5f && x < 20f && z > -20f && z < 24.5f) continue;
            Arvore(x, z, false);
        }
        for (float z = -17f; z < 13f; z += 3.4f) Arvore(-22.5f + Random.Range(-0.6f, 0.3f), z, false);
    }

    void Arvore(float x, float z, bool solida)
    {
        Transform t = Kit.Grupo("Pinheiro", fixo, new Vector3(x, 0f, z));
        if (solida)
        {
            CapsuleCollider c = t.gameObject.AddComponent<CapsuleCollider>();
            c.radius = 1.1f;
            c.height = 8f;
            c.center = new Vector3(0f, 3f, 0f);
        }
        Material folha = Pele.Mat("galho", Kit.Cor(Random.value < 0.5f ? 0xE0E6D4 : 0xC4D0C0), "Folha"), casca = Pele.Mat("casca", Color.white);
        if (folha != null && casca != null)
        {
            int modelo = Random.Range(0, 5);
            float alto = solida ? Random.Range(1f, 1.3f) : Random.Range(1.2f, 2f), largo = solida ? Random.Range(0.95f, 1.1f) : alto * 0.85f;
            Vector3 escala = new Vector3(largo, alto, largo);
            t.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Vestir(Mata.Copa(modelo), t, Vector3.zero, escala, folha);
            Vestir(Mata.Tronco(modelo), t, Vector3.zero, escala, casca);
            return;
        }
        float e = solida ? Random.Range(1f, 1.3f) : Random.Range(1.1f, 1.9f);
        Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 0.5f * e, 0f), new Vector3(0.38f, 0.6f, 0.38f) * e, MadeiraEscura);
        Color verde = Verdes[Random.Range(0, Verdes.Length)];
        for (int i = 0; i < 5; i++)
        {
            float largura = (3.3f - i * 0.56f) * (solida ? 1f : e);
            Color c = Color.Lerp(verde, Kit.Cor(0x8FAA58), i * 0.07f);
            GameObject g = Forma(Kit.Pinheiro(), t, new Vector3(0f, (0.75f + i * 0.82f) * e, 0f),
                                     new Vector3(largura, 1.55f * e, largura), c);
            g.transform.localRotation = Quaternion.Euler(Random.Range(-3f, 3f), Random.Range(0f, 360f), Random.Range(-3f, 3f));
        }
    }

    // ---------- CASA ----------
    void Casa()
    {
        float larg = CasaDir - CasaEsq, prof = CasaFundo - CasaFrente;
        float cx = (CasaEsq + CasaDir) / 2f, cz = (CasaFrente + CasaFundo) / 2f, f = CasaFrente;
        Caixa(fixo, new Vector3(cx, Teto / 2f, cz), new Vector3(larg, Teto, prof), Vermelho, true).name = "Casa";
        Caixa(fixo, new Vector3(cx, 0.15f, cz), new Vector3(larg + 0.16f, 0.3f, prof + 0.16f), Pedra);
        bool comTextura = Pele.Mat("parede", Color.white) != null;
        for (float y = 0.6f; y < Teto && !comTextura; y += 0.36f)
            Caixa(fixo, new Vector3(cx, y, cz), new Vector3(larg + 0.04f, 0.035f, prof + 0.04f), VermelhoEscuro);
        for (int i = 0; i < 4; i++)
            Caixa(fixo, new Vector3(i % 2 == 0 ? CasaEsq : CasaDir, Teto / 2f, i < 2 ? f : CasaFundo), new Vector3(0.3f, Teto, 0.3f), Branco);

        // Telhado: piso de madeira e mureta, aberta em cima da escada
        Caixa(fixo, new Vector3(cx, Teto + 0.01f, cz), new Vector3(larg, 0.04f, prof), Madeira);
        for (float x = CasaEsq + 0.75f; x < CasaDir && !comTextura; x += 0.75f)
            Caixa(fixo, new Vector3(x, Teto + 0.035f, cz), new Vector3(0.04f, 0.02f, prof), MadeiraEscura);
        float fimVao = EscadaX + 0.9f;
        Caixa(fixo, new Vector3((fimVao + CasaDir) / 2f, Teto + 0.25f, f + 0.12f), new Vector3(CasaDir - fimVao, 0.5f, 0.24f), Branco, true);
        Caixa(fixo, new Vector3(CasaDir - 0.12f, Teto + 0.25f, cz), new Vector3(0.24f, 0.5f, prof), Branco, true);
        Caixa(fixo, new Vector3(cx, Teto + 0.25f, CasaFundo - 0.12f), new Vector3(larg, 0.5f, 0.24f), Branco, true);

        // Chamine
        Caixa(fixo, new Vector3(-6.8f, Teto + 0.9f, 20f), new Vector3(1f, 1.8f, 1f), Tijolo, true);
        Caixa(fixo, new Vector3(-6.8f, Teto + 1.85f, 20f), new Vector3(1.2f, 0.2f, 1.2f), Pedra);

        // Porta vermelha com batente, degrau, toldo e luz
        Caixa(fixo, new Vector3(PortaX, 1.4f, f - 0.04f), new Vector3(2f, 2.8f, 0.14f), Branco);
        Caixa(fixo, new Vector3(PortaX, 1.3f, f - 0.1f), new Vector3(1.54f, 2.6f, 0.06f), Kit.Cor(0x1A1113));
        Caixa(fixo, new Vector3(PortaX, 0.06f, f - 0.6f), new Vector3(2.4f, 0.12f, 1.2f), Pedra);
        porta = Kit.Grupo("Porta", raiz, new Vector3(PortaX - 0.75f, 0f, f - 0.16f));
        Color vp = Kit.Cor(0xD3202B);
        Material imagem = Pele.Mat("porta", Color.white);
        if (imagem != null)
        {
            Caixa(porta, new Vector3(0.75f, 1.3f, 0.02f), new Vector3(1.5f, 2.5f, 0.1f), MadeiraEscura);
            for (int s = -1; s <= 1; s += 2) // frente e verso
            {
                GameObject face = Vestir(QuadroDaPorta(), porta, new Vector3(0.75f, 1.3f, 0.02f + s * 0.053f), new Vector3(1.5f, 2.5f, 1f), imagem);
                face.transform.localRotation = Quaternion.Euler(0f, s < 0 ? 0f : 180f, 0f);
            }
        }
        else
        {
            Caixa(porta, new Vector3(0.75f, 1.3f, 0f), new Vector3(1.5f, 2.5f, 0.1f), vp);
            Caixa(porta, new Vector3(0.75f, 1.9f, -0.06f), new Vector3(1.1f, 0.85f, 0.04f), VermelhoEscuro);
            Caixa(porta, new Vector3(0.75f, 0.75f, -0.06f), new Vector3(1.1f, 0.95f, 0.04f), VermelhoEscuro);
            Peca(PrimitiveType.Sphere, porta, new Vector3(1.36f, 1.25f, -0.12f), Vector3.one * 0.13f, Kit.Cor(0xE9B93A));
            Caixa(porta, new Vector3(1.36f, 1.05f, -0.07f), new Vector3(0.12f, 0.2f, 0.05f), Metal);
        }
        GameObject toldo = Caixa(fixo, new Vector3(PortaX, 3.05f, f - 0.65f), new Vector3(2.8f, 0.12f, 1.5f), MadeiraEscura);
        toldo.transform.localRotation = Quaternion.Euler(-14f, 0f, 0f);
        Peca(PrimitiveType.Sphere, fixo, new Vector3(PortaX + 1.35f, 2.3f, f - 0.2f), Vector3.one * 0.24f, LuzQuente, false, 1.6f);
        Kit.Luz(raiz, new Vector3(PortaX + 1.35f, 2.3f, f - 0.7f), LuzQuente, 7f, 1.6f);

        Janela(-9.3f, f);
        Janela(-16.6f, f);

        // Escada
        for (int s = -1; s <= 1; s += 2)
            Caixa(fixo, new Vector3(EscadaX + s * 0.42f, 2.45f, f - 0.14f), new Vector3(0.1f, 4.9f, 0.12f), Madeira);
        for (float y = 0.35f; y < 4.8f; y += 0.4f)
            Caixa(fixo, new Vector3(EscadaX, y, f - 0.14f), new Vector3(0.84f, 0.08f, 0.1f), Madeira);
    }

    static Mesh quadroDaPorta;
    static Mesh QuadroDaPorta()
    {
        if (quadroDaPorta != null) return quadroDaPorta;
        Mesh m = new Mesh();
        m.vertices = new[] { new Vector3(-0.5f, -0.5f, 0f), new Vector3(-0.5f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0f), new Vector3(0.5f, -0.5f, 0f) };
        m.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
        m.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
        m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        m.RecalculateBounds();
        quadroDaPorta = m;
        return m;
    }

    void Janela(float x, float f)
    {
        float l = x < -15f ? 1f : 2.2f;
        Caixa(fixo, new Vector3(x, 2.05f, f - 0.03f), new Vector3(l + 0.3f, 1.7f, 0.14f), Branco);
        Caixa(fixo, new Vector3(x, 2.05f, f - 0.08f), new Vector3(l, 1.4f, 0.08f), Kit.Cor(0xFFD98A), false, 0.75f);
        Caixa(fixo, new Vector3(x, 2.05f, f - 0.13f), new Vector3(0.08f, 1.4f, 0.05f), Branco);
        Caixa(fixo, new Vector3(x, 2.05f, f - 0.13f), new Vector3(l, 0.08f, 0.05f), Branco);
        Caixa(fixo, new Vector3(x, 1.08f, f - 0.22f), new Vector3(l + 0.4f, 0.28f, 0.36f), Madeira);
        for (float d = -l / 2f; d <= l / 2f; d += 0.28f)
            Peca(PrimitiveType.Sphere, fixo, new Vector3(x + d, 1.28f, f - 0.24f), new Vector3(0.26f, 0.22f, 0.26f),
                     Random.value > 0.4f ? Verdes[3] : Kit.Cor(0xE9B93A));
    }

    // ---------- LOJA NO TELHADO ----------
    void Loja()
    {
        Transform t = Kit.Grupo("Loja", fixo, PosLoja);
        Caixa(t, new Vector3(0f, 0.5f, 0f), new Vector3(3.2f, 1f, 0.8f), Madeira, true);
        Caixa(t, new Vector3(0f, 1.03f, 0f), new Vector3(3.5f, 0.1f, 1f), MadeiraEscura);
        for (float x = -1.2f; x <= 1.3f; x += 0.6f)
            Caixa(t, new Vector3(x, 0.5f, -0.41f), new Vector3(0.05f, 0.96f, 0.04f), MadeiraEscura);
        for (int s = -1; s <= 1; s += 2)
        {
            Caixa(t, new Vector3(s * 1.6f, 1.45f, 0.35f), new Vector3(0.12f, 2.9f, 0.12f), MadeiraEscura);
            Caixa(t, new Vector3(s * 1.6f, 1.3f, -0.95f), new Vector3(0.08f, 2.6f, 0.08f), MadeiraEscura);
        }
        for (int i = 0; i < 8; i++)
        {
            GameObject g = Caixa(t, new Vector3(-1.575f + i * 0.45f, 2.78f, -0.35f), new Vector3(0.45f, 0.08f, 1.9f), i % 2 == 0 ? Kit.Cor(0xD8CDB8) : Listra);
            g.transform.localRotation = Quaternion.Euler(-13f, 0f, 0f);
        }
        // Maletas de vida no balcao
        for (int i = -1; i <= 1; i++)
        {
            Transform k = Kit.Grupo("Kit de vida", t, new Vector3(i * 0.95f, 1.3f, 0f));
            float e = i == 0 ? 1f : 0.7f;
            k.localScale = Vector3.one * e;
            k.localPosition = new Vector3(i * 0.95f, 1.08f + 0.22f * e, 0f);
            Caixa(k, Vector3.zero, new Vector3(0.65f, 0.44f, 0.3f), Color.white, false, 0.15f);
            Caixa(k, new Vector3(0f, 0f, -0.01f), new Vector3(0.32f, 0.1f, 0.32f), Vermelho, false, 0.5f);
            Caixa(k, new Vector3(0f, 0f, -0.01f), new Vector3(0.1f, 0.32f, 0.32f), Vermelho, false, 0.5f);
            Caixa(k, new Vector3(0f, 0.26f, 0f), new Vector3(0.24f, 0.06f, 0.08f), Metal);
        }
        Kit.Luz(raiz, PosLoja + new Vector3(0f, 2.2f, -0.8f), LuzQuente, 7f, 1.6f);
    }

    // ---------- ENFEITES ----------
    void Barris(Vector3 b)
    {
        for (int i = 0; i < (int)b.z; i++)
        {
            Transform t = Kit.Grupo("Barril", fixo, new Vector3(b.x, i * 2.2f, b.y));
            CapsuleCollider c = t.gameObject.AddComponent<CapsuleCollider>();
            c.radius = 1.2f;
            c.height = 4.6f;
            c.center = new Vector3(0f, 1.1f, 0f);
            Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 1.1f, 0f), new Vector3(2.3f, 1.08f, 2.3f), Laranja);
            Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 1.1f, 0f), new Vector3(2.42f, 0.42f, 2.42f), Laranja);
            for (int k = 0; k < 4; k++)
                Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 0.12f + k * 0.65f, 0f), new Vector3(2.48f, 0.05f, 2.48f), Metal);
            Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 2.17f, 0f), new Vector3(2.05f, 0.03f, 2.05f), Laranja);
        }
    }

    void Rocha(float x, float z, float tam)
    {
        GameObject g = Forma(Kit.Pedra(), fixo, new Vector3(x, tam * 0.28f, z), new Vector3(tam * 1.5f, tam, tam * 1.25f),
                                 Pedra);
        g.name = "Pedra";
        g.transform.localRotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 360f), 0f);
        if (tam > 0.6f) g.AddComponent<SphereCollider>().radius = 0.5f;
    }

    void Arbusto(float x, float z)
    {
        Material folha = Pele.Mat("galho", Kit.Cor(0xD6E0B8), "Folha");
        if (folha != null)
        {
            for (int i = 0; i < 2; i++)
                Vestir(Mata.Moita(Random.Range(0, 3)), fixo, new Vector3(x + i * 0.6f - 0.3f, 0f, z + Random.Range(-0.3f, 0.3f)),
                       Vector3.one * Random.Range(0.9f, 1.3f), folha).transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            return;
        }
        for (int i = 0; i < 5; i++)
        {
            float t = Random.Range(0.5f, 0.95f);
            GameObject g = Forma(Kit.Pedra(), fixo, new Vector3(x + Random.Range(-0.5f, 0.5f), t * 0.35f, z + Random.Range(-0.5f, 0.5f)),
                                     new Vector3(t * 1.2f, t, t * 1.2f), Verdes[Random.Range(1, 4)]);
            g.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        }
    }

    void Poste(float x, float z, float lado)
    {
        Caixa(fixo, new Vector3(x, 1.5f, z), new Vector3(0.16f, 3f, 0.16f), MadeiraEscura, true);
        Caixa(fixo, new Vector3(x + lado * 0.35f, 2.85f, z), new Vector3(0.8f, 0.1f, 0.1f), MadeiraEscura);
        Caixa(fixo, new Vector3(x + lado * 0.65f, 2.45f, z), new Vector3(0.24f, 0.34f, 0.24f), LuzQuente, false, 1.6f);
        Caixa(fixo, new Vector3(x + lado * 0.65f, 2.66f, z), new Vector3(0.34f, 0.08f, 0.34f), Metal);
        Kit.Luz(raiz, new Vector3(x + lado * 0.65f, 2.2f, z), LuzQuente, 8f, 1.7f);
    }

    void Caixote(float x, float y, float z, float giro)
    {
        Transform t = Kit.Grupo("Caixote", fixo, new Vector3(x, y + 0.5f, z));
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        Caixa(t, Vector3.zero, Vector3.one * 0.94f, Madeira, true);
        for (int a = -1; a <= 1; a += 2)
            for (int b = -1; b <= 1; b += 2)
            {
                Caixa(t, new Vector3(a * 0.45f, 0f, b * 0.45f), new Vector3(0.12f, 1f, 0.12f), MadeiraEscura);
                Caixa(t, new Vector3(0f, a * 0.45f, b * 0.45f), new Vector3(1f, 0.12f, 0.12f), MadeiraEscura);
                Caixa(t, new Vector3(a * 0.45f, b * 0.45f, 0f), new Vector3(0.12f, 0.12f, 1f), MadeiraEscura);
            }
    }

    void Enfeites()
    {
        Rocha(-10f, 0.5f, 1.1f); Rocha(-6f, -14.6f, 1f); Rocha(13.6f, 5f, 1f); Rocha(6.2f, -3f, 0.9f);
        Rocha(13.8f, -6f, 1.3f); Rocha(-18.6f, 2f, 1.1f); Rocha(-4.2f, 1f, 0.8f);
        for (int i = 0; i < 40; i++)
        {
            Vector2 p = new Vector2(Random.Range(-19f, 15f), Random.Range(-15f, 13f));
            if (DistanciaDaTrilha(p) > 1.2f) Rocha(p.x, p.y, Random.Range(0.12f, 0.32f));
        }
        float[,] arbustos = { { 5.4f, 12f }, { 5.2f, 3.4f }, { 14.4f, 10f }, { 14.6f, 0f }, { -19f, 7f }, { -0.5f, 12.5f }, { -1f, 17f }, { -18.8f, -9f }, { 12f, -14.8f }, { -4f, 5.8f } };
        for (int i = 0; i < arbustos.GetLength(0); i++) Arbusto(arbustos[i, 0], arbustos[i, 1]);

        Poste(6.2f, 7f, 1f); Poste(13.2f, -10.5f, -1f); Poste(-4.8f, -8f, -1f); Poste(-16.2f, -12.4f, -1f);
        Caixote(-5.7f, 0f, 12.8f, 8f); Caixote(-6.9f, 0f, 13f, -5f); Caixote(-6.2f, 1f, 12.9f, 20f); Caixote(-18.8f, 0f, -1.5f, 30f);

        // Tronco caido
        GameObject tronco = Peca(PrimitiveType.Cylinder, fixo, new Vector3(-12.5f, 0.32f, -8.5f), new Vector3(0.7f, 1.6f, 0.7f), MadeiraEscura, true);
        tronco.transform.localRotation = Quaternion.Euler(90f, 65f, 0f);

        // Cerca na borda esquerda
        for (float z = -16f; z < 13.5f; z += 1.8f)
        {
            Caixa(fixo, new Vector3(-19.85f, 0.55f, z), new Vector3(0.14f, 1.1f, 0.14f), Madeira);
            for (int k = 0; k < 2; k++)
                Caixa(fixo, new Vector3(-19.85f, 0.45f + k * 0.4f, z + 0.9f), new Vector3(0.07f, 0.12f, 1.8f), Madeira)
                    .transform.localRotation = Quaternion.Euler(Random.Range(-3f, 3f), 0f, 0f);
        }

        // Lapides perto da chave
        for (int i = 0; i < 3; i++)
        {
            Transform t = Kit.Grupo("Lapide", fixo, new Vector3(-15.4f + i * 1.7f, 0f, -15.5f));
            t.localRotation = Quaternion.Euler(Random.Range(-6f, 6f), Random.Range(-12f, 12f), Random.Range(-7f, 7f));
            Caixa(t, new Vector3(0f, 0.4f, 0f), new Vector3(0.7f, 0.8f, 0.18f), Pedra, true);
            Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 0.8f, 0f), new Vector3(0.7f, 0.09f, 0.7f), Pedra)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }

        // Acampamento onde o jogador comeca
        Vector3 fogo = new Vector3(13f, 0f, 15.5f);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            Forma(Kit.Pedra(), fixo, fogo + new Vector3(Mathf.Cos(a) * 0.55f, 0.08f, Mathf.Sin(a) * 0.55f), Vector3.one * 0.32f, Pedra);
        }
        for (int i = 0; i < 3; i++)
        {
            GameObject lenha = Peca(PrimitiveType.Cylinder, fixo, fogo + new Vector3(0f, 0.14f, 0f), new Vector3(0.13f, 0.42f, 0.13f), MadeiraEscura);
            lenha.transform.localRotation = Quaternion.Euler(80f, i * 60f, 0f);
        }
        Color[] cores = { Kit.Cor(0xF2641A), Kit.Cor(0xFFA126), Kit.Cor(0xFFE07A) };
        for (int i = 0; i < 3; i++)
            chamas.Add(Forma(Kit.Pinheiro(), raiz, fogo + new Vector3(0f, 0.2f, 0f), Vector3.one * 0.5f, cores[i], 1.8f).transform);
        luzFogueira = Kit.Luz(raiz, fogo + new Vector3(0f, 1f, 0f), Kit.Cor(0xFF9440), 9f, 2.2f);

        Transform barraca = Kit.Grupo("Barraca", fixo, new Vector3(13.4f, 0f, 19f));
        for (int s = -1; s <= 1; s += 2)
        {
            GameObject lona = Caixa(barraca, new Vector3(s * 0.68f, 0.85f, 0f), new Vector3(0.07f, 2.2f, 2.6f), Kit.Cor(0x3F6E74), true);
            lona.transform.localRotation = Quaternion.Euler(0f, 0f, s * 39f);
        }
        Caixa(barraca, new Vector3(0f, 0.04f, 0f), new Vector3(2.4f, 0.06f, 2.4f), Kit.Cor(0x2B4A50));
    }
}
