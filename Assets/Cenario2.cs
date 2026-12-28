using System.Collections.Generic;
using UnityEngine;

// FASE 2: praca com fonte, piscina, poco, predio e a casa das 4 fechaduras.
public class Cenario2 : Cenario
{
    // Casa (a porta fica no alto da escada)
    const float CasaEsq = -18.2f, CasaDir = -7.2f, CasaFrente = 12f, CasaFundo = 19.6f;
    const float PortaX = -12.7f, Piso = 1.54f, AltoCasa = 3.6f;
    // Predio
    const float PredioEsq = 11.1f, PredioDir = 19.3f, PredioFrente = -9.8f, PredioFundo = -2.8f, AltoPredio = 4f;
    static readonly Vector2 Fonte = new Vector2(-13.1f, -4f), Piscina = new Vector2(0.2f, 5.6f), Poco = new Vector2(11.6f, 17.4f);
    const float RaioFonte = 3.9f, RaioPiscina = 3.1f;

    static readonly Vector2[][] trilhas =
    {
        new[] { new Vector2(9f, -9f), new Vector2(5f, -4.5f), new Vector2(-2f, -1.5f), new Vector2(-8f, 2.5f), new Vector2(-12f, 5f), new Vector2(PortaX, 8.6f) },
        new[] { new Vector2(9f, -9f), new Vector2(10.5f, -13f), new Vector2(15f, -13.2f) },
        new[] { new Vector2(0f, -2.4f), new Vector2(-6f, -9f), new Vector2(-13f, -10.4f), new Vector2(-18.4f, -9f) },
        new[] { new Vector2(3f, -3.4f), new Vector2(6f, 2f), new Vector2(8f, 9f), new Vector2(11f, 15f) }
    };
    protected override Vector2[][] Trilhas { get { return trilhas; } }

    // Ficam apagadas ate o jogador achar cada chave
    readonly List<Renderer> fechaduras = new List<Renderer>();
    Transform[] gotas;

    public Cenario2(Transform pai) : base(pai) { }

    protected override bool Ocupado(Vector2 p)
    {
        if (p.x > CasaEsq - 0.3f && p.x < CasaDir + 0.3f && p.y > 8f) return true;
        if (p.x > PredioEsq - 0.4f && p.y > PredioFrente - 0.4f && p.y < PredioFundo + 0.4f) return true;
        if (p.y < -17f) return true;
        return (p - Fonte).magnitude < RaioFonte + 0.4f || (p - Piscina).magnitude < RaioPiscina + 0.4f || (p - Poco).magnitude < 1.8f;
    }

    protected override void Construir()
    {
        esq = -20f; dir = 20f; frente = -18f; fundo = 20f;
        mapaEsq = -21f; mapaTopo = 21f;
        centroDoMenu = new Vector3(-3f, 1f, 2f);
        posPorta = new Vector3(PortaX, Piso, CasaFrente);

        Parede(new Vector3(-20.5f, 8f, 0f), new Vector3(1f, 30f, 50f));
        Parede(new Vector3(20.5f, 8f, 0f), new Vector3(1f, 30f, 50f));
        Parede(new Vector3(0f, 8f, 20.5f), new Vector3(50f, 30f, 1f));
        Parede(new Vector3(0f, 8f, -17.4f), new Vector3(50f, 30f, 1f));

        Muro();
        Casa();
        Predio();
        AFonte();
        APiscina();
        OPoco();
        Enfeites();

        Color pedra = Kit.Cor(0x9A9AA0), agua = Kit.Cor(0x5FB4CC), mata = new Color(0.3f, 0.55f, 0.32f, 0.9f);
        NoMapa(CasaEsq, CasaFrente - 2.4f, CasaDir, CasaFundo, Kit.Cor(0xC79B6A));
        NoMapa(PortaX - 0.9f, 8.6f, PortaX + 0.9f, CasaFrente, Kit.Cor(0xF6C338));
        NoMapa(PredioEsq, PredioFrente, PredioDir, PredioFundo, Kit.Cor(0xC79B6A));
        NoMapa(-20f, -19.4f, 20f, -17.6f, pedra);
        NoMapa(Fonte.x - RaioFonte, Fonte.y - RaioFonte, Fonte.x + RaioFonte, Fonte.y + RaioFonte, agua, true);
        NoMapa(Piscina.x - RaioPiscina, Piscina.y - RaioPiscina, Piscina.x + RaioPiscina, Piscina.y + RaioPiscina, agua, true);
        NoMapa(Poco.x - 1.2f, Poco.y - 1.2f, Poco.x + 1.2f, Poco.y + 1.2f, pedra, true);
        foreach (Vector2 a in Pinheiros) NoMapa(a.x - 1.5f, a.y - 1.5f, a.x + 1.5f, a.y + 1.5f, mata, true);
    }

