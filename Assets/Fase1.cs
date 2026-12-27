// FASE 1 - A casa vermelha
// Como usar: arraste este arquivo para a pasta Assets de um projeto 3D da Unity e aperte Play.
// O script monta o cenario sozinho. Nao precisa colocar em nenhum objeto.

using System.Collections.Generic;
using UnityEngine;
#if !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
#endif

public class Fase1 : MonoBehaviour
{
    // ---------- REGRAS (mude a vontade) ----------
    public const int BalasIniciais = 20;
    public const int VidaMaxima = 100;
    public const int TirosPorZumbi = 2;
    public const int DanoDoZumbi = 20;
    public const int PrecoDaVida = 3;      // moedas
    public const int CuraDaLoja = 50;

    // ---------- MAPA (x = esquerda/direita, y = frente/fundo) ----------
    static readonly Vector2 InicioJogador = new Vector2(9.5f, 14f);
    static readonly Vector2 PosChave = new Vector2(-18f, -15.5f);

    static readonly Vector2[] Zumbis =
    {
        new Vector2(-17f, 10f), new Vector2(-13f, 9f), new Vector2(-7f, 10.5f),
        new Vector2(-9f, 3f), new Vector2(-14.5f, -0.5f), new Vector2(-17.5f, -5f),
        new Vector2(1f, -11.5f), new Vector2(9f, 1f)
    };

    // x, z e quantos barris empilhados
    static readonly Vector3[] Barris =
    {
        new Vector3(-15f, 5f, 1), new Vector3(-8f, -6f, 1), new Vector3(-2f, 4f, 3)
    };

    // Casa: a frente fica em z = 14
    const float CasaEsq = -20f, CasaDir = -5f, CasaFrente = 14f, CasaFundo = 22f, Teto = 4f;
    const float EscadaX = -18.3f, PortaX = -14f;
    static readonly Vector3 PosLoja = new Vector3(-12f, Teto, 18.5f);

    // ---------- CORES ----------
    static readonly Color Vermelho = new Color(0.80f, 0.08f, 0.12f);
    static readonly Color VermelhoPorta = new Color(0.45f, 0.02f, 0.05f);
    static readonly Color Laranja = new Color(0.91f, 0.46f, 0.10f);
    static readonly Color Verde = new Color(0.05f, 0.38f, 0.18f);
    static readonly Color Marrom = new Color(0.45f, 0.27f, 0.13f);
    static readonly Color Amarelo = new Color(0.95f, 0.78f, 0.10f);
    static readonly Color Chao = new Color(0.55f, 0.68f, 0.48f);

    // ---------- ESTADO ----------
    int vida = VidaMaxima, balas = BalasIniciais, moedas;
    bool temChave, venceu, perdeu;
    float giro = 180f, inclinacao = 12f, quedaY, proximoTiro, fimDoDano, fimDoAviso;
    string aviso = "";

    CharacterController corpo;
    Transform jogador, chave, arma;
    Camera cam;
    GameObject clarao;
    readonly List<Transform> moedasNoChao = new List<Transform>();
    Mesh cone;

