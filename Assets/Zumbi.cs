using UnityEngine;

public class Zumbi : MonoBehaviour
{
    // Azul: resistente, de camiseta azul. So cai com 4 tiros de pistola (na cabeca nao vale por dois) ou 1 de doze.
    public enum Tipo { Comum, Corredor, Azul }

    const float DistanciaQueEnxerga = 11f;
    static readonly float[] Desvios = { 0f, 35f, -35f, 70f, -70f, 105f, -105f };

    Fase fase;
    Tipo tipo;
    Boneco boneco;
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

    public bool Morto { get { return morto; } }
    public bool Irritado { get { return irritado; } }

    public void Criar(Fase f, Vector2 onde, Tipo tipo)
    {
        fase = f;
        this.tipo = tipo;
        jeito = Random.Range(0f, 10f);
        vida = tipo == Tipo.Azul ? 4 : tipo == Tipo.Corredor ? 1 : 2;
        dano = tipo == Tipo.Azul ? 30 : 20;
        velocidade = tipo == Tipo.Azul ? 2.7f : tipo == Tipo.Corredor ? 5.2f : 3.6f;
        proximoGemido = Time.time + Random.Range(1f, 8f);

        gameObject.layer = Kit.CamadaZumbi;
        transform.localPosition = new Vector3(onde.x, 0.1f, onde.y);
        transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
        corpo = gameObject.AddComponent<CharacterController>();
        corpo.height = 1.75f;
        corpo.radius = 0.38f;
        corpo.center = new Vector3(0f, 0.9f, 0f);

        // Vermelhos, como no desenho, com roupa rasgada
        Boneco.Cores c;
        c.pele = Kit.Cor(tipo == Tipo.Corredor ? 0xE0483A : tipo == Tipo.Azul ? 0xA3171F : 0xC92A2A);
        c.camisa = Kit.Cor(tipo == Tipo.Corredor ? 0x6E2430 : tipo == Tipo.Azul ? 0x2450A0 : 0x7D1B22);
        c.calca = Kit.Cor(tipo == Tipo.Azul ? 0x2A2026 : 0x4A1C24);
        c.sapato = Kit.Cor(0x23161A);
        // Cada tipo tem um tom diferente
        Color tom = tipo == Tipo.Corredor ? Kit.Cor(0xFFD9C8) : Color.white;
        Modelo modelo = Modelo.Carregar("Zumbi");
        boneco = modelo != null ? new Boneco(transform, modelo, tom, tipo == Tipo.Azul ? "Zumbi/azul" : null) : new Boneco(transform, c, true);
        if (modelo == null) Enfeitar(tipo, c);

        partes = GetComponentsInChildren<Renderer>();
        originais = new Material[partes.Length];
        for (int i = 0; i < partes.Length; i++) originais[i] = partes[i].sharedMaterial;
    }

    // Detalhes do boneco simples, usado quando nao ha arquivos do modelo
    void Enfeitar(Tipo tipo, Boneco.Cores c)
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
            if (fase.Jogando && dist < 16f) fase.TocarEm(Sons.Gemido, transform.position, 0.6f);
        }

        Vector3 dir;
        float vel;
        const float alcance = 1.35f;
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
            else dir = Desviar(dir);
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
        boneco.Pernas(passo, Mathf.Clamp01(vel / 6f) * 0.95f, s);

        float manca = Mathf.Sin(passo) * Mathf.Clamp01(vel);
        float curva = irritado ? 20f : 12f;
        Boneco.Girar(boneco.tronco, curva + Mathf.Sin(t * 1.3f) * 3f, manca * 10f, manca * 7f, s);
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
        bool cabeca = tipo != Tipo.Azul && onde.y > transform.position.y + 1.4f;
        vida -= tipo == Tipo.Azul && deDoze ? vida : cabeca ? 2 * forca : forca;
        dir.y = 0f;
        empurrao = dir.normalized * (cabeca || forca > 2 ? 7f : 5f);
        golpe = -1f;
        proximoGolpe = Mathf.Max(proximoGolpe, Time.time + 0.3f);
        Piscar(true);
        Lasca.Soltar(fase.transform, onde, Kit.Cor(0x8E1B22), cabeca ? 12 : 7, 2f, 0.07f);
        fase.Tocar(Sons.Acerto, 0.7f);
        if (cabeca) fase.Avisar("Na cabeça!", 0.8f);
        if (vida > 0) return;

        morto = true;
        corpo.enabled = false;
        tombo = dir.normalized;
        chaoDoTombo = Kit.Chao(transform.position);
        fase.MorreuZumbi(transform.position);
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
        if (tempoMorto < 0.55f)
        {
            transform.position += tombo * 1.6f * (1f - t) * Time.deltaTime;
            Vector3 chao = transform.position;
            chao.y = Mathf.Lerp(chao.y, chaoDoTombo + 0.12f, t);
            transform.position = chao;
            // Cai para tras, na direcao do tiro
            Quaternion deitado = Quaternion.LookRotation(-tombo) * Quaternion.Euler(-88f, 0f, 0f);
            transform.rotation = Quaternion.Slerp(transform.rotation, deitado, t * t);
        }
        Boneco.Girar(boneco.tronco, 0f, 0f, 0f, s);
        Boneco.Girar(boneco.bracoE, -150f, 0f, -35f, s);
        Boneco.Girar(boneco.bracoD, -20f, 0f, 45f, s);
        Boneco.Girar(boneco.coxaE, -25f, 0f, -8f, s);
        Boneco.Girar(boneco.canelaE, 45f, 0f, 0f, s);
        if (poca == null) DerramarSangue();
        float r = Mathf.Clamp01(tempoMorto / TempoDaPoca);
        poca.localScale = Vector3.one * (1f - (1f - r) * (1f - r)); // cresce rapido e vai parando
        if (tempoMorto > TempoDaPoca) enabled = false; // o corpo fica no cenario, mas nao gasta mais processamento
    }

    // Manchas embaixo do corpo, na altura do chao daquele lugar
    void DerramarSangue()
    {
        Vector3 p = transform.position + tombo * 0.7f;
        p.y = Kit.Chao(p);
        poca = Kit.Grupo("Sangue", fase.transform, p);
        Material m = Kit.Mat(Kit.Cor(0x4A1013));
        for (int i = 0; i < 4; i++)
        {
            float raio = i == 0 ? 0.62f : Random.Range(0.22f, 0.4f);
            Vector2 d = i == 0 ? Vector2.zero : Random.insideUnitCircle * 0.75f;
            GameObject g = Kit.Forma(Pele.Disco(), poca, new Vector3(d.x, 0.012f + i * 0.002f, d.y), new Vector3(raio, 1f, raio * Random.Range(0.65f, 1f)), Color.white);
            g.GetComponent<Renderer>().sharedMaterial = m;
        }
    }
}
