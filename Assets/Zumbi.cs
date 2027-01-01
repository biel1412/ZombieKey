using System.Collections.Generic;
using UnityEngine;

public class Zumbi : MonoBehaviour
{
    // Azul: resistente, de camiseta azul. So cai com 4 tiros de pistola (na cabeca nao vale por dois) ou 1 de doze.
    // Gemeos: dois azuis unidos pelo corpo, com 4 bracos e 4 pernas. So caem com 8 tiros.
    // Aberracao: nove azuis em uma massa de carne que pulsa. So cai com 30 tiros, e segue o jogador de um cenario para o outro.
    // Nos dois, a cabeca nao vale mais, e cada tiro de doze conta como dois.
    public enum Tipo { Comum, Corredor, Azul, Gemeos, Aberracao }
    public const int VidaDosGemeos = 8, VidaDaAberracao = 30;

    const float DistanciaQueEnxerga = 11f;
    static readonly float[] Desvios = { 0f, 35f, -35f, 70f, -70f, 105f, -105f };

    Fase fase;
    Tipo tipo;
    // Os corpos desta criatura. Os comuns tem um so.
    class Corpo
    {
        public Boneco boneco;
        public float jeito;   // atraso, para os corpos nao se mexerem iguais
        public float inclina; // tronco para o lado, em graus
        public bool preso;    // sai da massa pela cintura, sem pisar no chao
    }
    readonly List<Corpo> corpos = new List<Corpo>();
    Boneco boneco;            // o primeiro deles
    Carne carne;
    CharacterController corpo;
    Renderer[] partes;
    Material[] originais;

    int vida, dano;
    float velocidade;
    bool irritado, morto, piscando;
    float fimPisca, golpe = -1f, proximoGolpe, trocarDirecao, proximoGemido, tempoMorto, passo, jeito;
    Vector3 passeio, empurrao, tombo;
    Transform poca;
    const float TempoDaPoca = 4f;
    bool escala;                          // passa por cima de muretas e sobe escadas (modo survive)
    float maisPerto = 999f, horaMaisPerto, chaoDoTombo;
    float alcance = 1.35f, largura = 0.38f, proximaBatida;
    // Caminho atras do jogador, pelas pegadas dele
    int pegada;
    float olharDeNovo, horaDoPasso, apertado;
    bool reto;
    Vector3 ultimoPasso;

    public bool Morto { get { return morto; } }
    public bool Irritado { get { return irritado; } }
    public bool Chefe { get { return tipo == Tipo.Gemeos || tipo == Tipo.Aberracao; } }
    public string NomeDoChefe { get { return tipo == Tipo.Gemeos ? "Os unidos" : "A aberração"; } }
    public int Vida { get { return Mathf.Max(0, vida); } set { vida = value; } }
    public int VidaTotal { get { return tipo == Tipo.Gemeos ? VidaDosGemeos : tipo == Tipo.Aberracao ? VidaDaAberracao : 2; } }