    public Transform Jogador { get { return jogador; } }
    public bool Acabou { get { return venceu || perdeu; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Comecar()
    {
        new GameObject("Fase 1").AddComponent<Fase1>();
    }

    void Start()
    {
        cone = CriarCone();
        MontarCenario();
        MontarCasa();
        CriarJogador();
        foreach (Vector2 p in Zumbis) CriarZumbi(p);

        cam = Camera.main;
        if (cam == null)
        {
            GameObject c = new GameObject("Camera");
            c.tag = "MainCamera";
            cam = c.AddComponent<Camera>();
            c.AddComponent<AudioListener>();
        }
        cam.nearClipPlane = 0.05f;
        cam.fieldOfView = 65f;
        TravarMouse(true);
        Avisar("Ache a chave e chegue ate a porta da casa vermelha!", 5f);
    }

    static void TravarMouse(bool travar)
    {
        Cursor.lockState = travar ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !travar;
    }

    // ==================== JOGO ====================
    void Update()
    {
        if (Acabou)
        {
            if (Entrada.Reiniciar)
            {
                gameObject.SetActive(false);
                Destroy(gameObject);
                Comecar();
            }
            return;
        }

        Vector2 olhar = Entrada.Olhar;
        giro += olhar.x * 2.5f;
        inclinacao = Mathf.Clamp(inclinacao - olhar.y * 2.5f, -35f, 60f);

        Mover();
        if (Entrada.Atirar) Atirar();
        PegarItens();
        if (Entrada.Usar) Usar();
        if (clarao.activeSelf && Time.time > proximoTiro - 0.2f) clarao.SetActive(false);
    }

    void LateUpdate()
    {
        if (cam == null || jogador == null) return;
        Quaternion rot = Quaternion.Euler(inclinacao, giro, 0f);
        Vector3 cabeca = jogador.position + Vector3.up * 1.7f;
        Vector3 desvio = rot * new Vector3(0.7f, 0.2f, -3.6f);
        float dist = desvio.magnitude;
        RaycastHit hit;
        if (Physics.SphereCast(cabeca, 0.2f, desvio.normalized, out hit, dist)) dist = hit.distance;
        cam.transform.SetPositionAndRotation(cabeca + desvio.normalized * dist, rot);
    }

    void Mover()
    {
        Vector2 a = Entrada.Andar;
        jogador.rotation = Quaternion.Euler(0f, giro, 0f);
        Vector3 p = jogador.position;

        bool naEscada = Mathf.Abs(p.x - EscadaX) < 0.9f && p.z > CasaFrente - 1f
                        && p.z < CasaFrente + 0.3f && p.y < Teto + 0.05f;
        if (naEscada && (a.y > 0f || !corpo.isGrounded))
        {
            quedaY = 0f;
            corpo.Move(new Vector3(a.x * 1.5f, a.y * 3.5f, a.y > 0f ? 2f : 0f) * Time.deltaTime);
            return;
        }

        Vector3 dir = Vector3.ClampMagnitude(jogador.right * a.x + jogador.forward * a.y, 1f);
        quedaY = corpo.isGrounded ? -2f : quedaY - 20f * Time.deltaTime;
        corpo.Move((dir * 5.5f + Vector3.up * quedaY) * Time.deltaTime);
    }

    void Atirar()
    {
        if (Time.time < proximoTiro) return;
        if (balas <= 0) { Avisar("Sem balas! Corra!", 1.5f); return; }
        balas--;
        proximoTiro = Time.time + 0.25f;
        clarao.SetActive(true);

        // O tiro vai para o centro da tela, comecando na altura do jogador
        Transform c = cam.transform;
        Vector3 cabeca = jogador.position + Vector3.up * 1.7f;
        float avanco = Mathf.Max(0f, Vector3.Dot(cabeca - c.position, c.forward));
        RaycastHit hit;
        if (Physics.Raycast(c.position + c.forward * avanco, c.forward, out hit, 60f))
        {
            Zumbi z = hit.collider.GetComponentInParent<Zumbi>();
            if (z != null) z.LevarTiro();
        }
    }

    void PegarItens()
    {
        if (!temChave)
        {
            chave.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
            if (Vector3.Distance(chave.position, jogador.position + Vector3.up) < 1.5f)
            {
                temChave = true;
                chave.gameObject.SetActive(false);
                Avisar("Voce achou a chave! Agora va ate a porta.", 4f);
            }
        }
        for (int i = moedasNoChao.Count - 1; i >= 0; i--)
        {
            Transform m = moedasNoChao[i];
            m.Rotate(0f, 180f * Time.deltaTime, 0f, Space.World);
            if (Vector3.Distance(m.position, jogador.position + Vector3.up * 0.7f) > 1.4f) continue;
            moedas++;
            moedasNoChao.RemoveAt(i);
            Destroy(m.gameObject);
        }
    }

    bool PertoDaPorta()
    {
        return Vector3.Distance(jogador.position, new Vector3(PortaX, 0f, CasaFrente)) < 2.2f;
    }

    bool PertoDaLoja()
    {
        return Vector3.Distance(jogador.position, PosLoja) < 2.8f;
    }

    void Usar()
    {
        if (PertoDaPorta())
        {
            if (temChave) { venceu = true; TravarMouse(false); }
            else Avisar("Trancada! Voce precisa achar a chave.", 2.5f);
        }
        else if (PertoDaLoja())
        {
            if (vida >= VidaMaxima) Avisar("Sua vida ja esta cheia.", 2f);
            else if (moedas < PrecoDaVida) Avisar("Faltam moedas. Zumbis derrubam moedas!", 2.5f);
            else
            {
                moedas -= PrecoDaVida;
                vida = Mathf.Min(VidaMaxima, vida + CuraDaLoja);
                Avisar("Vida recuperada!", 2f);
            }
        }
    }

    public void Machucar()
    {
        if (Acabou) return;
        vida = Mathf.Max(0, vida - DanoDoZumbi);
        fimDoDano = Time.time + 0.3f;
        if (vida == 0) { perdeu = true; TravarMouse(false); }
    }

    public void SoltarMoeda(Vector3 onde)
    {
        GameObject m = Peca(PrimitiveType.Cylinder, transform, new Vector3(onde.x, 0.7f, onde.z),
                            new Vector3(0.5f, 0.04f, 0.5f), Amarelo, false);
        m.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        moedasNoChao.Add(m.transform);
    }

    void Avisar(string texto, float segundos)
    {
        aviso = texto;
        fimDoAviso = Time.time + segundos;
    }

    // ==================== TELA ====================
    void OnGUI()
    {
        float w = Screen.width, h = Screen.height, u = h / 100f;

        if (Time.time < fimDoDano) Faixa(new Rect(0, 0, w, h), new Color(0.8f, 0f, 0f, 0.35f));

        Faixa(new Rect(2 * u, 2 * u, 40 * u, 4 * u), new Color(0f, 0f, 0f, 0.6f));
        Faixa(new Rect(2 * u, 2 * u, 40 * u * vida / VidaMaxima, 4 * u), Vermelho);
        Texto(new Rect(2 * u, 2 * u, 40 * u, 4 * u), "Vida " + vida, 2.6f * u, TextAnchor.MiddleCenter);
        Texto(new Rect(2 * u, 7 * u, 70 * u, 5 * u),
              "Balas " + balas + "    Moedas " + moedas + "    Chave: " + (temChave ? "sim" : "nao"),
              3.2f * u, TextAnchor.MiddleLeft);

        if (Acabou)
        {
            Faixa(new Rect(0, 0, w, h), new Color(0f, 0f, 0f, 0.7f));
            Texto(new Rect(0, h * 0.3f, w, 15 * u), venceu ? "Fase 1 completa!" : "Os zumbis te pegaram",
                  9 * u, TextAnchor.MiddleCenter);
            Texto(new Rect(0, h * 0.5f, w, 8 * u), "Aperte R para jogar de novo", 4 * u, TextAnchor.MiddleCenter);
            return;
        }

        Faixa(new Rect(w / 2 - 0.3f * u, h / 2 - 1.5f * u, 0.6f * u, 3 * u), Color.white);
        Faixa(new Rect(w / 2 - 1.5f * u, h / 2 - 0.3f * u, 3 * u, 0.6f * u), Color.white);

        if (Time.time < fimDoAviso)
            Texto(new Rect(0, h * 0.2f, w, 8 * u), aviso, 4 * u, TextAnchor.MiddleCenter);

        string dica = "";
        if (PertoDaPorta()) dica = "E - abrir a porta";
        else if (PertoDaLoja()) dica = "LOJA   E - comprar +" + CuraDaLoja + " de vida (" + PrecoDaVida + " moedas)";
        Texto(new Rect(0, h * 0.8f, w, 8 * u), dica, 4 * u, TextAnchor.MiddleCenter);
        Texto(new Rect(0, h - 5 * u, w - 2 * u, 4 * u),
              "WASD andar | Mouse mirar | Clique atirar | W na escada para subir", 2.4f * u, TextAnchor.MiddleRight);
    }

    static void Faixa(Rect r, Color c)
    {
        Color antes = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = antes;
    }

    static void Texto(Rect r, string t, float tamanho, TextAnchor onde)
    {
        GUIStyle s = new GUIStyle(GUI.skin.label);
        s.fontSize = Mathf.Max(10, (int)tamanho);
        s.fontStyle = FontStyle.Bold;
        s.alignment = onde;
        s.wordWrap = false;
        s.clipping = TextClipping.Overflow;
        s.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), t, s);
        s.normal.textColor = Color.white;
        GUI.Label(r, t, s);
    }

