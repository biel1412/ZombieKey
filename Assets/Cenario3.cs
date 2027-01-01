using System.Collections.Generic;
using UnityEngine;

// FASE 3: a casa por dentro, com sala, quarto e o laboratorio escondido no fundo.
public class Cenario3 : Cenario
{
    // Casa inteira (medidas por dentro). A sala fica a esquerda de Div e o laboratorio, a direita.
    const float Esq = -20f, Dir = 20f, Frente = -8f, Fundo = 8f, Div = -2f, Alto = 3.6f;
    // Quarto
    const float QuartoEsq = -14.5f, QuartoDir = -4f, QuartoFrente = 0.5f, PortaQuartoX = -5.9f;
    // Entrada do laboratorio
    const float LabDe = -4.2f, LabAte = -1f, AltoPorta = 2.7f;
    const float EntradaZ = 4.5f;
    const float PisoY = 0.05f;

    public static readonly Vector3 PosCaderno = new Vector3(-17.6f, 0.8f, -3.4f);
    public static readonly Vector3 PosQuarto = new Vector3(PortaQuartoX, 0f, QuartoFrente);
    public static readonly Vector3 PosTeclado = new Vector3(Div - 0.35f, 1.45f, -5.1f);
    public static readonly Vector3 PosCura = new Vector3(9.5f, 0f, 6.8f);
    public static readonly Vector3 PosDoze = new Vector3(14f, 0f, 6.8f);

    // Saida dos fundos, no fim do laboratorio: uma porta de aco que sobe, e uma camara ate a porta da floresta
    const float FundosDe = -0.3f, FundosAte = 2.3f, AltoFundos = 2.85f, CamaraDir = 24f, CamaraDe = -1.2f, CamaraAte = 3.2f;
    public static readonly Vector3 PosFundos = new Vector3(23.2f, 0.05f, 1f), LugarDosGemeos = new Vector3(21.9f, 0.05f, 1f);
    public static readonly Vector2 CaixaDosFundos = new Vector2(22.4f, -0.1f);

    public bool quartoAberto, labAberto, fundosAbertos;
    Transform portaDeAco;
    Renderer sinalDosFundos;
    Light luzDosFundos;

    static readonly Vector2[][] trilhas = { new[] { new Vector2(-30f, 7f), new Vector2(-25f, 5f), new Vector2(-20f, EntradaZ) } };
    protected override Vector2[][] Trilhas { get { return trilhas; } }

    static readonly Color Rosa = Kit.Cor(0xA81E72), RosaEscuro = Kit.Cor(0x7E1556), Aco = Kit.Cor(0x8C949C);
    static readonly Color VerdeCura = Kit.Cor(0x4CFF9A), LaranjaDoze = Kit.Cor(0xFF9A3C), LuzFria = Kit.Cor(0xBFE0FF);

    Transform portaQuarto, painelA, painelB;
    Collider travaQuarto;
    GameObject teto;
    Renderer luzTeclado, telaTv;
    Light brilhoTv, falha;
    readonly Transform[] tampas = new Transform[2];
    readonly GameObject[] premios = new GameObject[2];
    readonly Renderer[] sinais = new Renderer[2];
    readonly Light[] luzes = new Light[2];
    readonly List<Transform> bolhas = new List<Transform>();
    int aberta = -1;

    public Cenario3(Transform pai) : base(pai) { }

    protected override bool Ocupado(Vector2 p) { return p.x > Esq - 1f && p.x < Dir + 1f && p.y > Frente - 1f && p.y < Fundo + 1f || p.x > Dir && p.x < CamaraDir + 1f && p.y > CamaraDe - 1f && p.y < CamaraAte + 1f; }

    protected override void Construir()
    {
        esq = -25f; dir = 25f; frente = -14f; fundo = 14f;
        centroDoMenu = new Vector3(0f, 0f, 0f);
        posPorta = new Vector3(Esq + 0.4f, PisoY, EntradaZ); // ele sai por onde entrou
        QualitySettings.pixelLightCount = Mathf.Max(QualitySettings.pixelLightCount, 8); // muitas lampadas no mesmo comodo

        Paredes();
        Portas();
        Sala();
        Quarto();
        Laboratorio();
        Fundos();
        Teto();
        FlorestaAoRedor(120);
    }

    // ---------- PAREDES, PISO E TETO ----------
    // Placa entre dois cantos, com a textura contínua de uma para a outra
    static void Placa(Transform pai, string textura, Color tom, float x1, float y1, float z1, float x2, float y2, float z2, float metros, bool solido = true)
    {
        Vector3 a = new Vector3(x1, y1, z1), b = new Vector3(x2, y2, z2);
        Pele.Bloco(pai, (a + b) / 2f, b - a, Pele.Mat(textura, tom) ?? Kit.Mat(tom), metros, solido);
    }

    void Papel(float x1, float y1, float z1, float x2, float y2, float z2) { Placa(fixo, "papel", Color.white, x1, y1, z1, x2, y2, z2, 2.4f); }
    void Azulejo(float x1, float y1, float z1, float x2, float y2, float z2) { Placa(fixo, "azulejo", Color.white, x1, y1, z1, x2, y2, z2, 2f); }

