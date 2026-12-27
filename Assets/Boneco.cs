using UnityEngine;

// Corpo articulado (com joelhos e cotovelos) usado pelo jogador e pelos zumbis.
// Nas juntas, angulo X negativo leva o membro para a frente e positivo para tras.
public class Boneco
{
    public Transform raiz, quadril, tronco, cabeca, mao;
    public Transform bracoE, bracoD, antebracoE, antebracoD, coxaE, coxaD, canelaE, canelaD;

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
        quadril.localPosition = new Vector3(0f, 0.92f - Mathf.Abs(s) * 0.07f * amplitude, 0f);
    }

    public void PernasNoAr(float suave)
    {
        Girar(coxaE, -40f, 0f, 0f, suave);
        Girar(canelaE, 60f, 0f, 0f, suave);
        Girar(coxaD, 12f, 0f, 0f, suave);
        Girar(canelaD, 35f, 0f, 0f, suave);
    }
}