    // ==================== CONSTRUCAO ====================
    static GameObject Peca(PrimitiveType tipo, Transform pai, Vector3 pos, Vector3 escala, Color cor, bool solido)
    {
        GameObject g = GameObject.CreatePrimitive(tipo);
        if (!solido) DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(pai, false);
        g.transform.localPosition = pos;
        g.transform.localScale = escala;
        g.GetComponent<Renderer>().material.color = cor;
        return g;
    }

    GameObject Caixa(Vector3 pos, Vector3 escala, Color cor, bool solido)
    {
        return Peca(PrimitiveType.Cube, transform, pos, escala, cor, solido);
    }

    void MontarCenario()
    {
        Caixa(new Vector3(0f, -0.5f, 0f), new Vector3(80f, 1f, 80f), Chao, true);

        // Paredes invisiveis em volta do mapa
        Parede(new Vector3(-20.5f, 5f, 0f), new Vector3(1f, 20f, 50f));
        Parede(new Vector3(18.5f, 5f, 0f), new Vector3(1f, 20f, 50f));
        Parede(new Vector3(0f, 5f, 22.5f), new Vector3(50f, 20f, 1f));
        Parede(new Vector3(0f, 5f, -18.5f), new Vector3(50f, 20f, 1f));

        for (float z = 21f; z > -8f; z -= 2.6f) Arvore(3f, z);      // fileira do meio
        for (float z = 21f; z > -16f; z -= 2.6f) Arvore(17f, z);    // fileira da direita
        for (float x = -14f; x < 16f; x += 2.6f) Arvore(x, -17.5f); // fileira de baixo
        Arvore(-3f, 9f);
        Arvore(-1f, -5f);

        foreach (Vector3 b in Barris)
            for (int i = 0; i < (int)b.z; i++)
            {
                GameObject barril = Peca(PrimitiveType.Cylinder, transform,
                    new Vector3(b.x, 1.1f + i * 2.2f, b.y), new Vector3(2.4f, 1.08f, 2.4f), Laranja, true);
                barril.name = "Barril";
            }

        GameObject k = new GameObject("Chave");
        chave = k.transform;
        chave.SetParent(transform, false);
        chave.localPosition = new Vector3(PosChave.x, 1f, PosChave.y);
        Peca(PrimitiveType.Cylinder, chave, new Vector3(0f, 0.35f, 0f), new Vector3(0.45f, 0.05f, 0.45f), Amarelo, false)
            .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Peca(PrimitiveType.Cube, chave, new Vector3(0f, -0.1f, 0f), new Vector3(0.1f, 0.7f, 0.1f), Amarelo, false);
        Peca(PrimitiveType.Cube, chave, new Vector3(0.14f, -0.38f, 0f), new Vector3(0.22f, 0.1f, 0.1f), Amarelo, false);
        Peca(PrimitiveType.Cube, chave, new Vector3(0.12f, -0.2f, 0f), new Vector3(0.18f, 0.1f, 0.1f), Amarelo, false);

        if (FindAnyLight() == null)
        {
            Light l = new GameObject("Sol").AddComponent<Light>();
            l.type = LightType.Directional;
            l.shadows = LightShadows.Soft;
            l.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }
    }

