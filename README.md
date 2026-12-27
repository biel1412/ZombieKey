# Zombiekey

Jogo 3D em C# para Unity. Atravesse a floresta, ache a chave e chegue até a porta da casa vermelha.

## Como rodar

1. No Ubuntu, rode `./instalar-ubuntu.sh` para instalar o Unity Hub.
2. No Hub, instale uma versão LTS da Unity (6 ou mais nova).
3. Em **Projects > Add > Add project from disk**, escolha esta pasta. Se o Hub avisar que a versão é diferente, escolha a que você instalou.
4. Abra o projeto e aperte **Play**. O script monta o cenário sozinho.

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
