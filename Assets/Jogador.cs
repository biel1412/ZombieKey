using System.Collections.Generic;
using UnityEngine;

// Movimento, camera, armas e animacao do jogador.
public class Jogador : MonoBehaviour
{
    // ---------- MOVIMENTO (mude a vontade) ----------
    const float Andando = 4.6f, Correndo = 7.2f, Mirando = 2.8f;
    const float Aceleracao = 38f, Freio = 48f, ControleNoAr = 14f;
    const float ForcaPulo = 6.4f, Gravidade = 18f;
    const float FolegoTotal = 4f; // segundos correndo
    const float Sensibilidade = 2.3f;

    public Fase fase;
    public float folego = FolegoTotal;
    public float Folego01 { get { return folego / FolegoTotal; } }
    public float Abertura { get; private set; }   // o quanto a mira esta aberta (0 a 1)
    public float UltimoAcerto { get; private set; }
    public bool NaEscada { get; private set; }

    CharacterController corpo;
    Boneco boneco;
    Camera cam;
    Transform cano, pistola, doze;
    GameObject clarao;
    Light luzTiro;
    LineRenderer risco;

    Vector3 vel;
    float quedaY, giro = 180f, inclinacao = 8f, recuo, tremor;
    float ultimoChao, pediuPulo = -9f, proximoTiro, ultimoTiro = -9f, passo, distCam = 3.8f, ombro = 0.6f, alturaCam;
    public bool TemDoze { get; private set; }
    public bool UsandoDoze { get; private set; }
    bool cansado, estavaNoChao = true, mirando;

    public void Criar(Fase f, Vector2 inicio, float giroInicial)
    {
        giro = giroInicial;
        fase = f;
        UltimoAcerto = -9f;
        gameObject.layer = Kit.CamadaJogador;
        transform.localPosition = new Vector3(inicio.x, 0.1f, inicio.y);
        corpo = gameObject.AddComponent<CharacterController>();
        corpo.height = 1.8f;
        corpo.radius = 0.35f;
        corpo.stepOffset = 0.35f; // sobe degraus
        corpo.center = new Vector3(0f, 0.92f, 0f);

        // Mesmo visual do desenho: camisa amarela e calca verde
        Boneco.Cores c;
        c.pele = Kit.Cor(0x8A5A3A); c.camisa = Kit.Cor(0xF2BE1E); c.calca = Kit.Cor(0x2E7D3A); c.sapato = Kit.Cor(0x3A2A20);
        Modelo modelo = Modelo.Carregar("Jogador");
        boneco = modelo != null ? new Boneco(transform, modelo, Color.white) : new Boneco(transform, c, true);
        boneco.raiz.localRotation = Quaternion.Euler(0f, giro, 0f);
        if (modelo == null) // boneco simples, sem os arquivos do modelo
        {
            Color cabelo = Kit.Cor(0x2B1B14), mochila = Kit.Cor(0x7B3F2A);
            Kit.Peca(PrimitiveType.Sphere, boneco.cabeca, new Vector3(0f, 0.22f, -0.025f), new Vector3(0.335f, 0.29f, 0.33f), cabelo);
            Kit.Peca(PrimitiveType.Sphere, boneco.cabeca, new Vector3(0.05f, 0.31f, 0.08f), new Vector3(0.24f, 0.1f, 0.18f), cabelo);
            for (int s = -1; s <= 1; s += 2)
            {
                Kit.Peca(PrimitiveType.Sphere, boneco.cabeca, new Vector3(s * 0.065f, 0.16f, 0.15f), new Vector3(0.055f, 0.06f, 0.03f), Color.white);
                Kit.Peca(PrimitiveType.Sphere, boneco.cabeca, new Vector3(s * 0.065f, 0.16f, 0.163f), Vector3.one * 0.028f, Color.black);
                Kit.Caixa(boneco.tronco, new Vector3(s * 0.13f, 0.32f, 0.125f), new Vector3(0.05f, 0.34f, 0.04f), mochila);
            }
            Kit.Caixa(boneco.tronco, new Vector3(0f, 0.28f, -0.2f), new Vector3(0.34f, 0.42f, 0.18f), mochila);
            Kit.Caixa(boneco.tronco, new Vector3(0f, 0.2f, -0.3f), new Vector3(0.24f, 0.18f, 0.07f), Kit.Cor(0x5E2E1E));
            Kit.Peca(PrimitiveType.Cylinder, boneco.quadril, new Vector3(0f, 0.08f, 0f), new Vector3(0.4f, 0.03f, 0.29f), c.sapato);
        }

        // Pistola
        Color preto = Kit.Cor(0x24242A), cinza = Kit.Cor(0x55555F);
        Transform arma = Kit.Grupo("Pistola", boneco.mao, modelo != null ? new Vector3(0f, 0.095f, 0.015f) : new Vector3(0f, 0.05f, 0.06f));
        if (modelo != null) arma.localScale = Vector3.one * 0.8f;
        boneco.Dedos(25f, 75f, 1f); // a mao direita segura a pistola
        Kit.Caixa(arma, new Vector3(0f, 0.03f, 0.08f), new Vector3(0.05f, 0.07f, 0.28f), cinza);
        Kit.Caixa(arma, new Vector3(0f, -0.02f, 0.07f), new Vector3(0.045f, 0.05f, 0.24f), preto);
        Kit.Caixa(arma, new Vector3(0f, -0.09f, -0.03f), new Vector3(0.045f, 0.15f, 0.07f), preto);
        pistola = arma;
        cano = Kit.Grupo("Cano", arma, new Vector3(0f, 0.03f, 0.25f));
        clarao = Kit.Forma(Kit.Pinheiro(), cano, Vector3.zero, new Vector3(0.22f, 0.4f, 0.22f), Kit.Cor(0xFFD35A), 3f);
        clarao.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        luzTiro = Kit.Luz(cano, Vector3.zero, Kit.Cor(0xFFC060), 7f, 3f);
        risco = Kit.Grupo("Risco do tiro", transform, Vector3.zero).gameObject.AddComponent<LineRenderer>();
        risco.positionCount = 2;
        risco.startWidth = 0.01f;
        risco.endWidth = 0.035f;
        risco.sharedMaterial = Kit.Mat(Kit.Cor(0xFFE6A0), 2.5f);
        MostrarTiro(false);
        doze = Espingarda(boneco.mao, arma.localPosition);
        doze.localScale = arma.localScale;
        doze.gameObject.SetActive(false);

        cam = Camera.main;
        if (cam == null)
        {
            GameObject g = new GameObject("Camera");
            g.tag = "MainCamera";
            cam = g.AddComponent<Camera>();
            g.AddComponent<AudioListener>();
        }
        cam.nearClipPlane = 0.08f;
        cam.farClipPlane = 200f;
        Filtro.Ligar(cam);
        alturaCam = transform.position.y;
    }

