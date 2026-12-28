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
| E | Usar: portas, loja, caderno, teclado e prateleiras |
| 1 e 2 | Trocar entre pistola e doze (depois de pegar a doze) |
| Esc ou P | Pausar |
| R | Recomeçar, na pausa ou no fim |

## Fase 1: a casa vermelha

- 20 balas e 8 zumbis: comum (2 tiros), corredor (1 tiro) e o de camiseta azul (4 tiros de pistola ou 1 de doze).
- Tiro na cabeça vale por dois, menos no de camiseta azul.
- Cada zumbi solta 1 moeda. A loja no telhado vende 50 de vida por 3 moedas.
- A porta só abre com a chave.

## Fase 2: a praça

- Começa ao passar pela porta da fase 1, com vida cheia e 10 balas.
- 4 chaves abrem a porta da casa: atrás da fonte, dentro da piscina, atrás do pinheiro e na frente do prédio.
- 11 zumbis (2 de camiseta azul), 8 caixas de 5 balas (40 no total) e 2 kits de 50 de vida.
- No menu, as teclas 1 a 4 escolhem a fase.

## Fase 3: a casa e o laboratório

- Começa com a vida e as balas que sobraram da fase 2. Aberta direto pelo menu, começa com 10 balas e vida cheia.
- O caderno na mesa conta a história e traz o código da porta do laboratório, que muda a cada partida.
- O diamante no quarto abre só uma das duas prateleiras: a cura ou a doze com 16 cartuchos.
- Depois da escolha, ele sai pela mesma porta da entrada. A escolha fica guardada em `Fase.premio` para as próximas fases.
- 6 zumbis (1 de camiseta azul), 4 caixas de 5 balas e 2 kits de 50 de vida.

## Fase 4: a volta

- De volta à praça da fase 2, com a vida, as balas e o prêmio (cura ou doze) da fase 3. Aberta direto pelo menu, começa com a doze.
- 14 zumbis: 4 de camiseta azul e 10 vermelhos. A fase termina quando todos caem, e os 4 últimos vêm atrás do jogador.
- 12 caixas de 5 balas e 3 kits de 50 de vida. Se a munição acabar, aparece outra caixa.

## Arquivos em `Assets`

| Arquivo | O que tem |
| --- | --- |
| `Fase.cs` | Regras e fluxo de todas as fases |
| `Fase1.cs`, `Fase2.cs`, `Fase3.cs`, `Fase4.cs` | Regras e posições de cada fase |
| `Cenario.cs` | Céu, luz, chão, árvores e peças prontas |
| `Cenario1.cs`, `Cenario2.cs`, `Cenario3.cs` | Construções de cada fase (a fase 4 usa a praça do `Cenario2.cs`) |
| `Item.cs` | Chave, caixa de balas, kit de vida e diamante |
| `Jogador.cs` | Movimento, câmera, pistola e doze |
| `Zumbi.cs` | Tipos, perseguição e ataque |
| `Boneco.cs`, `Modelo.cs` | Corpo, animação e modelos 3D |
| `Pele.cs` | Texturas, pinheiros e arbustos |
| `Tela.cs` | Menu, painel, pausa e fim |
| `Sons.cs`, `Entrada.cs`, `Kit.cs` | Sons, teclas e ferramentas |

## Personagens

`Assets/Resources/Jogador` e `Assets/Resources/Zumbi` guardam a malha (`malha.bytes`) e a textura (`textura.jpg`) de cada personagem, montadas a partir de imagens de frente e de costas. `Zumbi/azul.jpg` é a roupa do zumbi de camiseta azul. Sem esses arquivos, o jogo usa bonecos simples.

## Cenário

`Assets/Resources/Cenario` guarda as texturas (grama, terra, parede, porta, madeira, casca, pedra, galho, céu, reboco, muro, mármore, água, assoalho, papel de parede, azulejo, piso do laboratório, tecido e as duas portas) e os quatro shaders que as usam. Para trocar uma textura, substitua a imagem mantendo o mesmo nome. Se uma faltar, a peça volta a ter cor lisa.