    public void Criar(Fase f, Vector2 onde, Tipo tipo, float alto = 0f)
    {
        fase = f;
        this.tipo = tipo;
        jeito = Random.Range(0f, 10f);
        vida = tipo == Tipo.Azul ? 4 : tipo == Tipo.Corredor ? 1 : 2;
        dano = tipo == Tipo.Azul ? 30 : 20;
        velocidade = tipo == Tipo.Azul ? 2.7f : tipo == Tipo.Corredor ? 5.2f : 3.6f;
        if (tipo == Tipo.Gemeos) { vida = VidaDosGemeos; dano = 30; velocidade = 3.1f; alcance = 1.6f; largura = 0.5f; }
        if (tipo == Tipo.Aberracao) { vida = VidaDaAberracao; dano = 40; velocidade = 4.2f; alcance = 2.1f; largura = 0.62f; }
        proximoGemido = Time.time + Random.Range(1f, 8f);

        gameObject.layer = Kit.CamadaZumbi;
        transform.localPosition = new Vector3(onde.x, alto + 0.1f, onde.y);
        transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        corpo = gameObject.AddComponent<CharacterController>();
        corpo.height = tipo == Tipo.Aberracao ? 2.5f : 1.75f;
        corpo.radius = largura;
        corpo.center = new Vector3(0f, corpo.height / 2f + 0.025f, 0f);

        // Vermelhos, como no desenho, com roupa rasgada. As criaturas unidas sao feitas de azuis.
        bool azul = tipo == Tipo.Azul || Chefe;
        Boneco.Cores c;
        c.pele = Kit.Cor(tipo == Tipo.Corredor ? 0xE0483A : tipo == Tipo.Azul ? 0xA3171F : 0xC92A2A);
        c.camisa = Kit.Cor(tipo == Tipo.Corredor ? 0x6E2430 : tipo == Tipo.Azul ? 0x2450A0 : 0x7D1B22);
        c.calca = Kit.Cor(tipo == Tipo.Azul ? 0x2A2026 : 0x4A1C24);
        c.sapato = Kit.Cor(0x23161A);
        // Cada tipo tem um tom diferente
        Color tom = tipo == Tipo.Corredor ? Kit.Cor(0xFFD9C8) : Color.white;
        Modelo modelo = Modelo.Carregar("Zumbi");
        System.Func<Transform, Boneco> novo = pai =>
        {
            Boneco b = modelo != null ? new Boneco(pai, modelo, tom, azul ? "Zumbi/azul" : null) : new Boneco(pai, c, true);
            if (modelo == null) Enfeitar(b, tipo, c);
            return b;
        };
        if (tipo == Tipo.Gemeos) MontarGemeos(novo);
        else if (tipo == Tipo.Aberracao) MontarAberracao(novo, modelo);
        else corpos.Add(new Corpo { boneco = novo(transform) });
        boneco = corpos[0].boneco;

        partes = GetComponentsInChildren<Renderer>();
        originais = new Material[partes.Length];
        for (int i = 0; i < partes.Length; i++) originais[i] = partes[i].sharedMaterial;
    }

    // ---------- CRIATURAS DE CORPOS UNIDOS ----------
    // Dois corpos que dividem metade do tronco, cada um virado um pouco para o seu lado
    void MontarGemeos(System.Func<Transform, Boneco> novo)
    {
        carne = new Carne(fase);
        for (int s = -1; s <= 1; s += 2)
        {
            Transform t = Kit.Grupo("Metade", transform, new Vector3(s * 0.215f, 0f, s * 0.05f));
            t.localRotation = Quaternion.Euler(0f, s * 13f, s * 5.5f);
            corpos.Add(new Corpo { boneco = novo(t), jeito = s * 1.7f, inclina = s * -12f });
        }
        // A emenda: carne viva da cintura ate os ombros
        carne.Por(transform, new Vector3(0f, 1.3f, 0.075f), new Vector3(0.17f, 0.36f, 0.2f));
        carne.Por(transform, new Vector3(0.015f, 1.06f, 0.06f), new Vector3(0.14f, 0.34f, 0.19f));
        carne.Por(transform, new Vector3(-0.01f, 1.2f, -0.07f), new Vector3(0.16f, 0.5f, 0.17f));
        carne.Por(transform, new Vector3(0f, 1.46f, 0f), new Vector3(0.16f, 0.14f, 0.17f));
    }