    // Doze de cano duplo, com coronha e telha de madeira. Tambem aparece na prateleira da fase 3.
    public static Transform Espingarda(Transform pai, Vector3 pos)
    {
        Color aco = Kit.Cor(0x4A4A52), madeira = Kit.Cor(0x6E4425);
        Transform t = Kit.Grupo("Doze", pai, pos);
        for (int s = -1; s <= 1; s += 2)
            Kit.Peca(PrimitiveType.Cylinder, t, new Vector3(s * 0.022f, 0.04f, 0.42f), new Vector3(0.042f, 0.36f, 0.042f), aco)
                .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        Material veio = Pele.Mat("madeira", Kit.Cor(0xB08468));
        Kit.Caixa(t, new Vector3(0f, 0.02f, 0.02f), new Vector3(0.07f, 0.09f, 0.2f), aco);
        Kit.Caixa(t, new Vector3(0f, -0.005f, 0.32f), new Vector3(0.075f, 0.055f, 0.26f), madeira);
        Kit.Caixa(t, new Vector3(0f, -0.07f, -0.06f), new Vector3(0.05f, 0.14f, 0.07f), madeira);
        Kit.Caixa(t, new Vector3(0f, -0.03f, -0.22f), new Vector3(0.05f, 0.11f, 0.32f), madeira).transform.localRotation = Quaternion.Euler(-10f, 0f, 0f);
        if (veio != null)
            foreach (Renderer r in t.GetComponentsInChildren<Renderer>())
                if (r.sharedMaterial == Kit.Mat(madeira)) Encapar(r, veio);
        return t;
    }

    // Troca a cor lisa pela imagem, no tamanho certo para uma peca pequena
    static void Encapar(Renderer r, Material m)
    {
        r.GetComponent<MeshFilter>().sharedMesh = Pele.MalhaCaixa(r.transform.localScale, 0.5f, r.transform.localPosition, true);
        r.sharedMaterial = m;
    }

    public void GanharDoze(int cartuchos)
    {
        TemDoze = true;
        fase.cartuchos += cartuchos;
        TrocarArma(true);
    }

    void TrocarArma(bool paraDoze)
    {
        if (paraDoze == UsandoDoze || (paraDoze && !TemDoze)) return;
        UsandoDoze = paraDoze;
        pistola.gameObject.SetActive(!paraDoze);
        doze.gameObject.SetActive(paraDoze);
        cano.SetParent(paraDoze ? doze : pistola, false);
        cano.localPosition = paraDoze ? new Vector3(0f, 0.04f, 0.8f) : new Vector3(0f, 0.03f, 0.25f);
        proximoTiro = Mathf.Max(proximoTiro, Time.time + 0.25f);
        fase.Tocar(Sons.Recarga, 0.8f);
    }