    void Paredes()
    {
        Color madeiraDoPiso = Kit.Cor(0xC9B6A6), fora = Kit.Cor(0xE0D0BC);
        Placa(fixo, "assoalho", madeiraDoPiso, Esq, -0.1f, Frente, Div, PisoY, Fundo, 3f);
        Placa(fixo, "pisolab", Color.white, Div, -0.1f, Frente, Dir, PisoY, Fundo, 4f);

        // Contorno da casa: papel de parede na sala, azulejo no laboratorio e reboco do lado de fora
        const float g = 0.3f;
        Papel(Esq - g, 0f, Fundo, Div - 0.1f, Alto, Fundo + g);
        Papel(Esq - g, 0f, Frente - g, Div - 0.1f, Alto, Frente);
        Papel(Esq - g, 0f, Frente, Esq, Alto, Fundo);
        Azulejo(Div - 0.1f, 0f, Fundo, Dir + g, Alto, Fundo + g);
        Azulejo(Div - 0.1f, 0f, Frente - g, Dir + g, Alto, Frente);
        Azulejo(Dir, 0f, Frente, Dir + g, Alto, FundosDe);
        Azulejo(Dir, 0f, FundosAte, Dir + g, Alto, Fundo);
        Azulejo(Dir, AltoFundos, FundosDe, Dir + g, Alto, FundosAte);
        Placa(fixo, "reboco", fora, Esq - g - 0.1f, 0f, Fundo + g, Dir + g + 0.1f, Alto, Fundo + g + 0.1f, 4f, false);
        Placa(fixo, "reboco", fora, Esq - g - 0.1f, 0f, Frente - g - 0.1f, Dir + g + 0.1f, Alto, Frente - g, 4f, false);
        Placa(fixo, "reboco", fora, Esq - g - 0.1f, 0f, Frente - g, Esq - g, Alto, Fundo + g, 4f, false);
        Placa(fixo, "reboco", fora, Dir + g, 0f, Frente - g, Dir + g + 0.1f, Alto, CamaraDe, 4f, false);
        Placa(fixo, "reboco", fora, Dir + g, 0f, CamaraAte, Dir + g + 0.1f, Alto, Fundo + g, 4f, false);

        // Quarto
        const float m = 0.12f;
        float p1 = PortaQuartoX - 0.77f, p2 = PortaQuartoX + 0.77f;
        Papel(QuartoEsq - m, 0f, QuartoFrente - m, QuartoEsq + m, Alto, Fundo);
        Papel(QuartoEsq + m, 0f, QuartoFrente - m, p1, Alto, QuartoFrente + m);
        Papel(p2, 0f, QuartoFrente - m, QuartoDir, Alto, QuartoFrente + m);
        Papel(p1, 2.6f, QuartoFrente - m, p2, Alto, QuartoFrente + m);

        // Bloco grosso e parede do teclado, que escondem o laboratorio
        Papel(QuartoDir, 0f, LabAte, Div - 0.1f, Alto, Fundo);
        Azulejo(Div - 0.1f, 0f, LabAte, Div, Alto, Fundo);
        Papel(Div - 0.35f, 0f, Frente, Div - 0.1f, Alto, LabDe);
        Azulejo(Div - 0.1f, 0f, Frente, Div, Alto, LabDe);
        Papel(Div - 0.35f, AltoPorta, LabDe, Div - 0.1f, Alto, LabAte);
        Azulejo(Div - 0.1f, AltoPorta, LabDe, Div, Alto, LabAte);

        // Rodape da sala e faixa do laboratorio
        Color rodape = MadeiraEscura, faixa = Kit.Cor(0x2F6E86);
        Rodape(Esq, Fundo - 0.03f, QuartoEsq - m, Fundo, rodape);
        Rodape(Esq, Frente, Div - 0.35f, Frente + 0.03f, rodape);
        Rodape(Esq, Frente, Esq + 0.03f, EntradaZ - 0.95f, rodape);
        Rodape(QuartoEsq - m - 0.03f, QuartoFrente - m, QuartoEsq - m, Fundo, rodape);
        Rodape(QuartoEsq - m, QuartoFrente - m - 0.03f, p1 - 0.1f, QuartoFrente - m, rodape);
        Rodape(QuartoEsq + m, Fundo - 0.03f, QuartoDir, Fundo, rodape);
        Rodape(QuartoDir - 0.03f, QuartoFrente + m, QuartoDir, Fundo, rodape);
        Kit.Caixa(fixo, new Vector3((Div + Dir) / 2f, 1.15f, Fundo - 0.01f), new Vector3(Dir - Div, 0.12f, 0.03f), faixa);
        Kit.Caixa(fixo, new Vector3((Div + Dir) / 2f, 1.15f, Frente + 0.01f), new Vector3(Dir - Div, 0.12f, 0.03f), faixa);
        Kit.Caixa(fixo, new Vector3(Dir - 0.01f, 1.15f, (Frente + FundosDe) / 2f), new Vector3(0.03f, 0.12f, FundosDe - Frente), faixa);
        Kit.Caixa(fixo, new Vector3(Dir - 0.01f, 1.15f, (FundosAte + Fundo) / 2f), new Vector3(0.03f, 0.12f, Fundo - FundosAte), faixa);
        Kit.Caixa(fixo, new Vector3(Div + 0.01f, 1.15f, (LabAte + 0.15f + Fundo) / 2f), new Vector3(0.03f, 0.12f, Fundo - LabAte - 0.15f), faixa);
    }

    void Rodape(float x1, float z1, float x2, float z2, Color cor)
    {
        Caixa(fixo, new Vector3((x1 + x2) / 2f, 0.14f, (z1 + z2) / 2f), new Vector3(x2 - x1, 0.18f, z2 - z1), cor);
    }

    // O teto so aparece quando o jogo comeca: no menu a casa fica aberta, como no desenho
    void Teto()
    {
        Transform t = Kit.Grupo("Teto", raiz, Vector3.zero);
        teto = t.gameObject;
        Placa(t, "reboco", Kit.Cor(0xD8CBB8), Esq - 0.3f, Alto, Frente - 0.3f, Div - 0.05f, Alto + 0.2f, Fundo + 0.3f, 4f);
        Placa(t, "reboco", Kit.Cor(0xE8F0F2), Div - 0.05f, Alto, Frente - 0.3f, Dir + 0.3f, Alto + 0.2f, Fundo + 0.3f, 4f);
        Placa(t, "reboco", Kit.Cor(0x8A8480), Dir + 0.3f, Alto - 0.2f, CamaraDe - 0.2f, CamaraDir + 0.2f, Alto, CamaraAte + 0.2f, 4f);
        for (float x = -18f; x < Div - 1f; x += 3.2f) Caixa(t, new Vector3(x, Alto - 0.07f, 0f), new Vector3(0.2f, 0.16f, 16f), MadeiraEscura);
        for (int i = 0; i < 4; i++) // calhas de luz
            for (int k = -1; k <= 1; k += 2)
            {
                Vector3 p = new Vector3(1f + i * 5.6f, Alto - 0.06f, k * 3.8f);
                bool queimada = (i == 1 && k < 0) || (i == 3 && k > 0);
                Kit.Caixa(t, p, new Vector3(2.2f, 0.08f, 0.42f), Aco);
                Kit.Caixa(t, p + Vector3.down * 0.05f, new Vector3(2f, 0.05f, 0.26f), queimada ? Kit.Cor(0x4A5055) : LuzFria, false, queimada ? 0f : 1.4f);
            }
        teto.SetActive(false);
    }

    // Dentro da casa nao entra sol: a luz vem das lampadas
    public override void AoEntrar()
    {
        teto.SetActive(true);
        if (RenderSettings.sun != null) RenderSettings.sun.intensity = 0f;
        RenderSettings.ambientSkyColor = Kit.Cor(0x565262);
        RenderSettings.ambientEquatorColor = Kit.Cor(0x504848);
        RenderSettings.ambientGroundColor = Kit.Cor(0x36302E);
        RenderSettings.fogColor = Kit.Cor(0x14131A);
        RenderSettings.fogStartDistance = 12f;
        RenderSettings.fogEndDistance = 55f;
    }

    // ---------- PORTAS ----------
    // Batente e porta numa parede. O giro diz para onde fica a frente (0 = -z, 90 = -x, -90 = +x).
    Transform PortaNaParede(Vector3 centro, float giro, string textura)
    {
        Transform t = Kit.Grupo("Batente", raiz, centro);
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        for (int s = -1; s <= 1; s += 2) Caixa(t, new Vector3(s * 0.84f, 1.32f, 0f), new Vector3(0.16f, 2.64f, 0.34f), MadeiraEscura);
        Caixa(t, new Vector3(0f, 2.68f, 0f), new Vector3(1.84f, 0.16f, 0.34f), MadeiraEscura);
        return MontarPorta(t, new Vector3(-0.75f, 0f, 0f), textura);
    }