    // Nove corpos: quatro carregam a massa, tres saem dos lados e dois de cima. Entre eles, mais rostos.
    void MontarAberracao(System.Func<Transform, Boneco> novo, Modelo modelo)
    {
        carne = new Carne(fase);
        float[] giros = { 24f, -28f, 128f, -132f };
        for (int i = 0; i < 4; i++)
        {
            Quaternion g = Quaternion.Euler(0f, giros[i], 0f);
            Transform t = Kit.Grupo("Carregador", transform, g * new Vector3(0f, 0f, 0.42f));
            t.localRotation = g * Quaternion.Euler(8f, 0f, 0f);
            corpos.Add(new Corpo { boneco = novo(t), jeito = i * 1.3f });
        }
        // giro, quanto deita para fora, altura da cintura
        Vector3[] presos = { new Vector3(78f, 62f, 1.35f), new Vector3(-82f, 56f, 1.5f), new Vector3(178f, 50f, 1.5f), new Vector3(30f, 30f, 1.72f), new Vector3(-36f, 22f, 1.78f) };
        for (int i = 0; i < presos.Length; i++)
        {
            Quaternion g = Quaternion.Euler(0f, presos[i].x, 0f);
            Transform cintura = Kit.Grupo("Preso", transform, g * new Vector3(0f, 0f, i < 3 ? 0.3f : 0.16f) + Vector3.up * presos[i].z);
            cintura.localRotation = g * Quaternion.Euler(presos[i].y, 0f, 0f);
            Transform t = Kit.Grupo("Corpo", cintura, new Vector3(0f, -0.95f, 0f));
            corpos.Add(new Corpo { boneco = novo(t), jeito = 5f + i * 2.1f, preso = true });
        }
        carne.Por(transform, new Vector3(0f, 1.25f, 0f), new Vector3(1.15f, 1.05f, 1.1f));
        carne.Por(transform, new Vector3(0.28f, 1.62f, 0.05f), new Vector3(0.78f, 0.7f, 0.76f));
        carne.Por(transform, new Vector3(-0.3f, 1.55f, -0.1f), new Vector3(0.8f, 0.76f, 0.8f));
        carne.Por(transform, new Vector3(0.05f, 0.85f, 0.14f), new Vector3(0.74f, 0.6f, 0.7f));
        carne.Por(transform, new Vector3(-0.05f, 1.5f, 0.36f), new Vector3(0.56f, 0.5f, 0.42f));
        carne.Por(transform, new Vector3(0.1f, 1.3f, -0.45f), new Vector3(0.6f, 0.66f, 0.5f));
        if (modelo == null) return;
        Material pele = modelo.Pele(Color.white, "Zumbi/azul");
        // giro, inclinacao, altura: presos na frente, nos lados e atras
        Vector3[] rostos = { new Vector3(-4f, 4f, 1.34f), new Vector3(34f, -12f, 1.02f), new Vector3(-48f, 10f, 1.12f), new Vector3(100f, 0f, 1f), new Vector3(-150f, -8f, 1.3f), new Vector3(150f, 6f, 1.08f),
                               new Vector3(4f, -20f, 1.72f), new Vector3(68f, -24f, 1.66f), new Vector3(-96f, -18f, 1.74f), new Vector3(176f, -22f, 1.7f), new Vector3(-60f, 0f, 1.52f) };
        for (int i = 0; i < rostos.Length; i++)
        {
            Quaternion g = Quaternion.Euler(0f, rostos[i].x, 0f);
            carne.Rosto(transform, g * new Vector3(0f, 0f, rostos[i].z > 1.6f ? 0.44f : 0.55f) + Vector3.up * rostos[i].z, g * Quaternion.Euler(rostos[i].y, 0f, i * 47f % 50f - 25f), 1.12f, modelo, pele);
        }
    }

    // Detalhes do boneco simples, usado quando nao ha arquivos do modelo
    static void Enfeitar(Boneco boneco, Tipo tipo, Boneco.Cores c)
    {
        Color osso = Kit.Cor(0xE8DCC0), escuro = Kit.Cor(0x2A0A0E);
        for (int s = -1; s <= 1; s += 2)
        {
            float o = s < 0 ? 0.075f : 0.055f; // um olho maior que o outro
            Kit.Peca(PrimitiveType.Sphere, boneco.cabeca, new Vector3(s * 0.07f, 0.17f, 0.135f), new Vector3(0.1f, 0.095f, 0.06f), escuro);
            Kit.Peca(PrimitiveType.Sphere, boneco.cabeca, new Vector3(s * 0.07f, 0.17f, 0.158f), Vector3.one * o, Kit.Cor(0xFFE45C), false, 1.8f);
        }
        Kit.Caixa(boneco.cabeca, new Vector3(0f, 0.045f, 0.13f), new Vector3(0.15f, 0.07f, 0.06f), escuro);
        for (int i = 0; i < 4; i++)
            Kit.Caixa(boneco.cabeca, new Vector3(-0.05f + i * 0.034f, i % 2 == 0 ? 0.07f : 0.025f, 0.162f), new Vector3(0.018f, 0.03f, 0.012f), osso);
        for (int i = 0; i < 5; i++) // barra da camisa rasgada
        {
            GameObject trapo = Kit.Caixa(boneco.quadril, new Vector3(-0.15f + i * 0.075f, -0.05f - (i * 37 % 5) * 0.015f, 0.125f),
                                         new Vector3(0.07f, 0.16f, 0.02f), c.camisa);
            trapo.transform.localRotation = Quaternion.Euler(0f, 0f, (i * 53 % 30) - 15f);
        }
        for (int i = 0; i < 3; i++) // costelas aparecendo
            Kit.Caixa(boneco.tronco, new Vector3(0.09f, 0.2f + i * 0.055f, 0.128f), new Vector3(0.13f, 0.022f, 0.03f), osso);
        if (tipo == Tipo.Corredor)
            for (int i = 0; i < 5; i++) // cabelo espetado
                Kit.Forma(Kit.Pinheiro(), boneco.cabeca, new Vector3(0f, 0.28f - Mathf.Abs(i - 2) * 0.01f, 0.1f - i * 0.055f), new Vector3(0.09f, 0.15f, 0.09f), escuro);
    }

