using System;
using System.Collections.Generic;
using UnityEngine;

// Cena sem controle do jogador: conversas, escolhas, camera parada e o final do jogo.
// A fase coloca os passos na fila (Falar, Esperar, Escolher, Fazer) e a Tela desenha o que estiver aqui.
public class Cena
{
    class Passo
    {
        public string quem, texto;      // fala
        public string[] opcoes;         // escolha
        public Action<int> aoEscolher;
        public float duracao;           // espera
        public Action inicio;
        public Action<float> durante;   // recebe de 0 a 1
    }

    const float Folga = 0.25f; // o clique que abriu a fala nao pode fechar a propria fala

    readonly Queue<Passo> fila = new Queue<Passo>();
    Passo atual;
    float comecou;

    // ---------- O QUE A TELA MOSTRA ----------
    public string Quem { get { return atual == null ? null : atual.quem; } }
    public string Texto { get { return atual == null ? null : atual.texto; } }
    // Quanto a boca de alguem esta aberta agora, de 0 a 1. So mexe na fala dessa pessoa.
    public float BocaDe(string quem)
    {
        return atual == null || atual.opcoes != null || atual.quem != quem ? 0f : Boneco.BocaNaFala(atual.texto, Time.time - comecou);
    }
    public string[] Opcoes { get { return atual == null ? null : atual.opcoes; } }
    public float escuro;                // 0 mostra o jogo, 1 cobre tudo de preto
    public string final;                // frase embaixo do FIM
    public float inicioDoFinal = -1f;   // -1 enquanto o final nao apareceu
    public string recadoDoFinal = "";
    public bool TemFinal { get { return inicioDoFinal >= 0f; } }
    public bool Vazia { get { return atual == null && fila.Count == 0; } }

    // ---------- CAMERA ----------
    public Vector3 camera, alvo;
    public float abertura = 45f;

    // Por cima do ombro de um, olhando para o outro. O lado mantem a camera sempre do mesmo lado dos dois.
    public void PorCimaDoOmbro(Vector3 de, Vector3 para, float lado)
    {
        Vector3 frente = (para - de).normalized, direita = Vector3.Cross(Vector3.up, frente);
        camera = de - frente * 0.95f + direita * 0.55f * lado + Vector3.up * 1.72f;
        alvo = para - direita * 0.12f * lado + Vector3.up * 1.42f;
        abertura = 40f;
    }

    // ---------- FILA ----------
    public void Falar(string quem, string texto, Action inicio = null) { fila.Enqueue(new Passo { quem = quem, texto = texto, inicio = inicio }); }
    public void Escolher(string pergunta, string[] opcoes, Action<int> aoEscolher) { fila.Enqueue(new Passo { texto = pergunta, opcoes = opcoes, aoEscolher = aoEscolher }); }
    public void Esperar(float segundos, Action inicio = null, Action<float> durante = null) { fila.Enqueue(new Passo { duracao = segundos, inicio = inicio, durante = durante }); }
    public void Fazer(Action acao) { Esperar(0f, acao); }

    public void Final(string frase, string recado = "")
    {
        Fazer(() => { final = frase; recadoDoFinal = recado; inicioDoFinal = Time.time; });
    }

    public void Atualizar()
    {
        if (atual == null)
        {
            if (fila.Count == 0) return;
            atual = fila.Dequeue();
            comecou = Time.time;
            Fase.TravarMouse(atual.opcoes == null);
            if (atual.inicio != null) atual.inicio();
        }

        float passou = Time.time - comecou;
        if (atual.opcoes != null)
        {
            if (passou < Folga) return;
            int n = Entrada.Digito - 1;
            if (Entrada.Atirar) n = Tela.OpcaoEm(Entrada.Mouse, atual.opcoes.Length);
            if (n < 0 || n >= atual.opcoes.Length) return;
            Action<int> escolheu = atual.aoEscolher;
            atual = null;
            Fase.TravarMouse(true);
            escolheu(n);
            return;
        }
        if (atual.texto != null)
        {
            if (Entrada.Pausar) // pula o resto da conversa
            {
                atual = null;
                while (fila.Count > 0 && fila.Peek().texto != null && fila.Peek().opcoes == null)
                {
                    Passo p = fila.Dequeue();
                    if (p.inicio != null) p.inicio();
                }
            }
            else if (passou > Folga && (Entrada.Atirar || Entrada.Usar || Entrada.Pular)) atual = null;
            return;
        }
        if (atual.durante != null) atual.durante(atual.duracao <= 0f ? 1f : Mathf.Clamp01(passou / atual.duracao));
        if (passou >= atual.duracao) atual = null;
    }
}