    // ---------- MURO DE PEDRA ----------
    void Muro()
    {
        Material m = Pele.Mat("muro", Kit.Cor(0xE4E0DA));
        for (int i = 0; i < 5; i++)
        {
            Vector3 p = new Vector3(-16.8f + i * 8.4f, 1.5f, -18.5f), e = new Vector3(8.4f, 3f, 1.3f);
            if (m != null) Pele.Caixa(fixo, p, e, m, 3.2f, true, false);
            else Kit.Caixa(fixo, p, e, Pedra, true);
        }
        // Lajes tortas em cima, como no desenho
        for (float x = -21f; x < 21f;)
        {
            float l = Random.Range(0.8f, 1.7f);
            Caixa(fixo, new Vector3(x + l / 2f, 3.12f + Random.Range(0f, 0.06f), -18.5f), new Vector3(l - 0.05f, 0.28f, 1.7f), Pedra)
                .transform.localRotation = Quaternion.Euler(0f, Random.Range(-2f, 2f), Random.Range(-1.5f, 1.5f));
            x += l;
        }
    }

    // ---------- CASA DAS 4 FECHADURAS ----------
    void Casa()
    {
        float larg = CasaDir - CasaEsq, prof = CasaFundo - CasaFrente, cx = (CasaEsq + CasaDir) / 2f, cz = (CasaFrente + CasaFundo) / 2f;
        Material muro = Pele.Mat("muro", Kit.Cor(0xC8BEB4));

        // Base alta de pedra, paredes e telhado
        if (muro != null) Pele.Caixa(fixo, new Vector3(cx, Piso / 2f, cz), new Vector3(larg, Piso, prof), muro, 3.2f, true, false);
        else Caixa(fixo, new Vector3(cx, Piso / 2f, cz), new Vector3(larg, Piso, prof), Pedra, true);
        Caixa(fixo, new Vector3(cx, Piso + AltoCasa / 2f, cz), new Vector3(larg - 0.2f, AltoCasa, prof - 0.2f), Bege, true);
        Caixa(fixo, new Vector3(cx, Piso + 0.05f, cz), new Vector3(larg + 0.2f, 0.22f, prof + 0.2f), Branco);
        for (int i = 0; i < 4; i++)
            Caixa(fixo, new Vector3(i % 2 == 0 ? CasaEsq + 0.15f : CasaDir - 0.15f, Piso + AltoCasa / 2f, i < 2 ? CasaFrente + 0.15f : CasaFundo - 0.15f), new Vector3(0.32f, AltoCasa, 0.32f), Branco);
        Caixa(fixo, new Vector3(cx, Piso + AltoCasa + 0.3f, cz), new Vector3(larg + 1.2f, 0.6f, prof + 1.2f), Pedra);
        Caixa(fixo, new Vector3(cx, Piso + AltoCasa + 0.02f, cz), new Vector3(larg + 0.6f, 0.14f, prof + 0.6f), Branco);

        // Patamar e escada: 7 degraus de 22 cm
        Caixa(fixo, new Vector3(PortaX, Piso / 2f, CasaFrente - 0.6f), new Vector3(2.6f, Piso, 1.2f), Pedra, true);
        for (int i = 0; i < 6; i++)
        {
            float alto = Piso * (i + 1) / 7f;
            Caixa(fixo, new Vector3(PortaX, alto / 2f, CasaFrente - 1.2f - (6 - i - 0.5f) * 0.4f), new Vector3(2.2f, alto, 0.41f), Pedra, true);
        }
        for (int s = -1; s <= 1; s += 2) // corrimao
        {
            GameObject rampa = Caixa(fixo, new Vector3(PortaX + s * 1.22f, 1.55f, CasaFrente - 2.4f), new Vector3(0.14f, 0.14f, 2.95f), Branco);
            rampa.transform.localRotation = Quaternion.Euler(-30f, 0f, 0f);
            Caixa(fixo, new Vector3(PortaX + s * 1.22f, 0.55f, CasaFrente - 3.6f), new Vector3(0.2f, 1.1f, 0.2f), Branco, true);
            Caixa(fixo, new Vector3(PortaX + s * 1.22f, Piso + 0.45f, CasaFrente - 1.1f), new Vector3(0.18f, 0.95f, 0.18f), Branco, true);
            Caixa(fixo, new Vector3(PortaX + s * 1.22f, Piso + 0.86f, CasaFrente - 0.55f), new Vector3(0.12f, 0.12f, 1.1f), Branco, true);
            Kit.Grupo("Lateral da escada", fixo, new Vector3(PortaX + s * 1.22f, 1f, CasaFrente - 2.2f)).gameObject
                .AddComponent<BoxCollider>().size = new Vector3(0.16f, 2f, 2.6f);
        }

        // Canteiros dos dois lados
        Canteiro(CasaEsq + 0.1f, PortaX - 1.4f);
        Canteiro(PortaX + 1.4f, CasaDir - 0.1f);

        // Porta com batente e 4 fechaduras em cima
        float f = CasaFrente + 0.1f;
        Caixa(fixo, new Vector3(PortaX, Piso + 1.4f, f - 0.04f), new Vector3(2f, 2.8f, 0.14f), Branco);
        Caixa(fixo, new Vector3(PortaX, Piso + 1.3f, f - 0.1f), new Vector3(1.54f, 2.6f, 0.06f), Kit.Cor(0x1A1113));
        CriarPorta(new Vector3(PortaX - 0.75f, Piso, f - 0.16f), "porta2");
        Caixa(fixo, new Vector3(PortaX, Piso + 3.02f, f - 0.14f), new Vector3(2.3f, 0.5f, 0.2f), MadeiraEscura);
        for (int i = 0; i < 4; i++)
        {
            GameObject g = Peca(PrimitiveType.Cylinder, raiz, new Vector3(PortaX - 0.78f + i * 0.52f, Piso + 3.02f, f - 0.26f), new Vector3(0.32f, 0.03f, 0.32f), Metal);
            g.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            fechaduras.Add(g.GetComponent<Renderer>());
            Caixa(raiz, new Vector3(PortaX - 0.78f + i * 0.52f, Piso + 3f, f - 0.3f), new Vector3(0.045f, 0.14f, 0.02f), Color.black);
        }
        for (int s = -1; s <= 1; s += 2)
            Peca(PrimitiveType.Sphere, fixo, new Vector3(PortaX + s * 1.35f, Piso + 2.2f, f - 0.18f), Vector3.one * 0.24f, LuzQuente, false, 1.6f);
        Kit.Luz(raiz, new Vector3(PortaX, Piso + 2.3f, f - 1.2f), LuzQuente, 9f, 1.7f);

        JanelaEm(new Vector3(-16.4f, Piso + 1.9f, f), 0f, 1.5f, true);
        JanelaEm(new Vector3(-9.1f, Piso + 1.9f, f), 0f, 1.5f, false);
        for (int i = 0; i < 2; i++) JanelaEm(new Vector3(CasaDir - 0.1f, Piso + 1.9f, 14f + i * 3.4f), -90f, 1.5f, i == 1);
    }