    bool DozeNaMao { get { return UsandoDoze && doze.gameObject.activeInHierarchy && doze.parent == boneco.mao; } }

    // Pistola, ou nada: a doze volta a acompanhar a mao e os punhos relaxam
    void SoltarDoze(float s)
    {
        boneco.SoltarPunhos(s);
        doze.localRotation = Quaternion.identity;
        doze.localPosition = pistola.localPosition;
        boneco.Dedos(25f, UsandoDoze || pistola.gameObject.activeSelf ? 75f : 25f, s);
    }

    // Doze com as duas maos: a direita no cabo e a esquerda na madeira embaixo do cano.
    // Apontando, a coronha encosta no ombro. Andando, ela fica atravessada no peito, com o cano para cima
    // e a coronha embaixo do antebraco.
    void SegurarDoze(bool apontando, Quaternion mira, float balanco, float suave)
    {
        Quaternion corpoTodo = boneco.raiz.rotation;
        Vector3 frente, cabo;
        if (apontando)
        {
            frente = mira * Vector3.forward;
            cabo = boneco.bracoD.position + frente * 0.33f + mira * new Vector3(-0.05f, -0.01f, 0f);
        }
        else
        {
            frente = corpoTodo * new Vector3(-0.5f, 0.65f - balanco * 0.08f, 0.5f).normalized;
            cabo = boneco.tronco.position + corpoTodo * new Vector3(0.17f + balanco * 0.03f, 0.12f + Mathf.Abs(balanco) * 0.03f, 0.29f);
        }
        Vector3 cima = apontando ? mira * Vector3.up : Vector3.up, lado = corpoTodo * Vector3.right;
        Quaternion giroDaDoze = Quaternion.LookRotation(frente, cima);
        // Cada mao e levada pelo no dos dedos, que fica encostado na madeira do lado de fora
        Transform no = boneco.dedosD != null ? boneco.dedosD : boneco.mao;
        float palmo = boneco.dedosD != null ? boneco.dedosD.localPosition.magnitude : 0f;
        Vector3 dedos = (giroDaDoze * new Vector3(-0.55f, -0.45f, 1f)).normalized;
        Vector3 alvo = cabo + giroDaDoze * (NoDireito - CaboDaDoze) * doze.localScale.x;
        boneco.Alcancar(true, alvo - dedos * palmo, Vector3.down + lado * 0.9f, suave, dedos, giroDaDoze * Vector3.left);
        doze.rotation = Quaternion.Slerp(doze.rotation, giroDaDoze, suave);
        doze.position += no.position - doze.TransformPoint(NoDireito);
        dedos = (doze.rotation * new Vector3(0.75f, 0.05f, 0.55f)).normalized;
        boneco.Alcancar(false, doze.TransformPoint(NoEsquerdo) - dedos * palmo, Vector3.down - lado * 0.8f, suave, dedos, doze.up);
        boneco.Dedos(75f, 75f, suave);
    }
    static readonly Vector3 CaboDaDoze = new Vector3(0f, -0.08f, -0.06f), NoDireito = new Vector3(0.06f, -0.085f, 0.01f), NoEsquerdo = new Vector3(0.04f, -0.078f, 0.33f);

    void MostrarTiro(bool sim)
    {
        clarao.SetActive(sim);
        luzTiro.enabled = sim;
        risco.enabled = sim;
    }

    void Update()
    {
        if (clarao.activeSelf && Time.time > ultimoTiro + 0.045f) MostrarTiro(false);
        if (!fase.Jogando)
        {
            if (fase.NaCena) Encenar();
            else if (Time.timeScale > 0f) boneco.Pernas(passo, 0f, Kit.Suave(8f));
            return;
        }

        Vector2 olhar = Entrada.Olhar * (Entrada.Mirar ? 0.6f : 1f) * Sensibilidade;
        giro += olhar.x;
        inclinacao = Mathf.Clamp(inclinacao - olhar.y, -40f, 65f);
        recuo = Mathf.Lerp(recuo, 0f, Kit.Suave(12f));
        tremor = Mathf.Lerp(tremor, 0f, Kit.Suave(9f));
        mirando = Entrada.Mirar && !NaEscada;
        boneco.Boca(0f, Kit.Suave(22f));

        Mover();
        if (Entrada.Arma == 1) TrocarArma(false);
        else if (Entrada.Arma == 2) TrocarArma(true);
        if (Entrada.Atirar && !fase.CliqueUsa) Atirar();
        Animar();

        float alvo = corpo.isGrounded ? Mathf.Clamp01(vel.magnitude / Correndo) : 1f;
        if (mirando) alvo *= 0.3f;
        Abertura = Mathf.Lerp(Abertura, Mathf.Max(alvo, Time.time < ultimoTiro + 0.1f ? 0.8f : 0f), Kit.Suave(12f));
    }

