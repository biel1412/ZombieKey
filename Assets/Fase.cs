using System.Collections.Generic;
using UnityEngine;

// Regras e fluxo comuns a todas as fases: menu, pausa, itens, porta e combate.
// Cada fase tem o seu arquivo (Fase1 a Fase5, FaseFloresta e Survive) com mapa, zumbis e objetivos.
// Outros arquivos:
//   Jogador (movimento, camera, tiro) | Zumbi | Boneco (corpo animado) | Item (chave, balas, vida)
//   Amada | Cena (conversas, escolhas e final) | Cenario (ambiente) | Tela (menus e painel) | Sons | Entrada (teclas) | Kit e Pele (ferramentas)
public abstract class Fase : MonoBehaviour
{
    public const int UltimaFase = 5;
    public const int NumeroDoSurvive = 6; // tecla do modo survive no menu
    public const int NumeroDaFloresta = 7; // a floresta murada, que fica no meio da fase 3
    public const int VidaMaxima = 100;
    public const int CuraDoKit = 50;

    // ---------- DIFICULDADE (escolhida no menu) ----------
    public enum Dificuldade { Facil, Medio, Dificil }
    public static readonly string[] NomesDaDificuldade = { "Fácil", "Médio", "Difícil" };
    public static Dificuldade dificuldade
    {
        get { return (Dificuldade)PlayerPrefs.GetInt("dificuldade", (int)Dificuldade.Medio); }
        private set { PlayerPrefs.SetInt("dificuldade", (int)value); PlayerPrefs.Save(); }
    }
    protected static T Conforme<T>(T facil, T medio, T dificil)
    {
        return dificuldade == Dificuldade.Facil ? facil : dificuldade == Dificuldade.Medio ? medio : dificil;
    }
    // Os mapas listam primeiro os itens que aparecem ate no dificil
    protected static Vector2[] Primeiros(Vector2[] lugares, int facil, int medio, int dificil)
    {
        Vector2[] so = new Vector2[Conforme(facil, medio, dificil)];
        System.Array.Copy(lugares, so, so.Length);
        return so;
    }
    // Segundos para sair da casa e chegar ate ela, nas fases 4 e 5 juntas
    public static float TempoDaVolta { get { return Conforme(120f, 70f, 45f); } }
    protected static string TempoPorExtenso { get { return Conforme("2 minutos", "1 minuto e 10 segundos", "45 segundos"); } }

    // ---------- O QUE CADA FASE DEFINE ----------
    public abstract int Numero { get; }
    public abstract string Nome { get; }
    public virtual string Titulo { get { return "Fase " + Numero + ": " + Nome; } }
    public abstract int BalasIniciais { get; }
    protected abstract Vector2 InicioJogador { get; }
    protected virtual float GiroInicial { get { return 180f; } }
    protected abstract Vector2[] PosChaves { get; }
    protected abstract Vector2[] PosZumbis { get; }
    protected abstract Zumbi.Tipo[] Tipos { get; }
    protected virtual Vector2[] CaixasDeBalas { get { return new Vector2[0]; } }
    protected virtual int BalasPorCaixa { get { return Conforme(5, 4, 4); } }
    protected virtual int CartuchosPorCaixa { get { return 0; } }
    protected virtual Vector2[] KitsDeVida { get { return new Vector2[0]; } }
    protected abstract Cenario CriarCenario();
    protected abstract string AvisoInicial { get; }
    // Lugar especial da fase, como a amada: texto da dica e o que acontece ao apertar E
    protected virtual string DicaExtra { get { return ""; } }
    protected virtual void UsarExtra() { }