    static Light FindAnyLight()
    {
        Object[] todas = Resources.FindObjectsOfTypeAll(typeof(Light));
        foreach (Object o in todas)
        {
            Light l = o as Light;
            if (l != null && l.gameObject.scene.IsValid() && l.isActiveAndEnabled) return l;
        }
        return null;
    }

    void Parede(Vector3 pos, Vector3 tamanho)
    {
        GameObject g = new GameObject("Limite do mapa");
        g.transform.SetParent(transform, false);
        g.transform.localPosition = pos;
        g.AddComponent<BoxCollider>().size = tamanho;
    }

    void Arvore(float x, float z)
    {
        GameObject t = new GameObject("Arvore");
        t.transform.SetParent(transform, false);
        t.transform.localPosition = new Vector3(x, 0f, z);
        CapsuleCollider c = t.AddComponent<CapsuleCollider>();
        c.radius = 1.1f;
        c.height = 6f;
        c.center = new Vector3(0f, 2.5f, 0f);
        Peca(PrimitiveType.Cylinder, t.transform, new Vector3(0f, 0.5f, 0f), new Vector3(0.5f, 0.5f, 0.5f), Marrom, false);
        for (int i = 0; i < 4; i++)
        {
            float largura = 3.4f - i * 0.65f;
            GameObject galho = Peca(PrimitiveType.Cube, t.transform, new Vector3(0f, 0.6f + i * 1.05f, 0f),
                new Vector3(largura, 1.9f, largura), Color.Lerp(Verde, Color.white, i * 0.04f), false);
            galho.GetComponent<MeshFilter>().sharedMesh = cone;
            galho.transform.localRotation = Quaternion.Euler(0f, i * 20f, 0f);
        }
    }

