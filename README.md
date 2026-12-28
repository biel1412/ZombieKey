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

## Fase 1: a casa vermelha

- Começa com a conversa dos dois na largada: ela foi mordida, e ele vai atrás da cura do dr. Martin. Clique passa a fala e Esc pula a conversa.
- Ela espera ao lado da fogueira. Com E, dá para falar com ela.
- 12 balas e 8 zumbis: comum (2 tiros), corredor (1 tiro) e o de camiseta azul (4 tiros de pistola ou 1 de doze).
- Tiro na cabeça vale por dois, menos no de camiseta azul.
- A porta só abre com a chave, que fica em cima de um toco. Chegue perto e aperte E para pegar.

## Fase 2: a praça

- Começa ao passar pela porta da fase 1, com vida cheia e 8 balas.
- 4 chaves abrem a porta da casa: atrás da fonte, dentro da piscina, atrás do pinheiro e na frente do prédio.
- 11 zumbis (2 de camiseta azul), 5 caixas de 4 balas (20 no total) e 1 kit de 50 de vida.
- No menu, as teclas 1 a 5 escolhem a fase.

## Fase 3: a casa e o laboratório

- Começa com a vida e as balas que sobraram da fase 2. Aberta direto pelo menu, começa com 8 balas e vida cheia.
- O caderno na mesa conta a história e traz o código da porta do laboratório, que muda a cada partida.
- O diamante no quarto abre só uma das duas prateleiras: a cura ou a doze com 8 cartuchos.
- Depois da escolha, ele sai pela mesma porta da entrada. A escolha fica guardada em `Fase.premio` para as próximas fases.
- 6 zumbis (1 de camiseta azul), 2 caixas de 4 balas e 1 kit de 50 de vida.

## Fase 4: a volta

- De volta à praça da fase 2, com a vida, as balas e o prêmio (cura ou doze) da fase 3. Aberta direto pelo menu, começa com a doze.
- 14 zumbis: 4 de camiseta azul e 10 vermelhos. Não é preciso matar todos: a placa leva para a floresta a qualquer momento.
- O relógio de 1 minuto começa aqui e vale para as fases 4 e 5 juntas. Se o tempo acabar, aparece "Você não chegou a tempo" e o jogo recomeça do início.
- 3 caixas de 4 balas (6 para quem escolheu a cura, que só tem a pistola) e 1 kit de 50 de vida.

## Fase 5: o reencontro

- De volta à floresta da fase 1, da casa até a largada. São 11 zumbis: 4 de camiseta azul e 7 vermelhos, com 4 caixas de 5 balas (6 com a cura) e 1 kit.
- Chegar perto da fogueira antes do tempo acabar começa a cena final, mesmo com zumbis vivos. Quem morre aqui recomeça a fase com o tempo que tinha ao entrar. Ela já virou zumbi.
- Com a cura: ela volta ao normal, os dois se abraçam e a câmera sobe para o céu.
- Sem a cura, ou se ele escolher matar: depois aparecem "Se matar" e "Se render".
- No menu, a tecla 5 troca entre começar com a doze e com a cura.

## Modo survive

- Libera quando a história termina, em qualquer final, e continua liberado nas próximas vezes. No menu, a tecla 6 abre o modo.
- Hordas sem fim na praça da fase 2: 5 zumbis na primeira, 10 na segunda, 15 na terceira e assim por diante. A partir da 3ª, alguns são de camiseta azul.
- Começa com vida cheia, a pistola (16 balas) e a doze (8 cartuchos).
- Balas e kits só caem dos zumbis, ao acaso: 30% soltam uma caixa (5 balas e 2 cartuchos) e 6% soltam um kit de 50 de vida. Quem está quase sem munição tem mais sorte.
- A pontuação é o total de abates. O recorde fica guardado no computador.
- No máximo 16 zumbis vivos ao mesmo tempo. Os outros da horda entram conforme eles caem.

## Arquivos em `Assets`

| Arquivo | O que tem |
| --- | --- |
| `Fase.cs` | Regras e fluxo de todas as fases |
| `Fase1.cs`, `Fase2.cs`, `Fase3.cs`, `Fase4.cs`, `Fase5.cs` | Regras e posições de cada fase |
| `Survive.cs` | Modo survive: hordas e o que cai dos zumbis |
| `Cenario.cs` | Céu, luz, chão, árvores e peças prontas |
| `Cenario1.cs`, `Cenario2.cs`, `Cenario3.cs` | Construções de cada fase (a fase 4 usa a praça do `Cenario2.cs`, e a fase 5, a floresta do `Cenario1.cs`) |
| `Fogueira.cs` | Fogueira da largada: pedras, lenha, fogo, faíscas e fumaça |
| `Barraca.cs` | Barraca do acampamento |
| `Item.cs` | Chave, caixa de balas, kit de vida e diamante |
| `Jogador.cs` | Movimento, câmera, pistola e doze |
| `Zumbi.cs` | Tipos, perseguição e ataque |
| `Amada.cs` | A amada: ferida, zumbi, curada |
| `Cena.cs` | Conversas, escolhas, câmera das cenas e final |
| `Boneco.cs`, `Modelo.cs` | Corpo, animação e modelos 3D |
| `Pele.cs` | Texturas, pinheiros e arbustos |
| `Tela.cs` | Menu, painel, pausa e fim |
| `Sons.cs`, `Entrada.cs`, `Kit.cs` | Sons, teclas e ferramentas |

## Personagens

`Assets/Resources/Jogador`, `Assets/Resources/Zumbi` e `Assets/Resources/Amada` guardam a malha (`malha.bytes`) e a textura (`textura.jpg`) de cada personagem, montadas a partir de imagens de frente e de costas (o jogador e a amada também usam imagens dos dois lados). `Zumbi/azul.jpg` é a roupa do zumbi de camiseta azul, e `Amada/zumbi.jpg` é a amada transformada. Sem esses arquivos, o jogo usa bonecos simples.

## Cenário

`Assets/Resources/Cenario` guarda as texturas (grama, terra, parede, porta, madeira, casca, pedra, galho, céu, reboco, muro, mármore, água, assoalho, papel de parede, azulejo, piso do laboratório, tecido, as duas portas, a fogueira, a barraca e as pedras do chão) e os seis shaders que as usam. Para trocar uma textura, substitua a imagem mantendo o mesmo nome. Se uma faltar, a peça volta a ter cor lisa.
