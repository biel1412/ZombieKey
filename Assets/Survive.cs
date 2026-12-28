using System.Collections.Generic;
using UnityEngine;

// MODO SURVIVE: hordas sem fim na praca da fase 2. Fica no menu, separado da historia.
// A primeira tem 5 zumbis e cada uma tem 5 a mais que a anterior. Balas e kits so caem dos zumbis, ao acaso.
public class Survive : Fase
{
    const int AMaisPorHorda = 5;
    const int AzuisAPartirDa = 3;       // horda em que aparecem os primeiros de camiseta azul
    const int MaximoVivos = 16;         // os outros entram conforme estes caem, para o jogo nao ficar pesado
    const int MaximoDeCorpos = 20;
    const float Descanso = 6f;          // segundos entre uma horda e outra
    static float ChanceDeBalas { get { return Conforme(0.4f, 0.3f, 0.2f); } }
    static float ChanceDeKit { get { return Conforme(0.1f, 0.06f, 0.03f); } }

    public override int Numero { get { return NumeroDoSurvive; } }
    public override string Nome { get { return "modo survive"; } }
    public override int BalasIniciais { get { return Conforme(20, 16, 10); } }
    protected override int BalasPorCaixa { get { return 5; } }
    protected override int CartuchosPorCaixa { get { return 2; } }
    protected override bool SaiPelaPorta { get { return false; } }
    protected override string AvisoInicial { get { return "Sobreviva às hordas!"; } }
    protected override Cenario CriarCenario() { return new Cenario2(transform, true); }
    protected override void ComecarDoMenu() { cartuchos = Conforme(10, 8, 5); }
    protected override void AoMontar() { jogador.GanharDoze(0); }

    static readonly Vector2[] nenhum = new Vector2[0];
    static readonly Zumbi.Tipo[] nenhumTipo = new Zumbi.Tipo[0];
    protected override Vector2 InicioJogador { get { return new Vector2(5f, -4.5f); } }
    protected override Vector2[] PosChaves { get { return nenhum; } }
    protected override Vector2[] PosZumbis { get { return nenhum; } }
    protected override Zumbi.Tipo[] Tipos { get { return nenhumTipo; } }

    // Por onde eles entram
    static readonly Vector2[] entradas =
    {
        new Vector2(-19.2f, 11f), new Vector2(-14.5f, 5.2f), new Vector2(-4.7f, 15.4f), new Vector2(1.6f, 12.3f), new Vector2(9.4f, 9.9f),
        new Vector2(13.5f, 14.6f), new Vector2(17.6f, 9f), new Vector2(-18.4f, -8.4f), new Vector2(-16.5f, -11.5f), new Vector2(-11f, -10.8f),
        new Vector2(-1.1f, -12f), new Vector2(8.6f, -12f), new Vector2(17.6f, -12.4f), new Vector2(9f, 1f), new Vector2(0.4f, -6f)
    };

    // ---------- HORDAS ----------
    int horda, recordeAntes;
    bool descansando = true;
    float proximaHorda, proximoZumbi;
    readonly List<Zumbi.Tipo> fila = new List<Zumbi.Tipo>(); // os que ainda vao entrar

    public override int Horda { get { return Mathf.Max(1, horda); } }
    public override string Bolsa { get { return "Horda " + Horda; } }

    public override bool BateuRecorde { get { return mortos > recordeAntes; } }

    protected override void AoComecar()
    {
        recordeAntes = Recorde;
        proximaHorda = Time.time + 4f;
    }