    void Update()
    {
        if (piscando && Time.time > fimPisca) Piscar(false);
        if (morto) { Cair(); return; }
        if (carne != null) Pulsar();
        if (fase.Acabou) { Animar(0f); return; }

        Vector3 ate = fase.jogador.transform.position - transform.position;
        float altura = Mathf.Abs(ate.y);
        ate.y = 0f;
        float dist = ate.magnitude;
        if (dist < maisPerto - 1f || dist < 5f) { maisPerto = dist; horaMaisPerto = Time.time; }
        if (!irritado && fase.Jogando && dist < DistanciaQueEnxerga && altura < 2.5f && Enxerga()) Acordar();

        if (Time.time > proximoGemido)
        {
            proximoGemido = Time.time + Random.Range(4f, 10f);
            if (fase.Jogando && dist < (Chefe ? 24f : 16f)) fase.TocarEm(Chefe ? Sons.Rugido : Sons.Gemido, transform.position, 0.6f);
        }

        Vector3 dir;
        float vel;
        if (golpe >= 0f) // preparando o golpe: da tempo de escapar
        {
            dir = ate.normalized;
            vel = 0f;
            float antes = golpe;
            golpe += Time.deltaTime;
            if (antes < 0.42f && golpe >= 0.42f && dist < alcance + 0.35f && altura < 1.5f && Alcanca()) fase.Machucar(dano);
            if (golpe > 0.8f) { golpe = -1f; proximoGolpe = Time.time + 0.5f; }
        }
        else if (irritado)
        {
            dir = ate.normalized;
            vel = velocidade;
            if (dist < alcance && Alcanca())
            {
                vel = 0f;
                if (altura < 1.5f && Time.time > proximoGolpe) golpe = 0f;
            }
            else dir = Chefe ? Perseguir(dir) : Desviar(dir);
        }
        else if (Chefe) // espera parado, de frente para o jogador
        {
            dir = ate.normalized;
            vel = 0f;
        }
        else
        {
            if (Time.time > trocarDirecao)
            {
                trocarDirecao = Time.time + Random.Range(2f, 5f);
                passeio = Random.value < 0.35f ? Vector3.zero : Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
            }
            vel = passeio == Vector3.zero ? 0f : 0.9f;
            dir = vel > 0f ? Desviar(passeio) : Vector3.zero;
        }

        if (dir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Kit.Suave(irritado ? 9f : 4f));
        // Passo arrastado: a velocidade sobe e desce a cada passada
        float arrasto = irritado && velocidade > 5f ? 1f : 0.8f + 0.35f * Mathf.Abs(Mathf.Sin(passo));
        corpo.SimpleMove(dir * vel * arrasto + empurrao);
        empurrao = Vector3.Lerp(empurrao, Vector3.zero, Kit.Suave(8f));
        Animar(vel);
    }

