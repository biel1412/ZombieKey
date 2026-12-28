using UnityEngine;

// FASE 5: o reencontro. Ele volta pela floresta da fase 1 ate a largada, onde deixou a amada.
// O caminho tem 4 zumbis azuis e 7 vermelhos. Quando todos caem e ele chega nela, comeca a cena final:
//   com a cura: ela volta ao normal, os dois se abracam e a camera sobe para o ceu
//   sem a cura (ou se ele escolher): ele a mata e decide entre se matar e se render
public class Fase5 : Fase
{
    const int UltimosQueAtacam = 4; // quando sobram poucos, eles vem ate o jogador
    const float DistanciaDoEncontro = 5f;

    public override int Numero { get { return 5; } }
    public override string Nome { get { return "o reencontro"; } }
    public override int BalasIniciais { get { return 15; } } // so vale quando a fase e aberta direto pelo menu
    protected override bool ContinuaDaAnterior { get { return true; } }
    protected override bool SaiPelaPorta { get { return false; } }
    protected override string AvisoInicial { get { return "Volte até a fogueira. Ela está esperando"; } }
    protected override Cenario CriarCenario() { return new Cenario1(transform); }

    // ---------- ABERTA DIRETO PELO MENU ----------
    static Premio premioDoMenu = Premio.Doze;
    public override string OpcaoDoMenu { get { return "Com " + (premio == Premio.Cura ? "a cura" : "a doze") + ". Aperte 5 para trocar"; } }
    protected override void TrocarOpcaoDoMenu() { premioDoMenu = premio == Premio.Cura ? Premio.Doze : Premio.Cura; }
    protected override void ComecarDoMenu()
    {
        premio = premioDoMenu;
        if (premio == Premio.Doze) cartuchos = Fase3.CartuchosDaDoze;
    }

    protected override bool TemVolta { get { return true; } }
    protected override string TextoDaVolta { get { return "Voltar para a praça"; } }

    // ---------- MAPA (x = esquerda/direita, y = frente/fundo) ----------
    static readonly Vector2[] nenhuma = new Vector2[0];
    static readonly Vector2[] zumbisNoMapa =
    {
        // Azuis
        new Vector2(-11.5f, -1f), new Vector2(-4f, -12.5f), new Vector2(9.5f, -7f), new Vector2(10f, 4f),
        // Vermelhos
        new Vector2(-17f, -2f), new Vector2(-7.5f, 2.6f), new Vector2(-14f, -10f), new Vector2(1f, -10.5f),
        new Vector2(6f, -13.5f), new Vector2(13f, -2.4f), new Vector2(8f, -1f)
    };
    static readonly Zumbi.Tipo[] tipos =
    {
        Zumbi.Tipo.Azul, Zumbi.Tipo.Azul, Zumbi.Tipo.Azul, Zumbi.Tipo.Azul,
        Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum, Zumbi.Tipo.Comum,
        Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum, Zumbi.Tipo.Comum
    };
    // 12 caixas. As tres primeiras ficam perto da saida, para quem chega quase sem municao
    static readonly Vector2[] caixas =
    {
        new Vector2(-16.6f, 12.2f), new Vector2(-11f, 12.2f), new Vector2(-8.6f, 11.4f),
        new Vector2(-18.4f, 9.5f), new Vector2(-7f, 8f), new Vector2(-16f, -6.5f), new Vector2(-9f, -13.6f), new Vector2(-4f, -7f),
        new Vector2(2f, -14.4f), new Vector2(14.4f, -12.6f), new Vector2(13.8f, 2.6f), new Vector2(6.4f, 3f)
    };
    static readonly Vector2[] kits = { new Vector2(-17.8f, 11f), new Vector2(-18.4f, -4.6f), new Vector2(7.4f, -10.4f) };

