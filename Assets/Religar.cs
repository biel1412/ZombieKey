using UnityEngine;

// Quando os scripts mudam com o Play ligado (um git pull, por exemplo), a Unity troca o codigo no meio
// da partida e apaga quase tudo que o jogo sabia. Sem isto, cada quadro daria erro.
// Este objeto roda antes de todos, joga fora a partida quebrada e abre o jogo de novo no menu.
[DefaultExecutionOrder(-1000)]
public class Religar : MonoBehaviour
{
    void Update()
    {
        foreach (Object o in Resources.FindObjectsOfTypeAll(typeof(Fase))) // conta tambem os cenarios desligados
        {
            GameObject g = ((Fase)o).gameObject;
            g.SetActive(false);
            Destroy(g);
        }
        Destroy(gameObject);
        Debug.Log("ZombieKey: os arquivos do jogo mudaram com o Play ligado, entao ele voltou para o menu.");
        Fase.Comecar();
    }
}
