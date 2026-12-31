using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Modelo 3D com textura, lido de Assets/Resources/<nome>/malha.bytes e textura.jpg.
// Foi montado a partir das imagens de frente e de costas de cada personagem.
public class Modelo
{
    // Ordem das juntas no arquivo
    public const int Quadril = 0, Tronco = 1, Cabeca = 2, BracoE = 3, BracoD = 4, AntebracoE = 5, AntebracoD = 6,
                     CoxaE = 7, CoxaD = 8, CanelaE = 9, CanelaD = 10, MaoE = 11, MaoD = 12, DedosE = 13, DedosD = 14,
                     Queixo = 15, Boca = 16; // so em quem fala: a boca e um ponto entre os labios, sem pele presa

    static readonly Dictionary<string, Modelo> prontos = new Dictionary<string, Modelo>();

    public Vector3[] juntas;
    public Mesh malha;
    Texture2D textura;
    readonly Dictionary<string, Material> tons = new Dictionary<string, Material>();

    // Devolve null se os arquivos nao existirem; ai o jogo usa o boneco simples
    public static Modelo Carregar(string nome)
    {
        Modelo m;
        if (prontos.TryGetValue(nome, out m) && m.malha != null) return m;
        TextAsset dados = Resources.Load<TextAsset>(nome + "/malha");
        Texture2D textura = Resources.Load<Texture2D>(nome + "/textura");
        if (dados == null || textura == null) return null;
        m = new Modelo();
        m.textura = textura;
        m.Ler(dados.bytes);
        prontos[nome] = m;
        return m;
    }

    void Ler(byte[] bytes)
    {
        using (BinaryReader r = new BinaryReader(new MemoryStream(bytes)))
        {
            int nj = r.ReadInt32(), nv = r.ReadInt32(), nt = r.ReadInt32();
            juntas = new Vector3[nj];
            for (int i = 0; i < nj; i++) juntas[i] = Ponto(r);
            Vector3[] v = new Vector3[nv], n = new Vector3[nv];
            Vector2[] uv = new Vector2[nv];
            BoneWeight[] pesos = new BoneWeight[nv];
            for (int i = 0; i < nv; i++)
            {
                v[i] = Ponto(r);
                n[i] = Ponto(r);
                uv[i] = new Vector2(r.ReadSingle(), r.ReadSingle());
                BoneWeight w = new BoneWeight();
                w.boneIndex0 = r.ReadByte(); w.boneIndex1 = r.ReadByte(); w.boneIndex2 = r.ReadByte();
                w.weight0 = r.ReadSingle(); w.weight1 = r.ReadSingle(); w.weight2 = r.ReadSingle();
                pesos[i] = w;
            }
            int[] t = new int[nt * 3];
            for (int i = 0; i < t.Length; i++) t[i] = r.ReadInt32();
            malha = new Mesh();
            malha.vertices = v;
            malha.normals = n;
            malha.uv = uv;
            if (nj > 1) malha.boneWeights = pesos; // objetos, como a chave, nao tem esqueleto
            malha.triangles = t;
            malha.RecalculateBounds();
        }
    }

    static Vector3 Ponto(BinaryReader r)
    {
        float x = r.ReadSingle(), y = r.ReadSingle(), z = r.ReadSingle();
        return new Vector3(x, y, z);
    }

    // A chave, sem esqueleto, e de metal gasto
    Material Pele3D() { return juntas.Length > 1 ? global::Pele.Realista(0.0035f, 0.3f, 0.15f, 22f, 0.2f) : global::Pele.Realista(0.004f, 0.75f, 0.5f, 6f, 0.15f); }

    // outraRoupa: imagem em Resources usada no lugar da textura normal
    public Material Pele(Color tom, string outraRoupa = null)
    {
        string chave = tom.r + "|" + tom.g + "|" + tom.b + "|" + outraRoupa;
        Material m;
        if (tons.TryGetValue(chave, out m) && m != null) return m;
        // Pele e roupa: relevo baixo, um pouco de brilho e textura fina
        m = Pele3D() ?? new Material(Kit.Mat(Color.white));
        Texture2D outra = outraRoupa == null ? null : Resources.Load<Texture2D>(outraRoupa);
        m.mainTexture = outra != null ? outra : textura;
        m.color = tom;
        tons[chave] = m;
        return m;
    }
}