    void Animar(float vel)
    {
        float s = Kit.Suave(12f), t = Time.time + jeito;
        passo += vel * 2.3f * Time.deltaTime;
        foreach (Corpo c in corpos) Animar(c, vel, s, t + c.jeito);
    }

    void Animar(Corpo c, float vel, float s, float t)
    {
        Boneco boneco = c.boneco;
        float passo = this.passo + c.jeito;
        if (!c.preso) boneco.Pernas(passo, Mathf.Clamp01(vel / 6f) * 0.95f, s);
        else // pernas encolhidas dentro da massa
        {
            Boneco.Girar(boneco.coxaE, -112f, 0f, 0f, s);
            Boneco.Girar(boneco.coxaD, -104f, 0f, 0f, s);
            Boneco.Girar(boneco.canelaE, 138f, 0f, 0f, s);
            Boneco.Girar(boneco.canelaD, 132f, 0f, 0f, s);
        }

        float manca = Mathf.Sin(passo) * Mathf.Clamp01(vel);
        float curva = irritado ? 20f : 12f;
        Boneco.Girar(boneco.tronco, curva + Mathf.Sin(t * 1.3f) * 3f, manca * 10f, manca * 7f + c.inclina, s);
        Boneco.Girar(boneco.cabeca, -curva * 0.7f, Mathf.Sin(t * 0.8f) * 12f, 12f + Mathf.Sin(t * 1.7f) * 6f, s);

        if (golpe >= 0f)
        {
            float g = golpe < 0.36f ? -165f : -45f; // levanta os bracos e desce
            Boneco.Girar(boneco.bracoE, g - curva, 12f, 0f, Kit.Suave(20f));
            Boneco.Girar(boneco.bracoD, g - curva, -12f, 0f, Kit.Suave(20f));
            Boneco.Girar(boneco.antebracoE, -20f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -20f, 0f, 0f, s);
        }
        else if (irritado) // bracos esticados para o jogador
        {
            Boneco.Girar(boneco.bracoE, -92f - curva + Mathf.Sin(t * 5f) * 9f, 6f, 0f, s);
            Boneco.Girar(boneco.bracoD, -78f - curva + Mathf.Sin(t * 4.3f) * 9f, -6f, 0f, s);
            Boneco.Girar(boneco.antebracoE, -12f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -24f, 0f, 0f, s);
        }
        else
        {
            Boneco.Girar(boneco.bracoE, -18f + manca * 14f, 0f, -5f, s);
            Boneco.Girar(boneco.bracoD, -30f - manca * 14f, 0f, 5f, s);
            Boneco.Girar(boneco.antebracoE, -16f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -40f, 0f, 0f, s);
        }
    }

    void Pulsar()
    {
        bool grande = tipo == Tipo.Aberracao;
        carne.Pulsar(grande ? 0.11f : 0.16f, grande ? 3 : 1);
        if (!grande || Time.time < proximaBatida) return;
        proximaBatida = Time.time + 1.15f;
        if (fase.Jogando) fase.TocarEm(Sons.Coracao, transform.position, 0.8f);
    }

    // Vai direto se o caminho esta livre. Se nao, anda por onde o jogador passou, e assim atravessa portas e comodos.
    Vector3 Perseguir(Vector3 direto)
    {
        List<Vector3> rastro = fase.rastro;
        Vector3 aqui = transform.position;
        if (Time.time > olharDeNovo)
        {
            olharDeNovo = Time.time + 0.2f;
            reto = Livre(fase.jogador.transform.position);
            for (int i = rastro.Count - 1; i > pegada && !reto; i--)
                if (Livre(rastro[i])) { pegada = i; break; }
            // Preso em um canto: se espreme por um instante
            if (Time.time > horaDoPasso + 1f)
            {
                if ((aqui - ultimoPasso).magnitude < 0.5f) apertado = Time.time + 1.5f;
                ultimoPasso = aqui;
                horaDoPasso = Time.time;
            }
            corpo.radius = Time.time < apertado ? 0.3f : largura;
        }
        if (reto || pegada >= rastro.Count) return direto;
        Vector3 d = rastro[pegada] - aqui;
        d.y = 0f;
        if (d.magnitude < 0.5f && pegada < rastro.Count - 1) pegada++;
        return d.sqrMagnitude < 0.01f ? direto : d.normalized;
    }

