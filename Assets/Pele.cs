using System.Collections.Generic;
using UnityEngine;

// Texturas do cenario, em Assets/Resources/Cenario. Se alguma faltar, a peca fica com a cor lisa.
public static class Pele
{
    static readonly Dictionary<string, Material> materiais = new Dictionary<string, Material>();
    static readonly Dictionary<string, Mesh> caixas = new Dictionary<string, Mesh>();

    public static Texture2D Imagem(string nome)
    {
        Texture2D t = Resources.Load<Texture2D>("Cenario/" + nome);
        if (t != null) t.anisoLevel = 8;
        return t;
    }

    // Material com textura, usando um dos shaders do projeto ou o padrao da Unity
    public static Material Mat(string nome, Color tom, string shader = null)
    {
        string chave = nome + "|" + shader + "|" + tom.r + "|" + tom.g + "|" + tom.b;
        Material m;
        if (materiais.TryGetValue(chave, out m) && m != null) return m;
        Texture2D t = Imagem(nome);
        if (t == null) return null;
        if (shader == null) m = Realista(nome) ?? new Material(Kit.Mat(Color.white));
        else
        {
            Shader s = Resources.Load<Shader>("Cenario/" + shader);
            if (s == null || !s.isSupported) return null;
            m = new Material(s);
        }
        m.mainTexture = t;
        m.color = tom;
        materiais[chave] = m;
        return m;
    }

    // Como cada imagem reage a luz: relevo em metros, brilho, sombra nas frestas e detalhe fino
    static Material Realista(string nome)
    {
        switch (nome)
        {
            case "muro": return Realista(0.05f, 0.18f, 0.7f, 5f, 0.3f);
            case "rocha": return Realista(0.03f, 0.22f, 0.6f, 5f, 0.5f);
            case "pedra": return Realista(0.02f, 0.2f, 0.6f, 5f, 0.4f);
            case "casca": return Realista(0.03f, 0.1f, 0.8f, 4f, 0.4f);
            case "parede": return Realista(0.014f, 0.22f, 0.6f, 5f, 0.25f);
            case "madeira": return Realista(0.012f, 0.3f, 0.6f, 5f, 0.25f);
            case "reboco": return Realista(0.016f, 0.12f, 0.5f, 7f, 0.4f);
            case "marmore": return Realista(0.003f, 0.62f, 0.2f, 6f, 0.1f);
            case "azulejo": return Realista(0.006f, 0.68f, 0.3f, 6f, 0.08f);
            case "pisolab": return Realista(0.004f, 0.6f, 0.3f, 6f, 0.12f);
            case "assoalho": return Realista(0.008f, 0.5f, 0.5f, 6f, 0.15f);
            case "carne": return Realista(0.016f, 0.72f, 0.7f, 6f, 0.15f);
            case "tecido": return Realista(0.01f, 0.06f, 0.4f, 9f, 0.4f);
            case "papel": return Realista(0.003f, 0.12f, 0.2f, 8f, 0.2f);
            case "porta": case "porta2": return Realista(0.02f, 0.42f, 0.5f, 5f, 0.12f);
            default: return Realista(0.01f, 0.2f, 0.5f, 5f, 0.25f);
        }
    }

    // Devolve null se o shader nao funcionar neste computador; ai vale o material padrao da Unity
    public static Material Realista(float relevo, float brilho, float frestas, float graoEscala, float graoForca)
    {
        Shader s = Resources.Load<Shader>("Cenario/Real");
        Texture2D grao = Imagem("grao");
        if (s == null || !s.isSupported || grao == null) return null;
        Material m = new Material(s);
        m.SetTexture("_Grao", grao);
        m.SetFloat("_Relevo", relevo);
        m.SetFloat("_Liso", brilho);
        m.SetFloat("_Fresta", frestas);
        m.SetFloat("_GraoEscala", graoEscala);
        m.SetFloat("_GraoForca", graoForca);
        return m;
    }

    static Material Brilhante(string chave, string imagem, Color cor)
    {
        Material m;
        if (materiais.TryGetValue(chave, out m) && m != null) return m;
        m = new Material(Kit.Mat(Color.white));
        Texture2D t = imagem == null ? null : Imagem(imagem);
        if (t != null) { m.mainTexture = t; m.color = Color.white; }
        else m.color = cor;
        if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", 0.9f);
        materiais[chave] = m;
        return m;
    }

    // Agua com ondas e folhas boiando
    public static Material Agua() { return Brilhante("agua brilhante", "agua", Kit.Cor(0x3E7A86)); }
    public static Material Vidro() { return Brilhante("vidro", null, Kit.Cor(0x24485C)); }

