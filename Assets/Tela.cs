using UnityEngine;

// Tudo o que aparece por cima do jogo: menu, painel, mapa, pausa e fim.
public class Tela : MonoBehaviour
{
    public Fase fase;

    static readonly Color Fundo = new Color(0.09f, 0.07f, 0.08f, 0.72f);
    static readonly Color Creme = Kit.Cor(0xF6EAD2), Apagado = new Color(0.96f, 0.92f, 0.82f, 0.62f);
    static readonly Color Vermelho = Kit.Cor(0xD93A3A), Amarelo = Kit.Cor(0xF6C338), Verde = Kit.Cor(0x7DBB55);

    float u, w, h, vidaLenta = 1f;
    GUIStyle estilo;

    void Update()
    {
        vidaLenta = Mathf.MoveTowards(vidaLenta, fase.vida / (float)Fase.VidaMaxima, 0.5f * Time.deltaTime);
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;
        w = Screen.width;
        h = Screen.height;
        u = Mathf.Min(h / 100f, w / 130f);
        if (estilo == null)
        {
            estilo = new GUIStyle(GUI.skin.label);
            estilo.wordWrap = false;
            estilo.clipping = TextClipping.Overflow;
            estilo.padding = new RectOffset(0, 0, 0, 0);
        }

        if (fase.NoMenu) { Menu(); return; }
        if (fase.Acabou) { Fim(); return; }
        if (fase.Pausado) { Pausa(); return; }
        Dano();
        Objetivo();
        Mapa();
        Vida();
        Municao();
        Mira();
        Mensagens();
    }

    // ---------- PAINEL ----------
    void Objetivo()
    {
        Painel(3 * u, 3 * u, 48 * u, 11 * u);
        Texto(5.5f * u, 4.2f * u, 40 * u, 4 * u, "Objetivo", 2.2f, Apagado, TextAnchor.MiddleLeft);
        Texto(5.5f * u, 8 * u, 44 * u, 4.5f * u, fase.Objetivo,
              2.8f, fase.TemChaves ? Amarelo : Creme, TextAnchor.MiddleLeft);
    }

    void Vida()
    {
        float y = h - 15 * u, v = fase.vida / (float)Fase.VidaMaxima;
        Painel(3 * u, y, 48 * u, 12 * u);
        // Cruz
        Bloco(6.6f * u, y + 2.6f * u, 1.8f * u, 5.4f * u, Vermelho, 0.4f * u);
        Bloco(4.8f * u, y + 4.4f * u, 5.4f * u, 1.8f * u, Vermelho, 0.4f * u);
        Bloco(12.5f * u, y + 3 * u, 30 * u, 4.4f * u, new Color(1f, 1f, 1f, 0.14f), 1 * u);
        if (vidaLenta > 0.01f) Bloco(12.5f * u, y + 3 * u, 30 * u * vidaLenta, 4.4f * u, new Color(1f, 0.95f, 0.85f, 0.6f), 1 * u);
        if (v > 0.01f) Bloco(12.5f * u, y + 3 * u, 30 * u * v, 4.4f * u, v > 0.35f ? Verde : Vermelho, 1 * u);
        Texto(43 * u, y + 3 * u, 6.5f * u, 4.4f * u, "" + fase.vida, 3.2f, Creme, TextAnchor.MiddleRight);
        // Folego
        Bloco(12.5f * u, y + 8.6f * u, 30 * u, 1.2f * u, new Color(1f, 1f, 1f, 0.14f), 0.6f * u);
        if (fase.jogador.Folego01 > 0.02f)
            Bloco(12.5f * u, y + 8.6f * u, 30 * u * fase.jogador.Folego01, 1.2f * u, Amarelo, 0.6f * u);
    }