    void Canteiro(float x1, float x2)
    {
        float cx = (x1 + x2) / 2f, l = x2 - x1, z = CasaFrente - 1.1f;
        Caixa(fixo, new Vector3(cx, 0.4f, z), new Vector3(l, 0.8f, 2f), MadeiraEscura, true);
        Caixa(fixo, new Vector3(cx, 0.81f, z), new Vector3(l - 0.2f, 0.04f, 1.8f), Kit.Cor(0x2E2118));
        Material folha = Pele.Mat("galho", Kit.Cor(0xD6E0B8), "Folha");
        for (float x = x1 + 0.6f; x < x2 - 0.3f && folha != null; x += 0.9f)
            Vestir(Mata.Moita(Random.Range(0, 3)), fixo, new Vector3(x, 0.8f, z + Random.Range(-0.4f, 0.4f)), Vector3.one * Random.Range(0.45f, 0.75f), folha)
                .transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
    }

    // Janela virada para a frente (-z); o giro muda o lado
    void JanelaEm(Vector3 pos, float giro, float l, bool acesa)
    {
        Transform t = Kit.Grupo("Janela", fixo, pos);
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        Caixa(t, new Vector3(0f, 0f, -0.03f), new Vector3(l + 0.3f, 2f, 0.14f), Branco);
        if (acesa) Caixa(t, new Vector3(0f, 0f, -0.08f), new Vector3(l, 1.7f, 0.08f), Kit.Cor(0xFFD98A), false, 0.75f);
        else
        {
            GameObject vidro = Kit.Caixa(t, new Vector3(0f, 0f, -0.08f), new Vector3(l, 1.7f, 0.08f), Kit.Cor(0x24485C));
            vidro.GetComponent<Renderer>().sharedMaterial = Pele.Vidro();
        }
        Caixa(t, new Vector3(0f, 0f, -0.13f), new Vector3(0.07f, 1.7f, 0.05f), Branco);
        Caixa(t, new Vector3(0f, 0f, -0.13f), new Vector3(l, 0.08f, 0.05f), Branco);
        Caixa(t, new Vector3(0f, -1.05f, -0.12f), new Vector3(l + 0.5f, 0.12f, 0.3f), Branco);
    }

