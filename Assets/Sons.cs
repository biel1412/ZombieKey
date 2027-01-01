using UnityEngine;

// Todos os sons sao calculados aqui, sem nenhum arquivo de audio.
public static class Sons
{
    const int Taxa = 22050;
    static AudioClip tiro, vazio, passo, chave, dano, gemido, acerto, cura, vento, recarga, doze, bipe, erro, trava, choro, tema, rugido, coracao;

    delegate float Onda(float t);

    static AudioClip Criar(ref AudioClip guardado, string nome, float duracao, Onda onda)
    {
        if (guardado != null) return guardado;
        float[] d = new float[(int)(Taxa * duracao)];
        for (int i = 0; i < d.Length; i++)
        {
            float fim = Mathf.Clamp01((d.Length - i) / 200f);
            d[i] = Mathf.Clamp(onda(i / (float)Taxa) * fim, -1f, 1f);
        }
        guardado = AudioClip.Create(nome, d.Length, 1, Taxa, false);
        guardado.SetData(d, 0);
        return guardado;
    }

    static float Seno(float hz, float t) { return Mathf.Sin(t * hz * Mathf.PI * 2f); }
    static float Ruido() { return Random.Range(-1f, 1f); }

    public static AudioClip Tiro { get { return Criar(ref tiro, "Tiro", 0.35f, t => Ruido() * Mathf.Exp(-t * 22f) * 0.8f + Seno(110f - t * 150f, t) * Mathf.Exp(-t * 14f) * 0.6f); } }
    public static AudioClip Doze { get { return Criar(ref doze, "Doze", 0.75f, t => Ruido() * Mathf.Exp(-t * 11f) + Seno(75f - t * 60f, t) * Mathf.Exp(-t * 9f) * 0.8f + (t > 0.42f ? Ruido() * Mathf.Exp(-(t - 0.42f) * 60f) * 0.4f : 0f)); } }
    public static AudioClip Bipe { get { return Criar(ref bipe, "Bipe", 0.09f, t => Seno(1180f, t) * 0.25f); } }
    public static AudioClip Erro { get { return Criar(ref erro, "Erro", 0.4f, t => (Seno(196f, t) > 0f ? 0.2f : -0.2f) * (t > 0.15f && t < 0.21f ? 0f : 1f)); } }
    public static AudioClip Trava { get { return Criar(ref trava, "Trava", 0.9f, t => Ruido() * Mathf.Exp(-t * 60f) * 0.6f + Ruido() * 0.12f * Mathf.Sin(Mathf.Clamp01(t / 0.9f) * Mathf.PI) + Seno(70f, t) * 0.15f * Mathf.Exp(-t * 3f)); } }
    public static AudioClip Vazio { get { return Criar(ref vazio, "Vazio", 0.06f, t => Ruido() * Mathf.Exp(-t * 120f) * 0.5f); } }
    public static AudioClip Chave { get { return Criar(ref chave, "Chave", 0.8f, t => Seno(t < 0.12f ? 523f : t < 0.24f ? 659f : t < 0.36f ? 784f : 1047f, t) * Mathf.Exp(-t * 3f) * 0.35f); } }
    public static AudioClip Cura { get { return Criar(ref cura, "Cura", 0.5f, t => Seno(440f + t * 600f, t) * Mathf.Exp(-t * 4f) * 0.3f); } }
    public static AudioClip Recarga { get { return Criar(ref recarga, "Recarga", 0.3f, t => Ruido() * (Mathf.Exp(-t * 90f) + (t > 0.14f ? Mathf.Exp(-(t - 0.14f) * 70f) : 0f)) * 0.6f); } }
    public static AudioClip Dano { get { return Criar(ref dano, "Dano", 0.25f, t => (Seno(140f - t * 200f, t) + Ruido() * 0.4f) * Mathf.Exp(-t * 14f) * 0.7f); } }

    public static AudioClip Passo
    {
        get
        {
            float f = 0f;
            return Criar(ref passo, "Passo", 0.12f, t => { f += (Ruido() - f) * 0.18f; return f * Mathf.Exp(-t * 35f) * 0.9f; });
        }
    }

