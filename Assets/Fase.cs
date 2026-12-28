using System.Collections.Generic;
using UnityEngine;

// Regras e fluxo comuns a todas as fases: menu, pausa, itens, porta e combate.
// Cada fase tem o seu arquivo (Fase1, Fase2, Fase3, Fase4...) com mapa, zumbis e objetivos.
// Outros arquivos:
//   Jogador (movimento, camera, tiro) | Zumbi | Boneco (corpo animado) | Item (chave, balas, vida)
//   Cenario (ambiente) | Tela (menus e painel) | Sons | Entrada (teclas) | Kit e Pele (ferramentas)
public abstract class Fase : MonoBehaviour
{
    public const int UltimaFase = 4;
    public const int VidaMaxima = 100;
    public const int CuraDoKit = 50;

    // ---------- O QUE CADA FASE DEFINE ----------
    public abstract int Numero { get; }
    public abstract string Nome { get; }
    public abstract int BalasIniciais { get; }
    protected abstract Vector2 InicioJogador { get; }
    protected virtual float GiroInicial { get { return 180f; } }
    protected abstract Vector2[] PosChaves { get; }
    protected abstract Vector2[] PosZumbis { get; }
    protected abstract Zumbi.Tipo[] Tipos { get; }
    protected virtual Vector2[] CaixasDeBalas { get { return new Vector2[0]; } }
    protected virtual int BalasPorCaixa { get { return 5; } }
    protected virtual Vector2[] KitsDeVida { get { return new Vector2[0]; } }
    protected abstract Cenario CriarCenario();
    protected abstract string AvisoInicial { get; }
    public virtual bool UsaMoedas { get { return false; } }
    // Lugar especial da fase, como a loja: texto da dica e o que acontece ao apertar E
    protected virtual string DicaExtra { get { return ""; } }
    protected virtual void UsarExtra() { }

    // Em algumas fases o clique perto de um objeto usa o objeto em vez de atirar
    public virtual bool CliqueUsa { get { return false; } }
    // Comeca com a vida e as balas que sobraram da fase anterior
    protected virtual bool ContinuaDaAnterior { get { return false; } }
    // Falso nas fases que terminam de outro jeito, sem passar por uma porta
    protected virtual bool SaiPelaPorta { get { return true; } }
    // Chamados a cada quadro de jogo e a cada zumbi derrotado
    protected virtual void AoJogar() { }
    protected virtual void AoMorrerZumbi() { }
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
    protected virtual void UsarPainel() { FecharPainel(); }
    // O que o jogador carrega, para mostrar no painel das fases sem chaves
    public virtual string Bolsa { get { return ""; } }

    // ---------- O QUE PASSA DE UMA FASE PARA A OUTRA ----------
    public enum Premio { Nenhum, Cura, Doze }
    // Escolha feita na fase 3. As proximas fases e o final do jogo dependem dela.
    public static Premio premio;
    static bool temSobra;
    static int vidaQueSobrou, balasQueSobraram, cartuchosQueSobraram;

    // ---------- ESTADO ----------
    enum Estado { Menu, Jogando, Painel, Pausado, Venceu, Perdeu }
    Estado estado;
    static bool pularMenu;

    [System.NonSerialized] public int vida = VidaMaxima, balas, cartuchos, chaves, moedas, tiros, acertos, mortos;
    [System.NonSerialized] public float tempo, inicioDoControle, fimDoDano, fimDoAviso, fimDaPartida;
    [System.NonSerialized] public string aviso = "";
    [System.NonSerialized] public Jogador jogador;
    [System.NonSerialized] public readonly List<Zumbi> zumbis = new List<Zumbi>();

    [System.NonSerialized] public Cenario cenario;
    readonly List<Item> itens = new List<Item>();
    AudioSource som;
    readonly List<Transform> moedasNoChao = new List<Transform>();