    void Portas()
    {
        porta = PortaNaParede(new Vector3(Esq + 0.1f, PisoY, EntradaZ), -90f, "porta2");

        portaQuarto = PortaNaParede(new Vector3(PortaQuartoX, PisoY, QuartoFrente), 0f, "porta");
        BoxCollider c = Kit.Grupo("Trava do quarto", raiz, new Vector3(PortaQuartoX, 1.3f, QuartoFrente)).gameObject.AddComponent<BoxCollider>();
        c.size = new Vector3(1.6f, 2.6f, 0.2f);
        travaQuarto = c;

        // Porta dupla de vidro do laboratorio: cada folha corre para dentro da parede
        painelA = FolhaDeVidro((LabDe + LabAte) / 2f + 0.8f, -1f);
        painelB = FolhaDeVidro((LabDe + LabAte) / 2f - 0.8f, 1f);
        Kit.Caixa(raiz, new Vector3(Div - 0.22f, AltoPorta + 0.06f, (LabDe + LabAte) / 2f), new Vector3(0.4f, 0.14f, 3.3f), Aco);

        // Teclado azul, como no desenho
        Transform t = Kit.Grupo("Teclado", raiz, PosTeclado);
        t.localRotation = Quaternion.Euler(0f, 90f, 0f);
        Kit.Caixa(t, Vector3.zero, new Vector3(0.5f, 0.72f, 0.14f), Kit.Cor(0x2B4CA0));
        Kit.Caixa(t, new Vector3(0f, 0.22f, -0.075f), new Vector3(0.38f, 0.16f, 0.02f), Kit.Cor(0x8CF0A8), false, 0.7f);
        for (int i = 0; i < 12; i++)
            Kit.Caixa(t, new Vector3(-0.12f + i % 3 * 0.12f, 0.06f - i / 3 * 0.1f, -0.08f), new Vector3(0.09f, 0.07f, 0.03f), Kit.Cor(0xC8D6F0), false, 0.15f);
        luzTeclado = Kit.Peca(PrimitiveType.Sphere, t, new Vector3(0f, 0.43f, -0.04f), Vector3.one * 0.1f, Kit.Cor(0xFF3B30), false, 1.6f).GetComponent<Renderer>();
        Kit.Luz(t, new Vector3(0f, 0.1f, -0.6f), Kit.Cor(0x7FA8FF), 4f, 1.4f);
    }

    Transform FolhaDeVidro(float z, float puxador)
    {
        Transform t = Kit.Grupo("Folha de vidro", raiz, new Vector3(Div - 0.2f, PisoY, z));
        GameObject v = Kit.Caixa(t, new Vector3(0f, AltoPorta / 2f, 0f), new Vector3(0.05f, AltoPorta - 0.1f, 1.5f), Color.white, true);
        v.GetComponent<Renderer>().sharedMaterial = Pele.Transparente(new Color(0.6f, 0.86f, 0.9f, 0.42f));
        for (int s = -1; s <= 1; s += 2)
        {
            Kit.Caixa(t, new Vector3(0f, AltoPorta / 2f, s * 0.76f), new Vector3(0.08f, AltoPorta - 0.04f, 0.08f), Aco);
            Kit.Caixa(t, new Vector3(0f, s > 0 ? AltoPorta - 0.08f : 0.06f, 0f), new Vector3(0.08f, 0.1f, 1.5f), Aco);
            Kit.Caixa(t, new Vector3(s * 0.07f, 1.2f, puxador * 0.58f), new Vector3(0.05f, 0.5f, 0.06f), Metal);
        }
        return t;
    }

    public void AbrirQuarto()
    {
        quartoAberto = true;
        travaQuarto.enabled = false;
    }

    // ---------- SAIDA DOS FUNDOS ----------
    void Fundos()
    {
        Color sujo = Kit.Cor(0x8C9494);
        const float g = 0.2f;
        Placa(fixo, "pisolab", sujo, Dir, -0.1f, CamaraDe, CamaraDir, PisoY, CamaraAte, 4f);
        Placa(fixo, "azulejo", sujo, Dir + 0.3f, 0f, CamaraAte, CamaraDir + g, Alto, CamaraAte + g, 2f);
        Placa(fixo, "azulejo", sujo, Dir + 0.3f, 0f, CamaraDe - g, CamaraDir + g, Alto, CamaraDe, 2f);
        Placa(fixo, "azulejo", sujo, CamaraDir, 0f, CamaraDe, CamaraDir + g, Alto, CamaraAte, 2f);
        PortaNaParede(new Vector3(CamaraDir - 0.1f, PisoY, PosFundos.z), 90f, "porta2");
        Mancha(21.6f, 0.9f, 0.9f); Mancha(22.9f, 1.8f, 0.6f);
        Kit.Luz(raiz, new Vector3(22.3f, 2.9f, 1f), Kit.Cor(0xFF4A3A), 6f, 1.8f);

        // Porta de aco com nervuras e faixas de aviso. Fica dentro da parede e sobe quando abre.
        float larg = FundosAte - FundosDe, meio = (FundosDe + FundosAte) / 2f;
        portaDeAco = Kit.Grupo("Porta de aco", raiz, new Vector3(Dir + 0.12f, PisoY, meio));
        Kit.Caixa(portaDeAco, new Vector3(0f, AltoFundos / 2f, 0f), new Vector3(0.1f, AltoFundos, larg), Kit.Cor(0x6C757C), true);
        for (int i = 0; i < 9; i++) Kit.Caixa(portaDeAco, new Vector3(-0.06f, 0.2f + i * 0.31f, 0f), new Vector3(0.05f, 0.07f, larg - 0.06f), Aco);
        for (int i = 0; i < 8; i++)
            Kit.Caixa(portaDeAco, new Vector3(-0.09f, 1.37f, -larg / 2f + 0.17f + i * 0.325f), new Vector3(0.02f, 0.24f, 0.17f), i % 2 == 0 ? Kit.Cor(0xE0B030) : Kit.Cor(0x1C1D22));
        for (int s = -1; s <= 1; s += 2) Kit.Caixa(fixo, new Vector3(Dir - 0.03f, AltoFundos / 2f, meio + s * (larg / 2f + 0.08f)), new Vector3(0.12f, AltoFundos, 0.16f), Aco);
        Kit.Caixa(fixo, new Vector3(Dir - 0.03f, AltoFundos + 0.05f, meio), new Vector3(0.12f, 0.16f, larg + 0.32f), Aco);
        sinalDosFundos = Kit.Peca(PrimitiveType.Sphere, raiz, new Vector3(Dir - 0.08f, AltoFundos + 0.34f, meio), Vector3.one * 0.18f, Kit.Cor(0xFF3B30), false, 1.6f).GetComponent<Renderer>();
        luzDosFundos = Kit.Luz(raiz, new Vector3(Dir - 0.7f, AltoFundos + 0.2f, meio), Kit.Cor(0xFF3B30), 5f, 1.1f);
    }

