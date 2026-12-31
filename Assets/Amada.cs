using UnityEngine;

// A amada do personagem: ferida na fase 1, zumbi no reencontro da fase 5.
public class Amada : MonoBehaviour
{
    public enum Pose { Ferida, Zumbi, Curada, Abraco, Caida }

    public Pose pose;
    public Transform abracado; // quem ela abraca
    Boneco boneco;
    Modelo modelo;
    Fase fase;
    SkinnedMeshRenderer pele;
    CapsuleCollider corpo;

    public static Amada Criar(Transform pai, Vector3 onde, Vector3 olhandoPara, Pose pose)
    {
        Amada a = Kit.Grupo("Amada", pai, onde).gameObject.AddComponent<Amada>();
        a.fase = pai.GetComponent<Fase>();
        a.Montar();
        a.Vestir(pose == Pose.Zumbi);
        a.pose = pose;
        a.OlharPara(olhandoPara, 1f);
        return a;
    }

    void Montar()
    {
        modelo = Modelo.Carregar("Amada");
        if (modelo != null) boneco = new Boneco(transform, modelo, Color.white);
        else // boneco simples, sem os arquivos do modelo
        {
            Boneco.Cores c;
            c.pele = Kit.Cor(0xE0B090); c.camisa = Kit.Cor(0x1C1A1E); c.calca = Kit.Cor(0x7C9CC4); c.sapato = Kit.Cor(0x2A2226);
            boneco = new Boneco(transform, c, true);
            Kit.Peca(PrimitiveType.Sphere, boneco.cabeca, new Vector3(0f, 0.17f, -0.04f), new Vector3(0.36f, 0.42f, 0.32f), Kit.Cor(0xA9814E));
        }
        pele = GetComponentInChildren<SkinnedMeshRenderer>();
        // Curativo em cima da mordida
        Kit.Peca(PrimitiveType.Cylinder, boneco.antebracoE, new Vector3(0f, -0.1f, 0f), new Vector3(0.098f, 0.045f, 0.098f), Kit.Cor(0xD9CDB8));
        Kit.Peca(PrimitiveType.Sphere, boneco.antebracoE, new Vector3(-0.012f, -0.1f, 0.028f), new Vector3(0.06f, 0.055f, 0.06f), Kit.Cor(0x7A1518));
        corpo = gameObject.AddComponent<CapsuleCollider>();
        corpo.height = 1.7f;
        corpo.radius = 0.3f;
        corpo.center = new Vector3(0f, 0.85f, 0f);
    }

    // Troca so a textura: normal ou zumbi
    public void Vestir(bool zumbi)
    {
        if (pele != null) pele.sharedMaterial = modelo.Pele(Color.white, zumbi ? "Amada/zumbi" : null);
    }

    public void SemColisao() { corpo.enabled = false; }

    public void OlharPara(Vector3 ponto, float suave)
    {
        Vector3 d = ponto - transform.position;
        d.y = 0f;
        if (d.sqrMagnitude > 0.001f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), suave);
    }

    void Update()
    {
        float s = Kit.Suave(9f), t = Time.time, respira = Mathf.Sin(t * 1.9f);
        boneco.Boca(fase != null && fase.NaCena ? fase.cena.BocaDe("ELA") : 0f, Kit.Suave(22f));
        if (pose == Pose.Caida)
        {
            // Cai para tras e fica deitada
            Vector3 frente = transform.forward;
            frente.y = 0f;
            if (frente.sqrMagnitude > 0.05f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(frente.normalized) * Quaternion.Euler(-88f, 0f, 0f), Kit.Suave(5f));
            Vector3 p = transform.position;
            p.y = Mathf.Lerp(p.y, 0.12f, Kit.Suave(5f));
            transform.position = p;
            boneco.Pernas(0f, 0f, s);
            Boneco.Girar(boneco.tronco, 0f, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, 0f, 24f, 0f, s);
            Boneco.Girar(boneco.bracoE, -4f, 0f, -22f, s);
            Boneco.Girar(boneco.bracoD, -4f, 0f, 26f, s);
            Boneco.Girar(boneco.antebracoE, -14f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -10f, 0f, 0f, s);
            return;
        }

        boneco.Pernas(0f, 0f, s);
        if (pose == Pose.Zumbi)
        {
            Boneco.Girar(boneco.tronco, 14f + Mathf.Sin(t * 1.3f) * 3f, Mathf.Sin(t * 0.9f) * 6f, 4f, s);
            Boneco.Girar(boneco.cabeca, -8f, Mathf.Sin(t * 0.8f) * 8f, 14f + Mathf.Sin(t * 1.7f) * 5f, s);
            Boneco.Girar(boneco.bracoE, -62f + Mathf.Sin(t * 2.1f) * 8f, 6f, 0f, s);
            Boneco.Girar(boneco.bracoD, -40f + Mathf.Sin(t * 1.6f) * 8f, -6f, 0f, s);
            Boneco.Girar(boneco.antebracoE, -18f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -34f, 0f, 0f, s);
        }
        else if (pose == Pose.Abraco && abracado != null)
        {
            Boneco.Girar(boneco.tronco, 4f + respira * 0.6f, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, 6f, -28f, -8f, s);
            Vector3 costas = abracado.position + transform.forward * 0.12f, lado = transform.right;
            boneco.Alcancar(false, costas + Vector3.up * 1.36f - lado * 0.13f, Vector3.down - lado * 2f, s, lado + Vector3.up * 0.3f);
            boneco.Alcancar(true, costas + Vector3.up * 1.24f + lado * 0.14f, Vector3.down + lado * 2f, s, -lado);
        }
        else if (pose == Pose.Ferida) // segura o braco mordido
        {
            Boneco.Girar(boneco.tronco, 7f + respira, 0f, -2f, s);
            Boneco.Girar(boneco.cabeca, 6f + respira, Mathf.Sin(t * 0.5f) * 5f, 3f, s);
            // Os dois cotovelos ficam para fora, ao lado do corpo, e as maos se encontram na frente da barriga
            Vector3 frente = transform.position + transform.forward * 0.25f, lado = transform.right;
            boneco.Alcancar(false, frente + Vector3.up * 1.09f - lado * 0.05f, Vector3.down - lado * 2f, s, lado + Vector3.up * 0.35f);
            boneco.Alcancar(true, frente + Vector3.up * 1.03f + lado * 0.03f, Vector3.down + lado * 2f, s, Vector3.up * 0.3f - lado);
        }
        else
        {
            Boneco.Girar(boneco.tronco, 2f + respira, 0f, 0f, s);
            Boneco.Girar(boneco.cabeca, 0f, 0f, 0f, s);
            Boneco.Girar(boneco.bracoE, -8f, 0f, -3f, s);
            Boneco.Girar(boneco.bracoD, -8f, 0f, 3f, s);
            Boneco.Girar(boneco.antebracoE, -14f, 0f, 0f, s);
            Boneco.Girar(boneco.antebracoD, -14f, 0f, 0f, s);
        }
    }
}