    public override void AoPegarChave(int quantas)
    {
        for (int i = 0; i < fechaduras.Count && i < quantas; i++) fechaduras[i].sharedMaterial = Kit.Mat(Kit.Cor(0xFFCB3D), 1.3f);
    }

    // ---------- PREDIO ----------
    void Predio()
    {
        float larg = PredioDir - PredioEsq, prof = PredioFundo - PredioFrente, cx = (PredioEsq + PredioDir) / 2f, cz = (PredioFrente + PredioFundo) / 2f;
        Caixa(fixo, new Vector3(cx, AltoPredio / 2f, cz), new Vector3(larg, AltoPredio, prof), Bege, true);
        Caixa(fixo, new Vector3(cx, 0.2f, cz), new Vector3(larg + 0.3f, 0.4f, prof + 0.3f), Pedra);
        Caixa(fixo, new Vector3(cx, AltoPredio + 0.25f, cz), new Vector3(larg + 1f, 0.5f, prof + 1f), Pedra);
        for (int i = 0; i < 4; i++)
            Caixa(fixo, new Vector3(i % 2 == 0 ? PredioEsq : PredioDir, AltoPredio / 2f, i < 2 ? PredioFrente : PredioFundo), new Vector3(0.3f, AltoPredio, 0.3f), Branco);
        for (int i = 0; i < 3; i++)
        {
            JanelaEm(new Vector3(PredioEsq + 1.5f + i * 2.6f, 2.1f, PredioFrente), 0f, 1.4f, i == 1);
            JanelaEm(new Vector3(PredioEsq, 2.1f, PredioFrente + 1.3f + i * 2.2f), 90f, 1.2f, i == 2);
        }
    }

