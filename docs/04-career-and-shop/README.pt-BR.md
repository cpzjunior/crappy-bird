| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Carreira e loja

A carreira conta a história de um pombo da cidade que sai do chafariz do parque e chega à
lua. A loja transforma cada voo em moedas e cosméticos. Este capítulo explica como os dois
foram projetados e como os números foram conferidos.

## Cinco etapas, cinco conjuntos de regras

Cada etapa muda as regras, não só os rivais, para parecer uma fase nova (`StageCatalog.Get`):

| Etapa | Regras | Percurso |
|---|---|---|
| Parque da Cidade | lento (230), passagens largas (240), **bombas ilimitadas**, guia de mira | 6000 unidades (300 m) |
| Centro da Cidade | mais rápido (250), passagens de 225, barriga de 5; **hora do rush** em alguns duelos | 7000 unidades |
| Praia | 265, passagens de 215, **vento do mar**, gaivotas (gaviões) | 8000 unidades |
| Noite de Tempestade | 280, passagens de 210, barriga de 4, **escuridão**, vento forte, gaviões | 8500 unidades |
| Base Lunar | **gravidade baixa** (batidas flutuantes, bombas lentas); meteoros ou o lado escuro | 9000 unidades |

O parque é o tutorial: bombas infinitas e o guia de mira deixam um jogador novo aprender o
atraso da queda sem pressão. Do centro em diante, a barriga faz de cada bomba uma decisão.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093558.png" alt="Tela da carreira"><br><sub>Tela da carreira</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093754.png" alt="Noite de Tempestade: escuridão e vento"><br><sub>Noite de Tempestade: escuridão e vento</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093826.png" alt="Base Lunar: gravidade baixa"><br><sub>Base Lunar: gravidade baixa</sub></td>
</tr>
</table>

## Duelos contra um fantasma

Um duelo da carreira é um `Flight` com dois pássaros no mesmo percurso com semente. Os dois
voam na mesma velocidade para a frente, então estão sempre lado a lado; o rival é desenhado
como um **fantasma** translúcido e nunca colide com o jogador. Os alvos são compartilhados:
quem acerta primeiro leva os pontos. O duelo termina quando os dois pássaros bateram ou
cruzaram a linha de chegada. Vence a maior pontuação; no empate, a maior distância; no
empate perfeito, o jogador.

Se o jogador bater, a câmera segue o rival em velocidade tripla (Enter pula para o final).
O resultado é o mesmo das duas formas: a simulação não se importa com a velocidade em que
roda.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093615.png" alt="Apresentação do rival"><br><sub>Apresentação do rival</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093618.png" alt="Duelo contra o fantasma do rival"><br><sub>Duelo contra o fantasma do rival</sub></td>
</tr>
</table>

## Chave

Oito pombos, eliminação simples: quartas de final, semifinal e final. O jogador é o
primeiro cabeça de chave, então o rival mais fraco vem primeiro e o campeão só na final.
Duelos entre duas CPUs são decididos pela nota, sem simulação. Tudo o que é aleatório vem da
semente da chave: o save guarda só etapa, semente e duelos vencidos, e o `Bracket.Restore`
reconstrói o resto.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093607.png" alt="Chave do Parque da Cidade"><br><sub>Chave do Parque da Cidade</sub></td>
</tr>
</table>

## Reputação e patentes

A reputação só cresce, então um jogador travado numa etapa ainda pode progredir rejogando
as anteriores. `Reputation.ForDuel` dá, vezes o multiplicador da etapa (parque 1, centro 2,
praia 3, noite de tempestade 5, lua 8):

| Item | Reputação |
|---|---|
| Vitória nas quartas / semifinal / final | 10 / 15 / 20 |
| Mira certeira (pelo menos 3 acertos e 75% das bombas no alvo) | 5 |
| Título (vencer a final) | 25 |
| Derrota (as pessoas viram você voar) | 2 |

As etapas abrem com 0, 60, 180, 400 e 700 de reputação; a Base Lunar também exige um
convite: o título da Noite de Tempestade. Vencer o parque uma vez dá de 70 a 85 de
reputação, o suficiente para o centro. Patentes: Filhote, Figurinha do Parque (50), Rebelde
dos Telhados (150), Ás do Céu (350), Mestre Bombardeiro (700) e Lenda (1200).

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093853.png" alt="Carreira completa (patente Lenda)"><br><sub>Carreira completa (patente Lenda)</sub></td>
</tr>
</table>

## História como dados

A história mora nos arquivos de tradução, em cinco idiomas: `chapter.{Etapa}.title/text`
(mostrado uma vez, com efeito de máquina de escrever), `epilogue.{Etapa}` (na tela do
troféu), `persona.*`, `line.*` e `boss.*`.