    void Municao()
    {
        float x = w - 43 * u, y = h - 15 * u;
        Painel(x, y, 40 * u, 12 * u);
        Texto(x + 2.5f * u, y + 1.5f * u, 11 * u, 9 * u, "" + fase.balas, 7f, fase.balas > 5 ? Creme : Vermelho, TextAnchor.MiddleCenter);
        for (int i = 0; i < 20; i++) // uma marca por bala
        {
            Color c = i < fase.balas ? (fase.balas > 5 ? Amarelo : Vermelho) : new Color(1f, 1f, 1f, 0.14f);
            Bloco(x + (15.5f + i % 10 * 2.25f) * u, y + (2.2f + i / 10 * 4.2f) * u, 1.3f * u, 3.4f * u, c, 0.6f * u);
        }
    }

    void Mapa()
    {
        float lado = 27 * u, x = w - lado - 3 * u, y = 3 * u;
        Painel(x, y, lado, lado);
        foreach (Cenario.Area a in fase.cenario.areas) Area(x, y, lado, a);
        foreach (Zumbi z in fase.zumbis)
            if (z != null && !z.Morto && (z.Irritado || Vector3.Distance(z.transform.position, fase.jogador.transform.position) < 12f))
                Ponto(x, y, lado, z.transform.position, 1.5f, Vermelho);
        Ponto(x, y, lado, fase.jogador.transform.position, 2.1f, Creme);

        y += lado + 1.5f * u;
        Painel(x, y, lado, 6.5f * u);
        float cx = x + 2 * u;
        if (fase.UsaMoedas)
        {
            Bloco(cx, y + 1.75f * u, 3 * u, 3 * u, Amarelo, 1.5f * u);
            Texto(x + 6.2f * u, y, 6 * u, 6.5f * u, "" + fase.moedas, 3.2f, Creme, TextAnchor.MiddleLeft);
            cx = x + lado - (2f + fase.TotalChaves * 5.6f) * u;
        }
        for (int i = 0; i < fase.TotalChaves; i++) DesenhoDaChave(cx + i * 5.9f * u, y + 2f * u, i < fase.chaves ? Amarelo : new Color(1f, 1f, 1f, 0.2f));
    }

    void DesenhoDaChave(float x, float y, Color c)
    {
        Bloco(x, y, 2.5f * u, 2.5f * u, c, 1.25f * u);
        Bloco(x + 0.8f * u, y + 0.8f * u, 0.9f * u, 0.9f * u, new Color(0.09f, 0.07f, 0.08f, 1f), 0.45f * u);
        Bloco(x + 2.4f * u, y + 0.95f * u, 2.6f * u, 0.6f * u, c, 0f);
        Bloco(x + 3.4f * u, y + 1.5f * u, 0.5f * u, 0.8f * u, c, 0f);
        Bloco(x + 4.4f * u, y + 1.5f * u, 0.5f * u, 0.9f * u, c, 0f);
    }

    void Area(float x, float y, float lado, Cenario.Area a)
    {
        float e = (lado - 2 * u) / 42f, l = (a.x2 - a.x1) * e;
        Bloco(x + u + (a.x1 - fase.cenario.mapaEsq) * e, y + u + (fase.cenario.mapaTopo - a.z2) * e, l, (a.z2 - a.z1) * e, a.cor, a.redonda ? l / 2f : 0.3f * u);
    }

    void Ponto(float x, float y, float lado, Vector3 p, float tam, Color c)
    {
        float e = (lado - 2 * u) / 42f, t = tam * u;
        Bloco(x + u + (p.x - fase.cenario.mapaEsq) * e - t / 2f, y + u + (fase.cenario.mapaTopo - p.z) * e - t / 2f, t, t, c, t / 2f);
    }

    void Mira()
    {
        float a = (0.9f + fase.jogador.Abertura * 2.6f) * u, g = 0.35f * u, l = 1.5f * u, cx = w / 2f, cy = h / 2f;
        bool acertou = Time.time < fase.jogador.UltimoAcerto + 0.15f;
        Color c = acertou ? Vermelho : new Color(1f, 1f, 1f, 0.9f);
        Bloco(cx - a - l, cy - g / 2f, l, g, c, 0f);
        Bloco(cx + a, cy - g / 2f, l, g, c, 0f);
        Bloco(cx - g / 2f, cy - a - l, g, l, c, 0f);
        Bloco(cx - g / 2f, cy + a, g, l, c, 0f);
        Bloco(cx - g / 2f, cy - g / 2f, g, g, c, 0f);
    }

