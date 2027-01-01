using UnityEngine;

// A FLORESTA MURADA, no meio da fase 3. Ele chega pelos fundos do laboratorio.
// A chave do portao esta escondida. Atras do portao espera a aberracao, e no bau esta a chave que abre a porta da casa.
public class FaseFloresta : Fase
{
    public override int Numero { get { return NumeroDaFloresta; } }
    public override string Nome { get { return "a floresta murada"; } }
    public override string Titulo { get { return "Fase 3: " + Nome; } }
    public override int BalasIniciais { get { return Conforme(12, 10, 6); } } // so vale quando e aberta direto pelo menu
    protected override bool ContinuaDaAnterior { get { return true; } }
    protected override bool SaiPelaPorta { get { return false; } }
    protected override string AvisoInicial { get { return "Tudo cercado por muros... Procure a chave do portão"; } }
    protected override Cenario CriarCenario() { mata = new CenarioFloresta(transform); return mata; }

    protected override void ComecarDoMenu()
    {
        premio = Premio.Doze;
        cartuchos = Fase3.CartuchosDaDoze;
    }

    // ---------- PASSAGENS ----------
    protected override int Anterior { get { return 3; } }
    protected override int Proxima { get { return 0; } }
    protected override bool TemVolta { get { return true; } }
    protected override string TextoDaVolta { get { return "Voltar para o laboratório"; } }

    // ---------- MAPA (x = esquerda/direita, y = frente/fundo) ----------
    static readonly Vector2[] chaveDoPortao = { CenarioFloresta.LugarDaChave };
    static readonly Vector2[] zumbisNoMapa =
    {
        // Azuis
        new Vector2(1.6f, 3f), new Vector2(-20f, -5f), new Vector2(-26f, 21.7f), new Vector2(22f, 8f),
        // Vermelhos
        new Vector2(-3f, -13f), new Vector2(-11f, -12f), new Vector2(-23.6f, 3f), new Vector2(-20.5f, 15.4f), new Vector2(9f, -4f),
        new Vector2(19f, 2.4f), new Vector2(20.6f, 20.8f), new Vector2(12f, -21f), new Vector2(23f, -15f), new Vector2(-2f, 7.6f)
    };
    static readonly Zumbi.Tipo[] tipos =
    {
        Zumbi.Tipo.Azul, Zumbi.Tipo.Azul, Zumbi.Tipo.Azul, Zumbi.Tipo.Azul,
        Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum, Zumbi.Tipo.Comum, Zumbi.Tipo.Comum,
        Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum, Zumbi.Tipo.Comum, Zumbi.Tipo.Corredor, Zumbi.Tipo.Comum
    };
    // As primeiras ficam ate no dificil. Duas estao do lado do portao, para quem vai enfrentar a aberracao.
    static readonly Vector2[] caixas =
    {
        new Vector2(1.6f, -25.4f), new Vector2(-4f, 9.4f), new Vector2(-22.8f, 9.6f), new Vector2(-1f, -20.6f), new Vector2(4f, 9.4f), new Vector2(24.6f, -14.6f), new Vector2(21.6f, 20.4f),
        new Vector2(11f, -6f), new Vector2(-27f, 20.4f), new Vector2(7.4f, 24f)
    };
    static readonly Vector2[] kits = { new Vector2(2.4f, 9.4f), new Vector2(23.8f, 20.6f), new Vector2(-18f, -7f) };