Os rivais comuns têm uma de quatro personas, que ajustam o perfil da CPU e escolhem o que o
rival diz (quatro falas por momento, nunca a mesma fala duas vezes seguidas):

| Persona | Voa assim |
|---|---|
| Voo cuidadoso | Margem de segurança maior, menos bombas |
| Destemido | Voa baixo em cada passagem para bombardear antes |
| Atirador de elite | Janela de mira estreita: poucas bombas, quase todas perfeitas |
| Guloso | Faz qualquer desvio por uma migalha |

Cada etapa termina com um campeão com nome e falas fixas, porque eles carregam o enredo:
Velho Gus, Don Pidgeone, Sandy Shades, Nightwing e Comandante Coo.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093603.png" alt="Capítulo 1: O Rei do Chafariz"><br><sub>Capítulo 1: O Rei do Chafariz</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093658.png" alt="Capítulo 2: A Liga dos Telhados"><br><sub>Capítulo 2: A Liga dos Telhados</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093720.png" alt="Capítulo 3: Verão na Orla"><br><sub>Capítulo 3: Verão na Orla</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093743.png" alt="Capítulo 4: A Corrida da Meia-Noite"><br><sub>Capítulo 4: A Corrida da Meia-Noite</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093816.png" alt="Capítulo 5: A Gravidade é Opcional"><br><sub>Capítulo 5: A Gravidade é Opcional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093655.png" alt="Campeão: Parque da Cidade"><br><sub>Campeão: Parque da Cidade</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093717.png" alt="Campeão: Centro da Cidade"><br><sub>Campeão: Centro da Cidade</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093739.png" alt="Campeão: Praia"><br><sub>Campeão: Praia</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093807.png" alt="Campeão: Noite de Tempestade"><br><sub>Campeão: Noite de Tempestade</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093846.png" alt="Campeão: Base Lunar"><br><sub>Campeão: Base Lunar</sub></td>
</tr>
</table>

## A economia de moedas

Todo voo paga `pontos / 10` moedas, mais 20 por vitória num duelo (`Coins.ForFlight`). Uma
regra só para todos os modos deixa a economia fácil de entender. A loja vende 27 itens em
cinco seções (mais 5 básicos gratuitos), num total de **12.500 moedas**.

A meta era "um jogador constante compra a loja inteira em poucas horas". Os números:

- um jogador constante (a CPU `Challenger`) ganha **de 60 a 95 moedas por voo** em duelos da
  carreira e em voos livres de 8000 unidades;
- um voo dura uns 30 segundos, mais uns 15 segundos de menus;
- 12.500 / 75 ≈ 167 voos × 45 s ≈ **2 horas**, mais para um iniciante.

`ShopTests.The_whole_shop_can_be_bought_in_a_few_hours` repete essa conta com voos simulados
e falha se uma mudança de preço levar o resultado para fora de 1 a 4 horas. Reiniciar a
carreira nunca tira moedas nem itens: eles ficam num arquivo separado.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093434.png" alt="Loja: óculos"><br><sub>Loja: óculos</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093450.png" alt="Loja: penas"><br><sub>Loja: penas</sub></td>
</tr>
</table>

## Balanceamento por simulação

A dificuldade foi validada por simulação (`Simulation.Run`). Cada CPU de referência voou 18
duelos por etapa (6 sementes × o rival mais fraco, um do meio e o campeão):

| Etapa | Vitórias do Rookie | Vitórias do Challenger | Vitórias do Master |
|---|---|---|---|
| Parque da Cidade | 12/18 | 16/18 | 18/18 |
| Centro da Cidade | 2/18 | 9/18 | 13/18 |
| Praia | 3/18 | 7/18 | 13/18 |
| Noite de Tempestade | 5/18 | 10/18 | 14/18 |
| Base Lunar | 3/18 | 6/18 | 14/18 |

O parque é vencível por um iniciante; do centro em diante, um jogador constante ganha cerca
de metade dos duelos, e a lua exige precisão. A CPU não enxerga a escuridão da noite de
tempestade, e a barriga de quatro limita todo mundo, por isso essa etapa fica perto da
praia. Os valores são um bom começo: testes reais de jogo devem fazer o ajuste fino.

Voos solo num percurso padrão de 8000 unidades (30 voos cada): o Rookie termina todos e faz
560 pontos em média com 47% de precisão, o Challenger 937 com 75%, o Master 1254 com 93%.
Com gaviões, caos ou gravidade baixa, o Master ainda termina de 27 a 30 dos 30.

## Modo debug

Builds de Debug (o padrão do `dotnet run`) ativam **F9** (vencer) e **F10** (perder). Elas
terminam o voo pelos eventos normais, então chave, reputação, moedas e troféu se comportam
como num voo de verdade. Builds Release as excluem (`GameInfo.IsDebugBuild`).

Próximo: [5. Áudio](../05-audio/README.pt-BR.md)
