# Zombiekey

Jogo 3D em C# para Unity. Atravesse a floresta, ache a chave e chegue até a porta da casa vermelha.

## Como rodar

1. Abra o projeto na Unity (ou copie `Assets/Fase1.cs` para a pasta `Assets` de um projeto 3D novo).
2. Aperte **Play**. O script monta o cenário sozinho.

## Controles

| Tecla | Ação |
| --- | --- |
| WASD | Andar (W na escada para subir) |
| Mouse | Mirar |
| Clique esquerdo | Atirar |
| E | Abrir a porta / comprar na loja |
| R | Jogar de novo, no fim da fase |

## Fase 1: a casa vermelha

- 20 balas e 8 zumbis; cada zumbi morre com 2 tiros e solta 1 moeda.
- A porta só abre com a chave.
- A loja no telhado vende 50 de vida por 3 moedas.

As regras e as posições do mapa ficam no começo de `Assets/Fase1.cs`.
