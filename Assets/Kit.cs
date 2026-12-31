using System.Collections.Generic;
using UnityEngine;

// Ferramentas para montar coisas por codigo: cores, materiais, pecas e malhas.
public static class Kit
{
    // Camadas que a Unity ja traz prontas
    public const int CamadaJogador = 2;   // "Ignore Raycast"
    public const int CamadaZumbi = 4;     // "Water", aqui usada so para separar os zumbis
    public const int SoCenario = ~((1 << CamadaJogador) | (1 << CamadaZumbi));
    public const int TudoMenosJogador = ~(1 << CamadaJogador);

    static readonly Dictionary<string, Material> materiais = new Dictionary<string, Material>();
    static Material modelo;
    static Mesh pinheiro, diamante;

    // Altura do chao, ou do degrau, embaixo de um ponto
    public static float Chao(Vector3 p)
    {
        RaycastHit hit;
        return Physics.Raycast(p + Vector3.up, Vector3.down, out hit, 3f, SoCenario) ? hit.point.y : 0f;
    }

    public static Color Cor(int hex)
    {
        return new Color(((hex >> 16) & 255) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f);
    }

    // Um material por cor, reaproveitado, para o jogo ficar leve
    public static Material Mat(Color cor, float brilho = 0f)
    {
        string chave = cor.r + "|" + cor.g + "|" + cor.b + "|" + brilho;
        Material m;
        if (materiais.TryGetValue(chave, out m) && m != null) return m;
        if (modelo == null)
        {
            GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            modelo = new Material(g.GetComponent<Renderer>().sharedMaterial);
            Object.DestroyImmediate(g);
            if (modelo.HasProperty("_Glossiness")) modelo.SetFloat("_Glossiness", 0.08f);
            if (modelo.HasProperty("_Smoothness")) modelo.SetFloat("_Smoothness", 0.08f);
        }
        m = new Material(modelo);
        m.color = cor;
        if (brilho > 0f)
        {
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", cor * brilho);
        }
        materiais[chave] = m;
        return m;
    }

    public static GameObject Peca(PrimitiveType tipo, Transform pai, Vector3 pos, Vector3 escala, Color cor,
                                  bool solido = false, float brilho = 0f)
    {
        GameObject g = GameObject.CreatePrimitive(tipo);
        if (!solido) Object.DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(pai, false);
        g.transform.localPosition = pos;
        g.transform.localScale = escala;
        g.GetComponent<Renderer>().sharedMaterial = Mat(cor, brilho);
        return g;
    }

    public static GameObject Caixa(Transform pai, Vector3 pos, Vector3 escala, Color cor, bool solido = false, float brilho = 0f)
    {
        return Peca(PrimitiveType.Cube, pai, pos, escala, cor, solido, brilho);
    }

    public static GameObject Forma(Mesh malha, Transform pai, Vector3 pos, Vector3 escala, Color cor, float brilho = 0f)
    {
        GameObject g = Peca(PrimitiveType.Cube, pai, pos, escala, cor, false, brilho);
        g.GetComponent<MeshFilter>().sharedMesh = malha;
        return g;
    }

    public static Transform Grupo(string nome, Transform pai, Vector3 pos)
    {
        GameObject g = new GameObject(nome);
        g.transform.SetParent(pai, false);
        g.transform.localPosition = pos;
        return g.transform;
    }

    public static Light Luz(Transform pai, Vector3 pos, Color cor, float alcance, float forca)
    {
        Light l = Grupo("Luz", pai, pos).gameObject.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = cor;
        l.range = alcance;
        l.intensity = forca;
        if (alcance > 7.5f) Filtro.Registrar(l);
        return l;
    }

