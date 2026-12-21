| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. Física do voo

Este capítulo acompanha **um frame** de um voo, do teclado até a tela, e explica a física no
caminho: batidas de asa e gravidade, bombas com resistência do ar, a previsão por trás do
guia de mira, as colisões e o percurso que se constrói na frente dos pássaros.

## A vida de um frame

```mermaid
sequenceDiagram
    participant Game as CrappyBirdGame
    participant Scene as FlightScene
    participant Ctrl as Controles
    participant Flight
    participant Bus as EventBus
    Game->>Scene: Update(1/60 s)
    Scene->>Ctrl: GetCommand (jogador e rival)
    Ctrl-->>Scene: BirdCommand (bater asas? soltar bomba?)
    Scene->>Flight: Update(dt, comandos)
    Flight->>Bus: BirdFlapped, BombDropped, TargetHit, BirdCrashed...
    Bus-->>Scene: sons, textos flutuantes, respingos, tremor
    Game->>Scene: Draw
```

- O `CrappyBirdGame` roda com **passo de tempo fixo** de 1/60 s (`IsFixedTimeStep = true`),
  então toda repetição de um percurso é idêntica, e a `FlightScene` nunca aceita um passo
  maior que 1/30 s.
- O `InputState` guarda o estado atual e o anterior de cada dispositivo: uma tecla só conta
  como "apertada" no frame em que desce. Segurar o Espaço não bate as asas sem parar; cada
  batida é uma decisão.
- Os controles nunca movem o pássaro. Eles devolvem um `BirdCommand` (`Flap`, `Drop`), e o
  `Flight` decide o que é permitido (uma bomba precisa de munição e de um pequeno intervalo).

## Batidas de asa e gravidade

O pássaro sempre voa para a frente na velocidade do voo; o jogador só controla o eixo
vertical. `Bird.Step` usa integração de **Euler semi-implícito**: primeiro a velocidade
muda, depois a posição anda com a velocidade nova.

```csharp
if (flap)
{
    velocityY = -rules.FlapSpeed;   // substitui a velocidade em vez de somar
}

velocityY = MathF.Min(velocityY + (rules.Gravity + gust) * dt, rules.MaxFallSpeed);
Position += new Vector2(forwardSpeed, velocityY) * dt;
```

Uma batida de asa **substitui** a velocidade vertical (como no Flappy Bird): ela é igual
estando o pássaro subindo ou caindo, então o tempo certo dá para aprender. Com as regras
padrão, uma batida levanta o pássaro `v² / (2g) = 470² / (2 · 1500) ≈ 74` unidades antes de
ele começar a cair de novo.

A velocidade terminal (`MaxFallSpeed`) mantém uma queda longa controlável, e o teto é macio:
bater as asas no alto da tela não faz nada, mas nunca mata.

### Aceleração

No voo livre a velocidade pode crescer com o tempo: `v = v0 + a · t`
(`FlightRules.SpeedAtTime`). O gerador do percurso trabalha com distâncias, não tempos,
então usa a equação de Torricelli para saber a velocidade dos pássaros num portão:
`v = √(v0² + 2 · a · d)` (`SpeedAtDistance`). Resolver `d = v0 · t + a · t² / 2` para `t` dá
`TimeToReach`, usado para posicionar os gaviões.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093523.png" alt="Contagem com a dica dos controles"><br><sub>Contagem com a dica dos controles</sub></td>
</tr>
</table>

## Bombas: caindo com resistência do ar

A bomba sai do pássaro com a velocidade dele para a frente e um pequeno empurrão para baixo.
A gravidade a puxa para baixo enquanto o **arrasto** puxa a velocidade horizontal em direção à
velocidade do vento:

```csharp
velocityX = wind + (velocity.X - wind) * MathF.Exp(-rules.BombDrag * dt);
velocityY = MathF.Min(velocity.Y + rules.BombGravity * dt, Bomb.MaxFallSpeed);
```

`exp(-arrasto · dt)` é um **decaimento exponencial**: o resultado não depende do tamanho do
passo. Contas com as regras padrão, soltando de Y = 300 a 260 unidades/s: a queda leva cerca
de 0,6 s, o pássaro anda 160 unidades nesse tempo e a bomba só uns 112. A bomba cai **cerca
de 50 unidades atrás do pássaro**: para acertar um alvo, solte um pouco antes de passar por
cima dele. Esse pequeno atraso é toda a habilidade do bombardeio.

### Previsão e o guia de mira

`BombPath.Predict` roda **a mesma** função `Bomb.Step` antecipadamente, com o mesmo passo,
até a bomba chegar ao chão ou a um portão. Como o código é compartilhado, a previsão é
exatamente o que vai acontecer (o teste `The_prediction_is_exactly_what_a_real_bomb_does`
confere). Dois clientes a usam:

- o **guia de mira** do parque e do voo livre, uma marca no chão onde cairia uma bomba
  solta agora;