    // ==================== MOVIMENTO ====================
    void Mover()
    {
        Vector2 a = Entrada.Andar;
        Vector3 p = transform.position;
        if (Entrada.Pular) pediuPulo = Time.time;

        // Escada
        Cenario mapa = fase.cenario;
        bool perto = mapa.temEscada && Mathf.Abs(p.x - mapa.escadaX) < 0.8f && p.z > mapa.escadaZ - 0.95f
                     && p.z < mapa.escadaZ + 0.3f && p.y < mapa.escadaTopo + 0.05f;
        bool noChao = corpo.isGrounded;
        // W sobe quando voce olha para a casa e desce quando olha para fora dela
        float sobe = a.y * (Mathf.Cos(giro * Mathf.PI / 180f) > -0.2f ? 1f : -1f);
        bool pegou = (sobe > 0f && p.y < mapa.escadaTopo - 0.1f) || (sobe < 0f && p.y > 1f);
        if (perto && (pegou || (NaEscada && (!noChao || sobe > 0f))) && Time.time > pediuPulo + 0.35f)
        {
            NaEscada = true;
            vel = Vector3.zero;
            quedaY = 0f;
            float paraCentro = Mathf.Clamp(mapa.escadaX - p.x, -0.2f, 0.2f) * 6f;
            float frente = sobe > 0f ? 2f : sobe < 0f && p.y > mapa.escadaTopo - 0.15f ? -2.5f : 0f;
            corpo.Move(new Vector3(paraCentro, sobe * 3.2f, frente) * Time.deltaTime);
            boneco.raiz.localRotation = Quaternion.Slerp(boneco.raiz.localRotation, Quaternion.identity, Kit.Suave(12f));
            passo += sobe * 3.2f * 2.6f * Time.deltaTime;
            return;
        }
        NaEscada = false;

        // Direcao em relacao a camera
        Quaternion olhando = Quaternion.Euler(0f, giro, 0f);
        Vector3 quer = Vector3.ClampMagnitude(olhando * new Vector3(a.x, 0f, a.y), 1f);

        // Corrida gasta folego
        bool correndo = Entrada.Correr && !cansado && !mirando && quer.magnitude > 0.1f && a.y >= 0f;
        folego = Mathf.Clamp(folego + (correndo ? -1f : 0.8f) * Time.deltaTime, 0f, FolegoTotal);
        if (folego <= 0f) cansado = true;
        if (folego > FolegoTotal * 0.35f) cansado = false;

        // Acelera e freia aos poucos
        float maxima = mirando ? Mirando : correndo ? Correndo : Andando;
        float forca = !noChao ? ControleNoAr : quer.magnitude > 0.1f ? Aceleracao : Freio;
        vel = Vector3.MoveTowards(vel, quer * maxima, forca * Time.deltaTime);

        // Pulo com tolerancia: vale um instante depois de sair do chao e um instante antes de tocar
        if (noChao) { ultimoChao = Time.time; if (quedaY < 0f) quedaY = -2f; }
        else quedaY -= Gravidade * Time.deltaTime;
        if (Time.time - pediuPulo < 0.13f && Time.time - ultimoChao < 0.12f)
        {
            quedaY = ForcaPulo;
            pediuPulo = ultimoChao = -9f;
            fase.Tocar(Sons.Passo, 0.7f);
        }

        float quedaAntes = quedaY;
        CollisionFlags bateu = corpo.Move((vel + Vector3.up * quedaY) * Time.deltaTime);
        if ((bateu & CollisionFlags.Above) != 0 && quedaY > 0f) quedaY = 0f;
        if (!estavaNoChao && corpo.isGrounded && quedaAntes < -3.5f)
        {
            Lasca.Soltar(fase.transform, transform.position + Vector3.up * 0.1f, Kit.Cor(0xA98C62), 7, 1.4f);
            fase.Tocar(Sons.Passo, 1f);
            tremor = Mathf.Max(tremor, 0.25f);
        }
        estavaNoChao = corpo.isGrounded;

        // O corpo vira para onde anda, ou para a mira quando esta atirando
        bool armaEmPe = mirando || Time.time < ultimoTiro + 0.7f;
        Quaternion alvo = boneco.raiz.localRotation;
        if (armaEmPe) alvo = olhando;
        else if (quer.sqrMagnitude > 0.05f) alvo = Quaternion.LookRotation(quer);
        boneco.raiz.localRotation = Quaternion.Slerp(boneco.raiz.localRotation, alvo, Kit.Suave(armaEmPe ? 22f : 13f));
    }