    public bool NoMenu { get { return estado == Estado.Menu; } }
    public bool Jogando { get { return estado == Estado.Jogando; } }
    public bool NoPainel { get { return estado == Estado.Painel; } }
    public bool Pausado { get { return estado == Estado.Pausado; } }
    public bool Venceu { get { return estado == Estado.Venceu; } }
    public bool Acabou { get { return estado == Estado.Venceu || estado == Estado.Perdeu; } }
    public int TotalZumbis { get { return PosZumbis.Length; } }
    public int TotalChaves { get { return PosChaves.Length; } }
    public bool TemChaves { get { return chaves >= TotalChaves; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Comecar()
    {
        pularMenu = false;
        temSobra = false;
        premio = Premio.Nenhum;
        Abrir(1);
    }

    static void Abrir(int numero)
    {
        Time.timeScale = 1f;
        GameObject g = new GameObject("Fase " + numero);
        if (numero == 4) g.AddComponent<Fase4>();
        else if (numero == 3) g.AddComponent<Fase3>();
        else if (numero == 2) g.AddComponent<Fase2>();
        else g.AddComponent<Fase1>();
    }

    // Fecha esta fase e abre outra (ou a mesma, do comeco)
    void Trocar(int numero, bool direto)
    {
        pularMenu = direto;
        if (!direto) // quem escolhe a fase no menu comeca do zero
        {
            temSobra = false;
            premio = Premio.Nenhum;
        }
        gameObject.SetActive(false);
        Destroy(gameObject);
        Abrir(numero);
    }

    protected void Start()
    {
        som = gameObject.AddComponent<AudioSource>();
        AudioSource vento = gameObject.AddComponent<AudioSource>();
        vento.clip = Sons.Vento;
        vento.loop = true;
        vento.volume = 0.35f;
        vento.Play();

        balas = BalasIniciais;
        if (ContinuaDaAnterior && temSobra)
        {
            vida = vidaQueSobrou;
            balas = balasQueSobraram;
            cartuchos = cartuchosQueSobraram;
        }
        else ComecarDoMenu();
        cenario = CriarCenario();
        foreach (Vector2 p in PosChaves) itens.Add(Item.Criar(transform, Item.Tipo.Chave, p));
        foreach (Vector2 p in CaixasDeBalas) itens.Add(Item.Criar(transform, Item.Tipo.Balas, p));
        foreach (Vector2 p in KitsDeVida) itens.Add(Item.Criar(transform, Item.Tipo.Vida, p));
        foreach (Vector2 p in Diamantes) itens.Add(Item.Criar(transform, Item.Tipo.Diamante, p));
        jogador = Kit.Grupo("Jogador", transform, Vector3.zero).gameObject.AddComponent<Jogador>();
        jogador.Criar(this, InicioJogador, GiroInicial);
        if (ContinuaDaAnterior && premio == Premio.Doze) jogador.GanharDoze(0); // ja vem com ela
        for (int i = 0; i < PosZumbis.Length; i++)
        {
            Zumbi z = Kit.Grupo("Zumbi", transform, Vector3.zero).gameObject.AddComponent<Zumbi>();
            z.Criar(this, PosZumbis[i], Tipos[i]);
            zumbis.Add(z);
        }
        gameObject.AddComponent<Tela>().fase = this;

        estado = Estado.Menu;
        if (pularMenu) Entrar();
    }

    // ==================== FLUXO ====================
    void Entrar()
    {
        if (estado == Estado.Menu) cenario.AoEntrar();
        estado = Estado.Jogando;
        inicioDoControle = Time.time + 0.2f; // o clique do menu nao gasta bala
        Time.timeScale = 1f;
        TravarMouse(true);
        if (tempo == 0f) Avisar(AvisoInicial, 4f);
    }

    protected void AbrirPainel()
    {
        estado = Estado.Painel;
        Time.timeScale = 0f;
        TravarMouse(false);
    }

    protected void FecharPainel() { Entrar(); }

    static void TravarMouse(bool travar)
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
                if (Entrada.Atirar) Entrar();
                else if (Entrada.Fase > 0 && Entrada.Fase <= UltimaFase && Entrada.Fase != Numero) Trocar(Entrada.Fase, false);
                break;
            case Estado.Painel:
                UsarPainel();
                break;
            case Estado.Pausado:
                if (Entrada.Reiniciar) Trocar(Numero, true);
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
                if (Entrada.Usar || (CliqueUsa && Entrada.Atirar)) Usar();
                break;
            default:
                if (Venceu && SaiPelaPorta) cenario.porta.localRotation = Quaternion.Slerp(cenario.porta.localRotation, Quaternion.Euler(0f, 105f, 0f), Kit.Suave(4f));
                if (Entrada.Reiniciar) Trocar(Numero, true);
                else if (Venceu && Time.time > fimDaPartida + 1.5f && Entrada.Atirar)
                {
                    if (Numero < UltimaFase)
                    {
                        temSobra = true;
                        vidaQueSobrou = vida;
                        balasQueSobraram = balas;
                        cartuchosQueSobraram = cartuchos;
                        Trocar(Numero + 1, true);
                    }
                    else Trocar(1, false);
                }
                break;
        }
    }