    public void AbrirFundos()
    {
        fundosAbertos = true;
        sinalDosFundos.sharedMaterial = Kit.Mat(VerdeCura, 1.6f);
        luzDosFundos.color = VerdeCura;
    }

    public void AbrirLaboratorio()
    {
        labAberto = true;
        luzTeclado.sharedMaterial = Kit.Mat(VerdeCura, 1.6f);
    }

    // ---------- SALA ----------
    void Sala()
    {
        // Mesas redondas, com o caderno na primeira
        MesaRedonda(PosCaderno.x, PosCaderno.z, 0.72f, 0.68f);
        MesaRedonda(-15.5f, -5.4f, 0.62f, 0.5f);
        Transform c = Kit.Grupo("Caderno", raiz, new Vector3(PosCaderno.x, PisoY + 0.7f, PosCaderno.z));
        c.localRotation = Quaternion.Euler(0f, 14f, 0f);
        Kit.Caixa(c, new Vector3(0f, 0.012f, 0f), new Vector3(0.86f, 0.03f, 0.58f), Kit.Cor(0x4A2C1A));
        for (int s = -1; s <= 1; s += 2)
        {
            Kit.Caixa(c, new Vector3(s * 0.2f, 0.045f, 0f), new Vector3(0.39f, 0.04f, 0.53f), Kit.Cor(0xF2E8CF), false, 0.25f).transform.localRotation = Quaternion.Euler(0f, 0f, s * 3f);
            for (int i = 0; i < 6; i++)
                Kit.Caixa(c, new Vector3(s * 0.2f, 0.07f, 0.18f - i * 0.07f), new Vector3(0.3f - (i * 7 % 4) * 0.03f, 0.006f, 0.012f), Kit.Cor(0x3A3A55)).transform.localRotation = Quaternion.Euler(0f, 0f, s * 3f);
        }
        Kit.Luz(raiz, PosCaderno + new Vector3(0f, 1.2f, 0f), Kit.Cor(0xFFE2A8), 4.5f, 1.8f);

        // Sofa encostado na parede do quarto e poltrona
        Sofa(new Vector3(-10.5f, PisoY, -0.5f), 0f, 3.2f);
        Sofa(new Vector3(-5.2f, PisoY, -4.1f), 90f, 1.3f);

        // Mesa e TV, de frente para o sofa
        Vector3 m = new Vector3(-10.6f, PisoY, -5.6f);
        Caixa(fixo, m + new Vector3(0f, 0.5f, 0f), new Vector3(3f, 0.1f, 1.1f), Madeira, true);
        Caixa(fixo, m + new Vector3(0f, 0.2f, 0f), new Vector3(2.7f, 0.06f, 0.9f), Madeira, true);
        for (int i = 0; i < 4; i++) Caixa(fixo, m + new Vector3(i % 2 == 0 ? -1.4f : 1.4f, 0.24f, i < 2 ? -0.45f : 0.45f), new Vector3(0.1f, 0.48f, 0.1f), MadeiraEscura);
        Color preto = Kit.Cor(0x1C1D22);
        Kit.Caixa(fixo, m + new Vector3(0f, 0.58f, 0f), new Vector3(0.8f, 0.05f, 0.5f), preto);
        Kit.Caixa(fixo, m + new Vector3(0f, 0.72f, -0.05f), new Vector3(0.14f, 0.3f, 0.1f), preto);
        Kit.Caixa(fixo, m + new Vector3(0f, 1.28f, 0f), new Vector3(1.9f, 1.05f, 0.12f), preto, true);
        telaTv = Kit.Caixa(raiz, m + new Vector3(0f, 1.29f, 0.065f), new Vector3(1.76f, 0.92f, 0.02f), Kit.Cor(0x9FB9D8), false, 0.9f).GetComponent<Renderer>();
        brilhoTv = Kit.Luz(raiz, m + new Vector3(0f, 1.4f, 1.2f), Kit.Cor(0x9FC4FF), 6f, 1.6f);

        // Tapete, estante, quadros e luminarias
        Kit.Caixa(fixo, new Vector3(-10.5f, PisoY + 0.012f, -3.1f), new Vector3(5.4f, 0.02f, 3.2f), Kit.Cor(0x5E1F2A));
        Kit.Caixa(fixo, new Vector3(-10.5f, PisoY + 0.018f, -3.1f), new Vector3(4.9f, 0.02f, 2.7f), Kit.Cor(0x8A6A3E));
        Kit.Caixa(fixo, new Vector3(-10.5f, PisoY + 0.024f, -3.1f), new Vector3(4.7f, 0.02f, 2.5f), Kit.Cor(0x6B2631));
        Estante(-7.2f, Frente + 0.25f);
        Janela(-17f, Frente + 0.03f); Janela(-12.5f, Frente + 0.03f);
        Quadro(new Vector3(-10.5f, 2.2f, QuartoFrente - 0.15f), 0f, 1.6f, 0.95f, Kit.Cor(0x3E5566));
        Quadro(new Vector3(-16.7f, 2f, Fundo - 0.04f), 0f, 0.8f, 1f, Kit.Cor(0x6B4A2E));
        Quadro(new Vector3(QuartoEsq - 0.15f, 2f, 3.4f), 90f, 1f, 0.8f, Kit.Cor(0x54613E));
        Abajur(-19.2f, -7.2f); Abajur(-13.2f, -0.35f);
        Pendente(-17f, 2.5f); Pendente(-6f, -2.6f);
        Mancha(-4.6f, -2.4f, 0.8f); Mancha(-3f, -2.9f, 0.5f);
    }

    void MesaRedonda(float x, float z, float raio, float alto)
    {
        Peca(PrimitiveType.Cylinder, fixo, new Vector3(x, PisoY + alto / 2f, z), new Vector3(raio * 2f, alto / 2f, raio * 2f), Laranja);
        Peca(PrimitiveType.Cylinder, fixo, new Vector3(x, PisoY + alto - 0.02f, z), new Vector3(raio * 2.12f, 0.035f, raio * 2.12f), Laranja);
        Kit.Grupo("Mesa redonda", fixo, new Vector3(x, alto / 2f, z)).gameObject.AddComponent<BoxCollider>().size = new Vector3(raio * 1.7f, alto, raio * 1.7f);
    }

