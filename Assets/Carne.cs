using System.Collections.Generic;
using UnityEngine;

// A massa de carne que une os corpos das criaturas: pedacos que pulsam, rostos presos nela e sangue espirrando.
public class Carne
{
    class Pedaco
    {
        public Transform t;
        public Vector3 tamanho;
        public float atraso;
    }

    const float Batida = 1.15f; // segundos entre uma pulsada e outra

    readonly Fase fase;
    readonly List<Pedaco> pedacos = new List<Pedaco>();
    readonly float comeco = Random.Range(0f, 1f);
    int batidas;

    public Carne(Fase f) { fase = f; }

    public Transform Por(Transform pai, Vector3 onde, Vector3 tamanho)
    {
        int i = pedacos.Count;
        GameObject g = Kit.Forma(Bolo(i), pai, onde, tamanho, Kit.Cor(0x8E1B22));
        Material m = Pele.Mat("carne", Color.white);
        if (m != null) g.GetComponent<Renderer>().sharedMaterial = m;
        g.transform.localRotation = Quaternion.Euler(i * 67f, i * 113f, i * 41f);
        pedacos.Add(new Pedaco { t = g.transform, tamanho = tamanho, atraso = i * 0.07f % 0.3f });
        return g.transform;
    }

    // Cabeca presa na massa, olhando para fora
    public void Rosto(Transform pai, Vector3 onde, Quaternion giro, float tamanho, Modelo modelo, Material pele)
    {
        Mesh m = Cabeca(modelo);
        GameObject g = Kit.Forma(m, pai, onde, Vector3.one * tamanho, Color.white);
        g.GetComponent<Renderer>().sharedMaterial = pele;
        g.transform.localRotation = giro;
        pedacos.Add(new Pedaco { t = g.transform, tamanho = Vector3.one * tamanho, atraso = pedacos.Count * 0.07f % 0.3f });
    }

    // Duas pancadas seguidas, como um coracao. De 0 a 1.
    static float Pulso(float t)
    {
        t = Mathf.Repeat(t, 1f);
        float a = (t - 0.12f) / 0.07f, b = (t - 0.34f) / 0.09f;
        return Mathf.Exp(-a * a) + 0.6f * Mathf.Exp(-b * b);
    }

    public void Pulsar(float forca, int espirros)
    {
        float t = Time.time / Batida + comeco;
        foreach (Pedaco p in pedacos) p.t.localScale = p.tamanho * (1f + forca * Pulso(t - p.atraso));
        if ((int)t == batidas) return;
        batidas = (int)t;
        for (int i = 0; i < espirros; i++)
        {
            Transform de = pedacos[Random.Range(0, pedacos.Count)].t;
            Vector3 fora = Random.onUnitSphere;
            fora.y = Mathf.Abs(fora.y);
            Lasca.Soltar(fase.transform, de.position + fora * de.lossyScale.x * 0.5f, Kit.Cor(0x7A0D14), 6, 1.9f, 0.055f);
        }
    }

    // ---------- MALHAS ----------
    static readonly Mesh[] bolos = new Mesh[4];
    // Bola cheia de caroços, com raio perto de 0.5
    static Mesh Bolo(int modelo)
    {
        modelo %= bolos.Length;
        if (bolos[modelo] != null) return bolos[modelo];
        const int voltas = 36, aneis = 22;
        float m = modelo * 2.3f + 0.4f;
        Vector3[] v = new Vector3[(voltas + 1) * (aneis + 1)];
        Vector2[] uv = new Vector2[v.Length];
        for (int y = 0; y <= aneis; y++)
            for (int x = 0; x <= voltas; x++)
            {
                float a = x % voltas * Mathf.PI * 2f / voltas, b = y * Mathf.PI / aneis;
                Vector3 d = new Vector3(Mathf.Cos(a) * Mathf.Sin(b), Mathf.Cos(b), Mathf.Sin(a) * Mathf.Sin(b));
                float r = 1f + 0.1f * Mathf.Sin(d.x * 4f + m) * Mathf.Cos(d.z * 3.6f + m * 2f) + 0.07f * Mathf.Sin(d.y * 7f + d.x * 5f + m * 3f)
                        + 0.04f * Mathf.Sin(d.x * 12f + m) * Mathf.Sin(d.z * 11f + d.y * 9f);
                int i = y * (voltas + 1) + x;
                v[i] = d * r * 0.5f;
                uv[i] = new Vector2(x * 2f / voltas, y / (float)aneis); // duas voltas da imagem, sem emenda
            }
        bolos[modelo] = Kit.Fechar(v, uv, voltas, aneis);
        return bolos[modelo];
    }

    static Mesh cabeca;
    // So a cabeca do modelo do zumbi, com o centro na origem
    static Mesh Cabeca(Modelo modelo)
    {
        if (cabeca != null) return cabeca;
        Mesh corpo = modelo.malha;
        Vector3[] v = corpo.vertices, n = corpo.normals;
        Vector2[] uv = corpo.uv;
        int[] t = corpo.triangles;
        BoneWeight[] pesos = corpo.boneWeights;
        Vector3 centro = modelo.juntas[Modelo.Cabeca] + Vector3.up * 0.12f;
        Dictionary<int, int> novo = new Dictionary<int, int>();
        List<Vector3> nv = new List<Vector3>(), nn = new List<Vector3>();
        List<Vector2> nuv = new List<Vector2>();
        List<int> nt = new List<int>();
        for (int i = 0; i < t.Length; i += 3)
        {
            if (!DaCabeca(pesos[t[i]]) || !DaCabeca(pesos[t[i + 1]]) || !DaCabeca(pesos[t[i + 2]])) continue;
            for (int k = 0; k < 3; k++)
            {
                int j = t[i + k], onde;
                if (!novo.TryGetValue(j, out onde))
                {
                    onde = nv.Count;
                    novo[j] = onde;
                    nv.Add(v[j] - centro); nn.Add(n[j]); nuv.Add(uv[j]);
                }
                nt.Add(onde);
            }
        }
        cabeca = new Mesh();
        cabeca.vertices = nv.ToArray();
        cabeca.normals = nn.ToArray();
        cabeca.uv = nuv.ToArray();
        cabeca.triangles = nt.ToArray();
        cabeca.RecalculateBounds();
        return cabeca;
    }

    static bool DaCabeca(BoneWeight w)
    {
        return (w.boneIndex0 == Modelo.Cabeca ? w.weight0 : 0f) + (w.boneIndex1 == Modelo.Cabeca ? w.weight1 : 0f) + (w.boneIndex2 == Modelo.Cabeca ? w.weight2 : 0f) > 0.5f;
    }
}
