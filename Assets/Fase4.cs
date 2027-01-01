using UnityEngine;

// FASE 4: a volta. O jogador sai da casa e encontra a praca da fase 2 cercada: 4 zumbis azuis e 10 vermelhos.
// Daqui ate a amada o tempo e curto (Fase.TempoDaVolta). Nao precisa matar ninguem: a placa da floresta esta sempre aberta.
public class Fase4 : Fase
{
    public override int Numero { get { return 4; } }
    public override string Nome { get { return "a volta"; } }
    public override int BalasIniciais { get { return Conforme(10, 8, 5); } } // so vale quando a fase e aberta direto pelo menu
    protected override bool ContinuaDaAnterior { get { return true; } }
    protected override bool SaiPelaPorta { get { return false; } }
    protected override string AvisoInicial { get { return "Você tem " + TempoPorExtenso + " para chegar até ela! Siga até a placa"; } }
    protected override Cenario CriarCenario() { return new Cenario2(transform, true); }

    protected override void ComecarDoMenu()
    {
        premio = Premio.Doze;
        cartuchos = Fase3.CartuchosDaDoze;
    }

    // ---------- PASSAGENS ----------
    protected override bool TemVolta { get { return true; } }
    protected override string TextoDaVolta { get { return "Voltar para dentro da casa"; } }
    // A placa que na fase 2 vinha da floresta, agora leva para ela
    static readonly Vector2 lugarDaPlaca = new Vector2(10.6f, -9.4f);
    protected override void AoMontar() { cenario.Placa(lugarDaPlaca, 132f); }
    protected override Vector3 LugarDaIda { get { return new Vector3(lugarDaPlaca.x, 0f, lugarDaPlaca.y); } }
    protected override bool PodeIr { get { return true; } }
    protected override string TextoDaIda { get { return "Ir para a floresta"; } }
    // A aberracao sai pela porta da casa, no alto da escada
    protected override Vector3 EntradaDe(int anterior) { return cenario.posPorta + Vector3.back * 0.6f; }
    protected override Vector2 InicioDaVisita { get { return lugarDaPlaca + new Vector2(-1.6f, 1.4f); } }

    // ---------- MAPA (x = esquerda/direita, y = frente/fundo) ----------
    static readonly Vector2[] nenhuma = new Vector2[0];
    static readonly Vector2[] zumbisNoMapa =
    {
        // Azuis
        new Vector2(0.4f, -6f), new Vector2(-16.5f, -11.5f), new Vector2(13.5f, 14.6f), new Vector2(9f, 1f),
        // Vermelhos
        new Vector2(-2.6f, 16f), new Vector2(1.6f, 12.3f), new Vector2(9.4f, 9.9f), new Vector2(17.6f, 9f), new Vector2(-18.4f, -8.4f),
        new Vector2(-11f, -10.8f), new Vector2(-1.1f, -12f), new Vector2(17.6f, -12.4f), new Vector2(8.6f, -12f), new Vector2(5.6f, -4f)
    };
    static readonly Zumbi.Tipo[] tipos =
    {
        Zumbi.Tipo.Azul, Zumbi.Tipo.Azul, Zumbi.Tipo.Azul, Zumbi.Tipo.Azul,
        Zumbi.Tipo.Comum, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum, Zumbi.Tipo.Comum,
        Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum
    };
    static readonly Vector2[] caixas = { new Vector2(-9.4f, 6.6f), new Vector2(4.6f, 0.4f), new Vector2(-6f, -15.4f), new Vector2(18.6f, -0.8f), new Vector2(12.4f, 9f) };
    static readonly Vector2[] kits = { new Vector2(4.6f, -9f), new Vector2(-18.8f, 0.6f) };

    protected override Vector2 InicioJogador { get { return new Vector2(-12.7f, 7.6f); } } // ao pe da escada da casa
    protected override Vector2[] PosChaves { get { return nenhuma; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }
    protected override Vector2[] CaixasDeBalas { get { return Primeiros(caixas, 5, 3, 1); } }
    protected override int BalasPorCaixa { get { return premio == Premio.Cura ? Conforme(8, 6, 6) : Conforme(5, 4, 4); } } // quem tem a cura so tem a pistola
    protected override Vector2[] KitsDeVida { get { return Primeiros(kits, 2, 1, 0); } }

    public override string Bolsa { get { return premio == Premio.Cura ? "A cura" : premio == Premio.Doze ? "A doze" : ""; } }

    protected override void AoComecar() { LigarRelogio(); }
}