    // Em algumas fases o clique perto de um objeto usa o objeto em vez de atirar
    public virtual bool CliqueUsa { get { return false; } }
    // Comeca com a vida e as balas que sobraram da fase anterior
    protected virtual bool ContinuaDaAnterior { get { return false; } }
    // Falso nas fases que terminam de outro jeito, sem passar por uma porta
    protected virtual bool SaiPelaPorta { get { return true; } }
    // Passagens para andar livremente entre os cenarios. Os que ja foram vencidos continuam la, sem zumbis.
    protected virtual int Anterior { get { return Numero - 1; } }
    protected virtual int Proxima { get { return Numero < UltimaFase ? Numero + 1 : 0; } } // 0 = nenhuma
    protected virtual bool TemVolta { get { return false; } }           // para o cenario anterior
    protected virtual Vector3 LugarDaVolta { get { return cenario.posPorta; } }
    protected virtual string TextoDaVolta { get { return ""; } }
    protected virtual string TextoDaIda { get { return "Abrir a porta"; } } // para o proximo, depois de vencer
    protected virtual bool PodeIr { get { return Vencida; } }
    protected virtual Vector3 LugarDaIda { get { return cenario.posPorta; } }
    // Onde o jogador aparece se o cenario anterior ainda nao tinha sido aberto (fase escolhida no menu)
    protected virtual Vector2 InicioDaVisita { get { return InicioJogador; } }
    // Chamado a cada quadro de jogo
    protected virtual void AoJogar() { }
    // Chamados quando a fase fica pronta e quando o jogador sai do menu pela primeira vez
    protected virtual void AoMontar() { }
    protected virtual void AoComecar() { }
    // Chamado quando ele volta para um cenario que ja existia
    protected virtual void AoRetomar(int de) { }
    // Porta ainda trancada: devolve true se a fase ja cuidou disso
    protected virtual bool AoTentarSair() { return false; }
    protected virtual string AvisoDaChave { get { return TotalChaves == 1 ? "Você achou a chave!" : TemChaves ? "Você tem todas as chaves! Vá até a porta." : "Chave " + chaves + " de " + TotalChaves; } }
    // O que falta para a porta final abrir. Nas fases com chaves, sao as chaves.
    public virtual bool PodeSair { get { return TemChaves; } }
    protected virtual string DicaDaSaida
    {
        get { return PodeSair ? "Abrir a porta" : TotalChaves == 1 ? "Porta trancada" : "Trancada: " + chaves + " de " + TotalChaves + " chaves"; }
    }
    protected virtual string AvisoDaSaida
    {
        get
        {
            int faltam = TotalChaves - chaves;
            return TotalChaves == 1 ? "Trancada! Ache a chave primeiro." : faltam == 1 ? "Falta 1 chave!" : "Faltam " + faltam + " chaves!";
        }
    }
    protected virtual Vector2[] Diamantes { get { return new Vector2[0]; } }
    protected virtual void AoPegarDiamante() { }
    // Paineis que param o jogo: o caderno (paginas) e o teclado da porta (o que ja foi digitado)
    public virtual string[] Caderno { get { return null; } }
    public virtual string Digitado { get { return null; } }
    public virtual string RecadoDoTeclado { get { return ""; } }
    // Fase aberta direto pelo menu, sem nada das anteriores
    protected virtual void ComecarDoMenu() { }
    // Linha a mais no menu, quando a fase pode comecar de dois jeitos
    public virtual string OpcaoDoMenu { get { return ""; } }
    protected virtual void TrocarOpcaoDoMenu() { }
    protected virtual void UsarPainel() { FecharPainel(); }
    // O que o jogador carrega, para mostrar no painel das fases sem chaves
    public virtual string Bolsa { get { return ""; } }

    // Modo survive: horda atual. Zero nas fases da historia.
    public virtual int Horda { get { return 0; } }
    public virtual bool BateuRecorde { get { return false; } }
    protected virtual void AoMatar(Vector3 onde) { }