    protected void Vencer() { Terminar(Estado.Venceu); }

    void Terminar(Estado como)
    {
        estado = como;
        fimDaPartida = Time.time;
        TravarMouse(false);
    }

    // ==================== ITENS, PORTA E LOJA ====================
    protected bool TemNoChao(Item.Tipo tipo)
    {
        foreach (Item it in itens) if (it.tipo == tipo) return true;
        return false;
    }

    protected void PorNoChao(Item.Tipo tipo, Vector2 onde) { itens.Add(Item.Criar(transform, tipo, onde)); }

    void PegarItens()
    {
        Vector3 p = jogador.transform.position;
        for (int i = itens.Count - 1; i >= 0; i--)
        {
            Item it = itens[i];
            if (Vector3.Distance(it.transform.position, p + Vector3.up) > 1.6f) continue;
            if (it.tipo == Item.Tipo.Vida && vida >= VidaMaxima)
            {
                if (Time.time > fimDoAviso) Avisar("Sua vida já está cheia. Volte depois!", 1f);
                continue;
            }
            if (it.tipo == Item.Tipo.Chave)
            {
                chaves++;
                cenario.AoPegarChave(chaves);
                Tocar(Sons.Chave, 1f);
                Avisar(TotalChaves == 1 ? "Você achou a chave!" : TemChaves ? "Você tem todas as chaves! Vá até a porta." : "Chave " + chaves + " de " + TotalChaves, 3f);
            }
            else if (it.tipo == Item.Tipo.Diamante)
            {
                Tocar(Sons.Chave, 1f);
                AoPegarDiamante();
            }
            else if (it.tipo == Item.Tipo.Balas)
            {
                balas += BalasPorCaixa;
                Tocar(Sons.Recarga, 1f);
                Avisar("+" + BalasPorCaixa + " balas", 1.5f);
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
        for (int i = moedasNoChao.Count - 1; i >= 0; i--)
        {
            Transform m = moedasNoChao[i];
            m.Rotate(0f, 200f * Time.deltaTime, 0f, Space.World);
            Vector3 alvo = p + Vector3.up * 0.8f;
            float d = Vector3.Distance(m.position, alvo);
            if (d < 3f) m.position = Vector3.MoveTowards(m.position, alvo, (3.5f - d) * 5f * Time.deltaTime); // a moeda vem ate voce
            if (d > 0.7f) continue;
            moedas++;
            Tocar(Sons.Moeda, 0.8f);
            moedasNoChao.RemoveAt(i);
            Destroy(m.gameObject);
        }
    }

    bool PertoDaPorta { get { return SaiPelaPorta && Vector3.Distance(jogador.transform.position, cenario.posPorta) < 2.3f; } }

    // Texto que aparece quando da para apertar E
    public string Dica
    {
        get
        {
            return PertoDaPorta ? DicaDaSaida : DicaExtra;
        }
    }

    void Usar()
    {
        if (!PertoDaPorta) { UsarExtra(); return; }
        if (PodeSair) { Tocar(Sons.Chave, 1f); Terminar(Estado.Venceu); return; }
        Tocar(Sons.Vazio, 1f);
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
        AoMorrerZumbi();
        if (!UsaMoedas) return;
        GameObject m = Kit.Peca(PrimitiveType.Cylinder, transform, new Vector3(onde.x, 0.7f, onde.z),
                                new Vector3(0.45f, 0.04f, 0.45f), Kit.Cor(0xFFCB3D), false, 0.6f);
        m.name = "Moeda";
        m.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        moedasNoChao.Add(m.transform);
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