    protected override Vector2 InicioJogador { get { return new Vector2(-14f, 12f); } } // na frente da porta vermelha
    protected override Vector2[] PosChaves { get { return nenhuma; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }
    protected override Vector2[] CaixasDeBalas { get { return caixas; } }
    protected override int BalasPorCaixa { get { return premio == Premio.Cura ? 10 : 8; } } // quem tem a cura so tem a pistola
    protected override Vector2[] KitsDeVida { get { return kits; } }
    public override string Bolsa { get { return premio == Premio.Cura ? "A cura" : premio == Premio.Doze ? "A doze" : ""; } }

    // ---------- ATE CHEGAR NELA ----------
    static readonly Vector3 DaqueleLado = Fase1.LugarDela, DesteLado = Fase1.LugarDele;
    Amada amada;

    protected override void AoMontar() { amada = Amada.Criar(transform, DaqueleLado, new Vector3(16f, 0f, 17f), Amada.Pose.Zumbi); }

    protected override void AoMorrerZumbi()
    {
        int faltam = TotalZumbis - mortos;
        if (faltam == 0) { Avisar("O caminho está livre. Vá até ela", 4f); return; }
        Avisar(faltam == 1 ? "Falta 1 zumbi!" : "Faltam " + faltam + " zumbis", 1.5f);
        if (faltam <= UltimosQueAtacam) AcordarTodos();
    }

    protected override void AoJogar()
    {
        if (mortos < TotalZumbis) SocorrerSemMunicao();
        if (Vector3.Distance(jogador.transform.position, DaqueleLado) > DistanciaDoEncontro) return;
        if (mortos >= TotalZumbis) Encontro();
        else if (Time.time > fimDoAviso) Avisar("Ainda tem zumbis por perto. Acabe com eles primeiro", 1.5f);
    }

    // ---------- O ENCONTRO ----------
    void Encontro()
    {
        ComecarCena();
        amada.SemColisao();
        jogador.Posicionar(DesteLado, DaqueleLado, Jogador.Pose.Parado);
        jogador.parceiro = amada.transform;
        cena.PorCimaDoOmbro(DesteLado, DaqueleLado, 1f);
        Ele("Eu voltei! Eu prometi que voltava...", true);
        cena.Esperar(1.6f, () => { VerEla(); Tocar(Sons.Gemido, 1f); }, t => amada.OlharPara(DesteLado, Kit.Suave(3f)));
        Ele("Não... Cheguei tarde demais.");
        if (premio == Premio.Cura)
        {
            Ele("Mas a cura do dr. Martin está comigo.");
            cena.Escolher("Ela não te reconhece mais. O que você faz?", new[] { "Usar a cura", "Matar" }, i => { if (i == 0) Curar(); else Matar(); });
        }
        else
        {
            Ele("Eu não trouxe a cura. Me perdoa...");
            cena.Escolher("Ela não te reconhece mais, e você está sem a cura.", new[] { "Matar" }, i => Matar());
        }
    }

    void VerEla() { cena.PorCimaDoOmbro(DesteLado, DaqueleLado, 1f); }
    void VerEle() { cena.PorCimaDoOmbro(DaqueleLado, DesteLado, -1f); }
    void Ele(string texto, bool olhandoEla = false) { cena.Falar("ELE", texto, () => { if (olhandoEla) VerEla(); else VerEle(); }); }
    void Ela(string texto) { cena.Falar("ELA", texto, VerEla); }

    static Vector3 Frente { get { return (DaqueleLado - DesteLado).normalized; } }
    static Vector3 Direita { get { return Vector3.Cross(Vector3.up, Frente); } }

    // Camera de lado, com os dois no quadro
    void VerOsDois(float distancia, float altura)
    {
        Vector3 meio = (jogador.transform.position + amada.transform.position) / 2f;
        cena.camera = meio + Direita * distancia + Vector3.up * altura;
        cena.alvo = meio + Vector3.up * 1.1f;
        cena.abertura = 42f;
    }

    // ---------- FINAL DA CURA ----------
    void Curar()
    {
        cena.Esperar(1.8f, () =>
        {
            jogador.MostrarArma(false);
            jogador.MostrarFrasco(true);
            jogador.pose = Jogador.Pose.Aplicando;
        }, t =>
        {
            jogador.transform.position = Vector3.Lerp(DesteLado, DaqueleLado - Frente * 0.62f, t);
            VerOsDois(3.4f, 1.5f);
        });
        cena.Esperar(1.6f, () => { Tocar(Sons.Cura, 1f); Brilho(); });
        cena.Esperar(1.4f, () =>
        {
            jogador.MostrarFrasco(false);
            jogador.pose = Jogador.Pose.Parado;
            amada.Vestir(false);
            amada.pose = Amada.Pose.Curada;
            Tocar(Sons.Chave, 0.8f);
            Brilho();
        });
        cena.Fazer(() => jogador.Posicionar(DaqueleLado - Frente * 1.1f, DaqueleLado, Jogador.Pose.Parado));
        cena.Falar("ELA", "Você... Você voltou.", () => cena.PorCimaDoOmbro(jogador.transform.position, DaqueleLado, 1f));
        cena.Falar("ELE", "Eu prometi.", () => cena.PorCimaDoOmbro(DaqueleLado, jogador.transform.position, -1f));
        // O abraco, e a camera sobe para o ceu
        cena.Esperar(4f, () =>
        {
            amada.abracado = jogador.transform;
            amada.pose = Amada.Pose.Abraco;
            jogador.pose = Jogador.Pose.Abraco;
            Tocar(Sons.Tema, 0.9f);
        }, t =>
        {
            jogador.transform.position = Vector3.Lerp(DaqueleLado - Frente * 1.1f, DaqueleLado - Frente * 0.3f, t * 4f);
            VerOsDois(3f - t * 0.5f, 1.5f);
        });
        Vector3 de = Vector3.zero, para = Vector3.zero;
        cena.Esperar(4.5f, () => { de = cena.camera; para = cena.alvo; }, t =>
        {
            float s = t * t * (3f - 2f * t);
            cena.camera = de + Vector3.up * 2.5f * s;
            cena.alvo = Vector3.Lerp(para, de - Direita * 6f + Vector3.up * 13f, s);
        });
        cena.Final("Ele cumpriu a promessa.");
    }

    void Brilho() { Lasca.Soltar(transform, amada.transform.position + Vector3.up * 1.2f, Kit.Cor(0x8CF0A8), 26, 2.4f, 0.05f, 0.5f); }

    // ---------- FINAIS SEM A CURA ----------
    void Matar()
    {
        cena.Esperar(1.8f, () => { jogador.pose = Jogador.Pose.Apontando; VerEle(); });
        Ele("Eu te amo. Me perdoa.");
        cena.Esperar(1.1f, () => VerOsDois(4.4f, 1.6f));
        cena.Esperar(2.4f, () => { jogador.DispararNaCena(); amada.pose = Amada.Pose.Caida; });
        cena.Esperar(1.4f, () => { jogador.pose = Jogador.Pose.Parado; VerEle(); });
        cena.Escolher("Ela se foi. E agora?", new[] { "Se matar", "Se render" }, i => { if (i == 0) FicarComEla(); else Render(); });
    }

    // Nada aparece: a tela escurece, so o som, e depois os dois lado a lado, de longe
    void FicarComEla()
    {
        cena.Esperar(1.6f, null, t => cena.escuro = t);
        cena.Esperar(1.2f);
        cena.Esperar(2.2f, () => Tocar(jogador.UsandoDoze ? Sons.Doze : Sons.Tiro, 0.6f));
        Vector3 alto = Vector3.zero, centro = Vector3.zero;
        cena.Esperar(6f, () =>
        {
            jogador.MostrarArma(false);
            // Deitado ao lado dela, virado para o mesmo lado
            Vector3 dela = amada.transform.position;
            dela.y = 0f;
            Vector3 aqui = dela + Direita * 0.72f;
            jogador.Posicionar(aqui, aqui - Frente, Jogador.Pose.Deitado);
            centro = dela + Direita * 0.36f + Frente * 0.85f;
            alto = centro + Direita * 5f - Frente * 1.5f + Vector3.up * 4f;
            Tocar(Sons.Tema, 0.7f);
        }, t =>
        {
            cena.camera = alto + (Vector3.up * 1.6f + Direita * 0.6f) * t;
            cena.alvo = centro;
            cena.abertura = 40f;
            cena.escuro = 1f - Mathf.Clamp01(t * 3f) * 0.85f;
        });
        cena.Esperar(1.6f, null, t => cena.escuro = 0.15f + 0.6f * t);
        cena.Final("Ele ficou ao lado dela.", "Se você precisa conversar, o CVV atende de graça, 24 horas: ligue 188");
    }

    // Larga a arma, se ajoelha chorando ao lado dela, e os zumbis cercam
    void Render()
    {
        Vector3 joelhos = Vector3.zero, olha = Vector3.zero;
        cena.Esperar(1.6f, () =>
        {
            olha = amada.transform.position + Frente * 0.9f;
            olha.y = 0f;
            joelhos = olha + Direita * 0.85f;
            jogador.LargarArma();
            VerOsDois(4.2f, 1.5f);
        });
        cena.Esperar(4.5f, () =>
        {
            jogador.Posicionar(joelhos, olha, Jogador.Pose.Ajoelhado);
            Tocar(Sons.Choro, 1f);
        }, t =>
        {
            cena.camera = olha - Direita * 2.7f - Frente * (1.2f - t * 0.6f) + Vector3.up * 1.25f;
            cena.alvo = joelhos + Vector3.up * 0.75f;
            cena.abertura = 42f;
        });
        cena.Esperar(6.5f, () =>
        {
            Tocar(Sons.Choro, 0.8f);
            for (int i = 0; i < 9; i++)
            {
                Vector3 p = joelhos + Quaternion.Euler(0f, i * 40f + 15f, 0f) * Vector3.forward * (6.2f + i % 3 * 0.7f);
                Zumbi z = Kit.Grupo("Zumbi", transform, Vector3.zero).gameObject.AddComponent<Zumbi>();
                z.Criar(this, new Vector2(p.x, p.z), i % 4 == 1 ? Zumbi.Tipo.Azul : Zumbi.Tipo.Comum);
                z.Arrastar(1.25f + i % 3 * 0.12f);
                z.Acordar();
            }
        }, t =>
        {
            cena.camera = joelhos - Direita * (3.4f + t * 2f) - Frente * 2.2f + Vector3.up * (1.6f + t * 4.4f);
            cena.alvo = joelhos + Vector3.up * 0.7f;
            cena.abertura = 50f;
            cena.escuro = Mathf.Clamp01((t - 0.8f) * 5f);
        });
        cena.Esperar(2f, () => { Tocar(Sons.Gemido, 1f); Tocar(Sons.Choro, 0.4f); });
        cena.Fazer(() => Tocar(Sons.Tema, 0.6f));
        cena.Final("Ele não quis seguir sem ela.");
    }
}