    // Cone com base em y = 0, altura 1 e diametro 1
    static Mesh CriarCone()
    {
        const int lados = 9;
        Vector3[] v = new Vector3[lados * 6];
        int[] t = new int[lados * 6];
        for (int i = 0; i < lados; i++)
        {
            float a = i * Mathf.PI * 2f / lados, b = (i + 1) * Mathf.PI * 2f / lados;
            Vector3 p = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.5f;
            Vector3 q = new Vector3(Mathf.Cos(b), 0f, Mathf.Sin(b)) * 0.5f;
            int k = i * 6;
            v[k] = p; v[k + 1] = Vector3.up; v[k + 2] = q;
            v[k + 3] = p; v[k + 4] = q; v[k + 5] = Vector3.zero;
        }
        for (int i = 0; i < t.Length; i++) t[i] = i;
        Mesh m = new Mesh();
        m.vertices = v;
        m.triangles = t;
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }

    void MontarCasa()
    {
        float cx = (CasaEsq + CasaDir) / 2f, cz = (CasaFrente + CasaFundo) / 2f;
        Caixa(new Vector3(cx, Teto / 2f, cz), new Vector3(CasaDir - CasaEsq, Teto, CasaFundo - CasaFrente), Vermelho, true);

        // Porta vermelha com batente branco
        Caixa(new Vector3(PortaX, 1.35f, CasaFrente - 0.03f), new Vector3(1.9f, 2.7f, 0.1f), Color.white, false);
        Caixa(new Vector3(PortaX, 1.25f, CasaFrente - 0.08f), new Vector3(1.5f, 2.5f, 0.1f), VermelhoPorta, false);
        Peca(PrimitiveType.Sphere, transform, new Vector3(PortaX + 0.55f, 1.2f, CasaFrente - 0.18f), Vector3.one * 0.15f, Amarelo, false);

        // Janela
        Caixa(new Vector3(-9f, 2f, CasaFrente - 0.03f), new Vector3(2.4f, 1.8f, 0.1f), Color.white, false);
        Caixa(new Vector3(-9f, 2f, CasaFrente - 0.08f), new Vector3(2f, 1.4f, 0.1f), new Color(0.4f, 0.7f, 0.8f), false);
        Caixa(new Vector3(-9f, 2f, CasaFrente - 0.14f), new Vector3(0.1f, 1.4f, 0.06f), Color.white, false);
        Caixa(new Vector3(-9f, 2f, CasaFrente - 0.14f), new Vector3(2f, 0.1f, 0.06f), Color.white, false);

        // Escada
        for (int lado = -1; lado <= 1; lado += 2)
            Caixa(new Vector3(EscadaX + lado * 0.5f, 2.2f, CasaFrente - 0.1f), new Vector3(0.12f, 4.4f, 0.12f), Marrom, false);
        for (float y = 0.4f; y < 4.3f; y += 0.45f)
            Caixa(new Vector3(EscadaX, y, CasaFrente - 0.1f), new Vector3(1f, 0.1f, 0.1f), Marrom, false);

        // Loja no telhado: balcao, toldo e a cruz de vida
        Vector3 l = PosLoja;
        Caixa(l + new Vector3(0f, 0.5f, 0f), new Vector3(3f, 1f, 0.8f), Marrom, true);
        for (int lado = -1; lado <= 1; lado += 2)
            Caixa(l + new Vector3(lado * 1.4f, 1.4f, 0.3f), new Vector3(0.12f, 2.8f, 0.12f), Marrom, false);
        for (int i = 0; i < 6; i++)
            Caixa(l + new Vector3(-1.4f + i * 0.56f, 2.8f, 0f), new Vector3(0.56f, 0.12f, 1.6f),
                  i % 2 == 0 ? Color.white : Vermelho, false);
        Caixa(l + new Vector3(0f, 1.4f, 0f), new Vector3(0.7f, 0.7f, 0.3f), Color.white, false);
        Caixa(l + new Vector3(0f, 1.4f, 0f), new Vector3(0.5f, 0.16f, 0.34f), Vermelho, false);
        Caixa(l + new Vector3(0f, 1.4f, 0f), new Vector3(0.16f, 0.5f, 0.34f), Vermelho, false);
    }

