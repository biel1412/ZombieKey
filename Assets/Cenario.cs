using System.Collections.Generic;
using UnityEngine;

// O que todo cenario tem em comum: ceu, luz, chao, grama, arvores e pecas prontas.
// Cada fase tem o seu proprio arquivo: Cenario1 (casa vermelha), Cenario2 (praca, nas fases 2 e 4),
// Cenario3 (casa por dentro) e CenarioFloresta (a floresta cercada por muros).
public abstract class Cenario
{
    protected static readonly Color Vermelho = Kit.Cor(0xB3262B), VermelhoEscuro = Kit.Cor(0x8E1B22), Branco = Kit.Cor(0xEDE3D0);
    protected static readonly Color Madeira = Kit.Cor(0x7A4E2C), MadeiraEscura = Kit.Cor(0x4F321D), Laranja = Kit.Cor(0xE0761B);
    protected static readonly Color Metal = Kit.Cor(0x3B3A40), LuzQuente = Kit.Cor(0xFFC46B), Pedra = Kit.Cor(0x85838A);
    protected static readonly Color Nevoa = Kit.Cor(0x665356);
    protected static readonly Color Tijolo = Kit.Cor(0x7B4339), Listra = Kit.Cor(0xA8252B);
    protected static readonly Color Bege = Kit.Cor(0xB08F63), PedraAzul = Kit.Cor(0x8FA6B2), PedraLaranja = Kit.Cor(0xC9743A);
    protected static readonly Color[] Verdes = { Kit.Cor(0x1F5A35), Kit.Cor(0x276B3C), Kit.Cor(0x1A4C33), Kit.Cor(0x34743A) };

    public Transform porta;
    public Vector3 posPorta;                 // onde o jogador aperta E
    public Vector3 centroDoMenu = new Vector3(-3f, 1f, 4f);

    // Escada de subir com W (so existe em algumas fases)
    public bool temEscada;
    public float escadaX, escadaZ, escadaTopo;

    protected Transform raiz, fixo;
    // Retangulo jogavel
    protected float esq = -20f, dir = 18f, frente = -18f, fundo = 22f;

    protected abstract Vector2[][] Trilhas { get; }
    protected virtual float Lado { get { return 48f; } }      // metros que o desenho das trilhas cobre
    protected virtual int Capim { get { return 1100; } }      // tufos de cada cor
    protected abstract void Construir();
    // Lugares onde nao nasce capim nem pedra
    protected virtual bool Ocupado(Vector2 p) { return false; }
    public virtual void Animar() { }
    public virtual void AoEntrar() { } // quando o jogador sai do menu
    // Quando o jogador volta para um cenario que ja existia
    public void Retomar()
    {
        CeuELuz();
        AoEntrar();
    }
    public virtual void AoPegarChave(int quantas) { }

    protected Cenario(Transform pai)
    {
        Random.InitState(1412);
        raiz = Kit.Grupo("Cenario", pai, Vector3.zero);
        fixo = Kit.Grupo("Parte fixa", raiz, Vector3.zero);
        CeuELuz();
        Chao();
        Construir();
        Grama();
        // Junta tudo o que nao se mexe, para o jogo rodar mais leve
        StaticBatchingUtility.Combine(fixo.gameObject);
        Random.InitState(System.Environment.TickCount);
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
        if (cor.Equals(Bege)) return Pele.Mat("reboco", Kit.Cor(0xF2E2CC));
        if (cor.Equals(PedraAzul)) return Pele.Mat("marmore", Color.white);
        if (cor.Equals(PedraLaranja)) return Pele.Mat("pedra", Kit.Cor(0xF09A58));
        return null;
    }

    protected static GameObject Caixa(Transform pai, Vector3 pos, Vector3 escala, Color cor, bool solido = false, float brilho = 0f)
    {
        Material m = brilho > 0f ? null : Textura(cor);
        return m == null ? Kit.Caixa(pai, pos, escala, cor, solido, brilho) : Pele.Caixa(pai, pos, escala, m, cor.Equals(Bege) ? 4f : cor.Equals(PedraAzul) ? 2.6f : 1.7f, solido,
            !cor.Equals(Bege) && !cor.Equals(PedraAzul)); // reboco e marmore nao tem veio para girar
    }