    // ---------- GUARDADO NO COMPUTADOR ----------
    public static int Recorde { get { return PlayerPrefs.GetInt(ChaveDoRecorde, 0); } } // mais zumbis abatidos em uma partida, em cada dificuldade
    static string ChaveDoRecorde { get { return Conforme("recorde facil", "recorde", "recorde dificil"); } }
    protected static void GuardarRecorde(int abates)
    {
        if (abates > Recorde) PlayerPrefs.SetInt(ChaveDoRecorde, abates);
    }

    // ---------- O QUE PASSA DE UMA FASE PARA A OUTRA ----------
    public enum Premio { Nenhum, Cura, Doze }
    // Escolha feita na fase 3. As proximas fases e o final do jogo dependem dela.
    public static Premio premio;
    protected static bool conversaVista; // a conversa da largada so aparece uma vez por partida
    protected static bool chaveDaCasa; // abre a porta da entrada da casa, que se tranca na fase 3
    static bool temSobra;
    static int vidaQueSobrou, balasQueSobraram, cartuchosQueSobraram;
    // Tempo que resta na volta. Negativo quando o relogio esta parado.
    static float relogio = -1f, relogioNaEntrada;

    // ---------- A ABERRACAO PERSEGUE ----------
    // Viva, ela vai atras do jogador: da floresta murada para a casa (3) e da casa para a praca (4)
    static int perseguicao;    // vida dela na entrada deste cenario. 0 = ninguem atras
    static int veioDe;
    Zumbi aberracao;
    float horaDaPerseguicao;
    [System.NonSerialized] public readonly List<Vector3> rastro = new List<Vector3>(); // por onde o jogador passou
    protected virtual Vector3 EntradaDe(int cenarioAnterior) { return cenario.posPorta; }

    protected Zumbi SoltarAberracao(Vector3 onde, int vidaDela)
    {
        aberracao = Nascer(new Vector2(onde.x, onde.z), Zumbi.Tipo.Aberracao, onde.y);
        aberracao.Vida = vidaDela;
        return aberracao;
    }

    void Perseguir()
    {
        Vector3 p = jogador.transform.position;
        if (rastro.Count == 0 || (rastro[rastro.Count - 1] - p).magnitude > 0.7f) rastro.Add(p);
        if (perseguicao == 0 || aberracao != null || Time.time < horaDaPerseguicao) return;
        Vector3 onde = EntradaDe(veioDe);
        if ((onde - p).magnitude < 2.6f && Time.time < horaDaPerseguicao + 5f) return; // nao nasce em cima dele
        SoltarAberracao(onde, perseguicao).Cacar();
        Tocar(Sons.Rugido, 1f);
        Avisar("Ela veio atrás de você!", 2.5f);
    }

    // Ao sair daqui, ela vem junto se ainda estiver viva
    void LevarAberracao(int para)
    {
        if (aberracao != null)
        {
            perseguicao = aberracao.Morto ? 0 : aberracao.Vida;
            if (!aberracao.Morto)
            {
                zumbis.Remove(aberracao);
                Destroy(aberracao.gameObject);
                aberracao = null;
            }
        }
        if (para != 3 && para != 4 && para != NumeroDaFloresta) perseguicao = 0;
        veioDe = Numero;
    }

    void Chegar()
    {
        rastro.Clear();
        horaDaPerseguicao = Time.time + 3f;
    }

    // A criatura grande que esta atacando agora, para mostrar a vida dela na tela
    public Zumbi Chefe
    {
        get
        {
            foreach (Zumbi z in zumbis) if (z != null && z.Chefe && z.Irritado && !z.Morto) return z;
            return null;
        }
    }

    // ---------- ESTADO ----------
    enum Estado { Menu, Jogando, Painel, Cena, Pausado, Venceu, Perdeu }
    Estado estado;
    static bool pularMenu, abrirVencida;
    static readonly Dictionary<int, Fase> guardadas = new Dictionary<int, Fase>(); // cenarios desligados, do jeito que ficaram
    public bool Vencida { get; private set; }
    AudioSource vento;