    // ---------- AGUA ----------
    // Tanque redondo: borda solida e agua dentro. Da para pular a borda.
    void Tanque(Vector3 c, float raio, float alto, float grosso, float agua, Color cor, bool solido)
    {
        int n = raio > 2f ? 24 : 16;
        float l = 2f * Mathf.PI * raio / n * 1.06f;
        for (int i = 0; i < n; i++)
        {
            float a = i * 360f / n;
            Quaternion q = Quaternion.Euler(0f, a, 0f);
            Caixa(fixo, c + q * new Vector3(0f, alto / 2f, raio - grosso / 2f), new Vector3(l, alto, grosso), cor, solido).transform.localRotation = q;
            Caixa(fixo, c + q * new Vector3(0f, alto + 0.03f, raio - grosso / 2f), new Vector3(l * 1.03f, 0.09f, grosso + 0.14f), cor).transform.localRotation = q;
        }
        Vestir(Pele.Disco(), raiz, c + Vector3.up * agua, Vector3.one * (raio - grosso * 0.5f), Pele.Agua());
    }

    void AFonte()
    {
        Vector3 c = new Vector3(Fonte.x, 0f, Fonte.y);
        Tanque(c, RaioFonte, 0.85f, 0.4f, 0.55f, PedraAzul, true);
        Peca(PrimitiveType.Cylinder, fixo, c + Vector3.up * 1.1f, new Vector3(1.1f, 1.1f, 1.1f), PedraAzul, true);
        Peca(PrimitiveType.Cylinder, fixo, c + Vector3.up * 2.1f, new Vector3(4.1f, 0.08f, 4.1f), PedraAzul);
        Tanque(c + Vector3.up * 2.1f, 2.1f, 0.5f, 0.22f, 0.36f, PedraAzul, false);
        Peca(PrimitiveType.Cylinder, fixo, c + Vector3.up * 2.9f, new Vector3(0.7f, 0.7f, 0.7f), PedraAzul);
        Peca(PrimitiveType.Cylinder, fixo, c + Vector3.up * 3.5f, new Vector3(2.2f, 0.07f, 2.2f), PedraAzul);
        Tanque(c + Vector3.up * 3.5f, 1.15f, 0.4f, 0.16f, 0.28f, PedraAzul, false);
        for (int i = 0; i < 5; i++)
            Peca(PrimitiveType.Cylinder, fixo, c + Vector3.up * (3.8f + i * 0.34f), new Vector3(0.42f - i * 0.08f, 0.18f, 0.42f - i * 0.08f), PedraAzul);

        gotas = new Transform[72];
        for (int i = 0; i < gotas.Length; i++)
            gotas[i] = Kit.Peca(PrimitiveType.Sphere, raiz, c, new Vector3(0.05f, 0.16f, 0.05f), Kit.Cor(0xBFE4EE), false, 0.35f).transform;
    }

    // A agua cai da ponta para o primeiro prato, dele para o segundo e dai para o tanque
    public override void Animar()
    {
        // A superficie da agua balanca devagar
        Pele.Agua().mainTextureOffset = new Vector2(Mathf.Sin(Time.time * 0.35f), Mathf.Cos(Time.time * 0.27f)) * 0.03f;

        Vector3 c = new Vector3(Fonte.x, 0f, Fonte.y);
        for (int i = 0; i < gotas.Length; i++)
        {
            int nivel = i % 3;
            float t = Time.time * (nivel == 2 ? 1.25f : 1.6f) + i * 0.377f;
            t -= Mathf.Floor(t);
            float a = i * 2.39996f;
            float r0 = nivel == 0 ? 0.05f : nivel == 1 ? 1.12f : 2.08f, r1 = nivel == 0 ? 0.8f : nivel == 1 ? 1.7f : 2.9f;
            float y0 = nivel == 0 ? 5.3f : nivel == 1 ? 3.95f : 2.65f, y1 = nivel == 0 ? 3.8f : nivel == 1 ? 2.5f : 0.55f;
            float r = Mathf.Lerp(r0, r1, t);
            float y = Mathf.Lerp(y0, y1, t * t) + (nivel == 0 ? Mathf.Sin(t * Mathf.PI) * 0.35f : 0f);
            gotas[i].localPosition = c + new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
        }
    }

