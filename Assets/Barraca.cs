using System.Collections.Generic;
using UnityEngine;

// Barraca do acampamento: cupula laranja e verde, com a entrada aberta e coberta por uma varanda.
public static class Barraca
{
    const float Largura = 1.4f, Fundo = 1.3f, Alto = 1.65f; // meia largura, meio comprimento e altura
    const float ArcoLargo = 1f, ArcoAlto = 1.32f;            // arco da varanda, junto da cupula

    // A entrada olha para -z, girada por "giro"
    public static void Montar(Transform pai, Vector3 onde, float giro)
    {
        Transform t = Kit.Grupo("Barraca", pai, onde);
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        Material lado = Lona("barracalado", 0xD98A4A), laranja = Lona("lonalaranja", 0xD98A4A), verde = Lona("lonaverde", 0x45524E);
        Material frente = Lona("barracafrente", 0xD98A4A), porta = Lona("barracaporta", 0x8A6A50);

        // Cupula: quatro panos que se encontram no alto. As costuras seguem os cantos.
        Vector3 fe = new Vector3(-Largura, 0f, -Fundo), fd = new Vector3(Largura, 0f, -Fundo);
        Vector3 te = new Vector3(-Largura, 0f, Fundo), td = new Vector3(Largura, 0f, Fundo);
        Pano(t, (u, v) => Cupula(te, fe, Vector3.left, u, v), lado, 16, 14);
        Pano(t, (u, v) => Cupula(td, fd, Vector3.right, u, v), lado, 16, 14);
        Pano(t, (u, v) => Cupula(fe, fd, Vector3.back * 0.1f, u, v), laranja, 16, 14);
        Pano(t, (u, v) => Cupula(td, te, Vector3.forward, u, v), laranja, 16, 14);
        foreach (Vector3 canto in new[] { fe, fd, te, td })
            Vareta(t, v => Cupula(canto, canto, Vector3.zero, 0f, v) * 1.004f, 0.014f, verde, 12);

        // Varanda: as duas paredes, a faixa de cima e a porta la dentro
        Pano(t, (u, v) => Varanda(Mathf.Lerp(0f, 0.34f, v), u), frente, 8, 10);
        Pano(t, (u, v) => Varanda(1f - Mathf.Lerp(0f, 0.34f, v), u), frente, 8, 10);
        Pano(t, (u, v) => Varanda(Mathf.Lerp(0.34f, 0.66f, u), v), verde, 12, 6);
        Vareta(t, v => Varanda(v, 1f), 0.018f, verde, 24);
        Vareta(t, v => Varanda(v, 0f), 0.02f, verde, 24);
        Pano(t, (u, v) => new Vector3((u - 0.5f) * 2f * ArcoLargo * 0.97f * Mathf.Sqrt(1f - 0.96f * v * v), v * ArcoAlto * 0.97f, -Fundo - 0.1f + v * 0.12f), porta, 12, 12);

        // Pano da entrada enrolado e preso no alto
        Vector3 a = Varanda(0.33f, 0.97f) + Vector3.down * 0.05f, b = Varanda(0.67f, 0.97f) + Vector3.down * 0.05f;
        Vareta(t, v => Vector3.Lerp(a, b, v) + Vector3.up * (Mathf.Sin(v * Mathf.PI) * 0.07f), 0.055f, laranja, 10);

        // Chao da varanda e barra preta em volta
        Kit.Caixa(t, new Vector3(0f, 0.012f, -Fundo - 0.3f), new Vector3(1.7f, 0.02f, 0.7f), Kit.Cor(0x2A2522));

        // Cordas ate as estacas
        Material corda = Kit.Mat(Kit.Cor(0xC9A24A));
        foreach (Vector3 canto in new[] { fe, fd, te, td })
        {
            Vector3 alto = Cupula(canto, canto, Vector3.zero, 0f, 0.42f), chao = canto * 1.5f;
            Corda(t, alto, chao, corda);
        }
        Corda(t, Cupula(te, fe, Vector3.left, 0.5f, 0.5f), new Vector3(-Largura - 1f, 0f, 0.1f), corda);
        Corda(t, Cupula(td, fd, Vector3.right, 0.5f, 0.5f), new Vector3(Largura + 1f, 0f, 0.1f), corda);

        Kit.Luz(t, new Vector3(0f, 0.8f, -Fundo - 0.35f), Kit.Cor(0xFFC070), 2.6f, 0.45f);

        // Ninguem atravessa a lona
        Transform corpo = Kit.Grupo("Corpo", t, new Vector3(0f, 0.7f, 0f));
        corpo.gameObject.AddComponent<BoxCollider>().size = new Vector3(Largura * 2f, 1.4f, Fundo * 2f);
        Transform varanda = Kit.Grupo("Varanda", t, new Vector3(0f, 0.6f, -Fundo - 0.35f));
        varanda.gameObject.AddComponent<BoxCollider>().size = new Vector3(ArcoLargo * 2f, 1.2f, 0.8f);
    }