    // Saia de galhos pontuda, como os pinheiros do desenho. Base em y = 0, altura 1.
    public static Mesh Pinheiro()
    {
        if (pinheiro != null) return pinheiro;
        const int lados = 18;
        Vector3[] borda = new Vector3[lados];
        for (int i = 0; i < lados; i++)
        {
            float a = i * Mathf.PI * 2f / lados;
            bool ponta = i % 2 == 0;
            float r = ponta ? 0.5f : 0.36f;
            borda[i] = new Vector3(Mathf.Cos(a) * r, ponta ? -0.12f : 0.06f, Mathf.Sin(a) * r);
        }
        List<Vector3> v = new List<Vector3>();
        for (int i = 0; i < lados; i++)
        {
            Vector3 p = borda[i], q = borda[(i + 1) % lados];
            v.Add(p); v.Add(Vector3.up); v.Add(q);
            v.Add(p); v.Add(q); v.Add(new Vector3(0f, 0.15f, 0f));
        }
        pinheiro = Malha(v);
        return pinheiro;
    }

    static readonly Mesh[] pedras = new Mesh[6];
    // Pedra arredondada e irregular, com raio perto de 0.5. Ha 6 modelos.
    public static Mesh Pedra(int modelo)
    {
        modelo %= pedras.Length;
        if (pedras[modelo] != null) return pedras[modelo];
        const int voltas = 28, aneis = 18;
        float m = modelo * 1.9f + 0.6f;
        Vector3[] v = new Vector3[(voltas + 1) * (aneis + 1)];
        Vector2[] uv = new Vector2[v.Length];
        for (int y = 0; y <= aneis; y++)
            for (int x = 0; x <= voltas; x++)
            {
                float a = x % voltas * Mathf.PI * 2f / voltas, b = y * Mathf.PI / aneis;
                Vector3 d = new Vector3(Mathf.Cos(a) * Mathf.Sin(b), Mathf.Cos(b), Mathf.Sin(a) * Mathf.Sin(b));
                float r = 1f + 0.12f * Mathf.Sin(d.x * 2.6f + m) * Mathf.Cos(d.z * 2.3f + m * 2f) + 0.07f * Mathf.Sin(d.y * 4.1f + d.x * 3f + m * 3f)
                        + 0.035f * Mathf.Sin(d.x * 7f + m) * Mathf.Sin(d.z * 8f + m * 1.3f) + 0.02f * Mathf.Sin(d.y * 11f + d.z * 6f + m);
                // Dois amassados, como os que a agua faz
                for (int k = 0; k < 2; k++)
                {
                    float g = m * 2.3f + k * 2.6f;
                    float perto = Mathf.Max(0f, Vector3.Dot(d, new Vector3(Mathf.Cos(g) * 0.92f, 0.38f, Mathf.Sin(g) * 0.92f)));
                    r -= 0.13f * Mathf.Pow(perto, 14f);
                }
                int i = y * (voltas + 1) + x;
                v[i] = d * r * 0.5f;
                // A imagem e vista de cima e desce pelos lados, sem emenda
                float longe = Mathf.Min(b / Mathf.PI * 0.72f, 0.49f);
                uv[i] = new Vector2(0.5f + Mathf.Cos(a + m) * longe, 0.5f + Mathf.Sin(a + m) * longe);
            }
        pedras[modelo] = Fechar(v, uv, voltas, aneis);
        return pedras[modelo];
    }

    public static Material MaterialDaPedra(int tom)
    {
        int[] cores = { 0xE6E0D8, 0xB9B2AA, 0xFFFAF2, 0xD2C4B2 };
        return Pele.Mat("rocha", Cor(cores[tom % cores.Length])) ?? Mat(Cor(0x7D7468));
    }

    // Liga os aneis em triangulos virados para fora e calcula as normais, sem emenda na volta
    public static Mesh Fechar(Vector3[] v, Vector2[] uv, int voltas, int aneis)
    {
        int l = voltas + 1;
        List<int> t = new List<int>();
        Vector3[] n = new Vector3[v.Length];
        Vector3 centro = (v[0] + v[v.Length - 1]) / 2f;
        for (int y = 0; y < aneis; y++)
            for (int x = 0; x < voltas; x++)
            {
                int a = y * l + x, b = a + 1, c = a + l, d = c + 1;
                foreach (int[] f in new[] { new[] { a, b, d }, new[] { a, d, c } })
                {
                    Vector3 face = Vector3.Cross(v[f[1]] - v[f[0]], v[f[2]] - v[f[0]]);
                    if (Vector3.Dot(face, v[f[0]] + v[f[1]] + v[f[2]] - centro * 3f) < 0f)
                    {
                        face = -face;
                        t.Add(f[0]); t.Add(f[2]); t.Add(f[1]);
                    }
                    else { t.Add(f[0]); t.Add(f[1]); t.Add(f[2]); }
                    foreach (int i in f) n[i] += face;
                }
            }
        for (int y = 0; y <= aneis; y++)
        {
            int a = y * l, b = a + voltas;
            n[a] = n[b] = n[a] + n[b];
        }
        for (int i = 0; i < n.Length; i++) n[i] = n[i].sqrMagnitude > 0f ? n[i].normalized : (v[i] - centro).normalized;
        Mesh m = new Mesh();
        m.vertices = v;
        m.normals = n;
        m.uv = uv;
        m.triangles = t.ToArray();
        m.RecalculateBounds();
        return m;
    }