    void APiscina()
    {
        Vector3 c = new Vector3(Piscina.x, 0f, Piscina.y);
        Tanque(c, RaioPiscina, 0.55f, 0.55f, 0.3f, PedraLaranja, true);
        for (int i = 0; i < 6; i++) // cone de pedra ao lado da chave
            Peca(PrimitiveType.Cylinder, fixo, c + new Vector3(1.1f, 0.15f + i * 0.24f, 0.5f), new Vector3(0.85f - i * 0.14f, 0.13f, 0.85f - i * 0.14f), Pedra);
    }

    void OPoco()
    {
        Vector3 c = new Vector3(Poco.x, 0f, Poco.y);
        for (int i = 0; i < 14; i++)
            for (int k = 0; k < 3; k++)
            {
                Quaternion q = Quaternion.Euler(0f, (i + k * 0.5f) * 360f / 14f, 0f);
                Caixa(fixo, c + q * new Vector3(0f, 0.17f + k * 0.33f, 1.1f), new Vector3(0.5f, 0.31f, 0.36f), Pedra).transform.localRotation = q * Quaternion.Euler(0f, Random.Range(-4f, 4f), 0f);
            }
        Peca(PrimitiveType.Cylinder, fixo, c + Vector3.up * 0.7f, new Vector3(1.9f, 0.02f, 1.9f), Color.black);
        CapsuleCollider col = Kit.Grupo("Poco", fixo, c).gameObject.AddComponent<CapsuleCollider>();
        col.radius = 1.3f;
        col.height = 3.6f;
        col.center = new Vector3(0f, -0.3f, 0f);
        for (int s = -1; s <= 1; s += 2) Caixa(fixo, c + new Vector3(s * 1.1f, 1.5f, 0f), new Vector3(0.14f, 2.2f, 0.14f), MadeiraEscura);
        Caixa(fixo, c + new Vector3(0f, 2.3f, 0f), new Vector3(2.4f, 0.12f, 0.12f), MadeiraEscura);
        Peca(PrimitiveType.Cylinder, fixo, c + new Vector3(0f, 1.7f, 0f), new Vector3(0.03f, 0.55f, 0.03f), Madeira);
        Peca(PrimitiveType.Cylinder, fixo, c + new Vector3(0f, 1.1f, 0f), new Vector3(0.36f, 0.16f, 0.36f), Madeira);
        for (int s = -1; s <= 1; s += 2)
            Caixa(fixo, c + new Vector3(0f, 2.75f, s * 0.55f), new Vector3(2.8f, 0.08f, 1.35f), MadeiraEscura).transform.localRotation = Quaternion.Euler(s * 35f, 0f, 0f);
    }

    // ---------- ENFEITES ----------
    static readonly Vector2[] Pinheiros = { new Vector2(3.2f, 18.6f), new Vector2(5.8f, 15.4f), new Vector2(16.6f, 18.2f), new Vector2(14f, 6.3f) };