    static Mesh disco;
    // Disco deitado de raio 1
    public static Mesh Disco()
    {
        if (disco != null) return disco;
        const int n = 40;
        Vector3[] v = new Vector3[n + 1], no = new Vector3[n + 1];
        Vector2[] uv = new Vector2[n + 1];
        int[] t = new int[n * 3];
        for (int i = 0; i <= n; i++)
        {
            float a = i * Mathf.PI * 2f / n;
            v[i] = i == n ? Vector3.zero : new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            no[i] = Vector3.up;
            uv[i] = new Vector2(v[i].x, v[i].z);
            if (i == n) continue;
            t[i * 3] = n; t[i * 3 + 1] = (i + 1) % n; t[i * 3 + 2] = i;
        }
        disco = new Mesh();
        disco.vertices = v;
        disco.normals = no;
        disco.uv = uv;
        disco.triangles = t;
        disco.RecalculateBounds();
        return disco;
    }

    static Mesh discoInteiro;
    // O mesmo disco, com a imagem aparecendo inteira uma vez so
    public static Mesh DiscoInteiro()
    {
        if (discoInteiro != null) return discoInteiro;
        Mesh d = Disco();
        Vector2[] uv = d.uv;
        for (int i = 0; i < uv.Length; i++) uv[i] = uv[i] * 0.5f + new Vector2(0.5f, 0.5f);
        discoInteiro = new Mesh();
        discoInteiro.vertices = d.vertices;
        discoInteiro.normals = d.normals;
        discoInteiro.uv = uv;
        discoInteiro.triangles = d.triangles;
        discoInteiro.RecalculateBounds();
        return discoInteiro;
    }

    // Caixa com a textura em tamanho real. Os veios seguem o lado mais comprido de cada face.
    public static GameObject Caixa(Transform pai, Vector3 pos, Vector3 escala, Material mat, float metros, bool solido, bool girar = true)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        if (!solido) Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(pai, false);
        g.transform.localPosition = pos;
        g.transform.localScale = escala;
        g.GetComponent<MeshFilter>().sharedMesh = MalhaCaixa(escala, metros, pos, girar);
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    // Vidro transparente, com o shader Vidro. A transparencia vem no alfa da cor.
    public static Material Transparente(Color cor)
    {
        string chave = "transparente|" + cor.r + "|" + cor.g + "|" + cor.b + "|" + cor.a;
        Material m;
        if (materiais.TryGetValue(chave, out m) && m != null) return m;
        Shader s = Resources.Load<Shader>("Cenario/Vidro");
        if (s == null || !s.isSupported) return Vidro();
        m = new Material(s);
        m.color = cor;
        materiais[chave] = m;
        return m;
    }

    // Parede, piso ou teto: a textura continua de uma peca para a outra, porque segue a posicao no mundo.
    // As faces sao divididas em quadros de ate 1 m, para a luz das lampadas ficar suave.
    public static GameObject Bloco(Transform pai, Vector3 pos, Vector3 tam, Material mat, float metros, bool solido)
    {
        GameObject g = Kit.Grupo("Bloco", pai, pos).gameObject;
        Vector3[] normais = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        List<Vector3> v = new List<Vector3>(), n = new List<Vector3>();
        List<Vector2> uv = new List<Vector2>();
        List<int> t = new List<int>();
        foreach (Vector3 no in normais)
        {
            Vector3 b = Mathf.Abs(no.y) > 0.5f ? Vector3.forward : Vector3.up;
            Vector3 a = Vector3.Cross(no, b); // direita de quem olha a face de frente
            float la = Mathf.Abs(Vector3.Dot(a, tam)), lb = Mathf.Abs(Vector3.Dot(b, tam));
            int na = Mathf.Max(1, Mathf.CeilToInt(la)), nb = Mathf.Max(1, Mathf.CeilToInt(lb));
            Vector3 centro = Vector3.Scale(no, tam) * 0.5f;
            int k = v.Count;
            for (int y = 0; y <= nb; y++)
                for (int x = 0; x <= na; x++)
                {
                    Vector3 p = centro + a * ((x / (float)na - 0.5f) * la) + b * ((y / (float)nb - 0.5f) * lb);
                    v.Add(p);
                    n.Add(no);
                    uv.Add(new Vector2(Vector3.Dot(p + pos, a), Vector3.Dot(p + pos, b)) / metros);
                }
            for (int y = 0; y < nb; y++)
                for (int x = 0; x < na; x++)
                {
                    int i = k + y * (na + 1) + x, c = i + na + 1;
                    t.Add(i); t.Add(c); t.Add(c + 1);
                    t.Add(i); t.Add(c + 1); t.Add(i + 1);
                }
        }
        Mesh m = new Mesh();
        m.vertices = v.ToArray();
        m.normals = n.ToArray();
        m.uv = uv.ToArray();
        m.triangles = t.ToArray();
        m.RecalculateBounds();
        g.AddComponent<MeshFilter>().sharedMesh = m;
        g.AddComponent<MeshRenderer>().sharedMaterial = mat;
        if (solido) g.AddComponent<BoxCollider>().size = tam;
        return g;
    }

