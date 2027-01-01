using System.Collections.Generic;
using UnityEngine;

// A floresta atras da casa, toda cercada por muros. No fundo ha um patio fechado por um portao, com o bau da chave da casa.
public class CenarioFloresta : Cenario
{
    // Muro de fora
    const float Esq = -32f, Dir = 32f, Frente = -30f, Fundo = 31f, Alto = 4.2f;
    // Patio
    const float PatioEsq = -11f, PatioDir = 11f, PatioFrente = 12f, VaoDoPortao = 1.9f; // metade do vao
    public static readonly Vector3 PosPortao = new Vector3(0f, 0f, PatioFrente);
    public static readonly Vector3 PosBau = new Vector3(0f, 0f, 27.6f);
    public static readonly Vector3 LugarDaAberracao = new Vector3(0f, 0f, 21.5f);
    public static readonly Vector2 LugarDaChave = new Vector2(-28.6f, 26.4f);

    static readonly Vector2[][] trilhas =
    {
        new[] { new Vector2(0f, -29f), new Vector2(1f, -22f), new Vector2(-3f, -14f), new Vector2(0f, -5f), new Vector2(2f, 4f), new Vector2(0f, 12f), new Vector2(0f, 20f) },
        new[] { new Vector2(-3f, -14f), new Vector2(-12f, -12f), new Vector2(-20f, -5f), new Vector2(-24f, 4f), new Vector2(-21.5f, 13f) },
        new[] { new Vector2(0f, -5f), new Vector2(10f, -4f), new Vector2(19f, 2f), new Vector2(24f, 11f), new Vector2(21f, 22f) },
        new[] { new Vector2(1f, -22f), new Vector2(12f, -21f), new Vector2(23f, -16f) }
    };
    protected override Vector2[][] Trilhas { get { return trilhas; } }
    protected override float Lado { get { return 72f; } }
    protected override int Capim { get { return 2400; } }

    // Passagem sem trilha marcada ate a chave, e clareiras. x, z e raio: aqui nao nasce arvore.
    static readonly Vector3[] clareiras =
    {
        new Vector3(-22.5f, 17.5f, 2.4f), new Vector3(-25f, 22f, 2.2f), new Vector3(-28.4f, 26.2f, 2.6f),
        new Vector3(-21.5f, 12f, 4.6f), new Vector3(21f, 21f, 5f), new Vector3(23.5f, -16f, 4.2f), new Vector3(0f, -26f, 4.5f), new Vector3(0f, 8f, 6.6f)
    };

    public bool portaoAberto, bauAberto;
    Transform folhaE, folhaD, tampa, chave;
    Light luzDoBau;

    public CenarioFloresta(Transform pai) : base(pai) { }

    static bool NoPatio(Vector2 p, float folga) { return p.x > PatioEsq - folga && p.x < PatioDir + folga && p.y > PatioFrente - folga; }

    protected override bool Ocupado(Vector2 p)
    {
        return (p - LugarDaChave).magnitude < 0.9f || (p - new Vector2(PosBau.x, PosBau.z)).magnitude < 1.3f || Mathf.Abs(p.y - PatioFrente) < 0.8f && NoPatio(p, 0.5f);
    }

    protected override void Construir()
    {
        esq = Esq + 0.8f; dir = Dir - 0.8f; frente = Frente + 0.8f; fundo = Fundo - 0.8f;
        centroDoMenu = new Vector3(0f, 1f, -4f);
        posPorta = new Vector3(0f, 0f, Frente + 0.8f);

        Muros();
        SaidaDaCasa();
        Patio();
        Mata();
        Cemiterio();
        Acampamento();
        Enfeites();
    }

    // Mais escura e com a nevoa mais perto do que a floresta do comeco
    public override void AoEntrar()
    {
        Color nevoa = Kit.Cor(0x4A4248);
        if (RenderSettings.sun != null)
        {
            RenderSettings.sun.intensity = 1.05f;
            RenderSettings.sun.color = Kit.Cor(0xE8B49A);
        }
        RenderSettings.ambientSkyColor = Kit.Cor(0x76728C);
        RenderSettings.ambientEquatorColor = Kit.Cor(0x6A6064);
        RenderSettings.fogColor = nevoa;
        RenderSettings.fogStartDistance = 9f;
        RenderSettings.fogEndDistance = 52f;
        if (RenderSettings.skybox != null) RenderSettings.skybox.SetColor("_Nevoa", nevoa);
    }

