| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Crappy Bird: Poop Bombing

Um jogo arcade de voo infinito feito com MonoGame (C#/.NET). Você é um pombo da cidade:
bata as asas entre os obstáculos, solte bombas nas pessoas, carros e estátuas lá embaixo,
encadeie acertos perfeitos em combos e gaste as moedas em chapéus, óculos e penas douradas.

Este é um **jogo didático**, feito com a skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): o código é todo
documentado, e a [documentação](#aprenda-com-o-código) explica como e por que ele foi
construído assim.

## Recursos

- **Voo no estilo Flappy Bird:** a gravidade sempre puxa, cada batida de asa dá a mesma
  velocidade para cima e o mundo passa por você. Os obstáculos vêm em pares (um pilar
  embaixo, um bloco em cima) com uma passagem entre eles.
- **Bombardeio com física de verdade:** a bomba sai com a velocidade do pássaro e a perde
  para a resistência do ar, então ela cai *atrás* de você: mire adiante. Os acertos são
  Perfeito, Bom ou Acerto, e acertos seguidos formam um combo de até x5.
- **Carreira em duelos:** cinco capítulos (Parque da Cidade, Centro, Praia, Noite de
  Tempestade e a secreta Base Lunar). Em cada duelo, um pombo rival voa o mesmo percurso ao
  seu lado como um fantasma translúcido; vence quem fizer mais pontos. Ganhe **reputação**
  e patentes para liberar etapas; os rivais têm estilos e coisas a dizer, e cada etapa tem
  um campeão com nome.
- **Loja:** todo voo paga moedas. Compre 27 cosméticos em cinco seções (penas, chapéus,
  óculos, estilos de bomba e rastros); um jogador constante compra tudo em duas ou três horas.
- **Voo livre:** voo infinito em qualquer cenário, com velocidade, aceleração, tamanho das
  passagens, bombas ilimitadas ou barriga de cinco, guia de mira e regras especiais. Supere
  o seu recorde em cada cenário.
- **Regras especiais:** vento, passagens estreitas, gaviões, noite, gravidade baixa, hora do
  rush e caos.
- **Opções:** 5 idiomas (English, Português, Español, Italiano, Deutsch); volume geral, da
  música e dos efeitos; teclado, mouse ou controle; tela cheia; 4 temas de cores do menu; e
  uma chave para os efeitos de movimento (tremor e relâmpagos).
- **Sem arquivos de arte nem de som:** tudo é desenhado com formas e sintetizado em código.

## Screenshots

> As capturas mostram o jogo em inglês; troque o idioma em **Opções**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221607.png" alt="Menu principal"><br><sub>Menu principal</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221704.png" alt="Batida num pilar"><br><sub>Batida num pilar</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221707.png" alt="Fim do voo e estatísticas"><br><sub>Fim do voo e estatísticas</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221948.png" alt="Duelo contra o fantasma do rival"><br><sub>Duelo contra o fantasma do rival</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221655.png" alt="Noite de Tempestade: escuridão e vento"><br><sub>Noite de Tempestade: escuridão e vento</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221636.png" alt="Loja: óculos"><br><sub>Loja: óculos</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221720.png" alt="Tela da carreira"><br><sub>Tela da carreira</sub></td>
</tr>
</table>

## Vídeos

> **Nota:** os vídeos não têm som. O MonoGame não expõe a mixagem de áudio, então o gravador do jogo (F3) captura só a imagem.

Clique numa imagem para abrir o vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261222-074624.mp4"><img src="docs/media/images/screenshot-20261222-074636.png" alt="Carreira: quartas do Parque da Cidade contra Mona Wing"></a><br><sub>▶ Carreira: quartas do Parque da Cidade contra Mona Wing</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-222207.mp4"><img src="docs/media/images/screenshot-20261221-221655.png" alt="Noite de Tempestade com gaviões"></a><br><sub>▶ Noite de Tempestade com gaviões</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-222248.mp4"><img src="docs/media/images/screenshot-20261221-222257.png" alt="Voo livre na Praia"></a><br><sub>▶ Voo livre na Praia</sub></td>
</tr>
</table>

## Requisitos

O jogo de desktop só precisa do [.NET 10 SDK](https://dotnet.microsoft.com/download). As outras
versões são opcionais:

| Versão | Projeto | MonoGame | O que instalar além do .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/CrappyBird` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/CrappyBird.Web` | WebGL2 3.8.7-preview.1 (uma prévia) | Workload `wasm-tools` |
| Android 9 ou mais novo | `src/CrappyBird.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e um JDK |

Os comandos estão em [Gerar as versões de navegador e Android](docs/03-how-to/README.pt-BR.md#gerar-as-versões-de-navegador-e-android).

## Executar

```bash
dotnet run --project src/CrappyBird
dotnet test
```

O primeiro build restaura as ferramentas de conteúdo do MonoGame
(`.config/dotnet-tools.json`) e compila as fontes.

## Como jogar

| | Teclado | Mouse | Controle | Toque |
|---|---|---|---|---|
| Bater as asas | Espaço, W ou Cima | Clique esquerdo | A ou RB | Toque em qualquer lugar |
| Soltar uma bomba | S, Baixo ou P | Clique direito | X, B ou RT | Botão redondo à esquerda |
| Menus | Setas, Enter, Esc | Passar, clicar, roda | D-pad, A, B | Botões na tela, ou dois toques na linha |
| Pausa | Esc | — | Start | Botão à esquerda |
| Tela cheia | F11 ou Alt+Enter | — | — | — |
| Screenshot | F2 | — | — | — |
| Gravar vídeo (precisa do ffmpeg) | F3 | — | — | — |

O teclado é o padrão; mude em **Opções**. Continue batendo as asas para ficar no ar e passe
pelas passagens; encostar num pilar, no chão ou num gavião termina o voo. A bomba mantém
parte da sua velocidade, então solte um pouco *antes* de estar em cima do alvo. Acertos
perfeitos valem o dobro e cada acerto seguido aumenta o combo; um erro o zera. Fora do
parque, a sua **barriga** só leva algumas bombas: coma as migalhas de pão que flutuam para
recarregar.

Nos builds de Debug, **F9** vence e **F10** perde o voo atual, útil para explorar os
capítulos seguintes ([detalhes](docs/04-career-and-shop/README.pt-BR.md#modo-debug)). Para
recomeçar, use **Reiniciar carreira** na tela da carreira (moedas e cosméticos são mantidos).

## Aprenda com o código

| Capítulo | O que você vai aprender |
|---|---|
| [1. Arquitetura](docs/01-architecture/README.pt-BR.md) | Camadas, a regra "o Core não conhece o MonoGame", padrões, o que mudou em relação ao jogo anterior |
| [2. Física do voo](docs/02-flight-physics/README.pt-BR.md) | Game loop, batidas de asa e gravidade, bombas com arrasto, previsão, colisões, o percurso procedural |
| [3. Receitas](docs/03-how-to/README.pt-BR.md) | Adicionar uma tela, um texto, um idioma, uma opção, uma regra, um alvo, um item da loja, um capítulo, um som |
| [4. Carreira e loja](docs/04-career-and-shop/README.pt-BR.md) | Etapas, duelos contra fantasmas, reputação, história como dados, a economia de moedas, balanceamento por simulação |
| [5. Áudio](docs/05-audio/README.pt-BR.md) | Como os sons e a música são sintetizados sem arquivos |

Regras garantidas pelo build: avisos são erros, sem usings implícitos, tipos de referência
anuláveis e **documentação XML obrigatória** em todo membro público.

## Release

`scripts/publish.ps1` roda os testes e gera um pacote autocontido por sistema em
`artifacts/release/<versão>/` ([detalhes](docs/03-how-to/README.pt-BR.md#publicar-uma-release)).

## Contribuição e licença

Contribuições são bem-vindas: veja o [CONTRIBUTING](CONTRIBUTING.pt-BR.md). O código está sob
a [Licença MIT](LICENSE).

## Créditos

Conceito original: [Crappy Bird: Poop Bombing](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/crappy-bird-poop-bombing), do
repositório [project-ideas](https://github.com/cpzjunior/project-ideas).

Fontes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro
(Mark Simonson), ambas sob a SIL Open Font License (veja `src/CrappyBird/Content/Fonts`).
Música e efeitos sonoros: originais, gerados pelo código do jogo.