    public static AudioClip Acerto
    {
        get
        {
            float f = 0f;
            return Criar(ref acerto, "Acerto", 0.18f, t => { f += (Ruido() - f) * 0.3f; return (f + Seno(90f, t) * 0.6f) * Mathf.Exp(-t * 22f); });
        }
    }

    public static AudioClip Gemido
    {
        get
        {
            float fase = 0f, f = 0f;
            return Criar(ref gemido, "Gemido", 1.3f, t =>
            {
                fase += (85f + 18f * Mathf.Sin(t * 5f) - t * 18f + Ruido() * 12f) / Taxa;
                float serra = (fase - Mathf.Floor(fase)) * 2f - 1f;
                f += (serra + Ruido() * 0.25f - f) * 0.12f;
                return f * Mathf.Sin(Mathf.Clamp01(t / 1.3f) * Mathf.PI) * 1.4f;
            });
        }
    }

    // Urro grosso de varias gargantas juntas
    public static AudioClip Rugido
    {
        get
        {
            float a = 0f, b = 0f, c = 0f, f = 0f;
            return Criar(ref rugido, "Rugido", 2.2f, t =>
            {
                float sobe = Mathf.Sin(Mathf.Clamp01(t / 2.2f) * Mathf.PI), treme = Ruido() * 9f;
                a += (48f + 14f * sobe + treme) / Taxa;
                b += (71f + 22f * sobe + 6f * Mathf.Sin(t * 9f) + treme) / Taxa;
                c += (103f - t * 14f + 8f * Mathf.Sin(t * 6f) + treme) / Taxa;
                float serra = (a - Mathf.Floor(a) + b - Mathf.Floor(b) + c - Mathf.Floor(c)) * 0.8f - 1.2f;
                f += (serra + Ruido() * 0.35f - f) * 0.16f;
                return f * sobe * 1.3f;
            });
        }
    }

    public static AudioClip Coracao { get { return Criar(ref coracao, "Coracao", 0.6f, t => Seno(52f, t) * Mathf.Exp(-t * 16f) * 0.9f + (t > 0.25f ? Seno(44f, t) * Mathf.Exp(-(t - 0.25f) * 14f) * 0.7f : 0f)); } }

    // Solucos: ar tremido com um fio de voz que vai caindo
    public static AudioClip Choro
    {
        get
        {
            float f = 0f;
            return Criar(ref choro, "Choro", 2.4f, t =>
            {
                f += (Ruido() - f) * 0.25f;
                float n = t % 0.8f, puxada = Mathf.Sin(Mathf.Clamp01(n / 0.5f) * Mathf.PI) * (0.6f + 0.4f * Mathf.Sin(t * 38f));
                return puxada * (f * 0.5f + Seno(290f - n * 90f, t) * 0.12f);
            });
        }
    }

    // Musica curta do final: quatro acordes lentos
    static readonly float[] Acordes = { 262f, 330f, 392f, 196f, 247f, 294f, 220f, 262f, 330f, 175f, 220f, 262f };
    public static AudioClip Tema
    {
        get
        {
            return Criar(ref tema, "Tema", 12f, t =>
            {
                int a = Mathf.Min(3, (int)(t / 3f));
                float n = t - a * 3f, soma = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float d = n - i * 0.35f;
                    if (d > 0f) soma += (Seno(Acordes[a * 3 + i], t) + Seno(Acordes[a * 3 + i] * 2f, t) * 0.3f) * Mathf.Exp(-d * 1.1f) * Mathf.Clamp01(d * 40f);
                }
                return soma * 0.16f * Mathf.Clamp01((3f - n) * 10f);
            });
        }
    }

    public static AudioClip Vento
    {
        get
        {
            float f = 0f;
            return Criar(ref vento, "Vento", 6f, t =>
            {
                f += (Ruido() - f) * 0.02f;
                return f * (0.7f + 0.3f * Mathf.Sin(t / 6f * Mathf.PI * 4f)) * Mathf.Clamp01(t * 4f) * Mathf.Clamp01((6f - t) * 4f);
            });
        }
    }
}