    [System.NonSerialized] public int vida = VidaMaxima, balas, cartuchos, chaves, tiros, acertos, mortos;
    [System.NonSerialized] public float tempo, inicioDoControle, fimDoDano, fimDoAviso, fimDaPartida;
    [System.NonSerialized] public string aviso = "";
    [System.NonSerialized] public Jogador jogador;
    [System.NonSerialized] public readonly List<Zumbi> zumbis = new List<Zumbi>();

    [System.NonSerialized] public Cenario cenario;
    public readonly Cena cena = new Cena();
    bool comecou;
    readonly List<Item> itens = new List<Item>();
    AudioSource som;

    public bool NoMenu { get { return estado == Estado.Menu; } }
    public bool Jogando { get { return estado == Estado.Jogando; } }
    public bool NoPainel { get { return estado == Estado.Painel; } }
    public bool NaCena { get { return estado == Estado.Cena; } }
    public bool Pausado { get { return estado == Estado.Pausado; } }
    public bool Venceu { get { return estado == Estado.Venceu; } }
    public bool RelogioLigado { get { return relogio >= 0f; } }
    public float Relogio { get { return relogio; } }
    public bool Atrasado { get { return estado == Estado.Perdeu && relogio == 0f; } } // perdeu porque o tempo acabou
    public bool Acabou { get { return estado == Estado.Venceu || estado == Estado.Perdeu; } }
    public int TotalZumbis { get { return Mathf.Max(PosZumbis.Length, mortos); } }
    public int TotalChaves { get { return PosChaves.Length; } }
    public bool TemChaves { get { return chaves >= TotalChaves; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void Comecar()
    {
        ligado = true;
        pularMenu = false;
        abrirVencida = false;
        guardadas.Clear();
        Zerar();
        Abrir(1);
    }

    // So fica falso com o jogo rodando se a Unity trocou os scripts no meio da partida
    static bool ligado;
    protected void OnEnable()
    {
        if (ligado) return;
        ligado = true;
        new GameObject("Religar").AddComponent<Religar>();
    }

    // Partida nova: nada das fases anteriores vale mais
    static void Zerar()
    {
        temSobra = false;
        conversaVista = false;
        premio = Premio.Nenhum;
        chaveDaCasa = false;
        perseguicao = 0;
        relogio = -1f;
        foreach (Fase f in guardadas.Values) if (f != null) Destroy(f.gameObject);
        guardadas.Clear();
    }

    static void Abrir(int numero)
    {
        Time.timeScale = 1f;
        GameObject g = new GameObject("Fase " + numero);
        if (numero == NumeroDoSurvive) g.AddComponent<Survive>();
        else if (numero == NumeroDaFloresta) g.AddComponent<FaseFloresta>();
        else if (numero == 5) g.AddComponent<Fase5>();
        else if (numero == 4) g.AddComponent<Fase4>();
        else if (numero == 3) g.AddComponent<Fase3>();
        else if (numero == 2) g.AddComponent<Fase2>();
        else g.AddComponent<Fase1>();
    }

    // Fecha esta fase e abre outra (ou a mesma, do comeco)
    void Trocar(int numero, bool direto)
    {
        pularMenu = direto;
        if (!direto) Zerar(); // quem escolhe a fase no menu comeca do zero
        gameObject.SetActive(false);
        Destroy(gameObject);
        Abrir(numero);
    }

    // Tenta a mesma fase de novo. O relogio volta ao que era na entrada dela.
    void Recomecar()
    {
        relogio = Numero == 5 ? relogioNaEntrada : -1f;
        if (Numero == 3 || Numero == NumeroDaFloresta)
        {
            chaveDaCasa = false;
            perseguicao = 0;
        }
        Fase floresta;
        if (Numero == 3 && guardadas.TryGetValue(NumeroDaFloresta, out floresta))
        {
            Destroy(floresta.gameObject);
            guardadas.Remove(NumeroDaFloresta);
            if (!guardadas.ContainsKey(4)) // quem ja tinha chegado na floresta recomeca de la, e nao da casa inteira
            {
                LevarAberracao(0);
                guardadas[3] = this;
                gameObject.SetActive(false);
                pularMenu = true;
                Abrir(NumeroDaFloresta);
                return;
            }
        }
        Trocar(Numero, true);
    }

    // Comeca a contar o tempo da volta, ou continua a contagem que ja vinha da fase anterior
    protected void LigarRelogio()
    {
        if (relogio < 0f) relogio = TempoDaVolta;
        relogioNaEntrada = relogio;
    }

    protected void PararRelogio() { relogio = -1f; }

    // Vai para outro cenario sem apagar este
    protected void IrPara(int numero)
    {
        LevarAberracao(numero);
        guardadas[Numero] = this;
        gameObject.SetActive(false);
        Fase outra;
        if (guardadas.TryGetValue(numero, out outra) && outra != null)
        {
            guardadas.Remove(numero);
            outra.Retomar(this);
            return;
        }
        temSobra = true;
        vidaQueSobrou = vida;
        balasQueSobraram = balas;
        cartuchosQueSobraram = cartuchos;
        abrirVencida = numero < Numero;
        pularMenu = true;
        Abrir(numero);
    }

    void Retomar(Fase de)
    {
        gameObject.SetActive(true);
        vida = de.vida;
        balas = de.balas;
        cartuchos = de.cartuchos;
        cenario.Retomar();
        vento.Play();
        jogador.MeiaVolta();
        if (Vencida) TirarZumbis();
        Chegar();
        Entrar();
        AoRetomar(de.Numero);
        if (aviso == "" || Time.time > fimDoAviso) Avisar(Vencida && perseguicao == 0 ? "Está tudo quieto por aqui" : "", 2.5f);
    }

    protected void TirarZumbis()
    {
        for (int i = zumbis.Count - 1; i >= 0; i--)
        {
            if (zumbis[i] != null && zumbis[i].Morto) continue; // os corpos ficam
            if (zumbis[i] != null) Destroy(zumbis[i].gameObject);
            zumbis.RemoveAt(i);
        }
    }

    protected void Start()
    {
        Vencida = abrirVencida;
        abrirVencida = false;
        som = gameObject.AddComponent<AudioSource>();
        vento = gameObject.AddComponent<AudioSource>();
        vento.clip = Sons.Vento;
        vento.loop = true;
        vento.volume = 0.35f;
        vento.Play();

        balas = BalasIniciais;
        if ((ContinuaDaAnterior || Vencida) && temSobra)
        {
            vida = vidaQueSobrou;
            balas = balasQueSobraram;
            cartuchos = cartuchosQueSobraram;
        }
        else ComecarDoMenu();
        cenario = CriarCenario();
        if (Vencida) // visita: so o cenario, com as chaves ja usadas
        {
            chaves = TotalChaves;
            cenario.AoPegarChave(chaves);
            comecou = true;
        }
        else
        {
            foreach (Vector2 p in PosChaves) itens.Add(Item.Criar(transform, Item.Tipo.Chave, p));
            foreach (Vector2 p in CaixasDeBalas) itens.Add(Item.Criar(transform, Item.Tipo.Balas, p));
            foreach (Vector2 p in KitsDeVida) itens.Add(Item.Criar(transform, Item.Tipo.Vida, p));
            foreach (Vector2 p in Diamantes) itens.Add(Item.Criar(transform, Item.Tipo.Diamante, p));
        }
        jogador = Kit.Grupo("Jogador", transform, Vector3.zero).gameObject.AddComponent<Jogador>();
        jogador.Criar(this, Vencida ? InicioDaVisita : InicioJogador, GiroInicial);
        if (ContinuaDaAnterior && premio == Premio.Doze) jogador.GanharDoze(0); // ja vem com ela
        for (int i = 0; i < PosZumbis.Length && !Vencida; i++)
            Nascer(PosZumbis[i], Tipos[i]);
        AoMontar();
        Chegar();
        gameObject.AddComponent<Tela>().fase = this;

        estado = Estado.Menu;
        if (pularMenu) Entrar();
        else TravarMouse(false); // o menu tem botoes
        if (Vencida && perseguicao == 0) Avisar("Está tudo quieto por aqui", 2.5f);
    }

    protected Zumbi Nascer(Vector2 onde, Zumbi.Tipo tipo, float alto = 0f)
    {
        Zumbi z = Kit.Grupo("Zumbi", transform, Vector3.zero).gameObject.AddComponent<Zumbi>();
        z.Criar(this, onde, tipo, alto);
        zumbis.Add(z);
        return z;
    }

    // ==================== FLUXO ====================
    void Entrar()
    {
        if (estado == Estado.Menu) cenario.AoEntrar();
        estado = Estado.Jogando;
        inicioDoControle = Time.time + 0.2f; // o clique do menu nao gasta bala
        Time.timeScale = 1f;
        TravarMouse(true);
        if (comecou) return;
        comecou = true;
        Avisar(AvisoInicial, 4f);
        AoComecar();
    }

    // Os botoes trocam o jogo escolhido. Clicar no resto da tela comeca.
    void CliqueNoMenu()
    {
        int botao = Tela.BotaoDoMenuEm(Entrada.Mouse);
        if (botao == Tela.BotaoDoSurvive) Trocar(Horda > 0 ? 1 : NumeroDoSurvive, false);
        else if (botao < 0) Entrar();
        else if (botao != (int)dificuldade)
        {
            dificuldade = (Dificuldade)botao;
            Trocar(Numero, false); // monta o mapa de novo, com os itens dessa dificuldade
        }
    }

    // Tira o controle do jogador. Quem chama coloca os passos em "cena".
    protected void ComecarCena() { estado = Estado.Cena; }
    protected void SairDaCena() { Entrar(); }

    protected void AbrirPainel()
    {
        estado = Estado.Painel;
        Time.timeScale = 0f;
        TravarMouse(false);
    }

    protected void FecharPainel() { Entrar(); }

    public static void TravarMouse(bool travar)
    {
        Cursor.lockState = travar ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !travar;
    }

    protected void OnDestroy() { Time.timeScale = 1f; }

    protected void Update()
    {
        cenario.Animar();

        switch (estado)
        {
            case Estado.Menu:
                if (Entrada.Atirar) CliqueNoMenu();
                else if (Entrada.Fase == Numero && OpcaoDoMenu != "")
                {
                    TrocarOpcaoDoMenu();
                    Trocar(Numero, false);
                }
                else if (Entrada.Fase > 0 && Entrada.Fase <= NumeroDaFloresta && Entrada.Fase != Numero) Trocar(Entrada.Fase, false);
                break;
            case Estado.Painel:
                UsarPainel();
                break;
            case Estado.Cena:
                cena.Atualizar();
                if (!cena.TemFinal || Time.time < cena.inicioDoFinal + 2f) break;
                TravarMouse(false);
                if (Entrada.Reiniciar) Recomecar();
                else if (Entrada.Fase == NumeroDoSurvive) { Zerar(); Trocar(NumeroDoSurvive, true); }
                else if (Entrada.Atirar) Trocar(1, false);
                break;
            case Estado.Pausado:
                if (Entrada.Reiniciar && !Vencida) Recomecar(); // em um cenario ja vencido nao ha o que recomecar
                else if (Entrada.Atirar || Entrada.Pausar) Entrar();
                break;
            case Estado.Jogando:
                if (Entrada.Pausar)
                {
                    estado = Estado.Pausado;
                    Time.timeScale = 0f;
                    TravarMouse(false);
                    break;
                }
                tempo += Time.deltaTime;
                PegarItens();
                AoJogar();
                if (Jogando) Perseguir();
                if (Jogando && RelogioLigado)
                {
                    relogio = Mathf.Max(0f, relogio - Time.deltaTime);
                    if (relogio == 0f) { Terminar(Estado.Perdeu); break; }
                }
                if (Jogando && Time.time >= inicioDoControle && (Entrada.Usar || (CliqueUsa && Entrada.Atirar))) Usar();
                break;
            default:
                if (Venceu && SaiPelaPorta) cenario.porta.localRotation = Quaternion.Slerp(cenario.porta.localRotation, Quaternion.Euler(0f, 105f, 0f), Kit.Suave(4f));
                if (Atrasado) // o jogo inteiro recomeca, desde a conversa da largada
                {
                    if (!Entrada.Reiniciar && !(Time.time > fimDaPartida + 1.5f && Entrada.Atirar)) break;
                    Zerar();
                    Trocar(1, true);
                }
                else if (Entrada.Reiniciar) Recomecar();
                else if (Horda > 0 && Time.time > fimDaPartida + 1.5f && Entrada.Atirar) Trocar(1, false);
                else if (Venceu && Time.time > fimDaPartida + 1.5f && Entrada.Atirar)
                {
                    if (Numero < UltimaFase)
                    {
                        Vencida = true;
                        IrPara(Numero + 1);
                    }
                    else Trocar(1, false);
                }
                break;
        }
    }

    void Terminar(Estado como)
    {
        estado = como;
        fimDaPartida = Time.time;
        TravarMouse(false);
    }

    // ==================== ITENS E PORTA ====================
    void PegarItens()
    {
        Vector3 p = jogador.transform.position;
        for (int i = itens.Count - 1; i >= 0; i--)
        {
            Item it = itens[i];
            if (it.tipo == Item.Tipo.Chave) continue; // essa e pega com E
            if (Vector3.Distance(it.transform.position, p + Vector3.up) > 1.6f) continue;
            if (it.tipo == Item.Tipo.Vida && vida >= VidaMaxima)
            {
                if (Time.time > fimDoAviso) Avisar("Sua vida já está cheia. Volte depois!", 1f);
                continue;
            }
            if (it.tipo == Item.Tipo.Diamante)
            {
                Tocar(Sons.Chave, 1f);
                AoPegarDiamante();
            }
            else if (it.tipo == Item.Tipo.Balas)
            {
                balas += BalasPorCaixa;
                cartuchos += CartuchosPorCaixa;
                Tocar(Sons.Recarga, 1f);
                Avisar("+" + BalasPorCaixa + " balas" + (CartuchosPorCaixa > 0 ? " e +" + CartuchosPorCaixa + " cartuchos" : ""), 1.5f);
            }
            else
            {
                vida = Mathf.Min(VidaMaxima, vida + CuraDoKit);
                Tocar(Sons.Cura, 1f);
                Avisar("+" + CuraDoKit + " de vida", 1.5f);
            }
            Lasca.Soltar(transform, it.transform.position, it.Cor, 14, 2.2f, 0.08f, 1f);
            itens.RemoveAt(i);
            Destroy(it.gameObject);
        }
    }

    // Deixa um item no lugar onde um zumbi caiu
    protected void SoltarItem(Item.Tipo tipo, Vector3 onde)
    {
        itens.Add(Item.Criar(transform, tipo, new Vector2(onde.x, onde.z), Kit.Chao(onde)));
    }

    // As criaturas grandes deixam municao, e a aberracao tambem um kit de vida
    public void Premiar(Vector3 onde, bool grande)
    {
        SoltarItem(Item.Tipo.Balas, onde + Vector3.right * 0.9f);
        if (!grande) return;
        SoltarItem(Item.Tipo.Balas, onde + Vector3.left * 1.1f);
        SoltarItem(Item.Tipo.Vida, onde + Vector3.back * 1.2f);
    }

    protected bool TemNoChao(Item.Tipo tipo)
    {
        foreach (Item it in itens) if (it.tipo == tipo) return true;
        return false;
    }

    // A chave ao alcance da mao, ou null
    Item ChavePerto
    {
        get
        {
            foreach (Item it in itens)
            {
                Vector3 d = it.transform.position - jogador.transform.position;
                if (it.tipo == Item.Tipo.Chave && Mathf.Abs(d.y) < 2f && new Vector2(d.x, d.z).magnitude < 1.8f) return it;
            }
            return null;
        }
    }

    void PegarChave(Item it)
    {
        chaves++;
        cenario.AoPegarChave(chaves);
        Tocar(Sons.Chave, 1f);
        Avisar(AvisoDaChave, 3f);
        itens.Remove(it);
        Destroy(it.gameObject);
    }

    bool PertoDaPorta { get { return SaiPelaPorta && Vector3.Distance(jogador.transform.position, cenario.posPorta) < 2.3f; } }

    bool Perto(Vector3 passagem)
    {
        Vector3 d = jogador.transform.position - passagem;
        return Mathf.Abs(d.y) < 2f && new Vector2(d.x, d.z).magnitude < 2.3f;
    }
    // A casa por dentro (fase 3) so existe para quem ja passou por ela, porque guarda a escolha
    bool PertoDaVolta { get { return TemVolta && (Numero != 4 || guardadas.ContainsKey(3)) && Perto(LugarDaVolta); } }
    bool PertoDaIda { get { return PodeIr && Proxima > 0 && Perto(LugarDaIda); } }

    // Texto que aparece quando da para apertar E
    public string Dica
    {
        get
        {
            return ChavePerto != null ? "Pegar a chave" : PertoDaVolta ? TextoDaVolta : PertoDaIda ? TextoDaIda : PertoDaPorta ? DicaDaSaida : DicaExtra;
        }
    }

    void Usar()
    {
        Item chave = ChavePerto;
        if (chave != null) { PegarChave(chave); return; }
        if (PertoDaVolta || PertoDaIda)
        {
            Tocar(Sons.Passo, 1f);
            bool volta = PertoDaVolta;
            if (!volta) Vencida = true; // quem passou por aqui nao encontra mais zumbis
            IrPara(volta ? Anterior : Proxima);
            return;
        }
        if (!PertoDaPorta) { UsarExtra(); return; }
        if (PodeSair) { Tocar(Sons.Chave, 1f); Terminar(Estado.Venceu); return; }
        Tocar(Sons.Vazio, 1f);
        if (AoTentarSair()) return;
        Avisar(AvisoDaSaida, 2.5f);
    }

    // ==================== COMBATE ====================
    public void Machucar(int dano)
    {
        if (!Jogando) return;
        vida = Mathf.Max(0, vida - dano);
        fimDoDano = Time.time + 0.6f;
        jogador.Apanhar();
        Tocar(Sons.Dano, 1f);
        if (vida == 0) Terminar(Estado.Perdeu);
    }

    public void Barulho(Vector3 onde, float raio)
    {
        foreach (Zumbi z in zumbis)
            if (z != null && Vector3.Distance(z.transform.position, onde) < raio) z.Acordar();
    }

    public void MorreuZumbi(Vector3 onde)
    {
        mortos++;
        AoMatar(onde);
    }

    // ==================== AVISOS E SOM ====================
    public void Avisar(string texto, float segundos)
    {
        aviso = texto;
        fimDoAviso = Time.time + segundos;
    }

    public void Tocar(AudioClip clip, float volume) { som.PlayOneShot(clip, volume); }
    public void TocarEm(AudioClip clip, Vector3 onde, float volume) { AudioSource.PlayClipAtPoint(clip, onde, volume); }
}
