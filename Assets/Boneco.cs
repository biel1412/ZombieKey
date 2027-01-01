using UnityEngine;

// Corpo articulado (com joelhos e cotovelos) usado pelo jogador e pelos zumbis.
// Nas juntas, angulo X negativo leva o membro para a frente e positivo para tras.
public class Boneco
{
    public Transform raiz, quadril, tronco, cabeca, mao;
    public Transform bracoE, bracoD, antebracoE, antebracoD, coxaE, coxaD, canelaE, canelaD, dedosE, dedosD;

    Transform punhoE, punhoD, queixo;
    float alturaQuadril = 0.92f;
    readonly bool detalhado; // true quando usa o modelo com textura

    public struct Cores { public Color pele, camisa, calca, sapato; }

    public Boneco(Transform pai, Cores c, bool mangaCurta)
    {
        raiz = Kit.Grupo("Boneco", pai, Vector3.zero);
        quadril = Kit.Grupo("Quadril", raiz, new Vector3(0f, 0.92f, 0f));
        Kit.Peca(PrimitiveType.Sphere, quadril, Vector3.zero, new Vector3(0.38f, 0.28f, 0.27f), c.calca);

        tronco = Kit.Grupo("Tronco", quadril, new Vector3(0f, 0.05f, 0f));
        Kit.Peca(PrimitiveType.Capsule, tronco, new Vector3(0f, 0.24f, 0f), new Vector3(0.4f, 0.3f, 0.27f), c.camisa);
        Kit.Peca(PrimitiveType.Sphere, tronco, new Vector3(0f, 0.4f, 0f), new Vector3(0.52f, 0.26f, 0.28f), c.camisa);
        Kit.Peca(PrimitiveType.Cylinder, tronco, new Vector3(0f, 0.54f, 0f), new Vector3(0.13f, 0.06f, 0.13f), c.pele);

        cabeca = Kit.Grupo("Cabeca", tronco, new Vector3(0f, 0.58f, 0f));
        Kit.Peca(PrimitiveType.Sphere, cabeca, new Vector3(0f, 0.15f, 0.01f), new Vector3(0.3f, 0.35f, 0.31f), c.pele);
        Kit.Peca(PrimitiveType.Sphere, cabeca, new Vector3(0f, 0.12f, 0.165f), new Vector3(0.05f, 0.06f, 0.06f), c.pele);

        Color antebraco = mangaCurta ? c.pele : c.camisa;
        bracoE = Membro(tronco, new Vector3(-0.26f, 0.42f, 0f), 0.29f, 0.13f, c.camisa);
        bracoD = Membro(tronco, new Vector3(0.26f, 0.42f, 0f), 0.29f, 0.13f, c.camisa);
        antebracoE = Membro(bracoE, new Vector3(0f, -0.28f, 0f), 0.27f, 0.1f, antebraco);
        antebracoD = Membro(bracoD, new Vector3(0f, -0.28f, 0f), 0.27f, 0.1f, antebraco);
        Kit.Peca(PrimitiveType.Sphere, antebracoE, new Vector3(0f, -0.29f, 0f), new Vector3(0.11f, 0.13f, 0.11f), c.pele);
        Kit.Peca(PrimitiveType.Sphere, antebracoD, new Vector3(0f, -0.29f, 0f), new Vector3(0.11f, 0.13f, 0.11f), c.pele);
        mao = Kit.Grupo("Mao", antebracoD, new Vector3(0f, -0.3f, 0f));
        mao.localRotation = Quaternion.Euler(90f, 0f, 0f);

        coxaE = Membro(quadril, new Vector3(-0.11f, -0.04f, 0f), 0.42f, 0.18f, c.calca);
        coxaD = Membro(quadril, new Vector3(0.11f, -0.04f, 0f), 0.42f, 0.18f, c.calca);
        canelaE = Membro(coxaE, new Vector3(0f, -0.41f, 0f), 0.4f, 0.14f, c.calca);
        canelaD = Membro(coxaD, new Vector3(0f, -0.41f, 0f), 0.4f, 0.14f, c.calca);
        Kit.Peca(PrimitiveType.Sphere, canelaE, new Vector3(0f, -0.41f, 0.05f), new Vector3(0.15f, 0.12f, 0.28f), c.sapato);
        Kit.Peca(PrimitiveType.Sphere, canelaD, new Vector3(0f, -0.41f, 0.05f), new Vector3(0.15f, 0.12f, 0.28f), c.sapato);
    }