    protected static GameObject Peca(PrimitiveType tipo, Transform pai, Vector3 pos, Vector3 escala, Color cor, bool solido = false, float brilho = 0f)
    {
        GameObject g = Kit.Peca(tipo, pai, pos, escala, cor, solido, brilho);
        Material m = brilho > 0f ? null : Textura(cor);
        if (m != null) g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    protected static GameObject Forma(Mesh malha, Transform pai, Vector3 pos, Vector3 escala, Color cor, float brilho = 0f)
    {
        GameObject g = Kit.Forma(malha, pai, pos, escala, cor, brilho);
        Material m = brilho > 0f ? null : Textura(cor);
        if (m != null) g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    protected static GameObject Vestir(Mesh malha, Transform pai, Vector3 pos, Vector3 escala, Material m)
    {
        GameObject g = Kit.Forma(malha, pai, pos, escala, Color.white);
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    // Placa de madeira com uma seta, que marca a passagem para outro cenario
    public void Placa(Vector2 onde, float giro)
    {
        Transform t = Kit.Grupo("Placa", raiz, new Vector3(onde.x, 0f, onde.y));
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        Caixa(t, new Vector3(0f, 0.8f, 0f), new Vector3(0.12f, 1.6f, 0.12f), MadeiraEscura, true);
        Caixa(t, new Vector3(0f, 1.42f, -0.09f), new Vector3(1.05f, 0.42f, 0.07f), Madeira);
        Caixa(t, new Vector3(-0.05f, 1.42f, -0.135f), new Vector3(0.56f, 0.07f, 0.03f), Branco);
        for (int s = -1; s <= 1; s += 2)
            Caixa(t, new Vector3(0.17f, 1.42f + s * 0.07f, -0.135f), new Vector3(0.26f, 0.07f, 0.03f), Branco)
                .transform.localRotation = Quaternion.Euler(0f, 0f, -s * 42f);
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
        sol.color = Kit.Cor(0xFFC596);
        sol.intensity = 1.35f;
        sol.shadows = LightShadows.Soft;
        sol.shadowStrength = 0.88f;
        sol.shadowBias = 0.04f;
        sol.shadowNormalBias = 0.3f;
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
    protected static float DistanciaDaLinha(Vector2 p, Vector2[] linha)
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

    protected float DistanciaDaTrilha(Vector2 p)
    {
        float menor = 999f;
        for (int i = 0; i < Trilhas.Length; i++) // os atalhos sao um pouco mais estreitos
            menor = Mathf.Min(menor, DistanciaDaLinha(p, Trilhas[i]) + (i == 0 ? 0f : 0.35f));
        return menor;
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
            solo.SetFloat("_Lado", Lado);
            g.GetComponent<Renderer>().sharedMaterial = solo;
            return;
        }

        const int n = 768;
        float lado = Lado;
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
                px[y * n + x] = Color.Lerp(c, grama, Mathf.Clamp01((borda - lado / 2f + 4f) / 4f));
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
    Texture2D Mascara()
    {
        const int n = 384;
        float lado = Lado;
        Color[] px = new Color[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                Vector2 p = new Vector2((x + 0.5f) / n - 0.5f, (y + 0.5f) / n - 0.5f) * lado;
                float fino = Mathf.PerlinNoise(p.x * 1.7f + 90f, p.y * 1.7f + 90f);
                float grande = Mathf.PerlinNoise(p.x * 0.25f + 50f, p.y * 0.25f + 50f);
                float d = DistanciaDaTrilha(p) + (fino - 0.5f) * 1.1f;
                bool dentro = Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) < lado / 2f - 1f; // a borda precisa ser grama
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
            for (int i = 0; i < Capim; i++)
            {
                Vector2 p = new Vector2(Random.Range(esq + 0.2f, dir), Random.Range(frente, fundo));
                if (DistanciaDaTrilha(p) < 1.7f) continue;
                if (Ocupado(p)) continue;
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
            Vector2 p = new Vector2(Random.Range(esq + 1f, dir - 3f), Random.Range(frente + 3f, fundo - 1f));
            if (DistanciaDaTrilha(p) < 1.9f || Ocupado(p)) continue;
            float h = Random.Range(0.18f, 0.32f);
            Peca(PrimitiveType.Cylinder, fixo, new Vector3(p.x, h / 2f, p.y), new Vector3(0.02f, h / 2f, 0.02f), Verdes[1]);
            Peca(PrimitiveType.Sphere, fixo, new Vector3(p.x, h, p.y), new Vector3(0.1f, 0.06f, 0.1f), flores[i % 3]);
        }
    }

    // ---------- LIMITES E FLORESTA ----------
    protected void Parede(Vector3 pos, Vector3 tamanho)
    {
        GameObject g = Kit.Grupo("Limite do mapa", raiz, pos).gameObject;
        g.layer = Kit.CamadaJogador; // a camera e os tiros atravessam o limite
        g.AddComponent<BoxCollider>().size = tamanho;
    }

    protected void Arvore(float x, float z, bool solida)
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
    // ---------- LOJA NO TELHADO ----------
    // ---------- ENFEITES ----------
    protected void Barris(Vector3 b)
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

    protected void Rocha(float x, float z, float tam)
    {
        int modelo = Mathf.Abs(Mathf.RoundToInt(x * 7f + z * 13f));
        GameObject g = Vestir(Kit.Pedra(modelo), fixo, new Vector3(x, tam * 0.28f, z), new Vector3(tam * 1.5f, tam, tam * 1.25f), Kit.MaterialDaPedra(modelo / 2));
        g.name = "Pedra";
        g.transform.localRotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 360f), 0f);
        if (tam > 0.6f) g.AddComponent<SphereCollider>().radius = 0.5f;
    }

    protected void Arbusto(float x, float z)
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
            GameObject g = Forma(Kit.Pedra(i), fixo, new Vector3(x + Random.Range(-0.5f, 0.5f), t * 0.35f, z + Random.Range(-0.5f, 0.5f)),
                                     new Vector3(t * 1.2f, t, t * 1.2f), Verdes[Random.Range(1, 4)]);
            g.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        }
    }