    // De costas para +z, olhando para -z
    void Sofa(Vector3 onde, float giro, float larg)
    {
        Transform t = Kit.Grupo("Sofa", fixo, onde);
        t.localRotation = Quaternion.Euler(0f, giro, 0f);
        Material tecido = Pele.Mat("tecido", Rosa), escuro = Pele.Mat("tecido", RosaEscuro);
        Estofado(t, new Vector3(0f, 0.25f, 0f), new Vector3(larg, 0.3f, 1f), escuro, RosaEscuro);
        Estofado(t, new Vector3(0f, 0.72f, 0.38f), new Vector3(larg, 0.8f, 0.26f), tecido, Rosa);
        for (int s = -1; s <= 1; s += 2)
        {
            Estofado(t, new Vector3(s * (larg / 2f - 0.13f), 0.45f, -0.05f), new Vector3(0.26f, 0.6f, 1.06f), tecido, Rosa);
            GameObject rolo = Kit.Peca(PrimitiveType.Cylinder, t, new Vector3(s * (larg / 2f - 0.13f), 0.76f, -0.05f), new Vector3(0.32f, 0.53f, 0.32f), Rosa);
            rolo.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            if (tecido != null) rolo.GetComponent<Renderer>().sharedMaterial = tecido;
            for (int k = -1; k <= 1; k += 2) Caixa(t, new Vector3(s * (larg / 2f - 0.12f), 0.05f, k * 0.4f), new Vector3(0.09f, 0.1f, 0.09f), MadeiraEscura);
        }
        int n = larg > 2f ? 3 : 1;
        float l = (larg - 0.54f) / n;
        for (int i = 0; i < n; i++)
        {
            float x = (i - (n - 1) / 2f) * l;
            Estofado(t, new Vector3(x, 0.47f, -0.12f), new Vector3(l - 0.03f, 0.17f, 0.78f), tecido, Rosa);
            Estofado(t, new Vector3(x, 0.8f, 0.2f), new Vector3(l - 0.05f, 0.5f, 0.16f), tecido, Rosa).transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
        }
        BoxCollider c = t.gameObject.AddComponent<BoxCollider>();
        c.center = new Vector3(0f, 0.5f, 0f);
        c.size = new Vector3(larg, 1f, 1.05f);
    }

    static GameObject Estofado(Transform t, Vector3 p, Vector3 e, Material m, Color cor)
    {
        return m != null ? Pele.Caixa(t, p, e, m, 1f, false, false) : Kit.Caixa(t, p, e, cor);
    }

    void Estante(float x, float z)
    {
        Transform t = Kit.Grupo("Estante", fixo, new Vector3(x, PisoY, z));
        Caixa(t, new Vector3(0f, 1.15f, -0.18f), new Vector3(2.2f, 2.3f, 0.06f), MadeiraEscura, true);
        for (int s = -1; s <= 1; s += 2) Caixa(t, new Vector3(s * 1.1f, 1.15f, 0.02f), new Vector3(0.07f, 2.3f, 0.42f), Madeira, true);
        Color[] capas = { Kit.Cor(0x6E2B2B), Kit.Cor(0x2F4A5E), Kit.Cor(0x4F5B34), Kit.Cor(0x8A6B35), Kit.Cor(0x4A3350) };
        for (int k = 0; k < 5; k++)
        {
            Caixa(t, new Vector3(0f, 0.06f + k * 0.56f, 0.02f), new Vector3(2.16f, 0.06f, 0.4f), Madeira, true);
            if (k == 4) continue;
            for (float px = -1f; px < 0.95f;)
            {
                float l = Random.Range(0.05f, 0.1f), a = Random.Range(0.28f, 0.42f);
                if (Random.value < 0.82f)
                    Kit.Caixa(t, new Vector3(px + l / 2f, 0.09f + k * 0.56f + a / 2f, 0.02f), new Vector3(l - 0.008f, a, 0.26f), capas[Random.Range(0, capas.Length)]);
                px += l;
            }
        }
    }

    // Janela com tabuas pregadas e luar atras
    void Janela(float x, float z)
    {
        Transform t = Kit.Grupo("Janela", fixo, new Vector3(x, 1.9f, z));
        Kit.Caixa(t, Vector3.zero, new Vector3(1.6f, 1.5f, 0.04f), Kit.Cor(0x7F98C0), false, 0.45f);
        for (int s = -1; s <= 1; s += 2)
        {
            Caixa(t, new Vector3(s * 0.84f, 0f, 0.03f), new Vector3(0.12f, 1.7f, 0.12f), Branco);
            Caixa(t, new Vector3(0f, s * 0.8f, 0.03f), new Vector3(1.8f, 0.12f, 0.14f), Branco);
        }
        Caixa(t, new Vector3(0f, 0f, 0.02f), new Vector3(0.06f, 1.5f, 0.05f), Branco);
        for (int i = 0; i < 3; i++)
            Caixa(t, new Vector3(0f, -0.45f + i * 0.45f, 0.11f), new Vector3(2f, 0.2f, 0.05f), Madeira).transform.localRotation = Quaternion.Euler(0f, 0f, Random.Range(-9f, 9f));
    }

    void Quadro(Vector3 p, float giro, float l, float a, Color cor)
    {
        Transform t = Kit.Grupo("Quadro", fixo, p);
        t.localRotation = Quaternion.Euler(0f, giro, Random.Range(-5f, 5f));
        Caixa(t, Vector3.zero, new Vector3(l + 0.16f, a + 0.16f, 0.06f), MadeiraEscura);
        Kit.Caixa(t, new Vector3(0f, 0f, -0.035f), new Vector3(l, a, 0.01f), cor);
        Kit.Caixa(t, new Vector3(0f, -a * 0.25f, -0.042f), new Vector3(l, a * 0.5f, 0.006f), Color.Lerp(cor, Color.black, 0.45f));
        Kit.Peca(PrimitiveType.Sphere, t, new Vector3(l * 0.2f, a * 0.2f, -0.04f), new Vector3(a * 0.22f, a * 0.22f, 0.01f), Kit.Cor(0xD8C890));
    }

    void Abajur(float x, float z)
    {
        Vector3 p = new Vector3(x, PisoY, z);
        Peca(PrimitiveType.Cylinder, fixo, p + Vector3.up * 0.03f, new Vector3(0.4f, 0.03f, 0.4f), Metal);
        Peca(PrimitiveType.Cylinder, fixo, p + Vector3.up * 0.8f, new Vector3(0.05f, 0.8f, 0.05f), Metal, true);
        Peca(PrimitiveType.Cylinder, fixo, p + Vector3.up * 1.72f, new Vector3(0.5f, 0.2f, 0.5f), LuzQuente, false, 0.9f);
        Kit.Luz(raiz, p + Vector3.up * 1.9f, LuzQuente, 7f, 1.5f);
    }

    void Pendente(float x, float z)
    {
        Peca(PrimitiveType.Cylinder, fixo, new Vector3(x, 3.25f, z), new Vector3(0.03f, 0.35f, 0.03f), Metal);
        Peca(PrimitiveType.Cylinder, fixo, new Vector3(x, 2.92f, z), new Vector3(0.5f, 0.06f, 0.5f), Metal);
        Peca(PrimitiveType.Sphere, fixo, new Vector3(x, 2.84f, z), Vector3.one * 0.2f, LuzQuente, false, 2f);
        Kit.Luz(raiz, new Vector3(x, 2.6f, z), LuzQuente, 9f, 1.6f);
    }

