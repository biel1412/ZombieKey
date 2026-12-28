using UnityEngine;

// Coisas que o jogador pega do chao: chave, caixa de balas, kit de vida e diamante.
public class Item : MonoBehaviour
{
    public enum Tipo { Chave, Balas, Vida, Diamante }
    public Tipo tipo;
    float altura;

    public Color Cor { get { return Kit.Cor(tipo == Tipo.Diamante ? 0xFF3B5C : tipo == Tipo.Chave ? 0xFFCB3D : tipo == Tipo.Balas ? 0xE8A53A : 0xE8463C); } }

    public static Item Criar(Transform pai, Tipo tipo, Vector2 onde, float chao = 0f)
    {
        float y = tipo == Tipo.Chave ? 0.642f : tipo == Tipo.Diamante ? 1.2f : 0.75f;
        y += chao;
        Transform t = Kit.Grupo(tipo.ToString(), pai, new Vector3(onde.x, y, onde.y));
        Item it = t.gameObject.AddComponent<Item>();
        it.tipo = tipo;
        it.altura = y;
        if (tipo == Tipo.Chave) it.Chave(pai);
        else if (tipo == Tipo.Balas) it.CaixaDeBalas();
        else if (tipo == Tipo.Diamante) it.Diamante();
        else it.KitDeVida();
        return it;
    }

    void Update()
    {
        if (tipo == Tipo.Chave) return; // fica parada em cima do toco
        transform.Rotate(0f, 80f * Time.deltaTime, 0f, Space.World);
        Vector3 p = transform.localPosition;
        p.y = altura + Mathf.Sin(Time.time * 2.2f + p.x) * 0.07f;
        transform.localPosition = p;
    }

    void Chave(Transform pai)
    {
        // Toco de arvore embaixo da chave
        Vector3 p = new Vector3(transform.localPosition.x, 0f, transform.localPosition.z);
        Kit.Peca(PrimitiveType.Cylinder, pai, p + Vector3.up * 0.3f, new Vector3(0.9f, 0.3f, 0.9f), Kit.Cor(0x4F321D), true)
            .GetComponent<Renderer>().sharedMaterial = Pele.Mat("casca", Color.white) ?? Kit.Mat(Kit.Cor(0x4F321D));
        Kit.Peca(PrimitiveType.Cylinder, pai, p + Vector3.up * 0.61f, new Vector3(0.8f, 0.02f, 0.8f), Kit.Cor(0xB08A5C));

        // Deitada no toco, cada uma virada para um lado
        transform.localRotation = Quaternion.Euler(0f, p.x * 47f + p.z * 31f, 0f);
        Modelo m = Modelo.Carregar("Chave");
        if (m != null) Kit.Forma(m.malha, transform, Vector3.zero, Vector3.one, Color.white).GetComponent<Renderer>().sharedMaterial = m.Pele(Color.white);
        else
        {
            Kit.Caixa(transform, Vector3.zero, new Vector3(0.5f, 0.03f, 0.04f), Cor);
            Kit.Caixa(transform, new Vector3(-0.2f, 0f, 0f), new Vector3(0.14f, 0.03f, 0.18f), Cor);
            Kit.Caixa(transform, new Vector3(0.18f, 0f, -0.06f), new Vector3(0.1f, 0.03f, 0.1f), Cor);
        }
        // Luz fraca, para dar para achar de longe
        Kit.Luz(transform, Vector3.up * 1.3f, Kit.Cor(0xFFD890), 4f, 0.7f);
    }

    void CaixaDeBalas()
    {
        Transform t = transform;
        Color verde = Kit.Cor(0x4E5B35), latao = Kit.Cor(0xE8A53A);
        Kit.Caixa(t, Vector3.zero, new Vector3(0.52f, 0.28f, 0.3f), verde);
        Kit.Caixa(t, new Vector3(0f, 0.15f, 0f), new Vector3(0.55f, 0.05f, 0.33f), Kit.Cor(0x3A4528));
        Kit.Caixa(t, new Vector3(0f, 0f, 0f), new Vector3(0.36f, 0.12f, 0.31f), latao, false, 0.35f);
        for (int i = 0; i < 5; i++) // balas em pe em cima da caixa
        {
            float x = -0.16f + i * 0.08f;
            Kit.Peca(PrimitiveType.Cylinder, t, new Vector3(x, 0.24f, 0f), new Vector3(0.055f, 0.07f, 0.055f), latao, false, 0.5f);
            Kit.Peca(PrimitiveType.Sphere, t, new Vector3(x, 0.32f, 0f), new Vector3(0.05f, 0.09f, 0.05f), Kit.Cor(0xB8652A), false, 0.3f);
        }
    }

    void Diamante()
    {
        // Vermelho, como no desenho: coroa em cima e ponta embaixo
        Kit.Forma(Kit.Diamante(), transform, Vector3.zero, Vector3.one * 0.5f, Cor, 0.7f);
        Kit.Luz(transform, Vector3.up * 0.3f, Cor, 4f, 1.2f);
    }

    void KitDeVida()
    {
        Transform t = transform;
        Color vermelho = Kit.Cor(0xD8272F);
        Kit.Caixa(t, Vector3.zero, new Vector3(0.6f, 0.42f, 0.26f), Color.white, false, 0.25f);
        Kit.Caixa(t, Vector3.zero, new Vector3(0.3f, 0.1f, 0.28f), vermelho, false, 0.7f);
        Kit.Caixa(t, Vector3.zero, new Vector3(0.1f, 0.3f, 0.28f), vermelho, false, 0.7f);
        Kit.Caixa(t, new Vector3(0f, 0.25f, 0f), new Vector3(0.22f, 0.06f, 0.07f), Kit.Cor(0x3B3A40));
    }
}