    bool Livre(Vector3 ponto)
    {
        Vector3 de = transform.position + Vector3.up * 1.1f, ate = ponto + Vector3.up * 1.1f - de;
        RaycastHit hit;
        return ate.magnitude < 28f && !Physics.Linecast(de, de + ate, Kit.SoCenario) && !Physics.SphereCast(de, 0.4f, ate, out hit, ate.magnitude, Kit.SoCenario);
    }

    // Porta fechada, vidro ou parede no meio: o golpe nao passa
    bool Alcanca()
    {
        Vector3 peito = Vector3.up * 1.3f;
        return !Physics.Linecast(transform.position + peito, fase.jogador.transform.position + peito, Kit.SoCenario);
    }

    bool Enxerga()
    {
        Vector3 olho = Vector3.up * 1.5f;
        return !Physics.Linecast(transform.position + olho, fase.jogador.transform.position + olho, Kit.SoCenario);
    }

    Vector3 Desviar(Vector3 querIr)
    {
        foreach (float d in Desvios)
        {
            Vector3 dir = Quaternion.Euler(0f, d, 0f) * querIr;
            RaycastHit hit;
            if (!Physics.SphereCast(transform.position + Vector3.up * (escala ? 1.35f : 0.8f), 0.35f, dir, out hit, 1.3f, Kit.TudoMenosJogador)) return dir;
        }
        return -querIr;
    }

    // ---------- MODO SURVIVE ----------
    // Ja entra atras do jogador, e sobe na fonte, na piscina e na escada para nao sobrar lugar seguro
    public void Cacar()
    {
        escala = true;
        corpo.stepOffset = 0.9f;
        horaMaisPerto = Time.time;
        Acordar();
    }

    // Faz tempo que nao consegue chegar mais perto do jogador
    public bool SemChegarPerto { get { return !morto && Time.time > horaMaisPerto + 7f; } }

    public void Mudar(Vector2 onde)
    {
        corpo.enabled = false; // o CharacterController desfaz mudancas de lugar enquanto esta ligado
        transform.position = new Vector3(onde.x, 0.1f, onde.y);
        corpo.enabled = true;
        maisPerto = 999f;
        horaMaisPerto = Time.time;
        golpe = -1f;
    }

    // Tira o corpo e o sangue do cenario
    public void Sumir()
    {
        if (poca != null) Destroy(poca.gameObject);
        Destroy(gameObject);
    }

    // Para as cenas: anda devagar
    public void Arrastar(float rapidez) { velocidade = rapidez; }

    public void Acordar()
    {
        if (irritado || morto) return;
        irritado = true;
        fase.TocarEm(Sons.Gemido, transform.position, 1f);
    }

    public void LevarTiro(Vector3 onde, Vector3 dir, int forca, bool deDoze)
    {
        if (morto) return;
        irritado = true;
        bool cabeca = tipo != Tipo.Azul && !Chefe && onde.y > transform.position.y + 1.4f;
        vida -= Chefe ? (deDoze ? 2 : 1) : tipo == Tipo.Azul && deDoze ? vida : cabeca ? 2 * forca : forca;
        dir.y = 0f;
        empurrao = dir.normalized * (tipo == Tipo.Aberracao ? 0.8f : Chefe ? 2.5f : cabeca || forca > 2 ? 7f : 5f);
        if (tipo != Tipo.Aberracao) // a aberracao nao para por causa de um tiro
        {
            golpe = -1f;
            proximoGolpe = Mathf.Max(proximoGolpe, Time.time + 0.3f);
        }
        Piscar(true);
        Lasca.Soltar(fase.transform, onde, Kit.Cor(0x8E1B22), cabeca ? 12 : 7, 2f, 0.07f);
        fase.Tocar(Sons.Acerto, 0.7f);
        if (cabeca) fase.Avisar("Na cabeça!", 0.8f);
        if (vida > 0) return;

        morto = true;
        corpo.enabled = false;
        tombo = dir.normalized;
        chaoDoTombo = Kit.Chao(transform.position);
        if (Chefe) fase.TocarEm(Sons.Rugido, transform.position, 1f);
        fase.MorreuZumbi(transform.position);
        if (Chefe) fase.Premiar(transform.position, tipo == Tipo.Aberracao);
    }