    void Mancha(float x, float z, float raio)
    {
        for (int i = 0; i < 5; i++)
        {
            float r = raio * Random.Range(0.25f, 0.7f);
            Vestir(Pele.Disco(), fixo, new Vector3(x + Random.Range(-raio, raio) * 0.6f, PisoY + 0.004f + i * 0.001f, z + Random.Range(-raio, raio) * 0.6f), new Vector3(r, 1f, r * Random.Range(0.6f, 1f)), Kit.Mat(Kit.Cor(0x4A1013)));
        }
    }

    // ---------- QUARTO ----------
    void Quarto()
    {
        // Cama vermelha com a cabeceira na parede do fundo
        Vector3 c = new Vector3(-9.4f, PisoY, 6.1f);
        Color lencol = Kit.Cor(0xC4202A), branco = Kit.Cor(0xE9E4DA);
        Material tecido = Pele.Mat("tecido", lencol), claro = Pele.Mat("tecido", branco);
        Caixa(fixo, c + new Vector3(0f, 0.28f, 0f), new Vector3(2.2f, 0.36f, 3.4f), MadeiraEscura, true);
        Estofado(fixo, c + new Vector3(0f, 0.56f, 0f), new Vector3(2.06f, 0.26f, 3.3f), claro, branco);
        Estofado(fixo, c + new Vector3(0f, 0.6f, -0.5f), new Vector3(2.24f, 0.26f, 2.4f), tecido, lencol);
        Estofado(fixo, c + new Vector3(0f, 0.75f, 0.62f), new Vector3(2.24f, 0.06f, 0.4f), claro, branco);
        for (int s = -1; s <= 1; s += 2) Estofado(fixo, c + new Vector3(s * 0.52f, 0.78f, 1.28f), new Vector3(0.88f, 0.2f, 0.52f), claro, branco).transform.localRotation = Quaternion.Euler(-12f, s * 4f, 0f);
        Caixa(fixo, c + new Vector3(0f, 0.8f, 1.75f), new Vector3(2.4f, 1.6f, 0.12f), Madeira, true);

        // Criado-mudo do diamante
        CriadoMudo(-12.7f, 6.9f); CriadoMudo(-7.4f, 7.3f);
        Peca(PrimitiveType.Cylinder, fixo, new Vector3(-7.4f, PisoY + 0.86f, 7.3f), new Vector3(0.09f, 0.14f, 0.09f), Metal);
        Peca(PrimitiveType.Cylinder, fixo, new Vector3(-7.4f, PisoY + 1.1f, 7.3f), new Vector3(0.36f, 0.14f, 0.36f), LuzQuente, false, 0.9f);
        Kit.Luz(raiz, new Vector3(-7.4f, 1.8f, 6.7f), LuzQuente, 8f, 1.7f);

        // Guarda-roupa e tapete
        Vector3 g = new Vector3(QuartoEsq + 0.55f, PisoY, 2.6f);
        Caixa(fixo, g + Vector3.up * 1.2f, new Vector3(0.8f, 2.4f, 2f), Madeira, true);
        for (int s = -1; s <= 1; s += 2)
        {
            Caixa(fixo, g + new Vector3(0.42f, 1.2f, s * 0.49f), new Vector3(0.05f, 2.2f, 0.94f), MadeiraEscura);
            Kit.Peca(PrimitiveType.Sphere, fixo, g + new Vector3(0.47f, 1.2f, s * 0.1f), Vector3.one * 0.07f, Kit.Cor(0xC9A24A));
        }
        Kit.Caixa(fixo, new Vector3(-9.4f, PisoY + 0.012f, 3.3f), new Vector3(3.2f, 0.02f, 2f), Kit.Cor(0x3E4A5C));
        Quadro(new Vector3(-9.4f, 2.4f, Fundo - 0.04f), 0f, 1.3f, 0.8f, Kit.Cor(0x7A4A3E));
    }

    void CriadoMudo(float x, float z)
    {
        Caixa(fixo, new Vector3(x, PisoY + 0.35f, z), new Vector3(0.8f, 0.7f, 0.7f), Madeira, true);
        Caixa(fixo, new Vector3(x, PisoY + 0.71f, z), new Vector3(0.9f, 0.05f, 0.8f), MadeiraEscura);
        Caixa(fixo, new Vector3(x, PisoY + 0.42f, z - 0.36f), new Vector3(0.66f, 0.28f, 0.03f), MadeiraEscura);
        Kit.Peca(PrimitiveType.Sphere, fixo, new Vector3(x, PisoY + 0.42f, z - 0.39f), Vector3.one * 0.06f, Kit.Cor(0xC9A24A));
    }