    protected void Poste(float x, float z, float lado)
    {
        Caixa(fixo, new Vector3(x, 1.5f, z), new Vector3(0.16f, 3f, 0.16f), MadeiraEscura, true);
        Caixa(fixo, new Vector3(x + lado * 0.35f, 2.85f, z), new Vector3(0.8f, 0.1f, 0.1f), MadeiraEscura);
        Caixa(fixo, new Vector3(x + lado * 0.65f, 2.45f, z), new Vector3(0.24f, 0.34f, 0.24f), LuzQuente, false, 1.6f);
        Caixa(fixo, new Vector3(x + lado * 0.65f, 2.66f, z), new Vector3(0.34f, 0.08f, 0.34f), Metal);
        Kit.Luz(raiz, new Vector3(x + lado * 0.65f, 2.2f, z), LuzQuente, 8f, 1.7f);
    }

    protected void Caixote(float x, float y, float z, float giro)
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

    // ---------- PORTA ----------
    protected void CriarPorta(Vector3 dobradica, string textura)
    {
        porta = MontarPorta(raiz, dobradica, textura);
    }

    // Porta de 1,5 m que abre pelo lado esquerdo, com a frente para -z
    protected static Transform MontarPorta(Transform pai, Vector3 dobradica, string textura)
    {
        Transform porta = Kit.Grupo("Porta", pai, dobradica);
        Color vp = Kit.Cor(0xD3202B);
        Material imagem = Pele.Mat(textura, Color.white);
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
        return porta;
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

    // Floresta em volta do mapa, so para enfeitar
    protected void FlorestaAoRedor(int quantas, float de = 27f, float ate = 46f)
    {
        for (int i = 0; i < quantas; i++)
        {
            float a = Random.Range(0f, Mathf.PI * 2f), r = Random.Range(de, ate);
            float x = Mathf.Cos(a) * r, z = Mathf.Sin(a) * r + (frente + fundo) / 2f;
            if (x > esq - 2.5f && x < dir + 2f && z > frente - 2f && z < fundo + 2.5f) continue;
            Arvore(x, z, false);
        }
    }

    protected void PedrinhasSoltas(int quantas)
    {
        for (int i = 0; i < quantas; i++)
        {
            Vector2 p = new Vector2(Random.Range(esq + 1f, dir - 3f), Random.Range(frente + 3f, fundo - 1f));
            if (DistanciaDaTrilha(p) > 1.2f && !Ocupado(p)) Rocha(p.x, p.y, Random.Range(0.12f, 0.32f));
        }
    }

    // Trecho de cerca entre dois pontos
    protected void Cerca(Vector2 de, Vector2 ate)
    {
        Vector2 d = ate - de;
        int partes = Mathf.Max(1, (int)(d.magnitude / 1.8f));
        float passo = d.magnitude / partes, giro = Mathf.Atan2(d.x, d.y) * 180f / Mathf.PI;
        Transform t = Kit.Grupo("Cerca", fixo, new Vector3(de.x, 0f, de.y));
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        for (int i = 0; i <= partes; i++)
        {
            Caixa(t, new Vector3(0f, 0.55f, i * passo), new Vector3(0.14f, 1.1f, 0.14f), Madeira);
            for (int k = 0; k < 2 && i < partes; k++)
                Caixa(t, new Vector3(0f, 0.45f + k * 0.4f, (i + 0.5f) * passo), new Vector3(0.07f, 0.12f, passo), Madeira)
                    .transform.localRotation = Quaternion.Euler(Random.Range(-3f, 3f), 0f, 0f);
        }
    }
}
