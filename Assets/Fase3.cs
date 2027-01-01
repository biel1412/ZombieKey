using UnityEngine;

// FASE 3: a casa por dentro. Leia o caderno, ache o diamante, abra o laboratorio
// e escolha uma das duas prateleiras: a cura ou a doze. A escolha fica em Fase.premio.
// Depois da escolha, a porta da entrada esta trancada. Ele volta, a porta de aco do fim do laboratorio se abre,
// e saem os dois zumbis unidos. Por ali ele chega na floresta murada (FaseFloresta), onde esta a chave da casa.
public class Fase3 : Fase
{
    public static int CartuchosDaDoze { get { return Conforme(10, 8, 8); } }

    public override int Numero { get { return 3; } }
    public override string Nome { get { return "o laboratório"; } }
    public override int BalasIniciais { get { return Conforme(10, 8, 5); } } // so vale quando a fase e aberta direto pelo menu
    protected override bool ContinuaDaAnterior { get { return true; } }
    protected override string AvisoInicial { get { return "Tem um caderno em cima da mesa..."; } }

    // ---------- MAPA (x = esquerda/direita, y = frente/fundo) ----------
    static readonly Vector2[] nenhuma = new Vector2[0];
    static readonly Vector2[] diamante = { new Vector2(-12.7f, 6.9f) }; // ao lado da cama
    static readonly Vector2[] zumbisNoMapa =
    {
        new Vector2(11f, 1.4f), new Vector2(13.4f, 3.4f), new Vector2(16.6f, 5f),
        new Vector2(14.6f, 0f), new Vector2(12.6f, -2.8f), new Vector2(17f, -2.6f)
    };
    static readonly Zumbi.Tipo[] tipos =
    {
        Zumbi.Tipo.Comum, Zumbi.Tipo.Azul, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor
    };
    static readonly Vector2[] caixas = { Cenario3.CaixaDosFundos, new Vector2(-5f, 1.6f), new Vector2(18.6f, -6.8f), new Vector2(0f, 6.6f) };
    static readonly Vector2[] kits = { new Vector2(-3.4f, -7f), new Vector2(0f, -6.9f) };