    // ---------- LABORATORIO ----------
    void Laboratorio()
    {
        Prateleira(0, PosCura.x, VerdeCura);
        Prateleira(1, PosDoze.x, LaranjaDoze);

        // A cura: frasco grande brilhando, com seringa e frascos menores
        Transform c = Kit.Grupo("Cura", raiz, new Vector3(PosCura.x, 1.62f, 7.55f));
        premios[0] = c.gameObject;
        Kit.Peca(PrimitiveType.Cylinder, c, new Vector3(0f, 0.2f, 0f), new Vector3(0.2f, 0.18f, 0.2f), VerdeCura, false, 1.1f);
        Kit.Peca(PrimitiveType.Cylinder, c, new Vector3(0f, 0.42f, 0f), new Vector3(0.12f, 0.05f, 0.12f), Aco);
        Kit.Peca(PrimitiveType.Cylinder, c, new Vector3(0f, 0.01f, 0f), new Vector3(0.24f, 0.02f, 0.24f), Aco);
        for (int s = -1; s <= 1; s += 2)
        {
            Kit.Peca(PrimitiveType.Cylinder, c, new Vector3(s * 0.36f, 0.12f, 0.05f), new Vector3(0.09f, 0.11f, 0.09f), VerdeCura, false, 0.7f);
            Kit.Peca(PrimitiveType.Cylinder, c, new Vector3(s * 0.36f, 0.25f, 0.05f), new Vector3(0.06f, 0.03f, 0.06f), Aco);
        }
        Transform seringa = Kit.Grupo("Seringa", c, new Vector3(0.62f, 0.05f, -0.08f));
        seringa.localRotation = Quaternion.Euler(0f, 25f, 90f);
        Kit.Peca(PrimitiveType.Cylinder, seringa, Vector3.zero, new Vector3(0.06f, 0.13f, 0.06f), Kit.Cor(0xCFEFE0), false, 0.3f);
        Kit.Peca(PrimitiveType.Cylinder, seringa, new Vector3(0f, 0.2f, 0f), new Vector3(0.012f, 0.08f, 0.012f), Aco);
        Kit.Peca(PrimitiveType.Cylinder, seringa, new Vector3(0f, -0.17f, 0f), new Vector3(0.05f, 0.03f, 0.05f), Aco);

        // A doze, de lado, com caixas de cartuchos
        Transform d = Kit.Grupo("Doze e municao", raiz, new Vector3(PosDoze.x, 1.62f, 7.55f));
        premios[1] = d.gameObject;
        Transform arma = Jogador.Espingarda(d, new Vector3(-0.35f, 0.42f, 0f));
        arma.localRotation = Quaternion.Euler(0f, 90f, 0f);
        arma.localScale = Vector3.one * 1.45f;
        for (int i = 0; i < 3; i++)
        {
            Vector3 p = new Vector3(-0.45f + i * 0.45f, 0.08f, -0.02f);
            Kit.Caixa(d, p, new Vector3(0.32f, 0.15f, 0.2f), Kit.Cor(0x8E2A1E));
            for (int k = 0; k < 4; k++)
            {
                Kit.Peca(PrimitiveType.Cylinder, d, p + new Vector3(-0.11f + k * 0.073f, 0.11f, 0f), new Vector3(0.05f, 0.05f, 0.05f), Kit.Cor(0xD8362A));
                Kit.Peca(PrimitiveType.Cylinder, d, p + new Vector3(-0.11f + k * 0.073f, 0.165f, 0f), new Vector3(0.052f, 0.012f, 0.052f), Kit.Cor(0xE0B040), false, 0.3f);
            }
        }

        Tubo(2.2f, 6.7f); Tubo(5f, 6.7f);
        Bancada(4.6f, 3.6f); Bancada(11f, 3.6f);
        // Maca virada e caixas, para se proteger
        Kit.Caixa(fixo, new Vector3(6.2f, PisoY + 0.8f, 1.2f), new Vector3(2.1f, 0.12f, 0.85f), Kit.Cor(0xC9D3D6), true);
        Kit.Caixa(fixo, new Vector3(6.2f, PisoY + 0.4f, 1.2f), new Vector3(1.9f, 0.08f, 0.7f), Aco, true);
        for (int i = 0; i < 4; i++) Kit.Caixa(fixo, new Vector3(6.2f + (i % 2 == 0 ? -0.95f : 0.95f), PisoY + 0.4f, 1.2f + (i < 2 ? -0.36f : 0.36f)), new Vector3(0.06f, 0.8f, 0.06f), Aco);
        Caixote(18.9f, PisoY, 6.8f, 8f); Caixote(18.7f, PisoY, 5.5f, -12f); Caixote(18.9f, PisoY + 1f, 6.6f, 30f);
        Mancha(6.6f, -0.2f, 1f); Mancha(12f, 0.6f, 1.2f); Mancha(15.6f, -3f, 0.9f); Mancha(1.4f, -2.6f, 0.7f); Mancha(9.6f, 5.4f, 0.7f);

        Kit.Luz(raiz, new Vector3(1.4f, 3.1f, -0.5f), LuzFria, 11f, 1.3f);
        falha = Kit.Luz(raiz, new Vector3(7.5f, 3.1f, -2.5f), LuzFria, 11f, 1.3f);
        Kit.Luz(raiz, new Vector3(12.5f, 3.1f, 1.5f), LuzFria, 12f, 1.4f);
        Kit.Luz(raiz, new Vector3(17.4f, 3.1f, -1f), LuzFria, 10f, 1.1f);
    }

    // Armario de vidro na parede do fundo. A tampa abre com o diamante.
    void Prateleira(int i, float x, Color cor)
    {
        const float l = 2.6f, a = 1.15f, y = 2.1f, p = 0.62f;
        Transform t = Kit.Grupo("Prateleira", raiz, new Vector3(x, y, Fundo - p / 2f));
        Kit.Caixa(t, new Vector3(0f, 0f, p / 2f - 0.03f), new Vector3(l, a, 0.05f), Kit.Cor(0x27343A));
        for (int s = -1; s <= 1; s += 2)
        {
            Kit.Caixa(t, new Vector3(s * l / 2f, 0f, 0f), new Vector3(0.08f, a + 0.08f, p), Aco);
            Kit.Caixa(t, new Vector3(0f, s * a / 2f, 0f), new Vector3(l + 0.08f, 0.08f, p), Aco);
        }
        // Gabinete embaixo, com o encaixe do diamante
        Kit.Caixa(t, new Vector3(0f, -1.32f, 0f), new Vector3(l, 1.45f, p), Kit.Cor(0x5D6A72), true);
        Kit.Caixa(t, new Vector3(0f, -0.72f, -p / 2f - 0.01f), new Vector3(0.44f, 0.18f, 0.04f), Metal);
        sinais[i] = Kit.Peca(PrimitiveType.Sphere, t, new Vector3(0f, -0.72f, -p / 2f - 0.03f), new Vector3(0.12f, 0.12f, 0.05f), cor, false, 1.5f).GetComponent<Renderer>();
        Kit.Caixa(t, new Vector3(0f, a / 2f - 0.06f, 0f), new Vector3(l - 0.2f, 0.04f, 0.12f), cor, false, 1.6f);
        luzes[i] = Kit.Luz(t, new Vector3(0f, 0.1f, -0.7f), cor, 5f, 2f);

        tampas[i] = Kit.Grupo("Tampa", t, new Vector3(0f, a / 2f, -p / 2f)); // dobradica em cima
        GameObject v = Kit.Caixa(tampas[i], new Vector3(0f, -a / 2f, 0f), new Vector3(l, a, 0.03f), Color.white);
        v.GetComponent<Renderer>().sharedMaterial = Pele.Transparente(new Color(0.65f, 0.88f, 0.9f, 0.2f));
        // Simbolo em cima: cruz para a cura, tres cartuchos para a doze
        Transform s2 = Kit.Grupo("Simbolo", t, new Vector3(0f, a / 2f + 0.35f, p / 2f - 0.04f));
        if (i == 0)
        {
            Kit.Caixa(s2, Vector3.zero, new Vector3(0.44f, 0.14f, 0.05f), cor, false, 1.4f);
            Kit.Caixa(s2, Vector3.zero, new Vector3(0.14f, 0.44f, 0.05f), cor, false, 1.4f);
        }
        else for (int k = -1; k <= 1; k++)
        {
            Kit.Caixa(s2, new Vector3(k * 0.19f, 0.05f, 0f), new Vector3(0.12f, 0.3f, 0.05f), cor, false, 1.4f);
            Kit.Caixa(s2, new Vector3(k * 0.19f, -0.17f, 0f), new Vector3(0.14f, 0.08f, 0.05f), Kit.Cor(0xFFE08A), false, 1.4f);
        }
    }

    public void AbrirPrateleira(bool cura)
    {
        aberta = cura ? 0 : 1;
        premios[aberta].SetActive(false);
        // A outra tranca para sempre
        int outra = 1 - aberta;
        sinais[outra].sharedMaterial = Kit.Mat(Kit.Cor(0xFF2A20), 1.6f);
        luzes[outra].color = Kit.Cor(0xFF3B30);
        luzes[outra].intensity = 1.2f;
    }

