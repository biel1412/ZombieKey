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
| E | Usar: portas, chaves, caderno, teclado e prateleiras |
| 1 e 2 | Trocar entre pistola e doze (depois de pegar a doze) |
| Esc ou P | Pausar |
| R | Recomeçar, na pausa ou no fim |

## Cenários abertos

- Depois de vencer um cenário, dá para voltar a ele e ir de novo para o próximo, sempre com E: pelas portas e pela placa da praça. A vida e as balas vão junto.
- Um cenário vencido fica sem zumbis vivos, do jeito que o jogador deixou. Os corpos ficam no chão, ensanguentados.

## Dificuldade

Escolhida nos botões do menu, vale para a história e para o survive. O jogo lembra a última escolha.

| | Fácil | Médio | Difícil |
| --- | --- | --- | --- |
| Tempo da volta (fases 4 e 5) | 2:00 | 1:10 | 0:45 |
| Fase 1: balas, caixas, kits | 16, 2, 1 | 10, 1, 0 | 9, 0, 0 |
| Fase 2: balas, caixas, kits | 12, 7, 2 | 8, 5, 1 | 6, 2, 1 |
| Fase 3: caixas, kits | 4, 2 | 3, 1 | 2, 0 |
| Floresta murada: caixas, kits | 10, 3 | 8, 2 | 5, 2 |
| Balas por caixa na floresta murada: doze, cura | 8, 14 | 6, 11 | 6, 11 |
| Fase 4: caixas, kits | 5, 2 | 3, 1 | 1, 0 |
| Fase 5: caixas, kits | 6, 2 | 4, 1 | 2, 1 |
| Balas por caixa (fases 1 a 3) | 5 | 4 | 4 |
| Balas por caixa na fase 4: doze, cura | 5, 8 | 4, 6 | 4, 6 |
| Balas por caixa na fase 5: doze, cura | 6, 8 | 5, 6 | 5, 6 |
| Cartuchos da doze na fase 3 | 10 | 8 | 8 |
| Survive: balas e cartuchos no começo | 20 e 10 | 16 e 8 | 10 e 5 |
| Survive: zumbis que soltam caixa, kit | 40%, 10% | 30%, 6% | 20%, 3% |

Cada kit cura 50. No survive, cada caixa tem 5 balas e 2 cartuchos.

## Fase 1: a casa vermelha

- Começa com a conversa dos dois na largada: ela foi mordida, e ele vai atrás da cura do dr. Martin. Clique passa a fala e Esc pula a conversa.
- Ela espera ao lado da fogueira. Com E, dá para falar com ela.
- 8 zumbis: comum (2 tiros), corredor (1 tiro) e o de camiseta azul (4 tiros de pistola ou 1 de doze).
- Tiro na cabeça vale por dois, menos no de camiseta azul.
- A porta só abre com a chave, que fica em cima de um toco. Chegue perto e aperte E para pegar.

## Fase 2: a praça

- Começa ao passar pela porta da fase 1, com vida cheia.
- 4 chaves abrem a porta da casa: atrás da fonte, dentro da piscina, atrás do pinheiro e na frente do prédio.
- 11 zumbis (2 de camiseta azul).
- No menu, as teclas 1 a 5 escolhem a fase.

## Fase 3: a casa e o laboratório

- Começa com a vida e as balas que sobraram da fase 2. Aberta direto pelo menu, começa com vida cheia.
- O caderno na mesa conta a história e traz o código da porta do laboratório, que muda a cada partida.
- O diamante no quarto abre só uma das duas prateleiras: a cura ou a doze.
- Depois da escolha, a porta da entrada está trancada. Quando ele volta ao laboratório, a porta de aço do fundo se abre e saem dois zumbis azuis unidos pelo corpo, que só caem com 8 tiros. Por ali ele chega à floresta murada.
- A escolha fica guardada em `Fase.premio` para as próximas fases.
- 6 zumbis (1 de camiseta azul), mais os dois unidos.

### A floresta murada

- Fica no meio da fase 3, cercada por muros. No menu, a tecla 7 começa nela.
- 14 zumbis: 4 de camiseta azul e 10 vermelhos. Uma chave escondida abre o portão do pátio.
- Atrás do portão espera a aberração: nove zumbis azuis em uma massa de carne que pulsa. Só cai com 30 tiros.
- Nessas duas criaturas a cabeça não vale mais, e cada tiro de doze conta como dois. Elas deixam munição ao cair.
- O baú no fundo do pátio guarda a chave que abre a porta da entrada da casa.
- Viva, a aberração persegue o jogador pela casa e até a praça da fase 4, com a vida que ainda tinha.
- Quem morre na casa depois de ter chegado aqui recomeça da floresta.

## Fase 4: a volta