    void Mensagens()
    {
        if (Time.time < fase.fimDoAviso)
        {
            float some = Mathf.Clamp01((fase.fimDoAviso - Time.time) * 3f);
            Color c = Creme;
            c.a = some;
            Texto(0, h * 0.2f, w, 6 * u, fase.aviso, 4.2f, c, TextAnchor.MiddleCenter);
        }

        string tecla = "E", dica = "";
        if (fase.jogador.NaEscada) { tecla = "W"; dica = "Subir (S desce)"; }
        else dica = fase.Dica;
        if (dica == "") return;
        float l = (dica.Length * 1.55f + 12f) * u, x = (w - l) / 2f, y = h * 0.68f;
        Painel(x, y, l, 7 * u);
        Bloco(x + 1.5f * u, y + 1.5f * u, 4 * u, 4 * u, Creme, 0.8f * u);
        Texto(x + 1.5f * u, y + 1.5f * u, 4 * u, 4 * u, tecla, 2.6f, Color.black, TextAnchor.MiddleCenter, false);
        Texto(x + 7.5f * u, y, l - 9 * u, 7 * u, dica, 2.8f, Creme, TextAnchor.MiddleLeft);
    }

    void Dano()
    {
        float f = Mathf.Clamp01((fase.fimDoDano - Time.time) / 0.6f) * 0.5f;
        if (fase.vida <= 30) f = Mathf.Max(f, 0.16f + Mathf.Sin(Time.time * 5f) * 0.06f);
        if (f <= 0f) return;
        for (int i = 0; i < 6; i++) // borda vermelha que clareia para o centro
        {
            float g = (6 - i) * 2.6f * u;
            Color c = new Color(0.75f, 0.05f, 0.05f, f * 0.35f);
            Bloco(0, 0, w, g, c, 0f);
            Bloco(0, h - g, w, g, c, 0f);
            Bloco(0, 0, g, h, c, 0f);
            Bloco(w - g, 0, g, h, c, 0f);
        }
    }

    // ---------- MENUS ----------
    static readonly string[,] Teclas =
    {
        { "W A S D", "Andar" }, { "Shift", "Correr" }, { "Espaço", "Pular" }, { "Clique", "Atirar" },
        { "Botão direito", "Mirar" }, { "E", "Porta e loja" }, { "Esc", "Pausar" }
    };

    void Menu()
    {
        float l = 56 * u;
        Bloco(0, 0, l, h, new Color(0.09f, 0.07f, 0.08f, 0.82f), 0f);
        Texto(6 * u, 10 * u, l, 12 * u, "ZombieKey", 8f, Creme, TextAnchor.MiddleLeft);
        Texto(6 * u, 22 * u, l, 5 * u, "Fase " + fase.Numero + ": " + fase.Nome, 3.2f, Amarelo, TextAnchor.MiddleLeft);
        Controles(6 * u, 36 * u);
        Botao(6 * u, 80 * u, 40 * u, "Clique para jogar");
        Texto(6 * u, 90 * u, 40 * u, 5 * u, fase.Numero == 1 ? "2 vai para a fase 2" : "1 volta para a fase 1", 2.6f, Apagado, TextAnchor.MiddleCenter);
    }

    void Controles(float x, float y)
    {
        for (int i = 0; i < Teclas.GetLength(0); i++)
        {
            Texto(x, y + i * 5.6f * u, 18 * u, 5 * u, Teclas[i, 0], 2.7f, Creme, TextAnchor.MiddleLeft);
            Texto(x + 21 * u, y + i * 5.6f * u, 22 * u, 5 * u, Teclas[i, 1], 2.7f, Apagado, TextAnchor.MiddleLeft);
        }
    }

