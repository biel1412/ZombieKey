using System.Collections.Generic;
using UnityEngine;

// Fogueira do acampamento: roda de pedras, lenha em pe, brasas, fogo, faiscas e fumaca.
public class Fogueira
{
    const float RaioDasPedras = 0.72f;
    const int Pedras = 14, Lenhas = 7, Faiscas = 14, Fumacas = 4;

    readonly Transform raiz;
    readonly Light luz;
    readonly List<Transform> chamas = new List<Transform>(), faiscas = new List<Transform>(), fumacas = new List<Transform>();
    readonly List<Material> tonsDaFumaca = new List<Material>();

    // fixo: pecas que nunca se mexem. pai: o que tem movimento.
    public Fogueira(Transform fixo, Transform pai, Vector3 onde)
    {
        raiz = Kit.Grupo("Fogueira", pai, onde);
        Transform parada = Kit.Grupo("Fogueira", fixo, onde);
        // Ninguem passa por cima do fogo
        CapsuleCollider corpo = parada.gameObject.AddComponent<CapsuleCollider>();
        corpo.radius = RaioDasPedras + 0.1f;
        corpo.height = 2.4f;

        int[] cores = { 0xC9B7A4, 0x97897C, 0xE0D2C2 };
        Mesh[] formas = { Seixo(1), Seixo(2), Seixo(3), Seixo(4) };
        for (int i = 0; i < Pedras; i++)
        {
            float a = i * Mathf.PI * 2f / Pedras + Random.Range(-0.05f, 0.05f), r = RaioDasPedras + Random.Range(-0.03f, 0.05f);
            GameObject g = Peca(formas[i % formas.Length], parada, new Vector3(Mathf.Cos(a) * r, 0.07f, Mathf.Sin(a) * r),
                                Pele.Mat("pedra", Kit.Cor(cores[i * 2 % 5 % 3])) ?? Kit.Mat(Kit.Cor(0x7D7468)));
            g.transform.localScale = new Vector3(Random.Range(0.3f, 0.36f), Random.Range(0.22f, 0.29f), Random.Range(0.25f, 0.31f));
            g.transform.localRotation = Quaternion.Euler(Random.Range(-8f, 8f), -a * Mathf.Rad2Deg + 90f + Random.Range(-20f, 20f), Random.Range(-8f, 8f));
        }

        GameObject cinza = Peca(Pele.DiscoInteiro(), parada, new Vector3(0f, 0.035f, 0f), Pele.Mat("cinza", Color.white, "Brasa") ?? Kit.Mat(Kit.Cor(0x3A322D)));
        cinza.transform.localScale = new Vector3(RaioDasPedras, 1f, RaioDasPedras);

        // Lenha apoiada uma na outra, com a ponta queimada para cima
        Material madeira = Pele.Mat("lenha", Color.white, "Brasa") ?? Pele.Mat("casca", Color.white) ?? Kit.Mat(Kit.Cor(0x4F321D));
        for (int i = 0; i < Lenhas; i++)
        {
            float a = (i + 0.3f) * Mathf.PI * 2f / Lenhas, fora = Random.Range(0.48f, 0.56f);
            Vector3 pe = new Vector3(Mathf.Cos(a) * fora, 0.06f, Mathf.Sin(a) * fora);
            Vector3 ponta = new Vector3(-Mathf.Cos(a + 0.5f) * 0.12f, Random.Range(0.56f, 0.7f), -Mathf.Sin(a + 0.5f) * 0.12f);
            Tora(parada, pe, ponta, Random.Range(0.05f, 0.07f), i, madeira);
        }
        for (int i = 0; i < 3; i++) // tocos menores, caidos nas brasas
        {
            float a = i * 2.1f + 0.7f;
            Vector3 d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            Tora(parada, d * 0.55f + Vector3.up * 0.07f, d * 0.2f + Vector3.up * 0.09f, 0.045f, i + 10, madeira);
        }

        // Fogo: imagens viradas para a camera, em tamanhos e tempos diferentes
        Chama(new Vector3(0f, 0.06f, 0f), 1.15f, 1.5f, 0f);
        Chama(new Vector3(0.12f, 0.05f, 0.14f), -0.95f, 1.15f, 0.37f);
        Chama(new Vector3(-0.14f, 0.05f, -0.12f), 0.85f, 1f, 0.71f);
        for (int i = 0; i < 5; i++)
        {
            float a = i * Mathf.PI * 2f / 5f + 0.4f;
            Chama(new Vector3(Mathf.Cos(a) * 0.33f, 0.05f, Mathf.Sin(a) * 0.33f), i % 2 == 0 ? 0.42f : -0.42f, 0.48f + i % 3 * 0.09f, i * 0.23f);
        }

        for (int i = 0; i < Faiscas; i++)
            faiscas.Add(Kit.Peca(PrimitiveType.Cube, raiz, Vector3.zero, Vector3.zero, Kit.Cor(0xFFA040), false, 2.5f).transform);
        for (int i = 0; i < Fumacas; i++)
        {
            Material m = Fogo("fumaca", 0.9f, 0f, 0.01f, i * 0.4f);
            if (m == null) break;
            tonsDaFumaca.Add(m);
            fumacas.Add(Peca(Folha(), raiz, Vector3.zero, m).transform);
        }

        luz = Kit.Luz(raiz, new Vector3(0f, 0.9f, 0f), Kit.Cor(0xFF9440), 10f, 2.4f);
        Animar();
    }