    void CriarJogador()
    {
        GameObject g = new GameObject("Jogador");
        g.layer = 2; // "Ignore Raycast": os tiros e a camera nao batem no proprio jogador
        jogador = g.transform;
        jogador.SetParent(transform, false);
        jogador.localPosition = new Vector3(InicioJogador.x, 0.1f, InicioJogador.y);
        corpo = g.AddComponent<CharacterController>();
        corpo.height = 1.8f;
        corpo.radius = 0.4f;
        corpo.center = new Vector3(0f, 0.9f, 0f);

        Color pele = new Color(0.50f, 0.32f, 0.20f), calca = new Color(0.10f, 0.50f, 0.15f);
        Peca(PrimitiveType.Sphere, jogador, new Vector3(0f, 1.62f, 0f), Vector3.one * 0.5f, pele, false);
        Peca(PrimitiveType.Cube, jogador, new Vector3(0f, 1.08f, 0f), new Vector3(0.55f, 0.6f, 0.3f), Amarelo, false);
        for (int lado = -1; lado <= 1; lado += 2)
            Peca(PrimitiveType.Cube, jogador, new Vector3(lado * 0.15f, 0.4f, 0f), new Vector3(0.24f, 0.8f, 0.26f), calca, false);
        Peca(PrimitiveType.Cube, jogador, new Vector3(-0.36f, 1.05f, 0f), new Vector3(0.16f, 0.6f, 0.18f), pele, false);
        Peca(PrimitiveType.Cube, jogador, new Vector3(0.36f, 1.25f, 0.3f), new Vector3(0.16f, 0.16f, 0.7f), pele, false);

        Color preto = new Color(0.1f, 0.1f, 0.12f);
        arma = new GameObject("Pistola").transform;
        arma.SetParent(jogador, false);
        arma.localPosition = new Vector3(0.36f, 1.33f, 0.75f);
        Peca(PrimitiveType.Cube, arma, Vector3.zero, new Vector3(0.09f, 0.12f, 0.42f), preto, false);
        Peca(PrimitiveType.Cube, arma, new Vector3(0f, -0.14f, -0.12f), new Vector3(0.08f, 0.22f, 0.12f), preto, false);
        clarao = Peca(PrimitiveType.Sphere, arma, new Vector3(0f, 0f, 0.32f), Vector3.one * 0.25f, new Color(1f, 0.9f, 0.3f), false);
        clarao.SetActive(false);
    }

