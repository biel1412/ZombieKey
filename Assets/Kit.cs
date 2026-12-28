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
    static Mesh pinheiro, pedra, diamante;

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

    // Pedra facetada, raio perto de 0.5
    public static Mesh Pedra()
    {
        if (pedra != null) return pedra;
        const int voltas = 7, aneis = 5;
        Vector3[,] p = new Vector3[aneis + 1, voltas];
        for (int y = 0; y <= aneis; y++)
            for (int x = 0; x < voltas; x++)
            {
                float a = x * Mathf.PI * 2f / voltas, b = y * Mathf.PI / aneis;
                float r = y == 0 || y == aneis ? 0.46f : 0.42f + 0.12f * Mathf.Abs(Mathf.Sin(x * 12.9f + y * 78.2f));
                p[y, x] = new Vector3(Mathf.Cos(a) * Mathf.Sin(b), Mathf.Cos(b), Mathf.Sin(a) * Mathf.Sin(b)) * r;
            }
        List<Vector3> v = new List<Vector3>();
        for (int y = 0; y < aneis; y++)
            for (int x = 0; x < voltas; x++)
            {
                int n = (x + 1) % voltas;
                Vector3 a = p[y, x], b = p[y, n], c = p[y + 1, x], d = p[y + 1, n];
                v.Add(c); v.Add(a); v.Add(b);
                v.Add(c); v.Add(b); v.Add(d);
            }
        pedra = Malha(v);
        Vector2[] uv = new Vector2[v.Count]; // textura projetada pelo lado de cada face
        for (int i = 0; i < v.Count; i += 3)
        {
            Vector3 n = Vector3.Cross(v[i + 1] - v[i], v[i + 2] - v[i]);
            float ax = Mathf.Abs(n.x), ay = Mathf.Abs(n.y), az = Mathf.Abs(n.z);
            for (int k = i; k < i + 3; k++)
                uv[k] = ay > ax && ay > az ? new Vector2(v[k].x, v[k].z) : ax > az ? new Vector2(v[k].z, v[k].y) : new Vector2(v[k].x, v[k].y);
        }
        pedra.uv = uv;
        return pedra;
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