    protected override Vector2 InicioJogador { get { return new Vector2(-18.2f, 4.5f); } }
    protected override float GiroInicial { get { return Vencida ? -90f : 176f; } }
    protected override Vector2 InicioDaVisita { get { return new Vector2(Cenario3.PosFundos.x - 0.6f, Cenario3.PosFundos.z); } }
    protected override Vector2[] PosChaves { get { return nenhuma; } }
    protected override Vector2[] Diamantes { get { return diamante; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }
    protected override Vector2[] CaixasDeBalas { get { return Primeiros(caixas, 4, 3, 2); } }
    protected override Vector2[] KitsDeVida { get { return Primeiros(kits, 2, 1, 0); } }

    // Depois da escolha, quem tem a cura so tem a pistola, e precisa de mais balas
    protected override int BalasPorCaixa { get { return premio == Premio.Cura ? Conforme(10, 9, 8) : Conforme(5, 4, 4); } }

    // ---------- ESTADO ----------
    Cenario3 casa;
    bool leu, temDiamante;
    string codigo;            // muda a cada partida, entao e preciso ler o caderno
    string digitado;          // null quando o teclado esta fechado
    string recado = "";

    protected override Cenario CriarCenario()
    {
        if (!Vencida) premio = Premio.Nenhum;
        codigo = Random.Range(1000, 10000).ToString();
        casa = new Cenario3(transform);
        return casa;
    }

    // ---------- CADERNO ----------
    public override string[] Caderno
    {
        get
        {
            return new[]
            {
                "Se você está lendo isto,\neu não consegui voltar.\n\nEscondi um diamante no\nquarto, ao lado da cama.\nEle abre uma das duas\nprateleiras de vidro do\nlaboratório.\n\nEm uma está a cura.\nNa outra, uma doze com\nmunição extra.",
                "!ATENÇÃO: o diamante só\n!funciona UMA vez e abre\n!UMA prateleira só.\nEscolha bem.\n\nE cuidado: o laboratório\nestá infestado.\n\nCódigo da porta:\n#" + codigo
            };
        }
    }

    // ---------- TECLADO DA PORTA ----------
    public override string Digitado { get { return digitado; } }
    public override string RecadoDoTeclado { get { return recado; } }

    protected override void UsarPainel()
    {
        if (digitado == null) // caderno
        {
            if (Entrada.Usar || Entrada.Atirar || Entrada.Pausar) FecharPainel();
            return;
        }
        int tecla = Entrada.Digito;
        if (Entrada.Apagar) tecla = 10;
        if (Entrada.Usar || Entrada.Pausar) tecla = 12;
        if (Entrada.Atirar) tecla = Tela.TeclaEm(Entrada.Mouse);
        if (tecla < 0) return;
        if (tecla == 12) { SairDoTeclado(); return; }
        recado = "";
        Tocar(Sons.Bipe, 1f);
        if (tecla == 10)
        {
            if (digitado.Length > 0) digitado = digitado.Substring(0, digitado.Length - 1);
            return;
        }
        digitado += tecla;
        if (digitado.Length < 4) return;
        if (digitado == codigo)
        {
            SairDoTeclado();
            casa.AbrirLaboratorio();
            Tocar(Sons.Trava, 1f);
            Avisar("Código certo! Cuidado, está infestado.", 3f);
            return;
        }
        digitado = "";
        recado = leu ? "Código errado" : "Código errado. Leia o caderno!";
        Tocar(Sons.Erro, 1f);
    }

    void SairDoTeclado()
    {
        digitado = null;
        recado = "";
        FecharPainel();
    }

    // ---------- O QUE DA PARA USAR ----------
    enum Alvo { Nada, Caderno, Quarto, Teclado, Cura, Doze, Fundos }

    bool Perto(Vector3 p, float raio)
    {
        Vector3 d = jogador.transform.position - p;
        d.y = 0f;
        return d.magnitude < raio;
    }

    Alvo AlvoAtual
    {
        get
        {
            if (Perto(Cenario3.PosCaderno, 1.9f)) return Alvo.Caderno;
            if (!casa.quartoAberto && Perto(Cenario3.PosQuarto, 1.7f)) return Alvo.Quarto;
            if (!casa.labAberto && Perto(Cenario3.PosTeclado, 1.8f)) return Alvo.Teclado;
            if (premio == Premio.Nenhum && Perto(Cenario3.PosCura, 1.9f)) return Alvo.Cura;
            if (premio == Premio.Nenhum && Perto(Cenario3.PosDoze, 1.9f)) return Alvo.Doze;
            if (casa.fundosAbertos && Perto(Cenario3.PosFundos, 1.5f)) return Alvo.Fundos;
            return Alvo.Nada;
        }
    }

    public override bool CliqueUsa { get { return Jogando && AlvoAtual == Alvo.Caderno; } }

    protected override string DicaExtra
    {
        get
        {
            switch (AlvoAtual)
            {
                case Alvo.Caderno: return "Ler o caderno";
                case Alvo.Quarto: return "Abrir o quarto";
                case Alvo.Teclado: return "Digitar o código";
                case Alvo.Cura: return temDiamante ? "Usar o diamante e pegar A CURA (só uma vez)" : "A cura. Precisa do diamante";
                case Alvo.Doze: return temDiamante ? "Usar o diamante e pegar A DOZE (só uma vez)" : "A doze. Precisa do diamante";
                case Alvo.Fundos: return "Sair pelos fundos";
                default: return "";
            }
        }
    }

    protected override void UsarExtra()
    {
        switch (AlvoAtual)
        {
            case Alvo.Caderno:
                leu = true;
                Tocar(Sons.Passo, 1f);
                AbrirPainel();
                break;
            case Alvo.Quarto:
                casa.AbrirQuarto();
                Tocar(Sons.Trava, 0.6f);
                break;
            case Alvo.Teclado:
                digitado = "";
                recado = "";
                AbrirPainel();
                break;
            case Alvo.Cura: Escolher(Premio.Cura); break;
            case Alvo.Doze: Escolher(Premio.Doze); break;
            case Alvo.Fundos:
                Tocar(Sons.Passo, 1f);
                IrPara(NumeroDaFloresta);
                break;
        }
    }

    protected override void AoPegarDiamante()
    {
        temDiamante = true;
        Avisar("Você achou o diamante!", 3f);
    }

    void Escolher(Premio qual)
    {
        if (!temDiamante)
        {
            Tocar(Sons.Vazio, 1f);
            Avisar("Trancada! Falta o diamante.", 2.5f);
            return;
        }
        premio = qual;
        casa.AbrirPrateleira(qual == Premio.Cura);
        Tocar(Sons.Trava, 1f);
        if (qual == Premio.Doze)
        {
            jogador.GanharDoze(CartuchosDaDoze);
            Avisar("Você pegou a doze! Agora volte pela entrada", 4f);
        }
        else
        {
            Tocar(Sons.Cura, 1f);
            Avisar("Você pegou a cura! Agora volte pela entrada", 4f);
        }
    }

    public override string Bolsa
    {
        get { return chaveDaCasa ? "Chave da casa" : premio == Premio.Cura ? "A cura" : premio == Premio.Doze ? "A doze" : temDiamante ? "Diamante" : ""; }
    }

    // ---------- SAIDA ----------
    // Antes da escolha, a porta da entrada leva de volta para a praca. Depois, so abre com a chave da casa, e leva para a fase 4.
    protected override bool TemVolta { get { return premio == Premio.Nenhum; } }
    protected override string TextoDaVolta { get { return "Voltar para a praça"; } }
    protected override string TextoDaIda { get { return "Sair da casa"; } }
    public override bool PodeSair { get { return premio != Premio.Nenhum && chaveDaCasa; } }
    protected override bool PodeIr { get { return Vencida && chaveDaCasa; } }
    protected override string DicaDaSaida { get { return !viuTrancada ? "Sair da casa" : chaveDaCasa ? "Destrancar e sair da casa" : "Porta trancada"; } }
    protected override string AvisoDaSaida { get { return casa.fundosAbertos ? "Trancada! Falta a chave da casa." : "Trancada! Procure outra saída no laboratório."; } }

    // ---------- A PORTA TRANCADA E OS FUNDOS ----------
    bool viuTrancada;
    Zumbi gemeos;

    protected override Vector3 EntradaDe(int anterior) { return anterior == 4 ? cenario.posPorta : Cenario3.PosFundos; }

    // Aberta pela floresta escolhida no menu: a casa ja esta como ele a deixou
    protected override void AoMontar()
    {
        if (!Vencida) return;
        viuTrancada = leu = temDiamante = true;
        casa.AbrirQuarto();
        casa.AbrirLaboratorio();
        casa.AbrirPrateleira(premio == Premio.Cura);
        casa.AbrirFundos();
    }

    protected override void AoRetomar(int de)
    {
        if (de != NumeroDaFloresta) return;
        Vector3 aqui = new Vector3(InicioDaVisita.x, Cenario3.PosFundos.y + 0.05f, InicioDaVisita.y);
        jogador.Posicionar(aqui, aqui + Vector3.left, Jogador.Pose.Parado);
        if (chaveDaCasa) Avisar("Agora volte até a porta da entrada", 3f);
    }

    protected override bool AoTentarSair()
    {
        if (viuTrancada) return false;
        viuTrancada = true;
        ComecarCena();
        Vector3 aqui = cenario.posPorta + Vector3.right * 1f;
        jogador.Posicionar(aqui, cenario.posPorta, Jogador.Pose.Parado);
        cena.Falar("ELE", "Está trancada... Como isso foi acontecer?", () =>
        {
            cena.camera = aqui + new Vector3(-0.95f, 1.6f, -0.75f);
            cena.alvo = aqui + new Vector3(0f, 1.5f, 0f);
            cena.abertura = 46f;
        });
        cena.Fazer(() =>
        {
            SairDaCena();
            Tocar(Sons.Trava, 1f);
            // Na entrada do laboratorio, para o que vem a seguir
            SoltarItem(Item.Tipo.Balas, new Vector3(0.6f, 0.05f, -4.4f));
            SoltarItem(Item.Tipo.Vida, new Vector3(0.6f, 0.05f, -0.4f));
            Avisar("Um barulho veio do laboratório...", 4f);
        });
        return true;
    }

    protected override void AoJogar()
    {
        if (!viuTrancada || casa.fundosAbertos || jogador.transform.position.x < 2.5f) return;
        ComecarCena();
        jogador.Posicionar(jogador.transform.position, Cenario3.PosFundos, Jogador.Pose.Parado);
        gemeos = Nascer(new Vector2(Cenario3.LugarDosGemeos.x, Cenario3.LugarDosGemeos.z), Zumbi.Tipo.Gemeos);
        gemeos.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
        cena.Esperar(1.9f, () =>
        {
            casa.AbrirFundos();
            Tocar(Sons.Trava, 1f);
        }, t => VerFundos(5.4f - t * 1.2f));
        cena.Esperar(1.3f, () => Tocar(Sons.Rugido, 1f), t => VerFundos(4.2f - t * 1f));
        cena.Fazer(() =>
        {
            SairDaCena();
            gemeos.Cacar();
            Avisar("Dois corpos em um só! Cuidado!", 3f);
        });
    }

    void VerFundos(float longe)
    {
        cena.camera = Cenario3.LugarDosGemeos + new Vector3(-longe - 0.6f, 1.5f, -0.9f);
        cena.alvo = Cenario3.LugarDosGemeos + Vector3.up * 1.15f;
        cena.abertura = 42f;
    }
}