    // ---------- MUROS ----------
    // Trecho de muro ao longo de x ou de z, com lajes tortas em cima
    void Muro(float x1, float z1, float x2, float z2, float alto, float grosso)
    {
        Material m = Pele.Mat("muro", Kit.Cor(0xD2CEC8));
        bool deitado = Mathf.Abs(x2 - x1) > Mathf.Abs(z2 - z1);
        float comprimento = deitado ? x2 - x1 : z2 - z1;
        int partes = Mathf.Max(1, Mathf.RoundToInt(comprimento / 8f));
        float passo = comprimento / partes;
        for (int i = 0; i < partes; i++)
        {
            float c = (i + 0.5f) * passo;
            Vector3 p = new Vector3(deitado ? x1 + c : x1, alto / 2f, deitado ? z1 : z1 + c);
            Vector3 e = deitado ? new Vector3(passo, alto, grosso) : new Vector3(grosso, alto, passo);
            if (m != null) Pele.Caixa(fixo, p, e, m, 3.2f, true, false);
            else Kit.Caixa(fixo, p, e, Pedra, true);
        }
        for (float c = 0f; c < comprimento - 0.3f;)
        {
            float l = Mathf.Min(Random.Range(1f, 2.1f), comprimento - c);
            Vector3 p = new Vector3(deitado ? x1 + c + l / 2f : x1, alto + 0.1f + Random.Range(0f, 0.06f), deitado ? z1 : z1 + c + l / 2f);
            Caixa(fixo, p, deitado ? new Vector3(l - 0.05f, 0.26f, grosso + 0.35f) : new Vector3(grosso + 0.35f, 0.26f, l - 0.05f), Pedra)
                .transform.localRotation = Quaternion.Euler(0f, Random.Range(-2f, 2f), Random.Range(-1.5f, 1.5f));
            c += l;
        }
    }

    void Muros()
    {
        Muro(Esq, Frente, Dir, Frente, Alto, 1.1f);
        Muro(Esq, Fundo, Dir, Fundo, Alto, 1.1f);
        Muro(Esq, Frente, Esq, Fundo, Alto, 1.1f);
        Muro(Dir, Frente, Dir, Fundo, Alto, 1.1f);
        // Ninguem passa por cima
        float l = Dir - Esq, p = Fundo - Frente, meio = (Frente + Fundo) / 2f;
        Parede(new Vector3(Esq, 12f, meio), new Vector3(1f, 20f, p));
        Parede(new Vector3(Dir, 12f, meio), new Vector3(1f, 20f, p));
        Parede(new Vector3(0f, 12f, Frente), new Vector3(l, 20f, 1f));
        Parede(new Vector3(0f, 12f, Fundo), new Vector3(l, 20f, 1f));
    }

    // Os fundos da casa: a porta por onde ele saiu do laboratorio
    void SaidaDaCasa()
    {
        Vector3 c = new Vector3(0f, 0f, Frente + 0.62f);
        Caixa(fixo, c + new Vector3(0f, 2.3f, -0.1f), new Vector3(7f, 4.6f, 0.3f), Bege, true);
        Caixa(fixo, c + new Vector3(0f, 4.7f, 0.1f), new Vector3(7.6f, 0.3f, 1.2f), Pedra);
        for (int s = -1; s <= 1; s += 2)
        {
            Caixa(fixo, c + new Vector3(s * 3.4f, 2.3f, 0f), new Vector3(0.3f, 4.6f, 0.4f), Branco);
            Caixa(fixo, c + new Vector3(s * 0.86f, 1.34f, 0.1f), new Vector3(0.2f, 2.68f, 0.2f), MadeiraEscura);
        }
        Caixa(fixo, c + new Vector3(0f, 2.72f, 0.1f), new Vector3(1.92f, 0.2f, 0.2f), MadeiraEscura);
        Caixa(fixo, c + new Vector3(0f, 0.05f, 0.7f), new Vector3(2.4f, 0.1f, 1.2f), Pedra);
        Transform porta = MontarPorta(raiz, c + new Vector3(0.75f, 0.02f, 0.12f), "porta2");
        porta.localRotation = Quaternion.Euler(0f, 180f, 0f); // de frente para a floresta
        Peca(PrimitiveType.Sphere, fixo, c + new Vector3(1.5f, 2.5f, 0.2f), Vector3.one * 0.24f, Kit.Cor(0xFF6A4A), false, 1.8f);
        Kit.Luz(raiz, c + new Vector3(1.5f, 2.5f, 0.8f), Kit.Cor(0xFF7A54), 9f, 1.7f);
    }