    void Piscar(bool sim)
    {
        piscando = sim;
        fimPisca = Time.time + 0.07f;
        Material claro = Kit.Mat(Kit.Cor(0xFFF0E0), 0.8f);
        for (int i = 0; i < partes.Length; i++) partes[i].sharedMaterial = sim ? claro : originais[i];
    }

    void Cair()
    {
        tempoMorto += Time.deltaTime;
        float t = Mathf.Clamp01(tempoMorto / 0.55f), s = Kit.Suave(10f);
        if (tipo == Tipo.Aberracao) Desabar();
        else if (tempoMorto < 0.55f)
        {
            transform.position += tombo * 1.6f * (1f - t) * Time.deltaTime;
            Vector3 chao = transform.position;
            chao.y = Mathf.Lerp(chao.y, chaoDoTombo + 0.12f, t);
            transform.position = chao;
            // Cai para tras, na direcao do tiro
            Quaternion deitado = Quaternion.LookRotation(-tombo) * Quaternion.Euler(-88f, 0f, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, deitado, t * t);
        }
        foreach (Corpo c in corpos)
        {
            Boneco.Girar(c.boneco.tronco, c.preso ? 35f : 0f, 0f, 0f, s);
            Boneco.Girar(c.boneco.bracoE, c.preso ? -40f : -150f, 0f, -35f, s);
            Boneco.Girar(c.boneco.bracoD, -20f, 0f, 45f, s);
            if (c.preso) continue;
            Boneco.Girar(c.boneco.coxaE, -25f, 0f, -8f, s);
            Boneco.Girar(c.boneco.canelaE, 45f, 0f, 0f, s);
        }
        if (poca == null) DerramarSangue();
        float r = Mathf.Clamp01(tempoMorto / TempoDaPoca);
        poca.localScale = Vector3.one * (1f - (1f - r) * (1f - r)); // cresce rapido e vai parando
        if (tempoMorto > TempoDaPoca) enabled = false; // o corpo fica no cenario, mas nao gasta mais processamento
    }

    // A massa murcha e desce, e os corpos que a carregavam caem para os lados
    void Desabar()
    {
        float t = Mathf.Clamp01(tempoMorto / 1.4f);
        t *= t;
        Vector3 p = transform.position;
        p.y = Mathf.Lerp(p.y, chaoDoTombo, Kit.Suave(6f));
        transform.position = p;
        transform.localScale = new Vector3(1f + 0.18f * t, 1f - 0.5f * t, 1f + 0.18f * t);
        for (int i = 0; i < 4; i++)
        {
            Transform c = corpos[i].boneco.raiz;
            c.localRotation = Quaternion.Euler(68f * t, 0f, 0f);
        }
        carne.Pulsar(0.11f * (1f - t), t < 1f ? 4 : 0);
    }

    // Manchas embaixo do corpo, na altura do chao daquele lugar
    void DerramarSangue()
    {
        Vector3 p = transform.position + tombo * 0.7f;
        p.y = Kit.Chao(p);
        poca = Kit.Grupo("Sangue", fase.transform, p);
        Material m = Kit.Mat(Kit.Cor(0x4A1013));
        float tam = tipo == Tipo.Aberracao ? 2.6f : Chefe ? 1.5f : 1f;
        for (int i = 0; i < (Chefe ? 8 : 4); i++)
        {
            float raio = i == 0 ? 0.62f : Random.Range(0.22f, 0.4f);
            Vector2 d = i == 0 ? Vector2.zero : Random.insideUnitCircle * 0.75f;
            GameObject g = Kit.Forma(Pele.Disco(), poca, new Vector3(d.x * tam, 0.012f + i * 0.002f, d.y * tam), new Vector3(raio * tam, 1f, raio * tam * Random.Range(0.65f, 1f)), Color.white);
            g.GetComponent<Renderer>().sharedMaterial = m;
        }
    }
}
