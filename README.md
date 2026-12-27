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
| WASD | Andar (na escada, W sobe e S desce) |
| Mouse | Olhar |
| Clique esquerdo | Atirar |
| Botão direito | Mirar |
| Shift | Correr, enquanto houver fôlego |
| Espaço | Pular |
| E | Abrir a porta / comprar na loja |
| Esc ou P | Pausar |
| R | Recomeçar, na pausa ou no fim |

## Fase 1: a casa vermelha

- 20 balas e 8 zumbis de três tipos: comum (2 tiros), corredor (1 tiro) e brutamontes (3 tiros). Tiro na cabeça vale por dois.
- Cada zumbi solta 1 moeda. A loja no telhado vende 50 de vida por 3 moedas.
- A porta só abre com a chave.

## Arquivos em `Assets`

| Arquivo | O que tem |
| --- | --- |
| `Fase1.cs` | Regras, posições do mapa, itens, porta e loja |
| `Jogador.cs` | Movimento, câmera e pistola |
| `Zumbi.cs` | Tipos, perseguição e ataque |
| `Boneco.cs` | Corpo articulado e animação |
| `Modelo.cs` | Lê os modelos 3D com textura de `Resources` |
| `Pele.cs` | Texturas, pinheiros e arbustos |
| `Cenario.cs` | Céu, luz, floresta, casa e enfeites |
| `Tela.cs` | Menu, painel, mapa, pausa e fim |
| `Sons.cs`, `Entrada.cs`, `Kit.cs` | Sons, teclas e ferramentas |

## Personagens

`Assets/Resources/Jogador` e `Assets/Resources/Zumbi` guardam a malha (`malha.bytes`) e a textura (`textura.jpg`) de cada personagem, montadas a partir de imagens de frente e de costas. Sem esses arquivos, o jogo usa bonecos simples.

## Cenário

`Assets/Resources/Cenario` guarda as texturas (grama, terra, parede, porta, madeira, casca, pedra, galho e céu) e os três shaders que as usam. Para trocar uma textura, substitua a imagem mantendo o mesmo nome. Se uma faltar, a peça volta a ter cor lisa.