    void CriarZumbi(Vector2 p)
    {
        GameObject g = new GameObject("Zumbi");
        g.transform.SetParent(transform, false);
        g.transform.localPosition = new Vector3(p.x, 0.1f, p.y);
        g.transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        CharacterController c = g.AddComponent<CharacterController>();
        c.height = 1.8f;
        c.radius = 0.4f;
        c.center = new Vector3(0f, 0.9f, 0f);

        Transform t = g.transform;
        Peca(PrimitiveType.Sphere, t, new Vector3(0f, 1.62f, 0f), Vector3.one * 0.48f, Vermelho, false);
        Peca(PrimitiveType.Cube, t, new Vector3(0f, 1.08f, 0f), new Vector3(0.55f, 0.6f, 0.3f), Vermelho, false);
        for (int lado = -1; lado <= 1; lado += 2)
        {
            Peca(PrimitiveType.Sphere, t, new Vector3(lado * 0.1f, 1.66f, 0.2f), Vector3.one * 0.12f, Color.white, false);
            Peca(PrimitiveType.Cube, t, new Vector3(lado * 0.36f, 1.25f, 0.35f), new Vector3(0.16f, 0.16f, 0.75f), Vermelho, false);
        }
        Zumbi z = g.AddComponent<Zumbi>();
        z.fase = this;
        z.pernaE = Peca(PrimitiveType.Cube, t, new Vector3(-0.15f, 0.4f, 0f), new Vector3(0.24f, 0.8f, 0.26f), Vermelho, false).transform;
        z.pernaD = Peca(PrimitiveType.Cube, t, new Vector3(0.15f, 0.4f, 0f), new Vector3(0.24f, 0.8f, 0.26f), Vermelho, false).transform;
    }
}

// ==================== ZUMBI ====================
public class Zumbi : MonoBehaviour
{
    public Fase1 fase;
    public Transform pernaE, pernaD;

    const float DistanciaQueEnxerga = 10f, VelocidadeCacando = 3.2f, VelocidadePasseando = 1f;
    static readonly float[] Desvios = { 0f, 35f, -35f, 70f, -70f, 105f, -105f };

    CharacterController corpo;
    int tirosLevados;
    bool irritado, morto;
    float proximoAtaque, trocarDirecao;
    Vector3 passeio;

    void Start() { corpo = GetComponent<CharacterController>(); }