    public static Mesh MalhaCaixa(Vector3 e, float metros, Vector3 pos, bool girar)
    {
        // Cada peca comeca num ponto diferente da textura
        int sorte = Mathf.Abs((int)(pos.x * 7f + pos.y * 13f + pos.z * 5f)) % 8;
        string chave = e.x.ToString("0.00") + "|" + e.y.ToString("0.00") + "|" + e.z.ToString("0.00") + "|" + metros + "|" + sorte + girar;
        Mesh m;
        if (caixas.TryGetValue(chave, out m) && m != null) return m;

        Vector3[] normais = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        List<Vector3> v = new List<Vector3>(), n = new List<Vector3>();
        List<Vector2> uv = new List<Vector2>();
        List<int> t = new List<int>();
        foreach (Vector3 no in normais)
        {
            // a = direcao horizontal da face vista de fora, b = direcao vertical
            Vector3 b = Mathf.Abs(no.y) > 0.5f ? Vector3.forward * no.y : Vector3.up;
            Vector3 a = Vector3.Cross(no, b);
            float la = Mathf.Abs(Vector3.Dot(a, e)), lb = Mathf.Abs(Vector3.Dot(b, e));
            int k = v.Count;
            for (int i = 0; i < 4; i++)
            {
                float x = i == 0 || i == 1 ? -0.5f : 0.5f, y = i == 0 || i == 3 ? -0.5f : 0.5f;
                v.Add((no + (a * x + b * y) * 2f) * 0.5f);
                n.Add(no);
                float ua = x * la / metros, ub = y * lb / metros;
                uv.Add((girar && la > lb ? new Vector2(ub, ua) : new Vector2(ua, ub)) + new Vector2(sorte * 0.37f, sorte * 0.19f));
            }
            // Sentido horario visto de fora
            Vector3 cruz = Vector3.Cross(v[k + 1] - v[k], v[k + 2] - v[k]);
            bool certo = Vector3.Dot(cruz, no) > 0f;
            int[] ordem = certo ? new[] { 0, 1, 2, 0, 2, 3 } : new[] { 0, 2, 1, 0, 3, 2 };
            foreach (int i in ordem) t.Add(k + i);
        }
        m = new Mesh();
        m.vertices = v.ToArray();
        m.normals = n.ToArray();
        m.uv = uv.ToArray();
        m.triangles = t.ToArray();
        m.RecalculateBounds();
        caixas[chave] = m;
        return m;
    }
}

// Pinheiros e arbustos feitos com a imagem do galho.
public static class Mata
{
    const int Modelos = 5;
    static readonly Mesh[] copas = new Mesh[Modelos], troncos = new Mesh[Modelos], moitas = new Mesh[3];

    class Obra
    {
        public readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>();
        public readonly List<Vector2> uv = new List<Vector2>();
        public readonly List<Color> c = new List<Color>();
        public readonly List<int> t = new List<int>();

        public Mesh Fechar()
        {
            Mesh m = new Mesh();
            m.vertices = v.ToArray();
            m.normals = n.ToArray();
            m.uv = uv.ToArray();
            m.colors = c.ToArray();
            m.triangles = t.ToArray();
            m.RecalculateBounds();
            return m;
        }

