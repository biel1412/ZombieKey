using UnityEngine;

// FASE 2: a praca. Junte as 4 chaves para abrir a porta da casa.
public class Fase2 : Fase
{
    public override int Numero { get { return 2; } }
    public override string Nome { get { return "a praça"; } }
    public override int BalasIniciais { get { return 10; } }
    protected override string AvisoInicial { get { return "Ache as 4 chaves da casa"; } }
    protected override Cenario CriarCenario() { return new Cenario2(transform); }

    // ---------- PASSAGENS ----------
    // A placa atras da largada leva de volta para a floresta
    protected override bool TemVolta { get { return true; } }
    protected override string TextoDaVolta { get { return "Voltar para a floresta"; } }
    static readonly Vector2 lugarDaPlaca = new Vector2(10.6f, -9.4f);
    protected override void AoMontar() { cenario.Placa(lugarDaPlaca, 132f); }
    protected override Vector3 LugarDaVolta { get { return new Vector3(lugarDaPlaca.x, 0f, lugarDaPlaca.y); } }
    protected override string TextoDaIda { get { return "Entrar na casa"; } }

    // ---------- MAPA (x = esquerda/direita, y = frente/fundo) ----------
    static readonly Vector2[] chavesNoMapa =
    {
        new Vector2(-19.1f, -4.2f), // atras da fonte
        new Vector2(-0.4f, 6f),     // dentro da piscina
        new Vector2(18.6f, 6.6f),   // atras do pinheiro
        new Vector2(14.7f, -13f)    // na frente do predio
    };
    static readonly Vector2[] zumbisNoMapa =
    {
        new Vector2(-19.2f, 11f), new Vector2(-14.5f, 5.2f), new Vector2(-4.7f, 15.4f), new Vector2(1.6f, 12.3f),
        new Vector2(9.4f, 9.9f), new Vector2(13.5f, 14.6f), new Vector2(-18.4f, -8.4f), new Vector2(-16.5f, -11.5f),
        new Vector2(-11f, -10.8f), new Vector2(-1.1f, -10.4f), new Vector2(17.6f, -12.4f)
    };
    static readonly Zumbi.Tipo[] tipos =
    {
        Zumbi.Tipo.Comum, Zumbi.Tipo.Azul, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor,
        Zumbi.Tipo.Comum, Zumbi.Tipo.Azul, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor,
        Zumbi.Tipo.Comum, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor
    };
    // 8 caixas de 5 balas = 40
    static readonly Vector2[] caixas =
    {
        new Vector2(4.6f, 0.4f), new Vector2(-9.2f, 2.6f), new Vector2(-5.2f, 18f), new Vector2(9.2f, 18.4f),
        new Vector2(18.6f, -0.8f), new Vector2(18.4f, -15.6f), new Vector2(-6f, -15.4f), new Vector2(-18.4f, -15.4f)
    };
    static readonly Vector2[] kits = { new Vector2(18.4f, 13f), new Vector2(-18.8f, 2.4f) };

    protected override Vector2 InicioJogador { get { return new Vector2(9f, -8f); } }
    protected override Vector2 InicioDaVisita { get { return new Vector2(-12.7f, 7.6f); } } // ao pe da escada da casa
    protected override float GiroInicial { get { return -48f; } }
    protected override Vector2[] PosChaves { get { return chavesNoMapa; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }
    protected override Vector2[] CaixasDeBalas { get { return caixas; } }
    protected override int BalasPorCaixa { get { return 5; } }
    protected override Vector2[] KitsDeVida { get { return kits; } }
}