    // ==================== ANIMACAO ====================
    void Animar()
    {
        float s = Kit.Suave(16f), v = new Vector2(vel.x, vel.z).magnitude;

        if (NaEscada)
        {
            float sobe = Mathf.Sin(passo);
            Boneco.Girar(boneco.tronco, 4f, 0f, 0f, s);
            Boneco.Girar(boneco.bracoE, -140f + sobe * 28f, 0f, 0f, s);
            Boneco.Girar(boneco.bracoD, -140f - sobe * 28f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoE, -25f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -25f, 0f, 0f, s);
            Boneco.Girar(boneco.coxaE, -50f - sobe * 25f, 0f, 0f, s);
            Boneco.Girar(boneco.coxaD, -50f + sobe * 25f, 0f, 0f, s);
            Boneco.Girar(boneco.canelaE, 65f + sobe * 15f, 0f, 0f, s);
            Boneco.Girar(boneco.canelaD, 65f - sobe * 15f, 0f, 0f, s);
            SoltarDoze(s);
            return;
        }

        float amp = Mathf.Clamp01(v / Correndo) * 0.95f;
        if (corpo.isGrounded)
        {
            float antes = passo;
            // Andando para tras com a arma em pe, as pernas tambem vao para tras
            float sentido = Vector3.Dot(vel, boneco.raiz.forward) < -0.5f ? -1f : 1f;
            passo += sentido * v * Mathf.Lerp(2.5f, 1.85f, amp) * Time.deltaTime;
            if (v > 0.8f && Mathf.Floor(antes / Mathf.PI) != Mathf.Floor(passo / Mathf.PI))
                fase.Tocar(Sons.Passo, v > 5f ? 0.55f : 0.3f);
            boneco.Pernas(passo, amp, s);
        }
        else boneco.PernasNoAr(s);

        float respira = Mathf.Sin(Time.time * 2.2f), balanco = Mathf.Sin(passo) * amp;
        bool armaEmPe = mirando || Time.time < ultimoTiro + 0.7f;
        if (DozeNaMao)
        {
            // De lado, com o ombro esquerdo na frente, para a mao esquerda alcancar a doze
            if (armaEmPe) Boneco.Girar(boneco.tronco, 5f, 30f, 0f, s);
            else Boneco.Girar(boneco.tronco, 4f + amp * 13f + respira, 10f + balanco * 7f, 0f, s);
            Boneco.Girar(boneco.cabeca, armaEmPe ? inclinacao * 0.5f : -amp * 9f, armaEmPe ? -27f : -10f - balanco * 6f, armaEmPe ? -6f : 0f, s);
            SegurarDoze(armaEmPe, Quaternion.Euler(inclinacao - recuo * 3f, giro, 0f), balanco, Kit.Suave(28f));
            return;
        }
        SoltarDoze(s);
        if (armaEmPe)
        {
            float mira = -90f + inclinacao - recuo * 7f;
            Boneco.Girar(boneco.tronco, 4f, 0f, 0f, s);
            Boneco.Girar(boneco.bracoD, mira - 4f, -18f, 0f, Kit.Suave(28f));
            Boneco.Girar(boneco.antebracoD, 0f, 0f, 0f, s);
            Boneco.Girar(boneco.bracoE, mira + 8f, 36f, 0f, Kit.Suave(28f));
            Boneco.Girar(boneco.antebracoE, -14f, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, inclinacao * 0.5f, 0f, 0f, s);
        }
        else
        {
            Boneco.Girar(boneco.tronco, 3f + amp * 13f + respira, balanco * 9f, 0f, s);
            Boneco.Girar(boneco.bracoE, balanco * 50f, 0f, -7f, s);
            Boneco.Girar(boneco.bracoD, -balanco * 42f - 8f, 0f, 7f, s);
            Boneco.Girar(boneco.antebracoE, -14f - amp * 65f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -20f - amp * 60f, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, -amp * 9f, -balanco * 7f, 0f, s);
        }
    }

    // ==================== CENAS ====================
    public enum Pose { Parado, Apontando, Aplicando, Abraco, Ajoelhado, Deitado }
    public Pose pose;            // usada quando a fase esta em uma cena
    public Transform parceiro;   // para quem ele aponta ou quem ele abraca
    Transform frasco;