    // Mesmo esqueleto, mas vestido com o modelo 3D texturizado
    public Boneco(Transform pai, Modelo m, Color tom, string outraRoupa = null)
    {
        detalhado = true;
        Vector3[] j = m.juntas;
        raiz = Kit.Grupo("Boneco", pai, Vector3.zero);
        quadril = Kit.Grupo("Quadril", raiz, j[Modelo.Quadril]);
        alturaQuadril = j[Modelo.Quadril].y;
        tronco = Kit.Grupo("Tronco", quadril, j[Modelo.Tronco] - j[Modelo.Quadril]);
        cabeca = Kit.Grupo("Cabeca", tronco, j[Modelo.Cabeca] - j[Modelo.Tronco]);
        Transform[] ossos = new Transform[j.Length];
        ossos[Modelo.Quadril] = quadril;
        ossos[Modelo.Tronco] = tronco;
        ossos[Modelo.Cabeca] = cabeca;

        for (int lado = 0; lado < 2; lado++) // 0 = esquerda, 1 = direita
        {
            Vector3 ombro = j[Modelo.BracoE + lado], cotovelo = j[Modelo.AntebracoE + lado];
            Vector3 punho = j[Modelo.MaoE + lado], dedos = j[Modelo.DedosE + lado];
            // O ombro abre um pouco o braco, para ele nao entrar no corpo
            Transform o = Kit.Grupo("Ombro", tronco, ombro - j[Modelo.Tronco]);
            Transform b = Kit.Grupo("Braco", o, Vector3.zero);
            Transform a = Kit.Grupo("Antebraco", b, Vector3.down * (cotovelo - ombro).magnitude);
            Transform p = Kit.Grupo("Punho", a, Vector3.down * (punho - cotovelo).magnitude);
            Transform d = Kit.Grupo("Dedos", p, Vector3.down * (dedos - punho).magnitude);
            // Pose da imagem: bracos abertos, em T ou em A
            float gb = Abertura(cotovelo - ombro), ga = Abertura(punho - cotovelo), gp = Abertura(dedos - punho);
            b.localRotation = Quaternion.Euler(0f, 0f, gb);
            a.localRotation = Quaternion.Euler(0f, 0f, ga - gb);
            p.localRotation = Quaternion.Euler(0f, 0f, gp - ga);
            ossos[Modelo.BracoE + lado] = b;
            ossos[Modelo.AntebracoE + lado] = a;
            ossos[Modelo.MaoE + lado] = p;
            ossos[Modelo.DedosE + lado] = d;

            Transform coxa = Kit.Grupo("Coxa", quadril, j[Modelo.CoxaE + lado] - j[Modelo.Quadril]);
            Transform canela = Kit.Grupo("Canela", coxa, j[Modelo.CanelaE + lado] - j[Modelo.CoxaE + lado]);
            ossos[Modelo.CoxaE + lado] = coxa;
            ossos[Modelo.CanelaE + lado] = canela;
            if (lado == 0) { bracoE = b; antebracoE = a; punhoE = p; dedosE = d; coxaE = coxa; canelaE = canela; }
            else
            {
                bracoD = b; antebracoD = a; punhoD = p; dedosD = d; coxaD = coxa; canelaD = canela;
                mao = Kit.Grupo("Mao", p, new Vector3(-0.035f, -0.075f, 0f));
                mao.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }
        }

        if (j.Length > Modelo.Boca) // quem fala tem queixo, e os dentes e o fundo da boca, que ja estao na malha, aparecem quando ele desce
        {
            queixo = Kit.Grupo("Queixo", cabeca, j[Modelo.Queixo] - j[Modelo.Cabeca]);
            Transform boca = Kit.Grupo("Boca", cabeca, j[Modelo.Boca] - j[Modelo.Cabeca]);
            ossos[Modelo.Queixo] = queixo;
            ossos[Modelo.Boca] = boca;
        }

        GameObject g = Kit.Grupo("Pele", raiz, Vector3.zero).gameObject;
        if (m.malha.bindposes == null || m.malha.bindposes.Length == 0)
        {
            Matrix4x4[] pose = new Matrix4x4[ossos.Length];
            for (int i = 0; i < ossos.Length; i++) pose[i] = ossos[i].worldToLocalMatrix * g.transform.localToWorldMatrix;
            m.malha.bindposes = pose;
        }
        SkinnedMeshRenderer r = g.AddComponent<SkinnedMeshRenderer>();
        r.bones = ossos;
        r.rootBone = quadril;
        r.sharedMesh = m.malha;
        r.sharedMaterial = m.Pele(tom, outraRoupa);
        r.updateWhenOffscreen = true;

        bracoE.localRotation = bracoD.localRotation = Quaternion.identity;
        antebracoE.localRotation = antebracoD.localRotation = Quaternion.identity;
        punhoE.localRotation = punhoD.localRotation = Quaternion.identity;
        bracoE.parent.localRotation = Quaternion.Euler(0f, 0f, -9f);
        bracoD.parent.localRotation = Quaternion.Euler(0f, 0f, 9f);
        Dedos(20f, 20f, 1f);
    }

