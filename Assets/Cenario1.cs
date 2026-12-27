using System.Collections.Generic;
using UnityEngine;

// FASE 1: floresta, casa vermelha e a loja no telhado.
public class Cenario1 : Cenario
{
    const float CasaEsq = -20f, CasaDir = -5f, CasaFrente = 14f, CasaFundo = 22f, Teto = 4f;
    const float EscadaX = -18.3f, PortaX = -14f;
    public static readonly Vector3 PosLoja = new Vector3(-12f, Teto, 18.5f);

    // Trilha de terra: guia o jogador pela fase (x, z)
    static readonly Vector2[] Trilha =
    {
        new Vector2(9.5f, 17f), new Vector2(10.5f, 8f), new Vector2(9f, 0f), new Vector2(10f, -8f),
        new Vector2(4f, -12f), new Vector2(-4f, -11f), new Vector2(-11f, -4f), new Vector2(-12f, 4f), new Vector2(PortaX, 14f)
    };
    static readonly Vector2[] Atalho = { new Vector2(-4f, -11f), new Vector2(-12f, -13.2f), new Vector2(-18f, -14.5f) };
    static readonly Vector2[][] trilhas = { Trilha, Atalho };
    protected override Vector2[][] Trilhas { get { return trilhas; } }

    // x, z e quantos barris empilhados
    static readonly Vector3[] PosBarris = { new Vector3(-15f, 5f, 1), new Vector3(-8f, -6f, 1), new Vector3(-2f, 4f, 3) };

    readonly List<Transform> chamas = new List<Transform>();
    Light luzFogueira;

    public Cenario1(Transform pai) : base(pai) { }

    protected override bool Ocupado(Vector2 p) { return p.x < CasaDir + 0.3f && p.y > CasaFrente - 0.4f; }

    protected override void Construir()
    {
        posPorta = new Vector3(PortaX, 0f, CasaFrente);
        temEscada = true;
        escadaX = EscadaX;
        escadaZ = CasaFrente;
        escadaTopo = Teto;

        Limites();
        Floresta();
        Casa();
        Loja();
        foreach (Vector3 b in PosBarris) Barris(b);
        Enfeites();

        Color mata = new Color(0.3f, 0.55f, 0.32f, 0.9f);
        NoMapa(CasaEsq, CasaFrente, CasaDir, CasaFundo, Kit.Cor(0xD93A3A));
        NoMapa(PortaX - 0.8f, 13f, PortaX + 0.8f, 14.6f, Kit.Cor(0xF6C338));
        NoMapa(2f, -8.5f, 4f, 22f, mata);
        NoMapa(16f, -16f, 18f, 22f, mata);
        NoMapa(-15f, -18.5f, 18f, -16.5f, mata);
    }

    public override void Animar()
    {
        float t = Time.time;
        for (int i = 0; i < chamas.Count; i++)
        {
            float p = 1f + Mathf.Sin(t * (9f + i * 2.3f) + i) * 0.2f;
            chamas[i].localScale = new Vector3(0.45f - i * 0.1f, (0.9f - i * 0.12f) * p, 0.45f - i * 0.1f);
        }
        luzFogueira.intensity = 2.2f + Mathf.Sin(t * 11f) * 0.25f + Mathf.Sin(t * 17f) * 0.2f;
    }

    void Limites()
    {
        Parede(new Vector3(-20.5f, 8f, 0f), new Vector3(1f, 30f, 50f));
        Parede(new Vector3(18.5f, 8f, 0f), new Vector3(1f, 30f, 50f));
        Parede(new Vector3(0f, 8f, 22.5f), new Vector3(50f, 30f, 1f));
        Parede(new Vector3(0f, 8f, -18.5f), new Vector3(50f, 30f, 1f));
    }

    void Floresta()
    {
        for (float z = 21f; z > -8f; z -= 2.6f) Arvore(3f, z, true);
        for (float z = 21f; z > -16f; z -= 2.6f) Arvore(17f, z, true);
        for (float x = -14f; x < 16f; x += 2.6f) Arvore(x, -17.5f, true);
        Arvore(-3f, 9f, true);
        Arvore(-1f, -5f, true);

        FlorestaAoRedor(130);
        for (float z = -17f; z < 13f; z += 3.4f) Arvore(-22.5f + Random.Range(-0.6f, 0.3f), z, false);
    }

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
        CriarPorta(new Vector3(PortaX - 0.75f, 0f, f - 0.16f), "porta");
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

    void Enfeites()
    {
        Rocha(-10f, 0.5f, 1.1f); Rocha(-6f, -14.6f, 1f); Rocha(13.6f, 5f, 1f); Rocha(6.2f, -3f, 0.9f);
        Rocha(13.8f, -6f, 1.3f); Rocha(-18.6f, 2f, 1.1f); Rocha(-4.2f, 1f, 0.8f);
        PedrinhasSoltas(40);
        float[,] arbustos = { { 5.4f, 12f }, { 5.2f, 3.4f }, { 14.4f, 10f }, { 14.6f, 0f }, { -19f, 7f }, { -0.5f, 12.5f }, { -1f, 17f }, { -18.8f, -9f }, { 12f, -14.8f }, { -4f, 5.8f } };
        for (int i = 0; i < arbustos.GetLength(0); i++) Arbusto(arbustos[i, 0], arbustos[i, 1]);

        Poste(6.2f, 7f, 1f); Poste(13.2f, -10.5f, -1f); Poste(-4.8f, -8f, -1f); Poste(-16.2f, -12.4f, -1f);
        Caixote(-5.7f, 0f, 12.8f, 8f); Caixote(-6.9f, 0f, 13f, -5f); Caixote(-6.2f, 1f, 12.9f, 20f); Caixote(-18.8f, 0f, -1.5f, 30f);

        // Tronco caido
        GameObject tronco = Peca(PrimitiveType.Cylinder, fixo, new Vector3(-12.5f, 0.32f, -8.5f), new Vector3(0.7f, 1.6f, 0.7f), MadeiraEscura, true);
        tronco.transform.localRotation = Quaternion.Euler(90f, 65f, 0f);

        // Cerca na borda esquerda
        Cerca(new Vector2(-19.85f, -16f), new Vector2(-19.85f, 13.4f));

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