    void Tubo(float x, float z)
    {
        Vector3 p = new Vector3(x, PisoY, z);
        Kit.Peca(PrimitiveType.Cylinder, fixo, p + Vector3.up * 0.2f, new Vector3(1.5f, 0.2f, 1.5f), Kit.Cor(0x4A555C));
        Kit.Peca(PrimitiveType.Cylinder, fixo, p + Vector3.up * 2.85f, new Vector3(1.5f, 0.2f, 1.5f), Kit.Cor(0x4A555C));
        Kit.Peca(PrimitiveType.Cylinder, raiz, p + Vector3.up * 1.52f, new Vector3(1.2f, 1.14f, 1.2f), Color.white)
            .GetComponent<Renderer>().sharedMaterial = Pele.Transparente(new Color(0.25f, 0.85f, 0.5f, 0.38f));
        Kit.Peca(PrimitiveType.Capsule, fixo, p + Vector3.up * 1.4f, new Vector3(0.42f, 0.62f, 0.36f), Kit.Cor(0x3C5A42)); // vulto la dentro
        Kit.Peca(PrimitiveType.Sphere, fixo, p + Vector3.up * 2.12f, new Vector3(0.3f, 0.36f, 0.32f), Kit.Cor(0x3C5A42));
        for (int i = 0; i < 6; i++)
            bolhas.Add(Kit.Peca(PrimitiveType.Sphere, raiz, p + new Vector3(Mathf.Cos(i * 2.4f) * 0.4f, 1f, Mathf.Sin(i * 2.4f) * 0.4f), Vector3.one * (0.04f + i % 3 * 0.02f), Kit.Cor(0xBFFFD8), false, 0.6f).transform);
        Kit.Luz(raiz, p + new Vector3(0f, 1.6f, -1f), Kit.Cor(0x5CFF9C), 5f, 1.3f);
        CapsuleCollider c = Kit.Grupo("Tubo", fixo, p).gameObject.AddComponent<CapsuleCollider>();
        c.radius = 0.75f;
        c.height = 4.6f;
        c.center = new Vector3(0f, 1.5f, 0f);
    }

    void Bancada(float x, float larg)
    {
        Transform t = Kit.Grupo("Bancada", fixo, new Vector3(x, PisoY, Frente + 0.55f));
        Color tampo = Kit.Cor(0xD5DEE0);
        Kit.Caixa(t, new Vector3(0f, 0.94f, 0f), new Vector3(larg, 0.08f, 1f), tampo, true);
        Kit.Caixa(t, new Vector3(0f, 0.45f, -0.05f), new Vector3(larg - 0.1f, 0.9f, 0.85f), Kit.Cor(0x5D6A72), true);
        for (int i = 0; i < 4; i++) Kit.Caixa(t, new Vector3((i - 1.5f) * larg / 4f, 0.5f, 0.385f), new Vector3(larg / 4f - 0.06f, 0.74f, 0.03f), Kit.Cor(0x7E8C94));
        // Computador
        Kit.Caixa(t, new Vector3(-larg * 0.3f, 1.02f, -0.1f), new Vector3(0.3f, 0.06f, 0.22f), Metal);
        Kit.Caixa(t, new Vector3(-larg * 0.3f, 1.32f, -0.12f), new Vector3(0.72f, 0.46f, 0.06f), Metal);
        Kit.Caixa(t, new Vector3(-larg * 0.3f, 1.32f, -0.085f), new Vector3(0.64f, 0.38f, 0.01f), Kit.Cor(0x2E8F62), false, 0.9f);
        for (int i = 0; i < 5; i++) Kit.Caixa(t, new Vector3(-larg * 0.3f - 0.08f + (i * 3 % 4) * 0.02f, 1.44f - i * 0.06f, -0.078f), new Vector3(0.42f - (i * 5 % 4) * 0.07f, 0.02f, 0.005f), Kit.Cor(0xBFFFD8), false, 1f);
        // Frascos coloridos
        Color[] cores = { Kit.Cor(0x57D8FF), Kit.Cor(0xFF6A5C), Kit.Cor(0xB9F04C), Kit.Cor(0xC98BFF) };
        for (int i = 0; i < 7; i++)
        {
            float px = i * 0.28f - 0.1f, pz = Random.Range(-0.3f, 0.2f), h = Random.Range(0.1f, 0.2f);
            Kit.Peca(PrimitiveType.Cylinder, t, new Vector3(px, 0.98f + h * 0.6f, pz), new Vector3(0.12f, h * 0.6f, 0.12f), cores[Random.Range(0, 4)], false, 0.45f);
            Kit.Peca(PrimitiveType.Cylinder, t, new Vector3(px, 0.98f + h * 1.2f + 0.05f, pz), new Vector3(0.05f, 0.05f, 0.05f), Kit.Cor(0xDCEBEC));
        }
    }

    // ---------- MOVIMENTO ----------
    public override void Animar()
    {
        float s = Kit.Suave(3f), t = Time.time;
        if (quartoAberto) portaQuarto.localRotation = Quaternion.Slerp(portaQuarto.localRotation, Quaternion.Euler(0f, -100f, 0f), s);
        if (labAberto)
        {
            float meio = (LabDe + LabAte) / 2f;
            Correr(painelA, meio + 2.4f);
            Correr(painelB, meio - 2.4f);
        }
        if (fundosAbertos)
        {
            Vector3 p = portaDeAco.localPosition;
            p.y = Mathf.MoveTowards(p.y, AltoFundos + 0.1f, 1.7f * Time.deltaTime);
            portaDeAco.localPosition = p;
        }
        if (aberta >= 0) tampas[aberta].localRotation = Quaternion.Slerp(tampas[aberta].localRotation, Quaternion.Euler(100f, 0f, 0f), s);

        // TV sem sinal e lampada falhando
        float chia = Mathf.PerlinNoise(t * 9f, 3f);
        brilhoTv.intensity = 1f + chia * 1.1f;
        telaTv.sharedMaterial = Kit.Mat(chia > 0.5f ? Kit.Cor(0x9FB9D8) : Kit.Cor(0x869FC0), 0.9f);
        falha.intensity = Mathf.PerlinNoise(t * 4f, 8f) > 0.38f ? 1.3f : 0.25f;
        for (int i = 0; i < bolhas.Count; i++)
        {
            Vector3 p = bolhas[i].localPosition;
            p.y = 0.5f + Mathf.Repeat(t * (0.25f + i % 4 * 0.07f) + i * 0.37f, 2.1f);
            bolhas[i].localPosition = p;
        }
    }

    static void Correr(Transform folha, float z)
    {
        Vector3 p = folha.localPosition;
        p.z = Mathf.MoveTowards(p.z, z, 1.4f * Time.deltaTime);
        folha.localPosition = p;
    }
}
