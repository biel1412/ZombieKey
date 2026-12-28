using UnityEngine;

// FASE 4: a volta. O jogador sai da casa e encontra a praca da fase 2 cercada: 4 zumbis azuis e 10 vermelhos.
// Termina quando todos caem.
public class Fase4 : Fase
{
    const int UltimosQueAtacam = 4; // quando sobram poucos, eles vem ate o jogador

    public override int Numero { get { return 4; } }
    public override string Nome { get { return "a volta"; } }
    public override int BalasIniciais { get { return 10; } } // so vale quando a fase e aberta direto pelo menu
    protected override bool ContinuaDaAnterior { get { return true; } }
    protected override bool SaiPelaPorta { get { return false; } }
    protected override string AvisoInicial { get { return "Eles cercaram a praça! Acabe com todos"; } }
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
    protected override string TextoDaIda { get { return "Ir para a floresta"; } }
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
    // 12 caixas
    static readonly Vector2[] caixas =
    {
        new Vector2(-9.4f, 6.6f), new Vector2(-18.8f, 4f), new Vector2(-5.2f, 18f), new Vector2(4.6f, 0.4f), new Vector2(9.2f, 18.4f),
        new Vector2(18.6f, -0.8f), new Vector2(18.4f, -15.6f), new Vector2(4f, -14.6f), new Vector2(-6f, -15.4f), new Vector2(-18.4f, -15.4f),
        new Vector2(-12f, -14f), new Vector2(12.4f, 9f)
    };
    static readonly Vector2[] kits = { new Vector2(18.4f, 13f), new Vector2(-18.8f, 0.6f), new Vector2(4.6f, -9f) };

    protected override Vector2 InicioJogador { get { return new Vector2(-12.7f, 7.6f); } } // ao pe da escada da casa
    protected override Vector2[] PosChaves { get { return nenhuma; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }
    protected override Vector2[] CaixasDeBalas { get { return caixas; } }
    protected override int BalasPorCaixa { get { return premio == Premio.Cura ? 8 : 5; } } // quem tem a cura so tem a pistola
    protected override Vector2[] KitsDeVida { get { return kits; } }

    public override string Bolsa { get { return premio == Premio.Cura ? "A cura" : premio == Premio.Doze ? "A doze" : ""; } }

    protected override void AoMorrerZumbi()
    {
        int faltam = TotalZumbis - mortos;
        if (faltam == 0) { Vencer(); return; }
        Avisar(faltam == 1 ? "Falta 1 zumbi!" : "Faltam " + faltam + " zumbis", 1.5f);
        if (faltam > UltimosQueAtacam) return;
        AcordarTodos();
    }

    protected override void AoJogar() { if (!Vencida) SocorrerSemMunicao(); }
}