    protected override Vector2 InicioJogador { get { return new Vector2(0f, -27.4f); } }
    protected override float GiroInicial { get { return 0f; } }
    protected override Vector2[] PosChaves { get { return chaveDoPortao; } }
    protected override Vector2[] PosZumbis { get { return zumbisNoMapa; } }
    protected override Zumbi.Tipo[] Tipos { get { return tipos; } }
    protected override Vector2[] CaixasDeBalas { get { return Primeiros(caixas, 10, 8, 5); } }
    protected override int BalasPorCaixa { get { return premio == Premio.Cura ? Conforme(14, 11, 11) : Conforme(8, 6, 6); } } // quem tem a cura so tem a pistola
    protected override int CartuchosPorCaixa { get { return premio == Premio.Doze ? Conforme(2, 2, 1) : 0; } }
    protected override Vector2[] KitsDeVida { get { return Primeiros(kits, 3, 2, 2); } }
    protected override string AvisoDaChave { get { return "Você achou a chave do portão!"; } }

    // ---------- PORTAO E BAU ----------
    CenarioFloresta mata;
    float tirarChave = -1f;

    enum Alvo { Nada, Portao, Bau }

    Alvo AlvoAtual
    {
        get
        {
            Vector3 p = jogador.transform.position;
            if (!mata.portaoAberto && Distancia(p, CenarioFloresta.PosPortao) < 2.3f) return Alvo.Portao;
            if (mata.portaoAberto && !mata.bauAberto && Distancia(p, CenarioFloresta.PosBau) < 1.9f) return Alvo.Bau;
            return Alvo.Nada;
        }
    }

    static float Distancia(Vector3 a, Vector3 b) { return new Vector2(a.x - b.x, a.z - b.z).magnitude; }

    protected override string DicaExtra
    {
        get
        {
            switch (AlvoAtual)
            {
                case Alvo.Portao: return TemChaves ? "Abrir o portão" : "Portão trancado";
                case Alvo.Bau: return "Abrir o baú";
                default: return "";
            }
        }
    }

    protected override void UsarExtra()
    {
        switch (AlvoAtual)
        {
            case Alvo.Portao:
                if (TemChaves) AbrirPortao();
                else
                {
                    Tocar(Sons.Vazio, 1f);
                    Avisar("Trancado! A chave está escondida na floresta.", 3f);
                }
                break;
            case Alvo.Bau:
                mata.AbrirBau();
                Tocar(Sons.Trava, 0.7f);
                tirarChave = Time.time + 0.7f;
                break;
        }
    }

    protected override void AoJogar()
    {
        if (tirarChave < 0f || Time.time < tirarChave) return;
        tirarChave = -1f;
        chaveDaCasa = true;
        mata.TirarChave();
        Tocar(Sons.Chave, 1f);
        Avisar("Você pegou a chave da casa! Volte para a porta!", 4f);
    }

    // O portao se abre, e a camera entra no patio, onde ela espera
    void AbrirPortao()
    {
        ComecarCena();
        Vector3 aqui = CenarioFloresta.PosPortao + new Vector3(0f, 0.05f, -2.6f);
        jogador.Posicionar(aqui, CenarioFloresta.PosPortao, Jogador.Pose.Parado);
        Vector3 dela = CenarioFloresta.LugarDaAberracao;
        Zumbi z = SoltarAberracao(dela, Zumbi.VidaDaAberracao);
        z.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        Vector3 de = aqui + new Vector3(0.9f, 1.9f, -2.4f);
        cena.Esperar(1.7f, () =>
        {
            Tocar(Sons.Chave, 0.8f);
            Tocar(Sons.Trava, 1f);
            mata.AbrirPortao();
        }, t => Ver(de, dela, 46f));
        cena.Esperar(2.6f, () => Tocar(Sons.Rugido, 1f), t =>
        {
            float s = t * t * (3f - 2f * t);
            Ver(Vector3.Lerp(de, dela + new Vector3(0.7f, 1.5f, -3.9f), s), dela, 46f);
        });
        cena.Fazer(() =>
        {
            SairDaCena();
            z.Cacar();
            Avisar("Nove corpos em um só! Fuja ou lute!", 3f);
        });
    }

    void Ver(Vector3 de, Vector3 para, float abertura)
    {
        cena.camera = de;
        cena.alvo = para + Vector3.up * 1.3f;
        cena.abertura = abertura;
    }
}
