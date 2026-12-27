using System.Collections.Generic;
using UnityEngine;

// FASE 1 - A casa vermelha
// Abra o projeto na Unity e aperte Play: a fase se monta sozinha.
// Regras e posicoes do mapa ficam aqui. Os outros arquivos:
//   Jogador (movimento, camera, tiro) | Zumbi | Boneco (corpo animado)
//   Cenario (ambiente) | Tela (menus e painel) | Sons | Entrada (teclas) | Kit (ferramentas)
public class Fase1 : MonoBehaviour
{
    // ---------- REGRAS ----------
    public const int BalasIniciais = 20;
    public const int VidaMaxima = 100;
    public const int PrecoDaVida = 3;   // moedas
    public const int CuraDaLoja = 50;

    // ---------- MAPA (x = esquerda/direita, y = frente/fundo) ----------
    static readonly Vector2 InicioJogador = new Vector2(9.5f, 14f);
    static readonly Vector2 PosChave = new Vector2(-18f, -15.2f);

    static readonly Vector2[] PosZumbis =
    {
        new Vector2(-17f, 10f), new Vector2(-13f, 9f), new Vector2(-7f, 10.5f), new Vector2(-9f, 3f),
        new Vector2(-14.5f, -0.5f), new Vector2(-17.5f, -5f), new Vector2(1f, -11.5f), new Vector2(9f, 1f)
    };
    static readonly Zumbi.Tipo[] Tipos =
    {
        Zumbi.Tipo.Comum, Zumbi.Tipo.Brutamontes, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor,
        Zumbi.Tipo.Comum, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum
    };

    // x, z e quantos barris empilhados
    static readonly Vector3[] Barris = { new Vector3(-15f, 5f, 1), new Vector3(-8f, -6f, 1), new Vector3(-2f, 4f, 3) };

    // ---------- ESTADO ----------
    enum Estado { Menu, Jogando, Pausado, Venceu, Perdeu }
    Estado estado;
    static bool pularMenu;

    [System.NonSerialized] public int vida = VidaMaxima, balas = BalasIniciais, moedas, tiros, acertos, mortos;
    [System.NonSerialized] public bool temChave;
    [System.NonSerialized] public float tempo, inicioDoControle, fimDoDano, fimDoAviso, fimDaPartida;
    [System.NonSerialized] public string aviso = "";
    [System.NonSerialized] public Jogador jogador;
    [System.NonSerialized] public readonly List<Zumbi> zumbis = new List<Zumbi>();

    Cenario cenario;
    Transform chave;
    AudioSource som;
    readonly List<Transform> moedasNoChao = new List<Transform>();