- a **CPU**, que solta uma bomba quando o ponto previsto (mais o seu próprio erro de mira)
  cai num alvo, considerando onde o alvo terá andado até lá.

## Acertos, notas e combos

Uma bomba que entra na caixa de um alvo o acerta. `Scoring.Grade` mede a distância até o
meio como fração da metade da largura do alvo, então um carro e uma pessoa são igualmente
justos:

| Distância do meio | Nota | Pontos |
|---|---|---|
| até 30% | Perfeito | base × 2 |
| até 65% | Bom | base × 1,5 |
| até a borda | Acerto | base |

Acertos seguidos multiplicam os pontos por 1, 2, 3, 4 e depois 5. Uma bomba que cai no chão
ou num portão zera o combo. Pontos base: pessoa 25, carro 15, estátua 10, VIP 60 (raro). A
pontuação total é **um ponto por metro** (20 unidades), mais as bombas, mais 5 por migalha.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093541.png" alt="Novo recorde e estatísticas do voo"><br><sub>Novo recorde e estatísticas do voo</sub></td>
</tr>
</table>

## Colisões

- **Chão:** o pássaro bate quando o seu círculo toca `GroundY`.
- **Portões:** um círculo contra dois retângulos. O teste prende o centro do círculo dentro
  do retângulo e compara a distância até esse ponto mais próximo com o raio.
- **Gaviões:** círculo contra círculo, com 80% do raio do gavião: uma pena encostando na
  ponta de uma asa não deveria acabar com a partida.
- **Migalhas:** círculo contra círculo; uma migalha dá 5 pontos e uma bomba, se a barriga
  tiver espaço.

Não são necessários sub-passos de física aqui (o Air Hockey Pro precisava de quatro): o
pássaro mais rápido anda cerca de 7 unidades por passo e o seu raio é 17, e uma bomba anda
no máximo 16 unidades por passo rumo a alvos de pelo menos 42 unidades de altura. Nada
consegue atravessar nada.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093538.png" alt="Batida num pilar"><br><sub>Batida num pilar</sub></td>
</tr>
</table>

## Um percurso que se constrói sozinho

O `Course` gera portões, alvos, migalhas e gaviões **um pouco à frente** dos pássaros e os
esquece **um pouco atrás**, então um voo infinito usa memória constante. Toda escolha
aleatória vem de um único `Random` com semente, numa ordem fixa: a mesma semente sempre
constrói o mesmo percurso, e é assim que os dois pássaros de um duelo enfrentam exatamente
os mesmos obstáculos.

O gerador nunca coloca um portão fora de alcance. A altura da próxima passagem pode mudar no
máximo o que um pássaro consegue subir no tempo entre os dois portões:

```text
SustainedClimbSpeed = FlapSpeed - Gravity × 0,2 s / 2 = 470 - 150 = 320 unidades/s
MaxHeightChange     = min(GapSize, SustainedClimbSpeed × segundos × 0,45)
```

O 0,45 é uma margem de segurança para os reflexos humanos. Os alvos ganham faixas só em chão
aberto, nunca embaixo de um pilar, e andam de um lado para o outro dentro delas.

### Gaviões e vento: funções do tempo

A posição de um gavião é uma função pura do tempo de voo: `x = spawnX - velocidade · t`. O
gerador escolhe `spawnX = meetX + velocidade · TimeToReach(meetX)`, então o gavião cruza um
ponto antes do meio do trecho exatamente quando os pássaros chegam lá, deixando tempo para
voltar à linha do próximo portão. O vento são duas ondas senoidais multiplicadas; ele
empurra as bombas para o lado e as rajadas sobem ou descem os pássaros. Por serem funções do
tempo, os dois são idênticos em toda repetição, e a CPU pode perguntar onde um gavião *vai
estar*.

## Eventos e reações

| Evento | Reação na `FlightScene` |
|---|---|
| `FlightStarted` | "JÁ!" e o sinal de largada |
| `BirdFlapped` | Um "fuip" suave (só do jogador) |
| `BombDropped` / `BellyEmpty` | Um assobio descendo / um zumbido grave e a barriga piscando |
| `TargetHit` | Splat, texto flutuante "+60 PERFEITO x3", pulso no placar |
| `BombMissed` | Um respingo no chão; "Combo perdido" se havia um |
| `CrumbEaten` | Um blip crocante e "+5 +1 bomba" |
| `BirdCrashed` | Barulho de batida, tremor, a causa; num duelo a câmera segue o rival |
| `FlightOver` | Moedas e recordes são salvos; vem a tela de resultado |

A escuridão é desenhada por `FlightEffects.DrawDarkness`: o SpriteBatch não tem máscaras,
então a área escura é desenhada em faixas horizontais que deixam um círculo de luz em volta
do jogador.

Próximo: [3. Receitas](../03-how-to/README.pt-BR.md)