    void Pausa()
    {
        Bloco(0, 0, w, h, new Color(0.05f, 0.04f, 0.05f, 0.8f), 0f);
        float x = w / 2f - 22 * u;
        Texto(x, 12 * u, 44 * u, 10 * u, "Pausado", 7f, Creme, TextAnchor.MiddleLeft);
        Controles(x, 28 * u);
        Botao(x, 74 * u, 44 * u, "Clique para continuar");
        Texto(x, 84 * u, 44 * u, 5 * u, "R recomeça a fase", 2.7f, Apagado, TextAnchor.MiddleCenter);
    }

    void Fim()
    {
        float t = Mathf.Clamp01((Time.time - fase.fimDaPartida - (fase.Venceu ? 0.9f : 0.3f)) * 2f);
        if (t <= 0f) return;
        Bloco(0, 0, w, h, new Color(0.05f, 0.04f, 0.05f, 0.82f * t), 0f);
        if (t < 1f) return;
        float x = w / 2f - 30 * u;
        Texto(x, 18 * u, 60 * u, 11 * u, fase.Venceu ? "Fase " + fase.Numero + " completa!" : "Os zumbis te pegaram", 6.5f,
              fase.Venceu ? Amarelo : Vermelho, TextAnchor.MiddleCenter);
        int s = (int)fase.tempo, pontaria = fase.tiros == 0 ? 0 : fase.acertos * 100 / fase.tiros;
        Linha(x, 38 * u, "Tempo", s / 60 + ":" + (s % 60).ToString("00"));
        Linha(x, 45 * u, "Zumbis derrotados", fase.mortos + " de " + fase.TotalZumbis);
        Linha(x, 52 * u, "Pontaria", pontaria + "%");
        Linha(x, 59 * u, "Balas restantes", "" + fase.balas);
        if (fase.Venceu)
        {
            Botao(x + 8 * u, 72 * u, 44 * u, fase.Numero < Fase.UltimaFase ? "Clique para a fase " + (fase.Numero + 1) : "Clique para voltar ao menu");
            Texto(x + 8 * u, 82 * u, 44 * u, 5 * u, "R joga esta fase de novo", 2.7f, Apagado, TextAnchor.MiddleCenter);
        }
        else Botao(x + 8 * u, 72 * u, 44 * u, "Aperte R para tentar de novo");
    }

    void Linha(float x, float y, string nome, string valor)
    {
        Texto(x + 8 * u, y, 30 * u, 6 * u, nome, 3f, Apagado, TextAnchor.MiddleLeft);
        Texto(x + 32 * u, y, 20 * u, 6 * u, valor, 3.4f, Creme, TextAnchor.MiddleRight);
    }

    // ---------- PECAS ----------
    void Botao(float x, float y, float l, string t)
    {
        Bloco(x, y, l, 8 * u, Amarelo, 2 * u);
        Texto(x, y, l, 8 * u, t, 3f, Kit.Cor(0x2A1D10), TextAnchor.MiddleCenter, false);
    }

    void Painel(float x, float y, float l, float a) { Bloco(x, y, l, a, Fundo, 1.6f * u); }

    static void Bloco(float x, float y, float l, float a, Color c, float canto)
    {
        GUI.DrawTexture(new Rect(x, y, l, a), Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0f, c, 0f, Mathf.Min(canto, Mathf.Min(l, a) / 2f));
    }

    void Texto(float x, float y, float l, float a, string t, float tamanho, Color c, TextAnchor onde, bool sombra = true)
    {
        estilo.fontSize = Mathf.Max(9, (int)(tamanho * u));
        estilo.fontStyle = FontStyle.Bold;
        estilo.alignment = onde;
        if (sombra)
        {
            estilo.normal.textColor = new Color(0f, 0f, 0f, 0.5f * c.a);
            GUI.Label(new Rect(x, y + 0.25f * u, l, a), t, estilo);
        }
        estilo.normal.textColor = c;
        GUI.Label(new Rect(x, y, l, a), t, estilo);
    }
}
