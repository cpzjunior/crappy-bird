| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Arquitetura

Este capítulo explica **como o código é organizado e por quê**. O Crappy Bird mantém a
arquitetura do [Air Hockey Pro](https://github.com/cpzjunior/air-hockey-pro): se você leu
aquele projeto, quase tudo vai parecer familiar, e a última tabela lista o que mudou.

## A regra principal: o Core não conhece o MonoGame

```mermaid
flowchart TD
    Program --> CrappyBirdGame
    CrappyBirdGame -->|cria| Services[GameServices]
    CrappyBirdGame --> Scenes
    Scenes --> UI
    Scenes --> Rendering
    Scenes --> Input
    Scenes --> Audio
    Scenes --> Localization
    Scenes --> Settings
    Scenes --> Core
    Input --> Core
    Settings --> Core
    subgraph Core [Core: C# puro, sem MonoGame]
        Flight
        Course
        Bird
        Bomb
        CpuController
        Career
        Shop
        EventBus
    end
```

Tudo em `Core/` é C# puro. Ele usa `System.Numerics.Vector2`, nunca os tipos do MonoGame.
As setas só apontam **para dentro** do Core, nunca para fora.

Por que isso importa:

- **Testável.** O voo, a CPU, a carreira e a loja rodam dentro de testes unitários, em
  milissegundos, sem janela. `CpuTests.The_master_finishes_every_stage` voa percursos
  inteiros com um pombo da CPU.
- **Reutilizável.** Voos livres e duelos da carreira usam a mesma classe `Flight`; só mudam
  as `FlightRules`, o cenário e o número de pássaros.
- **Simulável.** Como um voo é só C#, a dificuldade de cada etapa e os preços da loja foram
  conferidos simulando centenas de voos (veja o [capítulo 4](../04-career-and-shop/README.pt-BR.md)).

## Pasta por pasta

| Pasta | O que mora lá | Equivalente em sistemas de negócio |
|---|---|---|
| `Core/` | Regras, pássaro, bombas, percurso, voo, pontuação, vento, recordes | Domínio |
| `Core/Controllers/` | A interface de controle, os perfis e o cérebro da CPU | Serviços de domínio |
| `Core/Career/` | Etapas, rivais, reputação, chave, progresso da carreira | Domínio (outro agregado) |
| `Core/Shop/` | Cosméticos, catálogo e preços, moedas, carteira e guarda-roupa | Domínio (outro agregado) |
| `Core/Events/` | O barramento de eventos e os eventos do voo | Eventos de domínio |
| `Scenes/` | Uma classe por tela, a máquina de estados de telas, HUD e efeitos | Aplicação / controllers |
| `Scenes/Career/` | Central da carreira, capítulos, confronto, chave, troféu, perfil | Aplicação |
| `UI/` | O widget `Menu` usado por todas as telas | Componentes de UI |
| `Rendering/` | Primitivas de desenho e texto, temas, a câmera, a arte do pombo e do mundo | Infraestrutura (saída) |
| `Input/` | Teclado, mouse, controle, toque e texto digitado | Infraestrutura (entrada) |
| `Platform/` | O que muda entre desktop, navegador e Android | Adaptadores (portas) |
| `Audio/`, `Audio/Music/` | Efeitos sonoros e música sintetizados em código | Infraestrutura |
| `Localization/` | Traduções carregadas de `Content/Lang/*.json` | Infraestrutura |
| `Settings/` | Preferências e saves em JSON | Infraestrutura (persistência) |
| `CrappyBirdGame.cs` | Cria e conecta tudo | Composition root (o `Program.cs` de uma API) |

## Um jogo, várias plataformas

`Platform/IGamePlatform.cs` lista tudo o que muda entre os sistemas: onde ficam os saves, se o
jogo pode fechar, quais controles existem, como se digita um nome. As cenas fazem perguntas
("posso sair?") e nunca verificam em que sistema estão.

| Projeto | Classe de plataforma | Saves | Fica de fora |
|---|---|---|---|
| `src/CrappyBird` | `DesktopPlatform` | Arquivos | — |
| `src/CrappyBird.Web` | `WebPlatform` | `localStorage` do navegador | Capturas, "Sair" |
| `src/CrappyBird.Android` | `AndroidPlatform` | Arquivos do aplicativo | Capturas, opções de janela |

Os projetos web e Android incluem os arquivos do projeto de desktop, em vez de referenciar uma
biblioteca, porque cada um compila com um pacote diferente do MonoGame.

Há um único projeto de jogo: as camadas são separadas por pasta e namespace, não por
assembly. Isso basta para um jogo deste tamanho e mantém o build simples.

## Mundo e tela

O Core mede em **unidades de mundo**. Uma unidade de mundo é um pixel da tela virtual fixa
de 1280x720, então números como "o chão fica em Y = 640" são fáceis de imaginar. O mundo
tem exatamente uma tela de altura e é infinito para a direita.

`Rendering/FlightCamera.cs` é o único lugar que converte posições do mundo em posições da
tela. A câmera segue o pássaro do jogador na horizontal e o mantém em X = 320 na tela, então
o mundo passa e três quartos da tela mostram o que vem pela frente. Depois de uma batida num
duelo, a mesma câmera passa a seguir o rival: nada mais muda.

## Quatro saves, um armazenamento

`Settings/JsonFileStore<T>` salva qualquer objeto como JSON na pasta de dados do usuário e o
corrige (sanitiza) ao carregar. O jogo mantém quatro arquivos, então reiniciar um nunca
mexe nos outros:

| Arquivo | Classe | Conteúdo |
|---|---|---|
| `settings.json` | `GameSettings` | Preferências e as últimas escolhas do voo livre |
| `career.json` | `CareerProgress` | Perfil, reputação, títulos, capítulos lidos, etapa em andamento |
| `shop.json` | `ShopProgress` | Moedas, itens comprados e o que o pombo está usando |
| `records.json` | `FlightRecords` | Melhor pontuação de voo livre em cada cenário |

## O que é diferente de um sistema de negócio

| Sistema de negócio | Este jogo | Por quê |
|---|---|---|
| Requisições vão e vêm | Um **loop** roda 60 vezes por segundo | O mundo muda mesmo sem ninguém clicar |
| I/O assíncrono em todo lugar | Tudo é **síncrono** dentro de um frame | Um frame precisa terminar em cerca de 16 ms, de forma previsível |
| Repositórios, ORMs | Um arquivo JSON por objeto (`JsonFileStore<T>`) | Dados pequenos e locais |
| Serviços chamam uns aos outros | O voo **publica eventos**; os outros reagem | Adicionar uma reação nunca mexe no voo |
| Container de injeção de dependência | Um **composition root** escrito à mão | Poucos serviços; a ligação explícita é mais fácil de seguir |
| Os dados vêm de um banco | O percurso é **gerado** a partir de uma semente | Conteúdo infinito, idêntico para os dois pássaros de um duelo |

Um *Entity Component System* (ECS) valeria a pena com milhares de objetos parecidos. Aqui há
um ou dois pássaros e algumas dezenas de obstáculos e alvos na tela, então poucas classes
com bons nomes são mais claras.

## Padrões, e onde encontrá-los

| Padrão | Onde | Em uma frase |
|---|---|---|
| Máquina de estados | `Scenes/SceneManager.cs`, `Core/Flight.cs` (`FlightPhase`), `FlyerStatus` | Um estado por vez; as transições são explícitas |
| Observer / barramento de eventos | `Core/Events/` | Quem publica não conhece quem escuta |
| Strategy | `IBirdController`: teclado, mouse, controle, CPU | Mesma interface, comportamentos intercambiáveis |
| Command | `BirdCommand` | Os controles dizem o que querem; o voo decide o que é permitido |
| Composition root | `CrappyBirdGame.LoadContent` | Todos os serviços são criados num só lugar |
| Value objects / records | `FlightRules`, `Rival`, `BirdLook`, `ShopItem` | Dados imutáveis, alterados com `with` |
| Regras orientadas a dados | `FlightModifiers.Apply`, `StageCatalog`, `ShopCatalog` | Novas variações são novos dados, não novos caminhos de código |
| Aleatoriedade com semente | `Course`, `Bracket`, testes, simulações | Mesma semente, mesmo resultado: duelos justos e testes reproduzíveis |
| Funções puras do tempo | `Wind`, `Hawk.PositionAt` | Sem estado escondido: a CPU pode perguntar sobre o futuro |

## O que mudou em relação ao Air Hockey Pro

| Tema | Air Hockey Pro | Crappy Bird |
|---|---|---|
| Mundo | Uma mesa, sempre na tela | Um percurso infinito, gerado à frente dos pássaros e esquecido atrás deles |
| Movimento | O taco se move livremente em 2D | Velocidade constante para a frente; o jogador só bate as asas |
| Habilidade principal | Bater no disco com velocidade | Passar pelas passagens e mirar bombas que caem |
| Física | Colisões entre círculos com sub-passos | Gravidade, batidas de asa, bombas com arrasto do ar, colisões círculo-retângulo |
| CPU | Escolhe planos de guarda, bloqueio ou ataque | Planeja uma altitude, prevê onde a bomba cai, desvia de gaviões |
| Adversário | Do outro lado da mesa | Um fantasma voando o mesmo percurso; vence a maior pontuação |
| Progressão | Reputação e capítulos | O mesmo, mais moedas e uma loja de cosméticos |

As partes comuns (telas, menu, localização, áudio, configurações, chave da carreira, script
de release) foram **copiadas e adaptadas**, não movidas para uma biblioteca compartilhada.
Cada jogo da série foi feito para ser lido sozinho, de cima a baixo, sem precisar entender
antes um segundo repositório.

## Regras de qualidade garantidas pelo build

Elas ficam em `Directory.Build.props` e `CrappyBird.csproj`:

- **Avisos são erros** (`TreatWarningsAsErrors`).
- **Sem usings implícitos**: cada arquivo lista o que usa.
- **Tipos de referência anuláveis**: o compilador aponta possíveis `null`s.
- **Documentação XML obrigatória**: um tipo ou membro público sem `/// <summary>` quebra o
  build (aviso `CS1591`). Os membros privados também são documentados, por convenção.

Próximo: [2. Física do voo](../02-flight-physics/README.pt-BR.md)
