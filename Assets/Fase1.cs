using UnityEngine;

// FASE 1: a casa vermelha. Ache a chave e abra a porta.
public class Fase1 : Fase
{
    public const int PrecoDaVida = 3; // moedas

    public override int Numero { get { return 1; } }
    public override string Nome { get { return "a casa vermelha"; } }
    public override int BalasIniciais { get { return 20; } }
    public override bool UsaMoedas { get { return true; } }
    protected override string AvisoInicial { get { return "Siga a trilha e ache a chave"; } }
    public override string Objetivo { get { return TemChaves ? "Abra a porta da casa vermelha" : "Ache a chave da casa"; } }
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
        Zumbi.Tipo.Comum, Zumbi.Tipo.Brutamontes, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor,
        Zumbi.Tipo.Comum, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum
    };
    protected override Vector2 InicioJogador { get { return new Vector2(9.5f, 14f); } }
    protected override Vector2[] PosChaves { get { return chavesNoMapa; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }

    // ---------- LOJA NO TELHADO ----------
    bool PertoDaLoja { get { return Vector3.Distance(jogador.transform.position, Cenario1.PosLoja) < 2.8f; } }

    protected override string DicaExtra
    {
        get { return PertoDaLoja ? "Comprar +" + CuraDoKit + " de vida por " + PrecoDaVida + " moedas" : ""; }
    }

    protected override void UsarExtra()
    {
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