    protected override void AoJogar()
    {
        if (descansando)
        {
            if (Time.time >= proximaHorda) ComecarHorda();
            return;
        }
        int vivos = 0;
        foreach (Zumbi z in zumbis)
        {
            if (z.Morto) continue;
            vivos++;
            // Quem ficou preso atras de uma casa volta por outro lado
            if (!z.SemChegarPerto || SendoVisto(z.transform.position)) continue;
            Vector2 p;
            if (LugarParaEntrar(true, out p)) z.Mudar(p);
        }
        if (fila.Count > 0)
        {
            if (vivos >= MaximoVivos || Time.time < proximoZumbi) return;
            Vector2 p;
            if (!LugarParaEntrar(false, out p)) return;
            proximoZumbi = Time.time + 0.5f;
            LimparCorpos();
            Zumbi z = Nascer(p, fila[fila.Count - 1]);
            z.Cacar();
            fila.RemoveAt(fila.Count - 1);
        }
        else if (vivos == 0)
        {
            descansando = true;
            proximaHorda = Time.time + Descanso;
            Avisar("Você venceu a horda " + horda + "! Respire, a próxima já vem", 4f);
        }
    }

    void ComecarHorda()
    {
        descansando = false;
        horda++;
        int total = horda * AMaisPorHorda;
        int azuis = horda >= AzuisAPartirDa ? total / 6 : 0, corredores = total / 4;
        for (int i = 0; i < total; i++)
            fila.Insert(Random.Range(0, fila.Count + 1), i < azuis ? Zumbi.Tipo.Azul : i < azuis + corredores ? Zumbi.Tipo.Corredor : Zumbi.Tipo.Comum);
        PlayerPrefs.Save(); // grava o recorde no disco entre uma horda e outra
        Tocar(Sons.Gemido, 1f);
        Avisar("Horda " + horda + ": " + total + " zumbis", 3f);
    }

    bool SendoVisto(Vector3 pe)
    {
        Transform cam = Camera.main.transform;
        Vector3 peito = pe + Vector3.up * 1.2f;
        return Vector3.Dot(cam.forward, (peito - cam.position).normalized) > 0.5f && !Physics.Linecast(cam.position, peito, Kit.SoCenario);
    }

    // Sorteia uma entrada livre e longe do jogador, de preferencia onde ele nao esta olhando
    bool LugarParaEntrar(bool soEscondido, out Vector2 lugar)
    {
        lugar = Vector2.zero;
        Vector3 j = jogador.transform.position;
        float melhor = 0f;
        foreach (Vector2 e in entradas)
        {
            float d = (e - new Vector2(j.x, j.z)).magnitude;
            if (d < 10f || TemZumbiEm(e)) continue;
            bool visto = SendoVisto(new Vector3(e.x, 0f, e.y));
            if (visto && soEscondido) continue;
            float nota = visto ? d * 0.01f : 1f + Random.value; // a vista, so o mais longe
            if (nota <= melhor) continue;
            melhor = nota;
            lugar = e;
        }
        return melhor > 0f;
    }

    bool TemZumbiEm(Vector2 p)
    {
        foreach (Zumbi z in zumbis)
            if (!z.Morto && (new Vector2(z.transform.position.x, z.transform.position.z) - p).magnitude < 1.3f) return true;
        return false;
    }

    // Com corpos demais no chao, some o que estiver mais longe
    void LimparCorpos()
    {
        int corpos = 0;
        Zumbi longe = null;
        float maior = 0f;
        foreach (Zumbi z in zumbis)
        {
            if (!z.Morto) continue;
            corpos++;
            float d = Vector3.Distance(z.transform.position, jogador.transform.position);
            if (d > maior) { maior = d; longe = z; }
        }
        if (corpos <= MaximoDeCorpos) return;
        zumbis.Remove(longe);
        longe.Sumir();
    }

    // ---------- O QUE CAI DOS ZUMBIS ----------
    protected override void AoMatar(Vector3 onde)
    {
        GuardarRecorde(mortos); // a pontuacao e o total de abates
        // Quase sem municao e sem caixa no chao, a sorte ajuda um pouco
        bool aperto = balas + cartuchos * 2 < 8 && !TemNoChao(Item.Tipo.Balas);
        float sorte = Random.value;
        if (sorte < ChanceDeKit) SoltarItem(Item.Tipo.Vida, onde);
        else if (sorte < ChanceDeKit + (aperto ? ChanceDeBalas * 2f : ChanceDeBalas)) SoltarItem(Item.Tipo.Balas, onde);
    }
}
