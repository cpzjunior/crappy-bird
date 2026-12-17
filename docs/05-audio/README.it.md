| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio

Crappy Bird non contiene **nessun file audio**. Tutti gli effetti sonori e la musica del menu
vengono sintetizzati nel codice all'avvio del gioco e avvolti come `SoundEffect` di
MonoGame, con la stessa tecnica dei giochi precedenti della serie.

## Effetti da oscillatori

`ToneGenerator.Generate` costruisce un suono in quattro passi:

1. un **oscillatore** produce un'onda la cui altezza scivola da una frequenza iniziale a una
   finale;
2. un **inviluppo** dà forma al volume: un attacco di 4 ms (niente clic) e una dissolvenza
   lineare;
3. i campioni vengono moltiplicati per l'ampiezza;
4. vengono convertiti in **PCM mono a 16 bit**, il formato che `SoundEffect` si aspetta.

Sono disponibili tre forme d'onda:

| Forma d'onda | Suono | Usata per |
|---|---|---|
| Quadra | Brillante e ronzante, il classico bip da sala giochi | Fanfare, il ronzio della pancia vuota |
| Triangolare | Morbida e rotonda, come un flauto | Battiti d'ali, fischi, briciole, menu |
| Rumore | Valori casuali, ciascuno mantenuto per un ciclo ("sample and hold") | Schizzi e schianti |

Il rumore è una novità di questo gioco. La sua "frequenza" indica quanto spesso cambia il
valore casuale: le frequenze basse suonano umide e molli, quelle alte sibilano. Un seme fisso
rende ogni schizzo identico a ogni avvio.

## I suoni

| Suono | Ricetta |
|---|---|
| `Flap` | Sweep triangolare di 60 ms da 620 a 300 Hz: un "fuip" morbido (altezza casuale ±15%) |
| `Drop` | Triangolare di 220 ms che scende da 1300 a 700 Hz: il fischio della bomba dei cartoni animati |
| `Splat` | Rumore di 140 ms da 1800 a 300 Hz: umido e molle |
| `Perfect` | Campanella triangolare che sale da 880 a 1760 Hz, sopra lo schizzo |
| `Miss` | Uno schizzo di rumore breve e più piano a terra |
| `Empty` | Un ronzio quadro grave a 160 Hz |
| `Crumb` | Un blip triangolare ascendente di 70 ms |
| `Crash` | Rumore di 450 ms che scende da 400 a 60 Hz |
| `Countdown`, `Go`, `Finish`, `Victory` | Toni fissi e ascendenti |
| `Purchase` | Una campanella brillante che sale da 988 a 1319 Hz |

I suoni del rivale suonano al 40% del volume, così le azioni del giocatore risaltano sempre.

## La musica

`Audio/Music/` descrive le canzoni come dati (`Song`, `Note`) e le renderizza con
`SongRenderer`: una melodia con un vibrato leggero, arpeggi di accordi spezzati, un basso e
una cassa morbida, poi un filtro passa-basso, normalizzato a un picco di 0,55 perché nulla
distorca.

`MenuTheme` è un ciclo originale di 16 battute e 64 battiti a **104 BPM in Sol maggiore**,
un'allegra "passeggiata del piccione":

- **Accordi:** G - Em - C - D nelle sezioni A, la progressione pop più conosciuta che esista,
  e una sezione centrale più tranquilla, Am7 - Bm - C - D, senza batteria.
- **Basso:** fondamentale, quinta, fondamentale, ottava e di nuovo quinta, saltellante come
  una camminata.
- **Melodia:** solo la scala pentatonica di Sol maggiore (G A B D E), così nessuna nota può
  stonare con gli accordi, e niente sopra G5 (784 Hz), per evitare acuti penetranti.

I `MusicTests` verificano il limite di altezza, la scala, che ogni nota stia nel ciclo di 64
battiti e il picco renderizzato. `MusicService` ripete la traccia con dissolvenze: suona nei
menu, sfuma durante i voli e riprende da dove si era fermata.

Torna al [README](../../README.it.md)
