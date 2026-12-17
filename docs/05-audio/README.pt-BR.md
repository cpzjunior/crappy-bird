| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Áudio

O Crappy Bird não tem **nenhum arquivo de áudio**. Todos os efeitos sonoros e a música do
menu são sintetizados em código quando o jogo começa e embrulhados como `SoundEffect`s do
MonoGame, com a mesma técnica dos jogos anteriores da série.

## Efeitos a partir de osciladores

`ToneGenerator.Generate` monta um som em quatro passos:

1. um **oscilador** produz uma onda cuja altura desliza de uma frequência inicial até uma
   final;
2. um **envelope** dá forma ao volume: um ataque de 4 ms (sem estalos) e um fade-out linear;
3. as amostras são multiplicadas pela amplitude;
4. elas são convertidas para **PCM mono de 16 bits**, o formato que o `SoundEffect` espera.

Há três formas de onda:

| Forma de onda | Som | Usada em |
|---|---|---|
| Quadrada | Brilhante e zumbida, o bip clássico de fliperama | Fanfarras, o zumbido da barriga vazia |
| Triangular | Suave e redonda, como uma flauta | Batidas de asa, assobios, migalhas, menus |
| Ruído | Valores aleatórios, cada um mantido por um ciclo ("sample and hold") | Splats e batidas |

O ruído é novidade neste jogo. A sua "frequência" diz com que frequência o valor aleatório
muda: taxas baixas soam molhadas e gosmentas, taxas altas chiam. Uma semente fixa deixa todo
splat idêntico a cada início.

## Os sons

| Som | Receita |
|---|---|
| `Flap` | Varredura triangular de 60 ms de 620 a 300 Hz: um "fuip" suave (altura aleatória ±15%) |
| `Drop` | Triangular de 220 ms caindo de 1300 a 700 Hz: o assobio da bomba de desenho animado |
| `Splat` | Ruído de 140 ms de 1800 a 300 Hz: molhado e gosmento |
| `Perfect` | Sininho triangular subindo de 880 a 1760 Hz, por cima do splat |
| `Miss` | Um splat de ruído curto e mais baixo no chão |
| `Empty` | Um zumbido quadrado grave de 160 Hz |
| `Crumb` | Um blip triangular subindo, de 70 ms |
| `Crash` | Ruído de 450 ms caindo de 400 a 60 Hz |
| `Countdown`, `Go`, `Finish`, `Victory` | Tons fixos e subindo |
| `Purchase` | Um sininho brilhante subindo de 988 a 1319 Hz |

Os sons do rival tocam com 40% do volume, para que as ações do jogador sempre se destaquem.

## A música

`Audio/Music/` descreve músicas como dados (`Song`, `Note`) e as renderiza com o
`SongRenderer`: uma melodia com vibrato suave, arpejos de acordes quebrados, um baixo e um
bumbo suave, depois um filtro passa-baixa, normalizado para um pico de 0,55 para nada
distorcer.

`MenuTheme` é um loop original de 16 compassos e 64 tempos a **104 BPM em Sol maior**, um
alegre "desfile de pombo":

- **Acordes:** G - Em - C - D nas seções A, a progressão pop mais conhecida que existe, e uma
  seção do meio mais calma, Am7 - Bm - C - D, sem bateria.
- **Baixo:** fundamental, quinta, fundamental, oitava e quinta de novo, gingando como uma
  caminhada.
- **Melodia:** só a escala pentatônica de Sol maior (G A B D E), para nenhuma nota brigar com
  os acordes, e nada acima de G5 (784 Hz), para não haver agudos estridentes.

Os `MusicTests` conferem o limite de altura, a escala, que toda nota cabe no loop de 64
tempos e o pico renderizado. O `MusicService` toca a faixa em loop com fades: ela toca nos
menus, some durante os voos e volta de onde parou.

Voltar para o [README](../../README.pt-BR.md)