- De volta à praça da fase 2, com a vida, as balas e o prêmio (cura ou doze) da fase 3. Aberta direto pelo menu, começa com a doze.
- 14 zumbis: 4 de camiseta azul e 10 vermelhos. Não é preciso matar todos: a placa leva para a floresta a qualquer momento.
- O relógio começa aqui e vale para as fases 4 e 5 juntas. Se o tempo acabar, aparece "Você não chegou a tempo" e o jogo recomeça do início.

## Fase 5: o reencontro

- De volta à floresta da fase 1, da casa até a largada. São 11 zumbis: 4 de camiseta azul e 7 vermelhos.
- Chegar perto da fogueira antes do tempo acabar começa a cena final, mesmo com zumbis vivos. Quem morre aqui recomeça a fase com o tempo que tinha ao entrar. Ela já virou zumbi.
- Com a cura: ela volta ao normal, os dois se abraçam e a câmera sobe para o céu.
- Sem a cura, ou se ele escolher matar: depois aparecem "Se matar" e "Se render".
- No menu, a tecla 5 troca entre começar com a doze e com a cura.

## Modo survive

- É opcional e fica sempre no menu, no botão "Modo survive" ou na tecla 6.
- Hordas sem fim na praça da fase 2: 5 zumbis na primeira, 10 na segunda, 15 na terceira e assim por diante. A partir da 3ª, alguns são de camiseta azul.
- Começa com vida cheia, a pistola e a doze.
- Balas e kits só caem dos zumbis, ao acaso. A dificuldade muda a chance. Quem está quase sem munição tem mais sorte.
- A pontuação é o total de abates. O recorde de cada dificuldade fica guardado no computador.
- No máximo 16 zumbis vivos ao mesmo tempo. Os outros da horda entram conforme eles caem.

## Arquivos em `Assets`

| Arquivo | O que tem |
| --- | --- |
| `Fase.cs` | Regras e fluxo de todas as fases |
| `Fase1.cs`, `Fase2.cs`, `Fase3.cs`, `Fase4.cs`, `Fase5.cs` | Regras e posições de cada fase |
| `Survive.cs` | Modo survive: hordas e o que cai dos zumbis |
| `Cenario.cs` | Céu, luz, chão, árvores e peças prontas |
| `Cenario1.cs`, `Cenario2.cs`, `Cenario3.cs` | Construções de cada fase (a fase 4 usa a praça do `Cenario2.cs`, e a fase 5, a floresta do `Cenario1.cs`) |
| `FaseFloresta.cs`, `CenarioFloresta.cs` | A floresta murada: portão, baú e mapa |
| `Fogueira.cs` | Fogueira da largada: pedras, lenha, fogo, faíscas e fumaça |
| `Barraca.cs` | Barraca do acampamento |
| `Item.cs` | Chave, caixa de balas, kit de vida e diamante |
| `Jogador.cs` | Movimento, câmera, pistola e doze |
| `Zumbi.cs`, `Carne.cs` | Tipos, perseguição e ataque, e a carne que une as criaturas |
| `Amada.cs` | A amada: ferida, zumbi, curada |
| `Cena.cs` | Conversas, movimento da boca, escolhas, câmera das cenas e final |
| `Boneco.cs`, `Modelo.cs` | Corpo, animação e modelos 3D |
| `Pele.cs` | Texturas, relevo, pinheiros e arbustos |
| `Filtro.cs` | Sombras, contraste, brilho e acabamento da imagem |
| `Tela.cs` | Menu, painel, pausa e fim |
| `Sons.cs`, `Entrada.cs`, `Kit.cs` | Sons, teclas e ferramentas |

## Personagens

`Assets/Resources/Jogador`, `Assets/Resources/Zumbi` e `Assets/Resources/Amada` guardam a malha (`malha.bytes`) e a textura (`textura.jpg`) de cada personagem, montadas a partir de imagens de frente e de costas (o jogador e a amada também usam imagens dos dois lados). `Zumbi/azul.jpg` é a roupa do zumbi de camiseta azul, e `Amada/zumbi.jpg` é a amada transformada. Sem esses arquivos, o jogo usa bonecos simples.

## Cenário

`Assets/Resources/Cenario` guarda as texturas (grama, terra, parede, porta, madeira, casca, pedra, galho, céu, reboco, muro, mármore, água, assoalho, papel de parede, azulejo, piso do laboratório, tecido, as duas portas, a fogueira, a barraca e as pedras do chão) e os shaders que as usam. `Real.shader` tira o relevo e o brilho da própria imagem, e `Filtro.shader` faz o acabamento da tela. Para trocar uma textura, substitua a imagem mantendo o mesmo nome. Se uma faltar, a peça volta a ter cor lisa.