    // ---------- PATIO DO PORTAO ----------
    void Patio()
    {
        const float a = 3.8f, g = 0.9f;
        Muro(PatioEsq, PatioFrente, -VaoDoPortao - 0.5f, PatioFrente, a, g);
        Muro(VaoDoPortao + 0.5f, PatioFrente, PatioDir, PatioFrente, a, g);
        Muro(PatioEsq, PatioFrente, PatioEsq, Fundo, a, g);
        Muro(PatioDir, PatioFrente, PatioDir, Fundo, a, g);
        Parede(new Vector3(PatioEsq, 11f, (PatioFrente + Fundo) / 2f), new Vector3(0.9f, 15f, Fundo - PatioFrente));
        Parede(new Vector3(PatioDir, 11f, (PatioFrente + Fundo) / 2f), new Vector3(0.9f, 15f, Fundo - PatioFrente));

        // Pilares com lampioes vermelhos e o portao de madeira com ferragens
        for (int s = -1; s <= 1; s += 2)
        {
            Vector3 p = new Vector3(s * (VaoDoPortao + 0.5f), 0f, PatioFrente);
            Caixa(fixo, p + Vector3.up * 2.15f, new Vector3(1f, 4.3f, 1.3f), Pedra, true);
            Caixa(fixo, p + Vector3.up * 4.4f, new Vector3(1.3f, 0.25f, 1.6f), Pedra);
            Caixa(fixo, p + new Vector3(0f, 4.75f, 0f), new Vector3(0.3f, 0.45f, 0.3f), Kit.Cor(0xFF5A3C), false, 1.8f);
            Caixa(fixo, p + new Vector3(0f, 5.02f, 0f), new Vector3(0.44f, 0.1f, 0.44f), Metal);
        }
        Kit.Luz(raiz, new Vector3(0f, 3.9f, PatioFrente - 1.6f), Kit.Cor(0xFF6A48), 10f, 1.9f);
        folhaE = Folha(-1f);
        folhaD = Folha(1f);

        // Bau no fundo, em cima de um degrau de pedra
        Caixa(fixo, PosBau + new Vector3(0f, 0.1f, 0.2f), new Vector3(3f, 0.2f, 2f), Pedra, true);
        Transform b = Kit.Grupo("Bau", raiz, PosBau + Vector3.up * 0.2f);
        Caixa(b, new Vector3(0f, 0.04f, 0f), new Vector3(1.3f, 0.08f, 0.8f), MadeiraEscura);
        for (int s = -1; s <= 1; s += 2)
        {
            Caixa(b, new Vector3(0f, 0.32f, s * 0.36f), new Vector3(1.3f, 0.56f, 0.07f), Madeira);
            Caixa(b, new Vector3(s * 0.615f, 0.32f, 0f), new Vector3(0.07f, 0.56f, 0.68f), Madeira);
            Caixa(b, new Vector3(s * 0.45f, 0.32f, -0.4f), new Vector3(0.1f, 0.58f, 0.03f), Metal);
        }
        Kit.Grupo("Corpo do bau", b, new Vector3(0f, 0.45f, 0f)).gameObject.AddComponent<BoxCollider>().size = new Vector3(1.3f, 0.9f, 0.8f);
        tampa = Kit.Grupo("Tampa", b, new Vector3(0f, 0.6f, 0.4f)); // dobradica atras
        Caixa(tampa, new Vector3(0f, 0.09f, -0.4f), new Vector3(1.36f, 0.18f, 0.86f), Madeira);
        Caixa(tampa, new Vector3(0f, 0.2f, -0.4f), new Vector3(1.3f, 0.08f, 0.56f), MadeiraEscura);
        for (int s = -1; s <= 1; s += 2) Caixa(tampa, new Vector3(s * 0.45f, 0.12f, -0.4f), new Vector3(0.1f, 0.26f, 0.9f), Metal);
        Kit.Caixa(tampa, new Vector3(0f, 0f, -0.85f), new Vector3(0.2f, 0.24f, 0.05f), Kit.Cor(0xD0A040));
        chave = Kit.Grupo("Chave da casa", b, new Vector3(0f, 0.34f, 0f));
        Modelo m = Modelo.Carregar("Chave");
        if (m != null) Kit.Forma(m.malha, chave, Vector3.zero, Vector3.one * 1.3f, Color.white).GetComponent<Renderer>().sharedMaterial = m.Pele(Color.white);
        else Kit.Caixa(chave, Vector3.zero, new Vector3(0.5f, 0.04f, 0.12f), Kit.Cor(0xFFCB3D));
        luzDoBau = Kit.Luz(raiz, PosBau + new Vector3(0f, 1.7f, -0.9f), LuzQuente, 7f, 1.5f);

        // Ossos e sangue: ela esta ali ha muito tempo. As pedras servem de protecao.
        Material sangue = Kit.Mat(Kit.Cor(0x4A1013));
        for (int i = 0; i < 16; i++)
        {
            float r = Random.Range(0.3f, 1.3f);
            Vestir(Pele.Disco(), fixo, new Vector3(Random.Range(-5f, 5f), 0.012f + i * 0.001f, Random.Range(17f, 26f)), new Vector3(r, 1f, r * Random.Range(0.5f, 1f)), sangue);
        }
        Color osso = Kit.Cor(0xD8CDB4);
        for (int i = 0; i < 26; i++)
        {
            Vector3 p = new Vector3(Random.Range(-8f, 8f), 0.04f, Random.Range(15f, 29f));
            Kit.Peca(PrimitiveType.Capsule, fixo, p, new Vector3(0.06f, Random.Range(0.14f, 0.26f), 0.06f), osso).transform.localRotation = Quaternion.Euler(90f, Random.Range(0f, 360f), 0f);
            if (i % 5 == 0) Kit.Peca(PrimitiveType.Sphere, fixo, p + new Vector3(0.3f, 0.07f, 0.1f), new Vector3(0.2f, 0.19f, 0.25f), osso);
        }
        Rocha(-5.6f, 18.6f, 1.7f); Rocha(5.8f, 20.6f, 1.8f); Rocha(-5f, 25.2f, 1.5f);
        Arvore(-8.6f, 28.4f, true); Arvore(8.6f, 28.4f, true); Arvore(8.8f, 14.6f, true); Arvore(-8.8f, 14.6f, true);
    }