    public bool NoMenu { get { return estado == Estado.Menu; } }
    public bool Jogando { get { return estado == Estado.Jogando; } }
    public bool Pausado { get { return estado == Estado.Pausado; } }
    public bool Venceu { get { return estado == Estado.Venceu; } }
    public bool Acabou { get { return estado == Estado.Venceu || estado == Estado.Perdeu; } }
    public int TotalZumbis { get { return PosZumbis.Length; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Comecar()
    {
        pularMenu = false;
        Nova();
    }

    static void Nova()
    {
        Time.timeScale = 1f;
        new GameObject("Fase 1").AddComponent<Fase1>();
    }

    void Start()
    {
        som = gameObject.AddComponent<AudioSource>();
        AudioSource vento = gameObject.AddComponent<AudioSource>();
        vento.clip = Sons.Vento;
        vento.loop = true;
        vento.volume = 0.35f;
        vento.Play();

        cenario = new Cenario(transform, Barris);
        CriarChave();
        jogador = Kit.Grupo("Jogador", transform, Vector3.zero).gameObject.AddComponent<Jogador>();
        jogador.Criar(this, InicioJogador);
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

    void CriarChave()
    {
        Color ouro = Kit.Cor(0xFFCB3D);
        Vector3 p = new Vector3(PosChave.x, 0f, PosChave.y);
        Kit.Peca(PrimitiveType.Cylinder, transform, p + Vector3.up * 0.3f, new Vector3(0.9f, 0.3f, 0.9f), Kit.Cor(0x4F321D), true)
            .GetComponent<Renderer>().sharedMaterial = Pele.Mat("casca", Color.white) ?? Kit.Mat(Kit.Cor(0x4F321D));
        Kit.Peca(PrimitiveType.Cylinder, transform, p + Vector3.up * 0.61f, new Vector3(0.8f, 0.02f, 0.8f), Kit.Cor(0xB08A5C));

        chave = Kit.Grupo("Chave", transform, p + Vector3.up * 1.25f);
        for (int i = 0; i < 10; i++) // argola
        {
            float a = i * Mathf.PI / 5f;
            Transform t = Kit.Caixa(chave, new Vector3(Mathf.Cos(a) * 0.17f, 0.32f + Mathf.Sin(a) * 0.17f, 0f), new Vector3(0.07f, 0.13f, 0.07f), ouro, false, 0.7f).transform;
            t.localRotation = Quaternion.Euler(0f, 0f, i * 36f);
        }
        Kit.Caixa(chave, new Vector3(0f, -0.12f, 0f), new Vector3(0.07f, 0.56f, 0.07f), ouro, false, 0.7f);
        Kit.Caixa(chave, new Vector3(0.1f, -0.36f, 0f), new Vector3(0.17f, 0.07f, 0.07f), ouro, false, 0.7f);
        Kit.Caixa(chave, new Vector3(0.08f, -0.24f, 0f), new Vector3(0.13f, 0.07f, 0.07f), ouro, false, 0.7f);
        Kit.Luz(chave, Vector3.zero, ouro, 5f, 2f);
    }

    // ==================== FLUXO ====================
    void Entrar()
    {
        estado = Estado.Jogando;
        inicioDoControle = Time.time + 0.2f; // o clique do menu nao gasta bala
        Time.timeScale = 1f;
        TravarMouse(true);
        if (tempo == 0f) Avisar("Siga a trilha e ache a chave", 4f);
    }

    static void TravarMouse(bool travar)
    {
        Cursor.lockState = travar ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !travar;
    }

    void Reiniciar()
    {
        pularMenu = true;
        gameObject.SetActive(false);
        Destroy(gameObject);
        Nova();
    }

    void OnDestroy() { Time.timeScale = 1f; }

    void Update()
    {
        cenario.Animar();
        chave.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);

        switch (estado)
        {
            case Estado.Menu:
                if (Entrada.Atirar) Entrar();
                break;
            case Estado.Pausado:
                if (Entrada.Reiniciar) Reiniciar();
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
                if (Entrada.Usar) Usar();
                break;
            default:
                if (Venceu) cenario.porta.localRotation = Quaternion.Slerp(cenario.porta.localRotation, Quaternion.Euler(0f, 105f, 0f), Kit.Suave(4f));
                if (Entrada.Reiniciar) Reiniciar();
                break;
        }
    }

    void Terminar(Estado como)
    {
        estado = como;
        fimDaPartida = Time.time;
        TravarMouse(false);
    }

    // ==================== ITENS, PORTA E LOJA ====================
    void PegarItens()
    {
        Vector3 p = jogador.transform.position;
        if (!temChave && Vector3.Distance(chave.position, p + Vector3.up) < 1.6f)
        {
            temChave = true;
            chave.gameObject.SetActive(false);
            Tocar(Sons.Chave, 1f);
            Lasca.Soltar(transform, chave.position, Kit.Cor(0xFFCB3D), 14, 2.2f, 0.08f, 1f);
            Avisar("Você achou a chave!", 3f);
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

    public bool PertoDaPorta
    {
        get { return Vector3.Distance(jogador.transform.position, new Vector3(Cenario.PortaX, 0f, Cenario.CasaFrente)) < 2.3f; }
    }

    public bool PertoDaLoja
    {
        get { return Vector3.Distance(jogador.transform.position, Cenario.PosLoja) < 2.8f; }
    }

    void Usar()
    {
        if (PertoDaPorta)
        {
            if (temChave) { Tocar(Sons.Chave, 1f); Terminar(Estado.Venceu); }
            else { Tocar(Sons.Vazio, 1f); Avisar("Trancada! Ache a chave primeiro.", 2.5f); }
        }
        else if (PertoDaLoja)
        {
            if (vida >= VidaMaxima) Avisar("Sua vida já está cheia", 2f);
            else if (moedas < PrecoDaVida) Avisar("Faltam moedas. Zumbis derrubam moedas!", 2.5f);
            else
            {
                moedas -= PrecoDaVida;
                vida = Mathf.Min(VidaMaxima, vida + CuraDaLoja);
                Tocar(Sons.Cura, 1f);
                Avisar("Vida recuperada!", 2f);
            }
        }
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