    void PosteDeRua(float x, float z, float giro)
    {
        Transform t = Kit.Grupo("Poste de rua", fixo, new Vector3(x, 0f, z));
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        Caixa(t, new Vector3(0f, 0.2f, 0f), new Vector3(0.5f, 0.4f, 0.5f), Pedra, true);
        Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 3.4f, 0f), new Vector3(0.16f, 3.4f, 0.16f), Metal, true);
        Caixa(t, new Vector3(0f, 6.75f, 0.7f), new Vector3(0.12f, 0.12f, 1.6f), Metal);
        Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 6.5f, 1.35f), new Vector3(0.62f, 0.12f, 0.62f), Metal);
        Peca(PrimitiveType.Sphere, t, new Vector3(0f, 6.36f, 1.35f), new Vector3(0.42f, 0.3f, 0.42f), LuzQuente, false, 2f);
        Kit.Luz(t, new Vector3(0f, 5.6f, 1.35f), LuzQuente, 14f, 2f);
    }

    void Banco(float x, float z, float giro)
    {
        Transform t = Kit.Grupo("Banco", fixo, new Vector3(x, 0f, z));
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        for (int i = 0; i < 3; i++) Caixa(t, new Vector3(0f, 0.48f, -0.16f + i * 0.17f), new Vector3(1.9f, 0.06f, 0.14f), Madeira, i == 1);
        for (int i = 0; i < 2; i++) Caixa(t, new Vector3(0f, 0.75f + i * 0.2f, 0.27f), new Vector3(1.9f, 0.14f, 0.05f), Madeira);
        for (int s = -1; s <= 1; s += 2)
        {
            Caixa(t, new Vector3(s * 0.8f, 0.23f, 0f), new Vector3(0.09f, 0.46f, 0.5f), Metal, true);
            Caixa(t, new Vector3(s * 0.8f, 0.7f, 0.3f), new Vector3(0.09f, 0.6f, 0.06f), Metal);
        }
    }

    void BarrilPequeno(float x, float z)
    {
        Transform t = Kit.Grupo("Barril", fixo, new Vector3(x, 0f, z));
        CapsuleCollider c = t.gameObject.AddComponent<CapsuleCollider>();
        c.radius = 0.45f;
        c.height = 2.4f;
        c.center = new Vector3(0f, 0f, 0f);
        Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 0.55f, 0f), new Vector3(0.8f, 0.55f, 0.8f), Madeira);
        for (int k = 0; k < 3; k++) Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 0.18f + k * 0.37f, 0f), new Vector3(0.85f, 0.04f, 0.85f), k == 1 ? Kit.Cor(0xD9A02E) : Metal);
    }

    void Enfeites()
    {
        foreach (Vector2 a in Pinheiros) Arvore(a.x, a.y, true);
        FlorestaAoRedor(140);
        for (float z = -15f; z < 20f; z += 3.4f) { Arvore(-22.6f + Random.Range(-0.5f, 0.3f), z, false); Arvore(22.6f + Random.Range(-0.3f, 0.5f), z, false); }
        for (float x = -19f; x < 20f; x += 3.4f) Arvore(x, 22.8f + Random.Range(-0.3f, 0.6f), false);
        Cerca(new Vector2(-19.9f, -17.6f), new Vector2(-19.9f, 19.9f));
        Cerca(new Vector2(-19.9f, 19.9f), new Vector2(19.9f, 19.9f));
        Cerca(new Vector2(19.9f, 19.9f), new Vector2(19.9f, -17.6f));

        PosteDeRua(-18.6f, 7f, 90f);
        PosteDeRua(7.6f, -2.6f, -60f);
        PosteDeRua(8.4f, 12.6f, -90f);
        Poste(-4.4f, -13.6f, 1f);

        BarrilPequeno(2.2f, 0.4f); BarrilPequeno(3.3f, 1.5f);
        // Mesinha redonda perto dos barris
        Peca(PrimitiveType.Cylinder, fixo, new Vector3(3.2f, 0.35f, -0.7f), new Vector3(0.3f, 0.35f, 0.3f), Pedra, true);
        Peca(PrimitiveType.Cylinder, fixo, new Vector3(3.2f, 0.74f, -0.7f), new Vector3(1.1f, 0.05f, 1.1f), Pedra);

        Banco(-4.6f, 5.6f, 90f); Banco(0.2f, 10.4f, 180f); Banco(-13.1f, 1.5f, 180f); Banco(-7.7f, -4.4f, -90f);
        Arbusto(-6.2f, 12f); Arbusto(10.2f, -1.6f); Arbusto(19f, 3f); Arbusto(-19.2f, -13f); Arbusto(8f, -16f); Arbusto(0f, -16.2f); Arbusto(-12f, -15.8f); Arbusto(11f, 10f); Arbusto(18.8f, 16.6f); Arbusto(-1.5f, 18.6f);
        Rocha(-2.6f, -6.4f, 0.9f); Rocha(6.6f, -12.8f, 1f); Rocha(17f, 1.2f, 0.9f); Rocha(-7.4f, -12.4f, 0.7f);
        Caixote(10.2f, 0f, -4.2f, 12f); Caixote(10.1f, 0f, -5.5f, -6f); Caixote(-5.9f, 0f, 16f, 15f);
        PedrinhasSoltas(35);
    }
}
