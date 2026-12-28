using UnityEngine;

// FASE 3: a casa por dentro. Leia o caderno, ache o diamante, abra o laboratorio
// e escolha uma das duas prateleiras: a cura ou a doze. A escolha fica em Fase.premio.
public class Fase3 : Fase
{
    const int CartuchosDaDoze = 16;

    public override int Numero { get { return 3; } }
    public override string Nome { get { return "o laboratório"; } }
    public override int BalasIniciais { get { return 10; } } // so vale quando a fase e aberta direto pelo menu
    protected override bool ContinuaDaAnterior { get { return true; } }
    protected override string AvisoInicial { get { return "Tem um caderno em cima da mesa..."; } }
    public override string Objetivo
    {
        get
        {
            if (premio != Premio.Nenhum) return "Saia pela porta vermelha";
            if (!leu) return "Leia o caderno";
            if (!temDiamante) return "Ache o diamante no quarto";
            return casa.labAberto ? "Escolha uma prateleira" : "Abra o laboratório";
        }
    }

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
        Zumbi.Tipo.Comum, Zumbi.Tipo.Brutamontes, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor
    };
    static readonly Vector2[] caixas = { new Vector2(-15.2f, -7f), new Vector2(-5f, 1.6f), new Vector2(0f, 6.6f), new Vector2(18.6f, -6.8f) };
    static readonly Vector2[] kits = { new Vector2(-3.4f, -7f), new Vector2(0f, -6.9f) };

    protected override Vector2 InicioJogador { get { return new Vector2(-18.2f, 4.5f); } }
    protected override float GiroInicial { get { return 176f; } }
    protected override Vector2[] PosChaves { get { return nenhuma; } }
    protected override Vector2[] Diamantes { get { return diamante; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }
    protected override Vector2[] CaixasDeBalas { get { return caixas; } }
    protected override Vector2[] KitsDeVida { get { return kits; } }

    // ---------- ESTADO ----------
    Cenario3 casa;
    bool leu, temDiamante;
    string codigo;            // muda a cada partida, entao e preciso ler o caderno
    string digitado;          // null quando o teclado esta fechado
    string recado = "";

    protected override Cenario CriarCenario()
    {
        premio = Premio.Nenhum;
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
                "Se você está lendo isto,\neu não consegui voltar.\n\nEscondi um diamante no quarto,\nao lado da cama. Ele abre uma\ndas duas prateleiras de vidro\nda sala do laboratório.\n\nEm uma está a cura.\nNa outra, uma doze com\nmunição extra.",
                "!ATENÇÃO: o diamante só pode\n!ser usado UMA vez. Só dá para\n!abrir UMA prateleira.\nEscolha bem.\n\nE cuidado: o laboratório está\ninfestado.\n\nCódigo da porta:\n#" + codigo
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
    enum Alvo { Nada, Caderno, Quarto, Teclado, Cura, Doze }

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
            Avisar("Você pegou a doze! 1 e 2 trocam de arma", 4f);
        }
        else
        {
            Tocar(Sons.Cura, 1f);
            Avisar("Você pegou a cura! Guarde bem.", 4f);
        }
    }

    public override string Bolsa
    {
        get { return premio == Premio.Cura ? "A cura" : premio == Premio.Doze ? "A doze" : temDiamante ? "Diamante" : ""; }
    }

    // ---------- SAIDA ----------
    public override bool PodeSair { get { return premio != Premio.Nenhum; } }
    protected override string DicaDaSaida { get { return PodeSair ? "Abrir a porta" : "Escolha uma prateleira antes de sair"; } }
    protected override string AvisoDaSaida { get { return "Ainda não! Abra uma das prateleiras."; } }
}