    // Angulo do osso em relacao ao braco caido: 90 e o braco direito aberto em T
    static float Abertura(Vector3 osso) { return Mathf.Atan2(osso.x, -osso.y) * 180f / Mathf.PI; }

    // Leva o punho ate um ponto do mundo. A dica diz para que lado o cotovelo dobra, e a mao pode apontar para outra direcao.
    // Com a palma dada, a mao gira para encostar nela, e o antebraco divide o giro para a pele nao torcer no punho.
    public void Alcancar(bool direita, Vector3 alvo, Vector3 dica, float suave, Vector3 mao = default(Vector3), Vector3 palma = default(Vector3))
    {
        Transform b = direita ? bracoD : bracoE, a = direita ? antebracoD : antebracoE, p = direita ? punhoD : punhoE;
        float braco = (a.position - b.position).magnitude, antebraco = p != null ? (p.position - a.position).magnitude : 0.29f;
        Vector3 ate = alvo - b.position;
        float dist = Mathf.Clamp(ate.magnitude, 0.08f, braco + antebraco - 0.005f);
        Vector3 reto = ate.normalized, lado = Perpendicular(dica, reto);
        float co = Mathf.Clamp((braco * braco + dist * dist - antebraco * antebraco) / (2f * braco * dist), -1f, 1f);
        Vector3 cotovelo = reto * braco * co + lado * braco * Mathf.Sqrt(1f - co * co);
        Vector3 resto = (reto * dist - cotovelo).normalized;
        // O cotovelo dobra para a frente do osso, entao a frente dos dois sai do mesmo eixo
        Vector3 cimaB = -cotovelo.normalized, eixo = Vector3.Cross(cimaB, Perpendicular(resto, cimaB));
        b.rotation = Quaternion.Slerp(b.rotation, Quaternion.LookRotation(Vector3.Cross(eixo, cimaB), cimaB), suave);
        Quaternion giroA = Quaternion.LookRotation(Vector3.Cross(eixo, -resto), -resto);
        if (p != null && palma.sqrMagnitude > 0.01f)
        {
            mao = mao.normalized;
            Vector3 x = Perpendicular(direita ? -palma : palma, mao);
            Quaternion giroP = Quaternion.LookRotation(Vector3.Cross(x, -mao), -mao);
            Quaternion torcido = Quaternion.LookRotation(Vector3.Cross(Perpendicular(x, resto), -resto), -resto);
            a.rotation = Quaternion.Slerp(a.rotation, Quaternion.Slerp(giroA, torcido, 0.5f), suave);
            p.rotation = Quaternion.Slerp(p.rotation, giroP, suave);
            return;
        }
        a.rotation = Quaternion.Slerp(a.rotation, giroA, suave);
        if (p == null || mao.sqrMagnitude < 0.01f) return;
        mao = mao.normalized;
        p.rotation = Quaternion.Slerp(p.rotation, Quaternion.LookRotation(Perpendicular(a.forward, mao), -mao), suave);
    }