        // Um galho: folha dobrada em tres pedacos, que cai na ponta
        public void Galho(Vector3 base0, float giro, float subida, float queda, float comp, float larg, float torce, float luz)
        {
            Quaternion q = Quaternion.Euler(0f, giro, 0f);
            Vector3 lado = q * Quaternion.Euler(0f, 0f, torce) * Vector3.right;
            Vector3 p = base0, fora = q * Vector3.forward;
            int k = v.Count;
            const int partes = 3;
            for (int i = 0; i <= partes; i++)
            {
                float f = i / (float)partes;
                Vector3 normal = (Vector3.up * 0.8f + fora * (0.35f + f * 0.5f)).normalized;
                float claro = luz * Mathf.Lerp(0.42f, 1.08f, f); // mais escuro perto do tronco
                for (int s = -1; s <= 1; s += 2)
                {
                    v.Add(p + lado * (s * larg * 0.5f));
                    n.Add((normal + lado * (s * 0.25f)).normalized);
                    uv.Add(new Vector2(s < 0 ? 0.01f : 0.99f, Mathf.Lerp(0.02f, 0.99f, f)));
                    c.Add(new Color(claro, claro, claro));
                }
                float ang = Mathf.Lerp(subida, queda, f);
                p += q * Quaternion.Euler(-ang, 0f, 0f) * Vector3.forward * (comp / partes);
            }
            for (int i = 0; i < partes; i++)
            {
                int a = k + i * 2;
                t.Add(a); t.Add(a + 2); t.Add(a + 1);
                t.Add(a + 1); t.Add(a + 2); t.Add(a + 3);
            }
        }
    }

    public static Mesh Copa(int i)
    {
        i = i % Modelos;
        if (copas[i] != null) return copas[i];
        Obra o = new Obra();
        float giro = Random.Range(0f, 360f);
        for (int anel = 0; anel < 13; anel++)
        {
            float f = anel / 12f;
            float y = Mathf.Lerp(0.55f, 5.35f, Mathf.Pow(f, 0.92f));
            int quantos = f < 0.35f ? 8 : f < 0.75f ? 7 : 5;
            float comp = Mathf.Lerp(1.95f, 0.5f, f);
            giro += 26f;
            for (int g = 0; g < quantos; g++)
            {
                float c = comp * Random.Range(0.82f, 1.12f);
                o.Galho(new Vector3(0f, y + Random.Range(-0.12f, 0.12f), 0f), giro + g * 360f / quantos + Random.Range(-10f, 10f),
                        Mathf.Lerp(8f, 50f, f), Mathf.Lerp(-32f, 8f, f), c, c * 0.92f, Random.Range(-16f, 16f), Random.Range(0.8f, 1.1f));
            }
        }
        for (int g = 0; g < 4; g++) o.Galho(new Vector3(0f, 5.2f, 0f), g * 90f, 82f, 88f, 0.95f, 0.6f, 0f, 1f); // ponta
        copas[i] = o.Fechar();
        return copas[i];
    }

    public static Mesh Moita(int i)
    {
        i = i % moitas.Length;
        if (moitas[i] != null) return moitas[i];
        Obra o = new Obra();
        for (int g = 0; g < 20; g++)
        {
            float c = Random.Range(0.6f, 1f), alto = g % 3 == 0 ? 72f : g % 3 == 1 ? 45f : 22f;
            o.Galho(new Vector3(Random.Range(-0.2f, 0.2f), 0.02f, Random.Range(-0.2f, 0.2f)), g * 137.5f, alto, alto - 35f, c, c * 0.85f, Random.Range(-15f, 15f), Random.Range(0.75f, 1.1f));
        }
        moitas[i] = o.Fechar();
        return moitas[i];
    }

    public static Mesh Tronco(int i)
    {
        i = i % Modelos;
        if (troncos[i] != null) return troncos[i];
        Obra o = new Obra();
        const int lados = 10, aneis = 7;
        float torto = Random.Range(0f, 10f);
        for (int y = 0; y <= aneis; y++)
        {
            float f = y / (float)aneis, alt = f * 5.6f;
            float raio = Mathf.Lerp(0.23f, 0.03f, f) + (y == 0 ? 0.1f : 0f); // raiz mais larga
            Vector3 centro = new Vector3(Mathf.Sin(f * 4f + torto), 0f, Mathf.Cos(f * 3f + torto)) * 0.05f * f;
            for (int x = 0; x <= lados; x++)
            {
                float a = x * Mathf.PI * 2f / lados;
                Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                o.v.Add(centro + d * raio + Vector3.up * (alt - (y == 0 ? 0.1f : 0f)));
                o.n.Add(d);
                o.uv.Add(new Vector2(x / (float)lados * 1.5f, alt * 0.7f));
                o.c.Add(Color.white);
            }
        }
        for (int y = 0; y < aneis; y++)
            for (int x = 0; x < lados; x++)
            {
                int a = y * (lados + 1) + x, b = a + lados + 1;
                o.t.Add(a); o.t.Add(b); o.t.Add(b + 1);
                o.t.Add(a); o.t.Add(b + 1); o.t.Add(a + 1);
            }
        troncos[i] = o.Fechar();
        return troncos[i];
    }
}