    void Update()
    {
        if (morto || fase.Acabou) return;

        Vector3 ate = fase.Jogador.position - transform.position;
        float altura = Mathf.Abs(ate.y);
        ate.y = 0f;
        float dist = ate.magnitude;

        if (!irritado && dist < DistanciaQueEnxerga && altura < 2f && Enxerga()) irritado = true;

        Vector3 querIr;
        float vel;
        if (irritado)
        {
            querIr = ate.normalized;
            vel = VelocidadeCacando;
            if (dist < 1.3f)
            {
                vel = 0f;
                if (altura < 1.5f && Time.time > proximoAtaque)
                {
                    proximoAtaque = Time.time + 1f;
                    fase.Machucar();
                }
            }
        }
        else
        {
            if (Time.time > trocarDirecao)
            {
                trocarDirecao = Time.time + Random.Range(2f, 4f);
                passeio = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
            }
            querIr = passeio;
            vel = VelocidadePasseando;
        }

        Vector3 dir = vel > 0f ? DesviarDeObstaculos(querIr) : querIr;
        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), 360f * Time.deltaTime);
        corpo.SimpleMove(dir * vel);

        float passo = Mathf.Sin(Time.time * vel * 3f) * 25f * Mathf.Clamp01(vel);
        pernaE.localRotation = Quaternion.Euler(passo, 0f, 0f);
        pernaD.localRotation = Quaternion.Euler(-passo, 0f, 0f);
    }

    bool Enxerga()
    {
        Vector3 olho = Vector3.up * 1.6f;
        RaycastHit hit;
        if (!Physics.Linecast(transform.position + olho, fase.Jogador.position + olho, out hit)) return true;
        return hit.collider.GetComponent<Zumbi>() != null; // outro zumbi nao tapa a visao
    }

    Vector3 DesviarDeObstaculos(Vector3 querIr)
    {
        foreach (float d in Desvios)
        {
            Vector3 dir = Quaternion.Euler(0f, d, 0f) * querIr;
            if (!Physics.SphereCast(transform.position + Vector3.up, 0.35f, dir, out _, 1.2f)) return dir;
        }
        return -querIr;
    }

    public void LevarTiro()
    {
        if (morto) return;
        irritado = true;
        tirosLevados++;
        if (tirosLevados < Fase1.TirosPorZumbi) return;
        morto = true;
        corpo.enabled = false;
        fase.SoltarMoeda(transform.position);
        transform.Rotate(-90f, 0f, 0f);
        transform.position += Vector3.up * 0.2f;
        Destroy(gameObject, 1.5f);
    }
}

// ==================== TECLADO E MOUSE ====================
// Funciona com o sistema de entrada antigo e com o novo da Unity.
static class Entrada
{
#if ENABLE_LEGACY_INPUT_MANAGER
    static float Eixo(KeyCode menos, KeyCode mais) { return (Input.GetKey(mais) ? 1f : 0f) - (Input.GetKey(menos) ? 1f : 0f); }
    public static Vector2 Andar { get { return new Vector2(Eixo(KeyCode.A, KeyCode.D), Eixo(KeyCode.S, KeyCode.W)); } }
    public static Vector2 Olhar { get { return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")); } }
    public static bool Atirar { get { return Input.GetMouseButtonDown(0); } }
    public static bool Usar { get { return Input.GetKeyDown(KeyCode.E); } }
    public static bool Reiniciar { get { return Input.GetKeyDown(KeyCode.R); } }
#else
    static Keyboard T { get { return Keyboard.current; } }
    static float Eixo(Key menos, Key mais) { return T == null ? 0f : (T[mais].isPressed ? 1f : 0f) - (T[menos].isPressed ? 1f : 0f); }
    public static Vector2 Andar { get { return new Vector2(Eixo(Key.A, Key.D), Eixo(Key.S, Key.W)); } }
    public static Vector2 Olhar { get { return Mouse.current == null ? Vector2.zero : Mouse.current.delta.ReadValue() * 0.05f; } }
    public static bool Atirar { get { return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame; } }
    public static bool Usar { get { return T != null && T.eKey.wasPressedThisFrame; } }
    public static bool Reiniciar { get { return T != null && T.rKey.wasPressedThisFrame; } }
#endif
}