    // Normais suaves: cada ponto recebe a media das faces em volta
    public static Vector3[] Normais(Vector3[] v, List<int> t)
    {
        Vector3[] n = new Vector3[v.Length];
        for (int i = 0; i < t.Count; i += 3)
        {
            Vector3 face = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
            n[t[i]] += face; n[t[i + 1]] += face; n[t[i + 2]] += face;
        }
        for (int i = 0; i < n.Length; i++) n[i] = n[i].sqrMagnitude > 0f ? n[i].normalized : Vector3.up;
        return n;
    }

    // Diamante lapidado, largura 1
    public static Mesh Diamante()
    {
        if (diamante != null) return diamante;
        const int lados = 8;
        List<Vector3> v = new List<Vector3>();
        for (int i = 0; i < lados; i++)
        {
            float a = i * Mathf.PI * 2f / lados, b = (i + 1) * Mathf.PI * 2f / lados;
            Vector3 p = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), q = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b));
            Vector3 meia = Vector3.up * 0.14f, alto = Vector3.up * 0.34f, ponta = Vector3.down * 0.45f;
            v.Add(p * 0.28f + alto); v.Add(Vector3.zero + alto); v.Add(q * 0.28f + alto);
            v.Add(p * 0.5f + meia); v.Add(p * 0.28f + alto); v.Add(q * 0.28f + alto);
            v.Add(p * 0.5f + meia); v.Add(q * 0.28f + alto); v.Add(q * 0.5f + meia);
            v.Add(ponta); v.Add(p * 0.5f + meia); v.Add(q * 0.5f + meia);
        }
        diamante = Malha(v);
        return diamante;
    }

    static Mesh Malha(List<Vector3> v)
    {
        int[] t = new int[v.Count];
        for (int i = 0; i < t.Length; i++) t[i] = i;
        Mesh m = new Mesh();
        m.vertices = v.ToArray();
        m.triangles = t;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    // Suavizacao que nao depende da velocidade do computador
    public static float Suave(float rapidez) { return 1f - Mathf.Exp(-rapidez * Time.deltaTime); }
}

// Pedacinhos que voam e somem: poeira, faiscas, lascas.
public class Lasca : MonoBehaviour
{
    Vector3 vel;
    float vida, total, tamanho;

    public static void Soltar(Transform pai, Vector3 onde, Color cor, int quantas, float forca, float tamanho = 0.09f, float brilho = 0f)
    {
        for (int i = 0; i < quantas; i++)
        {
            GameObject g = Kit.Caixa(pai, onde, Vector3.one * tamanho, cor, false, brilho);
            Lasca l = g.AddComponent<Lasca>();
            l.vel = new Vector3(Random.Range(-1f, 1f), Random.Range(0.3f, 1.5f), Random.Range(-1f, 1f)) * forca;
            l.total = l.vida = Random.Range(0.3f, 0.6f);
            l.tamanho = tamanho;
        }
    }

    void Update()
    {
        vida -= Time.deltaTime;
        if (vida <= 0f) { Destroy(gameObject); return; }
        vel += Vector3.down * 9f * Time.deltaTime;
        transform.position += vel * Time.deltaTime;
        transform.Rotate(300f * Time.deltaTime, 200f * Time.deltaTime, 0f);
        transform.localScale = Vector3.one * tamanho * (vida / total);
    }
}