    Transform Folha(float lado)
    {
        const float l = VaoDoPortao, a = 3.3f;
        Transform t = Kit.Grupo("Folha do portao", raiz, new Vector3(lado * l, 0.05f, PatioFrente));
        Transform q = Kit.Grupo("Tabuas", t, new Vector3(-lado * l / 2f, a / 2f, 0f));
        Kit.Grupo("Solido", q, Vector3.zero).gameObject.AddComponent<BoxCollider>().size = new Vector3(l, a, 0.2f);
        for (int i = 0; i < 6; i++)
            Caixa(q, new Vector3((i - 2.5f) * l / 6f, (i * 37 % 5) * 0.02f, 0f), new Vector3(l / 6f - 0.015f, a, 0.12f), i % 2 == 0 ? Madeira : MadeiraEscura);
        for (int s = -1; s <= 1; s++) Caixa(q, new Vector3(0f, s * 1.2f, -0.09f), new Vector3(l - 0.04f, 0.16f, 0.06f), Metal);
        Peca(PrimitiveType.Cylinder, q, new Vector3(-lado * (l / 2f - 0.22f), -0.3f, -0.13f), new Vector3(0.24f, 0.03f, 0.24f), Metal).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        return t;
    }

    public void AbrirPortao() { portaoAberto = true; }

    public void AbrirBau() { bauAberto = true; }
    public void TirarChave()
    {
        chave.gameObject.SetActive(false);
        luzDoBau.intensity = 0.5f;
    }

    public override void Animar()
    {
        float s = Kit.Suave(2.2f);
        if (portaoAberto) // abre para dentro
        {
            folhaE.localRotation = Quaternion.Slerp(folhaE.localRotation, Quaternion.Euler(0f, -98f, 0f), s);
            folhaD.localRotation = Quaternion.Slerp(folhaD.localRotation, Quaternion.Euler(0f, 98f, 0f), s);
        }
        if (bauAberto) tampa.localRotation = Quaternion.Slerp(tampa.localRotation, Quaternion.Euler(105f, 0f, 0f), Kit.Suave(6f));
    }

