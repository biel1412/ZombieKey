using UnityEngine;

// FASE 1: a casa vermelha. Ache a chave e abra a porta.
public class Fase1 : Fase
{
    public const int PrecoDaVida = 4; // moedas

    public override int Numero { get { return 1; } }
    public override string Nome { get { return "a casa vermelha"; } }
    public override int BalasIniciais { get { return 16; } }
    public override bool UsaMoedas { get { return true; } }
    protected override string AvisoInicial { get { return "Siga a trilha e ache a chave"; } }
    protected override Cenario CriarCenario() { return new Cenario1(transform); }

    // ---------- MAPA (x = esquerda/direita, y = frente/fundo) ----------
    static readonly Vector2[] chavesNoMapa = { new Vector2(-18f, -15.2f) };
    static readonly Vector2[] zumbisNoMapa =
    {
        new Vector2(-17f, 10f), new Vector2(-13f, 9f), new Vector2(-7f, 10.5f), new Vector2(-9f, 3f),
        new Vector2(-14.5f, -0.5f), new Vector2(-17.5f, -5f), new Vector2(1f, -11.5f), new Vector2(9f, 1f)
    };
    static readonly Zumbi.Tipo[] tipos =
    {
        Zumbi.Tipo.Comum, Zumbi.Tipo.Azul, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor,
        Zumbi.Tipo.Comum, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum
    };
    protected override Vector2 InicioJogador { get { return new Vector2(LugarDele.x, LugarDele.z); } }
    protected override Vector2 InicioDaVisita { get { return new Vector2(-14f, 12.2f); } }
    protected override string TextoDaIda { get { return "Ir para a praça"; } }
    protected override Vector2[] PosChaves { get { return chavesNoMapa; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }

    // ---------- A CONVERSA DA LARGADA ----------
    // Onde os dois conversam, ao lado da fogueira. A fase 5 volta para o mesmo lugar.
    public static readonly Vector3 LugarDela = new Vector3(10.4f, 0f, 14.6f), LugarDele = new Vector3(8.8f, 0f, 13.6f);
    Amada amada;

    protected override void AoMontar() { amada = Amada.Criar(transform, LugarDela, LugarDele, Amada.Pose.Ferida); }

    protected override void AoComecar()
    {
        if (conversaVista) return; // quem recomeca a fase nao precisa ver de novo
        ComecarCena();
        jogador.Posicionar(LugarDele, LugarDela, Jogador.Pose.Parado);
        Ela("Olha o meu braço... Um deles me mordeu.");
        Ele("Não... Deixa eu ver isso.");
        Ela("Eu não tenho muito tempo. Daqui a pouco eu viro um deles.");
        Ela("É melhor você me matar agora, enquanto eu ainda sou eu.");
        Ele("Não! Isso eu não vou fazer.");
        Ele("Antes de morrer, o dr. Martin me contou que trabalhou em uma cura, no laboratório dele.");
        Ele("Eu vou até lá buscar. Me espera aqui, perto do fogo.");
        Ela("E se você não voltar a tempo?");
        Ele("Eu volto. Eu prometo.");
        cena.Fazer(() =>
        {
            conversaVista = true;
            jogador.Posicionar(LugarDele, LugarDele + Vector3.back, Jogador.Pose.Parado);
            SairDaCena();
            Avisar(AvisoInicial, 4f);
        });
    }

    void Ela(string texto) { cena.Falar("ELA", texto, () => cena.PorCimaDoOmbro(LugarDele, LugarDela, 1f)); }
    void Ele(string texto) { cena.Falar("ELE", texto, () => cena.PorCimaDoOmbro(LugarDela, LugarDele, -1f)); }

    // ---------- LOJA NO TELHADO ----------
    bool PertoDela { get { return Vector3.Distance(jogador.transform.position, amada.transform.position) < 1.5f; } }
    bool PertoDaLoja { get { return Vector3.Distance(jogador.transform.position, Cenario1.PosLoja) < 2.8f; } }

    protected override string DicaExtra
    {
        get { return PertoDela ? "Falar com ela" : PertoDaLoja ? "Comprar +" + CuraDoKit + " de vida por " + PrecoDaVida + " moedas" : ""; }
    }

    protected override void UsarExtra()
    {
        if (PertoDela)
        {
            ComecarCena();
            Vector3 aqui = jogador.transform.position;
            amada.OlharPara(aqui, 1f);
            jogador.Posicionar(aqui, LugarDela, Jogador.Pose.Parado);
            cena.Falar("ELA", "Eu confio em você, sei que vai conseguir.", () => cena.PorCimaDoOmbro(aqui, LugarDela, 1f));
            cena.Fazer(SairDaCena);
            return;
        }
        if (!PertoDaLoja) return;
        if (vida >= VidaMaxima) Avisar("Sua vida já está cheia", 2f);
        else if (moedas < PrecoDaVida) Avisar("Faltam moedas. Zumbis derrubam moedas!", 2.5f);
        else
        {
            moedas -= PrecoDaVida;
            vida = Mathf.Min(VidaMaxima, vida + CuraDoKit);
            Tocar(Sons.Cura, 1f);
            Avisar("Vida recuperada!", 2f);
        }
    }
}