    // Poe o jogador em um lugar da cena, virado para um ponto
    public void Posicionar(Vector3 onde, Vector3 olhandoPara, Pose novaPose)
    {
        corpo.enabled = false; // o corpo fisico nao deixa mudar de lugar direto
        transform.position = onde;
        corpo.enabled = true;
        vel = Vector3.zero;
        quedaY = 0f;
        pose = novaPose;
        Vector3 d = olhandoPara - onde;
        d.y = 0f;
        boneco.raiz.localRotation = Quaternion.LookRotation(d.normalized);
        giro = Mathf.Atan2(d.x, d.z) * 180f / Mathf.PI;
        inclinacao = 8f;
    }

    // Ao trocar de cenario, ele chega de costas para a passagem
    public void MeiaVolta()
    {
        giro += 180f;
        inclinacao = 8f;
        vel = Vector3.zero;
        alturaCam = transform.position.y;
        boneco.raiz.localRotation = Quaternion.Euler(0f, giro, 0f);
    }

    public void MostrarArma(bool sim)
    {
        pistola.gameObject.SetActive(sim && !UsandoDoze);
        doze.gameObject.SetActive(sim && UsandoDoze);
        boneco.Dedos(25f, sim ? 75f : 25f, 1f);
    }

    // Clarao e som do tiro da cena, sem gastar bala
    public void DispararNaCena()
    {
        ultimoTiro = Time.time;
        recuo = 2f;
        clarao.SetActive(true);
        luzTiro.enabled = true;
        fase.Tocar(UsandoDoze ? Sons.Doze : Sons.Tiro, 0.6f);
    }

    // A arma sai da mao e fica no chao
    public void LargarArma()
    {
        Transform arma = UsandoDoze ? doze : pistola;
        MostrarTiro(false);
        arma.SetParent(fase.transform, true);
        arma.position = transform.position + boneco.raiz.right * 0.6f + boneco.raiz.forward * 0.25f + Vector3.up * 0.06f;
        arma.rotation = boneco.raiz.rotation * Quaternion.Euler(0f, 60f, 90f);
        boneco.Dedos(25f, 25f, 1f);
        fase.Tocar(Sons.Recarga, 0.7f);
    }

    public void MostrarFrasco(bool sim)
    {
        if (frasco == null)
        {
            frasco = Kit.Grupo("Cura", boneco.mao, new Vector3(0f, 0.06f, 0.02f));
            Kit.Peca(PrimitiveType.Cylinder, frasco, Vector3.zero, new Vector3(0.05f, 0.07f, 0.05f), Kit.Cor(0x6BE08A), false, 1.4f);
            Kit.Peca(PrimitiveType.Cylinder, frasco, new Vector3(0f, 0.08f, 0f), new Vector3(0.03f, 0.02f, 0.03f), Kit.Cor(0xD8D8DC));
        }
        frasco.gameObject.SetActive(sim);
    }