    public void Animar()
    {
        float t = Time.time;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 d = raiz.position - cam.transform.position;
            Quaternion vira = Quaternion.Euler(0f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f);
            foreach (Transform c in chamas) c.rotation = vira;
            foreach (Transform f in fumacas) f.rotation = vira;
        }
        for (int i = 0; i < faiscas.Count; i++)
        {
            float ciclo = t * (0.45f + i % 5 * 0.09f) + i * 0.37f, p = ciclo - Mathf.Floor(ciclo), a = i * 2.4f + Mathf.Floor(ciclo) * 1.7f;
            float longe = 0.12f + p * 0.4f;
            faiscas[i].localPosition = new Vector3(Mathf.Cos(a) * longe + Mathf.Sin(t * 5f + i) * 0.05f, 0.5f + p * 1.9f, Mathf.Sin(a) * longe);
            float e = 0.014f * (1f - p);
            faiscas[i].localScale = new Vector3(e, e * 3f, e);
        }
        for (int i = 0; i < fumacas.Count; i++)
        {
            float ciclo = t * 0.16f + i / (float)fumacas.Count, p = ciclo - Mathf.Floor(ciclo), l = 0.6f + p * 1.3f;
            fumacas[i].localPosition = new Vector3(0.15f * Mathf.Sin(i * 2f + t * 0.3f) - p * 0.5f, 0.9f + p * 1.9f, p * 0.3f);
            fumacas[i].localScale = new Vector3(i % 2 == 0 ? l : -l, l, 1f);
            tonsDaFumaca[i].color = new Color(0.55f, 0.53f, 0.55f, 0.5f * Mathf.Sin(p * Mathf.PI));
        }
        luz.intensity = 2.4f + Mathf.Sin(t * 11f) * 0.25f + Mathf.Sin(t * 17f) * 0.2f;
    }

    // ---------- PECAS ----------
    static GameObject Peca(Mesh malha, Transform pai, Vector3 pos, Material m)
    {
        GameObject g = Kit.Forma(malha, pai, pos, Vector3.one, Color.white);
        g.GetComponent<Renderer>().sharedMaterial = m;
        return g;
    }

    // Cada um tem o seu material, porque o tempo e a cor mudam de um para o outro
    static Material Fogo(string imagem, float cobre, float sobe, float treme, float fase)
    {
        Material comum = Pele.Mat(imagem, Color.white, "Fogo");
        if (comum == null) return null;
        Material m = new Material(comum);
        m.SetFloat("_Cobre", cobre);
        m.SetFloat("_Sobe", sobe);
        m.SetFloat("_Treme", treme);
        m.SetFloat("_Fase", fase);
        return m;
    }

    void Chama(Vector3 pos, float largura, float altura, float fase)
    {
        Material m = Fogo("fogo", 0.55f, 0.22f, 0.03f, fase);
        GameObject g = m != null ? Peca(Folha(), raiz, pos, m) : Kit.Forma(Kit.Pinheiro(), raiz, pos, Vector3.one, Kit.Cor(0xFFA126), 1.8f);
        g.transform.localScale = m != null ? new Vector3(largura, altura, 1f) : new Vector3(largura * 0.4f, altura * 0.6f, largura * 0.4f);
        Renderer r = g.GetComponent<Renderer>();
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        chamas.Add(g.transform);
    }

    static void Tora(Transform pai, Vector3 pe, Vector3 ponta, float grossura, int modelo, Material m)
    {
        Vector3 d = ponta - pe;
        GameObject g = Peca(MalhaDaTora(modelo, grossura, d.magnitude), pai, pe, m);
        g.transform.localRotation = Quaternion.FromToRotation(Vector3.up, d) * Quaternion.Euler(0f, modelo * 77f, 0f);
    }

    static Mesh folha;
    // Retangulo em pe de largura 1 e altura 1, com a base em y = 0
    static Mesh Folha()
    {
        if (folha != null) return folha;
        folha = new Mesh();
        folha.vertices = new[] { new Vector3(-0.5f, 0f, 0f), new Vector3(-0.5f, 1f, 0f), new Vector3(0.5f, 1f, 0f), new Vector3(0.5f, 0f, 0f) };
        folha.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
        folha.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
        folha.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        folha.RecalculateBounds();
        return folha;
    }

    // Pedra arredondada e irregular, de tamanho 1
    static Mesh Seixo(int modelo)
    {
        const int voltas = 16, aneis = 10;
        Vector3[] v = new Vector3[(voltas + 1) * (aneis + 1)];
        Vector2[] uv = new Vector2[v.Length];
        for (int y = 0; y <= aneis; y++)
            for (int x = 0; x <= voltas; x++)
            {
                float a = x % voltas * Mathf.PI * 2f / voltas, b = y * Mathf.PI / aneis;
                Vector3 d = new Vector3(Mathf.Cos(a) * Mathf.Sin(b), Mathf.Cos(b), Mathf.Sin(a) * Mathf.Sin(b));
                // Lados meio achatados, com calombos suaves
                float r = 0.5f / Mathf.Pow(Mathf.Pow(Mathf.Abs(d.x), 2.6f) + Mathf.Pow(Mathf.Abs(d.y), 2.6f) + Mathf.Pow(Mathf.Abs(d.z), 2.6f), 1f / 2.6f);
                r *= 1f + 0.09f * Mathf.Sin(d.x * 4f + modelo * 1.9f) * Mathf.Sin(d.z * 5f + modelo) + 0.05f * Mathf.Sin(d.y * 7f + d.x * 6f + modelo * 3f);
                int i = y * (voltas + 1) + x;
                v[i] = d * r;
                uv[i] = new Vector2(x / (float)voltas * 1.2f + modelo * 0.31f, y / (float)aneis * 0.6f + modelo * 0.17f);
            }
        return Fechar(v, uv, voltas, aneis);
    }

    // Tora torta, da base (y = 0) ate a ponta
    static Mesh MalhaDaTora(int modelo, float grossura, float comprimento)
    {
        const int voltas = 14, meio = 9, aneis = meio + 2; // o primeiro e o ultimo anel fecham as pontas
        Vector3[] v = new Vector3[(voltas + 1) * (aneis + 1)];
        Vector2[] uv = new Vector2[v.Length];
        for (int y = 0; y <= aneis; y++)
            for (int x = 0; x <= voltas; x++)
            {
                float p = Mathf.Clamp01((y - 1) / (float)meio), a = x % voltas * Mathf.PI * 2f / voltas;
                float r = y == 0 || y == aneis ? 0f : grossura * (1f - 0.22f * p);
                r *= 1f + 0.1f * Mathf.Sin(a * 3f + modelo) + 0.06f * Mathf.Sin(p * 11f + a * 2f + modelo * 2f);
                float torto = Mathf.Sin(p * Mathf.PI) * 0.03f * Mathf.Sin(modelo * 1.7f);
                int i = y * (voltas + 1) + x;
                v[i] = new Vector3(Mathf.Cos(a) * r + torto, p * comprimento, Mathf.Sin(a) * r);
                uv[i] = new Vector2(x / (float)voltas + modelo * 0.13f, 0.03f + 0.94f * p);
            }
        return Fechar(v, uv, voltas, aneis);
    }

    // Liga os aneis em triangulos virados para fora e calcula as normais, sem emenda na volta
    static Mesh Fechar(Vector3[] v, Vector2[] uv, int voltas, int aneis)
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
}