    // ---------- FLORESTA ----------
    void Mata()
    {
        List<Vector2> feitas = new List<Vector2>();
        for (int i = 0; i < 2600 && feitas.Count < 135; i++)
        {
            Vector2 p = new Vector2(Random.Range(Esq + 1.9f, Dir - 1.9f), Random.Range(Frente + 2f, Fundo - 2f));
            if (NoPatio(p, 2.2f) || DistanciaDaTrilha(p) < 2.9f) continue;
            bool livre = true;
            foreach (Vector3 c in clareiras) if ((p - new Vector2(c.x, c.y)).magnitude < c.z) livre = false;
            foreach (Vector2 q in feitas) if ((p - q).magnitude < 3.7f) { livre = false; break; }
            if (!livre) continue;
            feitas.Add(p);
            Arvore(p.x, p.y, true);
        }
        FlorestaAoRedor(70, 40f, 54f);
    }

    // No fim da trilha da esquerda. A chave fica mais para o fundo, onde a trilha ja acabou.
    void Cemiterio()
    {
        for (int i = 0; i < 7; i++)
        {
            Transform t = Kit.Grupo("Lapide", fixo, new Vector3(-24.6f + i % 4 * 2f + i / 4 * 0.9f, 0f, 13.4f - i / 4 * 2.9f));
            t.localRotation = Quaternion.Euler(Random.Range(-9f, 9f), Random.Range(-14f, 14f), Random.Range(-10f, 10f));
            Caixa(t, new Vector3(0f, 0.4f, 0f), new Vector3(0.7f, 0.8f, 0.18f), Pedra, true);
            Peca(PrimitiveType.Cylinder, t, new Vector3(0f, 0.8f, 0f), new Vector3(0.7f, 0.09f, 0.7f), Pedra).transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        }
        // Pedras e moitas que escondem o canto da chave
        Rocha(-25.4f, 27.4f, 1.7f); Rocha(-29.9f, 22.8f, 1.3f);
        Arbusto(-25.4f, 25.6f); Arbusto(-30f, 24.4f); Arbusto(-27.2f, 23.4f);
    }

    // No fim da trilha da direita, um acampamento abandonado
    void Acampamento()
    {
        Barraca.Montar(fixo, new Vector3(22.6f, 0f, 23.4f), 200f);
        Caixote(18.4f, 0f, 23f, 14f); Caixote(17.6f, 0f, 21.8f, -20f); Caixote(18.1f, 1f, 22.6f, 35f);
        for (int i = 0; i < 7; i++) // fogueira apagada
        {
            float a = i * Mathf.PI * 2f / 7f;
            Rocha(20.6f + Mathf.Cos(a) * 0.6f, 19f + Mathf.Sin(a) * 0.6f, 0.3f);
        }
        for (int i = 0; i < 3; i++)
            Peca(PrimitiveType.Cylinder, fixo, new Vector3(20.6f, 0.1f, 19f), new Vector3(0.12f, 0.42f, 0.12f), Kit.Cor(0x1C1614)).transform.localRotation = Quaternion.Euler(84f, i * 60f, 0f);
        Barris(new Vector3(26.4f, -18.6f, 1)); Caixote(21.2f, 0f, -18.6f, 24f); Caixote(22.4f, 0f, -19.2f, -8f);
    }

    void Enfeites()
    {
        Poste(3.2f, -20.5f, -1f); Poste(-5.6f, -11f, 1f); Poste(4.4f, 1f, -1f); Poste(-18f, -8.6f, -1f); Poste(-26.6f, 6f, 1f);
        Poste(13f, -5.4f, 1f); Poste(26.4f, 8f, -1f); Poste(19f, -20f, 1f); Poste(24.4f, 19f, -1f);
        Rocha(5f, -11f, 1.2f); Rocha(-9f, -7.6f, 1.3f); Rocha(-16f, 1f, 1.5f); Rocha(14f, 1.6f, 1.2f); Rocha(9f, -15f, 1.4f); Rocha(-5.6f, 8.6f, 1.1f);
        PedrinhasSoltas(70);
        for (int i = 0; i < 26; i++)
        {
            Vector2 p = new Vector2(Random.Range(Esq + 2f, Dir - 2f), Random.Range(Frente + 3f, Fundo - 2f));
            if (!NoPatio(p, 1f) && DistanciaDaTrilha(p) > 2f) Arbusto(p.x, p.y);
        }
        GameObject tronco = Peca(PrimitiveType.Cylinder, fixo, new Vector3(-12f, 0.34f, -15f), new Vector3(0.7f, 1.8f, 0.7f), MadeiraEscura, true);
        tronco.transform.localRotation = Quaternion.Euler(90f, 40f, 0f);
    }
}