    // Abre a boca: 0 fechada, 1 bem aberta
    public void Boca(float abertura, float suave)
    {
        if (queixo != null) Girar(queixo, abertura * 6f, 0f, 0f, suave);
    }

    // Mexe a boca acompanhando as letras da fala. Vogais abrem, e M, B e P fecham.
    // Nao ha voz gravada: a boca segue o ritmo de quem le a frase em voz alta.
    public static float BocaNaFala(string texto, float segundos)
    {
        const float LetrasPorSegundo = 14f;
        float onde = segundos * LetrasPorSegundo;
        int i = (int)onde;
        if (texto == null || i >= texto.Length) return 0f;
        float agora = Abertura(texto[i]), depois = i + 1 < texto.Length ? Abertura(texto[i + 1]) : 0f;
        return Mathf.Lerp(agora, depois, onde - i);
    }

    static float Abertura(char letra)
    {
        letra = char.ToLowerInvariant(letra);
        if ("aáàâã".IndexOf(letra) >= 0) return 1f;
        if ("eéêoóôõ".IndexOf(letra) >= 0) return 0.75f;
        if ("iíuú".IndexOf(letra) >= 0) return 0.4f;
        if ("mbp".IndexOf(letra) >= 0) return 0f;
        return char.IsLetter(letra) ? 0.25f : 0f;
    }

    public void SoltarPunhos(float suave)
    {
        if (!detalhado) return;
        Girar(punhoE, 0f, 0f, 0f, suave);
        Girar(punhoD, 0f, 0f, 0f, suave);
    }

    static Vector3 Perpendicular(Vector3 v, Vector3 eixo) { return (v - eixo * Vector3.Dot(v, eixo)).normalized; }

    // Ajoelhado: coxas quase em pe e canelas no chao
    public void Ajoelhar(float suave)
    {
        Girar(coxaE, -28f, -4f, 0f, suave);
        Girar(coxaD, -28f, 4f, 0f, suave);
        Girar(canelaE, 116f, 0f, 0f, suave);
        Girar(canelaD, 116f, 0f, 0f, suave);
        quadril.localPosition = Vector3.Lerp(quadril.localPosition, new Vector3(0f, 0.46f, 0f), suave);
    }

    // Fecha os dedos em direcao a palma, em graus
    public void Dedos(float esquerda, float direita, float suave)
    {
        if (!detalhado) return;
        Girar(dedosE, 0f, 0f, esquerda, suave);
        Girar(dedosD, 0f, 0f, -direita, suave);
    }

    static Transform Membro(Transform pai, Vector3 pos, float comprimento, float grossura, Color cor)
    {
        Transform t = Kit.Grupo("Junta", pai, pos);
        Kit.Peca(PrimitiveType.Capsule, t, new Vector3(0f, -comprimento / 2f, 0f),
                 new Vector3(grossura, comprimento / 2f + grossura * 0.25f, grossura), cor);
        return t;
    }

    public static void Girar(Transform t, float x, float y, float z, float suave)
    {
        t.localRotation = Quaternion.Slerp(t.localRotation, Quaternion.Euler(x, y, z), suave);
    }

    // passo: ciclo da caminhada; amplitude: 0 parado, 1 correndo
    public void Pernas(float passo, float amplitude, float suave)
    {
        float s = Mathf.Sin(passo), c = Mathf.Cos(passo), abre = 48f * amplitude;
        Girar(coxaE, -s * abre - 4f * amplitude, 0f, 0f, suave);
        Girar(coxaD, s * abre - 4f * amplitude, 0f, 0f, suave);
        Girar(canelaE, 4f + Mathf.Max(0f, c) * 75f * amplitude, 0f, 0f, suave);
        Girar(canelaD, 4f + Mathf.Max(0f, -c) * 75f * amplitude, 0f, 0f, suave);
        quadril.localPosition = new Vector3(0f, alturaQuadril - Mathf.Abs(s) * 0.07f * amplitude, 0f);
    }

    public void PernasNoAr(float suave)
    {
        Girar(coxaE, -40f, 0f, 0f, suave);
        Girar(canelaE, 60f, 0f, 0f, suave);
        Girar(coxaD, 12f, 0f, 0f, suave);
        Girar(canelaD, 35f, 0f, 0f, suave);
    }
}