    // ---------- FORMAS ----------
    // De um canto ao outro (u) e do chao ate o alto (v). O pano estufa um pouco para fora no meio.
    static Vector3 Cupula(Vector3 de, Vector3 ate, Vector3 fora, float u, float v)
    {
        float a = v * Mathf.PI / 2f, meio = 1f - (2f * u - 1f) * (2f * u - 1f);
        Vector3 borda = Vector3.Lerp(de, ate, u) + fora * (0.2f * meio);
        return borda * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(a)), 0.9f) + Vector3.up * (Alto * Mathf.Sin(a) + 0.01f);
    }

    // Arco da varanda: p vai de um pe (0) ao outro (1). f vai da cupula (0) ate a ponta (1), mais comprida no chao.
    static Vector3 Varanda(float p, float f)
    {
        float a = p * Mathf.PI, s = Mathf.Max(0f, Mathf.Sin(a));
        float largo = ArcoLargo * (1f + 0.1f * f), alto = ArcoAlto * (1f - 0.03f * f);
        float x = -Mathf.Cos(a), abre = Mathf.Abs(x);
        x = Mathf.Sign(x) * Mathf.Pow(abre, 0.8f);
        return new Vector3(x * largo, Mathf.Pow(s, 0.85f) * alto, -Fundo + 0.45f * s - 0.05f - f * Mathf.Lerp(0.95f, 0.75f, s));
    }

    // ---------- PECAS ----------
    static Material Lona(string imagem, int cor) { return Pele.Mat(imagem, Color.white, "Folha") ?? Kit.Mat(Kit.Cor(cor)); }

    static void Pano(Transform pai, System.Func<float, float, Vector3> forma, Material m, int nu, int nv)
    {
        int l = nu + 1;
        Vector3[] v = new Vector3[l * (nv + 1)];
        Vector2[] uv = new Vector2[v.Length];
        List<int> t = new List<int>();
        for (int y = 0; y <= nv; y++)
            for (int x = 0; x <= nu; x++)
            {
                int i = y * l + x;
                uv[i] = new Vector2(x / (float)nu, y / (float)nv);
                v[i] = forma(uv[i].x, uv[i].y);
                uv[i] = new Vector2(0.01f + 0.98f * uv[i].x, 0.01f + 0.98f * uv[i].y);
                if (x == nu || y == nv) continue;
                t.Add(i); t.Add(i + l); t.Add(i + l + 1);
                t.Add(i); t.Add(i + l + 1); t.Add(i + 1);
            }
        // Os triangulos olham para fora da barraca
        Vector3 soma = Vector3.zero, centro = new Vector3(0f, 0.3f, 0f);
        for (int i = 0; i < t.Count; i += 3)
        {
            Vector3 face = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]);
            Vector3 fora = v[t[i]] - centro;
            fora.z = Mathf.Abs(v[t[i]].z) > Fundo * 1.05f && Mathf.Abs(fora.x) > 0.3f ? 0f : fora.z;
            soma.x += Vector3.Dot(face, fora);
        }
        if (soma.x < 0f)
            for (int i = 0; i < t.Count; i += 3) { int k = t[i + 1]; t[i + 1] = t[i + 2]; t[i + 2] = k; }
        Mesh malha = new Mesh();
        malha.vertices = v;
        malha.uv = uv;
        malha.triangles = t.ToArray();
        malha.normals = Kit.Normais(v, t);
        malha.RecalculateBounds();
        Kit.Forma(malha, pai, Vector3.zero, Vector3.one, Color.white).GetComponent<Renderer>().sharedMaterial = m;
    }

    // Tubo fino que segue uma curva
    static void Vareta(Transform pai, System.Func<float, Vector3> curva, float raio, Material m, int partes)
    {
        const int lados = 7;
        Vector3[] v = new Vector3[(lados + 1) * (partes + 1)];
        Vector2[] uv = new Vector2[v.Length];
        for (int y = 0; y <= partes; y++)
        {
            float p = y / (float)partes;
            Vector3 c = curva(p), d = (curva(Mathf.Min(1f, p + 0.02f)) - curva(Mathf.Max(0f, p - 0.02f))).normalized;
            Vector3 a = Vector3.Cross(d, Mathf.Abs(d.y) > 0.9f ? Vector3.forward : Vector3.up).normalized, b = Vector3.Cross(d, a);
            for (int x = 0; x <= lados; x++)
            {
                float g = x % lados * Mathf.PI * 2f / lados;
                v[y * (lados + 1) + x] = c + (a * Mathf.Cos(g) + b * Mathf.Sin(g)) * raio;
                uv[y * (lados + 1) + x] = new Vector2(0.2f + x / (float)lados * 0.5f, 0.1f + p * 0.8f);
            }
        }
        List<int> t = new List<int>();
        for (int y = 0; y < partes; y++)
            for (int x = 0; x < lados; x++)
            {
                int i = y * (lados + 1) + x, j = i + lados + 1;
                t.Add(i); t.Add(i + 1); t.Add(j + 1);
                t.Add(i); t.Add(j + 1); t.Add(j);
            }
        Mesh malha = new Mesh();
        malha.vertices = v;
        malha.uv = uv;
        malha.triangles = t.ToArray();
        malha.normals = Kit.Normais(v, t);
        malha.RecalculateBounds();
        Kit.Forma(malha, pai, Vector3.zero, Vector3.one, Color.white).GetComponent<Renderer>().sharedMaterial = m;
    }

    static void Corda(Transform pai, Vector3 de, Vector3 ate, Material m)
    {
        Vareta(pai, v => Vector3.Lerp(de, ate, v), 0.006f, m, 1);
        Kit.Caixa(pai, ate + Vector3.up * 0.04f, new Vector3(0.025f, 0.12f, 0.025f), Kit.Cor(0x8C2F26));
    }
}