    void Encenar()
    {
        float s = Kit.Suave(9f), respira = Mathf.Sin(Time.time * 2.2f);
        Vector3 frente = boneco.raiz.forward, lado = boneco.raiz.right, aqui = transform.position;
        recuo = Mathf.Lerp(recuo, 0f, Kit.Suave(9f));
        boneco.Boca(fase.cena.BocaDe("ELE"), Kit.Suave(22f));
        if (pose == Pose.Ajoelhado) // maos nos olhos, chorando
        {
            float soluco = Mathf.Max(0f, Mathf.Sin(Time.time * 7f)) * Mathf.Clamp01(Mathf.Sin(Time.time * 1.7f) + 0.6f);
            boneco.Ajoelhar(s);
            Boneco.Girar(boneco.tronco, 22f + soluco * 4f, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, 22f + soluco * 5f, 0f, 0f, s);
            Transform c = boneco.cabeca;
            for (int d = 0; d < 2; d++)
            {
                float x = d == 1 ? 1f : -1f;
                boneco.Alcancar(d == 1, c.position + c.up * 0.06f + c.forward * 0.16f + c.right * x * 0.075f, Vector3.down + lado * x * 0.5f + frente * 0.4f, s, c.up - c.right * x * 0.35f - c.forward * 0.25f);
            }
            return;
        }
        boneco.Pernas(0f, 0f, s);
        if (pose == Pose.Deitado)
        {
            Vector3 f = frente;
            f.y = 0f;
            if (f.sqrMagnitude > 0.05f) boneco.raiz.rotation = Quaternion.LookRotation(f.normalized) * Quaternion.Euler(-88f, 0f, 0f);
            boneco.raiz.localPosition = new Vector3(0f, 0.06f, 0f);
            Boneco.Girar(boneco.tronco, 0f, 0f, 0f, 1f);
            Boneco.Girar(boneco.cabeca, 0f, -24f, 0f, 1f);
            Boneco.Girar(boneco.bracoE, -4f, 0f, -26f, 1f);
            Boneco.Girar(boneco.bracoD, -4f, 0f, 22f, 1f);
            Boneco.Girar(boneco.antebracoE, -10f, 0f, 0f, 1f);
            Boneco.Girar(boneco.antebracoD, -14f, 0f, 0f, 1f);
        }
        else if (pose == Pose.Apontando)
        {
            if (DozeNaMao)
            {
                Boneco.Girar(boneco.tronco, 5f, 30f, 0f, s);
                Boneco.Girar(boneco.cabeca, 6f, -27f, -6f, s);
                SegurarDoze(true, boneco.raiz.rotation * Quaternion.Euler(2f - recuo * 3f, 0f, 0f), 0f, s);
                return;
            }
            float mira = -88f - recuo * 7f;
            Boneco.Girar(boneco.tronco, 4f, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, 6f, 0f, 0f, s);
            Boneco.Girar(boneco.bracoD, mira, -18f, 0f, s);
            Boneco.Girar(boneco.antebracoD, 0f, 0f, 0f, s);
            Boneco.Girar(boneco.bracoE, mira + 8f, 36f, 0f, s);
            Boneco.Girar(boneco.antebracoE, -14f, 0f, 0f, s);
        }
        else if (pose == Pose.Aplicando && parceiro != null) // encosta o frasco nela
        {
            Boneco.Girar(boneco.tronco, 8f, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, 4f, 0f, 0f, s);
            boneco.Alcancar(true, parceiro.position + Vector3.up * 1.36f - frente * 0.2f + lado * 0.14f, Vector3.down + lado, s);
            boneco.Alcancar(false, parceiro.position + Vector3.up * 1.28f - frente * 0.12f - lado * 0.2f, Vector3.down - lado, s);
        }
        else if (pose == Pose.Abraco && parceiro != null)
        {
            Boneco.Girar(boneco.tronco, 5f + respira * 0.6f, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, 12f, -26f, -6f, s);
            Vector3 costas = parceiro.position + frente * 0.12f;
            boneco.Alcancar(false, costas + Vector3.up * 1.08f - lado * 0.16f, Vector3.down - lado * 2f, s, lado);
            boneco.Alcancar(true, costas + Vector3.up * 1.2f + lado * 0.16f, Vector3.down + lado * 2f, s, -lado + Vector3.up * 0.2f);
        }
        else if (DozeNaMao)
        {
            Boneco.Girar(boneco.tronco, 3f + respira, 10f, 0f, s);
            Boneco.Girar(boneco.cabeca, 3f, -10f, 0f, s);
            SegurarDoze(false, boneco.raiz.rotation, 0f, s);
        }
        else
        {
            Boneco.Girar(boneco.tronco, 3f + respira, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, 3f, 0f, 0f, s);
            Boneco.Girar(boneco.bracoE, -4f, 0f, -7f, s);
            Boneco.Girar(boneco.bracoD, -10f, 0f, 7f, s);
            Boneco.Girar(boneco.antebracoE, -14f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -20f, 0f, 0f, s);
        }
    }

    // ==================== TIRO ====================
    struct Ferida
    {
        public readonly Vector3 onde;
        public readonly int forca;
        public Ferida(Vector3 onde, int forca) { this.onde = onde; this.forca = forca; }
    }
    readonly Dictionary<Zumbi, Ferida> feridos = new Dictionary<Zumbi, Ferida>();

    void Atirar()
    {
        if (Time.time < proximoTiro || Time.time < fase.inicioDoControle || NaEscada) return;
        proximoTiro = Time.time + (UsandoDoze ? 0.8f : 0.24f);
        if ((UsandoDoze ? fase.cartuchos : fase.balas) <= 0)
        {
            bool outra = UsandoDoze ? fase.balas > 0 : TemDoze && fase.cartuchos > 0;
            fase.Tocar(Sons.Vazio, 0.8f);
            fase.Avisar(outra ? "Sem munição! Troque de arma com " + (UsandoDoze ? "1" : "2") : "Sem balas! Corra!", 1.5f);
            return;
        }
        if (UsandoDoze) fase.cartuchos--;
        else fase.balas--;
        fase.tiros++;

        // O tiro sai do centro da tela, contando a partir da altura do jogador
        Transform c = cam.transform;
        Vector3 cabeca = transform.position + Vector3.up * 1.6f;
        Vector3 origem = c.position + c.forward * Mathf.Max(0f, Vector3.Dot(cabeca - c.position, c.forward));
        Vector3 fim = origem + c.forward * 60f;
        feridos.Clear();
        int chumbos = UsandoDoze ? 8 : 1; // a doze espalha: de perto derruba qualquer um
        for (int i = 0; i < chumbos; i++)
        {
            Vector2 erro = Random.insideUnitCircle * (UsandoDoze ? 0.075f : Abertura * 0.022f);
            Vector3 dir = (c.forward + c.right * erro.x + c.up * erro.y).normalized;
            RaycastHit hit;
            if (!Physics.Raycast(origem, dir, out hit, 60f, Kit.TudoMenosJogador)) continue;
            if (i == 0) fim = hit.point;
            Zumbi z = hit.collider.GetComponentInParent<Zumbi>();
            if (z == null) Lasca.Soltar(fase.transform, hit.point, Kit.Cor(0xB9A07A), UsandoDoze ? 2 : 6, 1.8f, 0.06f);
            else if (feridos.ContainsKey(z)) feridos[z] = new Ferida(feridos[z].onde, feridos[z].forca + 1);
            else feridos[z] = new Ferida(hit.point, 1);
        }
        if (feridos.Count > 0)
        {
            fase.acertos++;
            UltimoAcerto = Time.time;
            foreach (KeyValuePair<Zumbi, Ferida> f in feridos) f.Key.LevarTiro(f.Value.onde, c.forward, f.Value.forca, UsandoDoze);
        }

        ultimoTiro = Time.time;
        boneco.raiz.localRotation = Quaternion.Euler(0f, giro, 0f);
        MostrarTiro(true);
        risco.SetPosition(0, cano.position);
        risco.SetPosition(1, fim);
        recuo = UsandoDoze ? 4f : 1.6f;
        tremor = Mathf.Max(tremor, UsandoDoze ? 0.8f : 0.35f);
        fase.Tocar(UsandoDoze ? Sons.Doze : Sons.Tiro, 0.6f);
        fase.Barulho(transform.position, UsandoDoze ? 14f : 9f);
    }

    public void Apanhar() { tremor = 1f; }

    // ==================== CAMERA ====================
    void LateUpdate()
    {
        if (cam == null || Time.timeScale == 0f) return;

        if (fase.NoMenu) // passeio lento em volta do mapa
        {
            float a = Time.time * 0.07f + 3.6f;
            Vector3 centro = fase.cenario.centroDoMenu;
            cam.transform.position = centro + new Vector3(Mathf.Cos(a) * 27f, 15f, Mathf.Sin(a) * 27f);
            cam.transform.rotation = Quaternion.LookRotation(centro - cam.transform.position);
            cam.fieldOfView = 55f;
            return;
        }

        if (fase.NaCena)
        {
            cam.transform.position = fase.cena.camera;
            cam.transform.rotation = Quaternion.LookRotation(fase.cena.alvo - fase.cena.camera);
            cam.fieldOfView = fase.cena.abertura;
            return;
        }

        float v = vel.magnitude;
        alturaCam = Mathf.Lerp(alturaCam, transform.position.y, Kit.Suave(14f));
        ombro = Mathf.Lerp(ombro, mirando ? 0.55f : 0.6f, Kit.Suave(12f));
        float querDist = mirando ? 1.9f : 3.8f;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, mirando ? 46f : v > 5.5f ? 68f : 61f, Kit.Suave(10f));

        Quaternion rot = Quaternion.Euler(inclinacao - recuo, giro, 0f);
        Vector3 cabeca = new Vector3(transform.position.x, alturaCam + 1.62f, transform.position.z);
        Vector3 lado = rot * Vector3.right, tras = rot * Vector3.back;

        // Primeiro o ombro, depois a distancia, sem atravessar paredes
        RaycastHit hit;
        float o = ombro;
        if (Physics.SphereCast(cabeca, 0.18f, lado, out hit, ombro, Kit.SoCenario)) o = hit.distance;
        Vector3 eixo = cabeca + lado * o;
        if (Physics.SphereCast(eixo, 0.18f, tras, out hit, querDist, Kit.SoCenario)) querDist = hit.distance;
        distCam = querDist < distCam ? Mathf.Lerp(distCam, querDist, Kit.Suave(30f)) : Mathf.Lerp(distCam, querDist, Kit.Suave(7f));
        if (hit.collider != null) distCam = Mathf.Min(distCam, querDist + 0.1f);

        float t = Time.time * 28f;
        Vector3 treme = new Vector3(Mathf.PerlinNoise(t, 0f) - 0.5f, Mathf.PerlinNoise(0f, t) - 0.5f, 0f) * tremor * 2.4f;
        cam.transform.position = eixo + tras * distCam;
        cam.transform.rotation = rot * Quaternion.Euler(treme.x, treme.y, 0f);
    }
}
