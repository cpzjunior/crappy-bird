| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Crappy Bird: Poop Bombing

Un gioco arcade di volo infinito realizzato con MonoGame (C#/.NET). Sei un piccione di città:
sbatti le ali tra gli ostacoli, sgancia bombe su persone, auto e statue là sotto, concatena
colpi perfetti in combo e spendi le monete in cappelli, occhiali e piume dorate.

È un **gioco didattico**, realizzato con la skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): il codice è
interamente documentato e la [documentazione](#impara-dal-codice) spiega come e perché è
costruito così.

## Caratteristiche

- **Volo in stile Flappy Bird:** la gravità tira sempre, ogni battito d'ali dà la stessa
  velocità verso l'alto e il mondo ti scorre accanto. Gli ostacoli arrivano a coppie (un
  pilastro sotto, un blocco sopra) con un passaggio in mezzo.
- **Bombardamento con fisica vera:** la bomba parte con la velocità dell'uccello e la perde
  per la resistenza dell'aria, quindi cade *dietro* di te: mira in anticipo. I colpi sono
  Perfetto, Bene o Colpito, e i colpi consecutivi creano una combo fino a x5.
- **Carriera a duelli:** cinque capitoli (Parco cittadino, Centro, Spiaggia, Notte di
  tempesta e la segreta Base lunare). In ogni duello un piccione rivale vola lo stesso
  percorso accanto a te come un fantasma traslucido; vince il punteggio più alto. Guadagna
  **reputazione** e gradi per sbloccare le tappe; i rivali hanno stili e cose da dire, e ogni
  tappa ha un campione con un nome.
- **Negozio:** ogni volo paga monete. Compra 27 oggetti estetici in cinque reparti (piume,
  cappelli, occhiali, stili di bomba e scie); un giocatore costante compra tutto in due o tre
  ore.
- **Volo libero:** volo infinito in qualsiasi scenario, con velocità, accelerazione,
  dimensione dei passaggi, bombe illimitate o pancia da cinque, guida di mira e regole
  speciali. Batti il tuo record in ogni scenario.
- **Regole speciali:** vento, passaggi stretti, falchi, notte, gravità bassa, ora di punta e
  caos.
- **Opzioni:** 5 lingue (English, Português, Español, Italiano, Deutsch); volume generale,
  della musica e degli effetti; tastiera, mouse o controller; schermo intero; 4 temi di
  colore del menu; e un interruttore per gli effetti di movimento (scosse e lampi).
- **Nessun file di grafica o audio:** tutto è disegnato con forme e sintetizzato nel codice.

## Screenshot

> Le catture mostrano il gioco in inglese; cambia la lingua in **Opzioni**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221607.png" alt="Menu principale"><br><sub>Menu principale</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221704.png" alt="Schianto contro un pilastro"><br><sub>Schianto contro un pilastro</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221707.png" alt="Fine del volo e statistiche"><br><sub>Fine del volo e statistiche</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221948.png" alt="Duello contro il fantasma del rivale"><br><sub>Duello contro il fantasma del rivale</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221655.png" alt="Notte di tempesta: buio e vento"><br><sub>Notte di tempesta: buio e vento</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221636.png" alt="Negozio: occhiali"><br><sub>Negozio: occhiali</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221720.png" alt="Schermata della carriera"><br><sub>Schermata della carriera</sub></td>
</tr>
</table>

## Video

> **Nota:** i video non hanno audio. MonoGame non espone il mix audio, quindi il registratore del gioco (F3) cattura solo l'immagine.

Clicca su un'immagine per aprire il video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261222-074624.mp4"><img src="docs/media/images/screenshot-20261222-074636.png" alt="Carriera: quarti del Parco cittadino contro Mona Wing"></a><br><sub>▶ Carriera: quarti del Parco cittadino contro Mona Wing</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-222207.mp4"><img src="docs/media/images/screenshot-20261221-221655.png" alt="Notte di tempesta con falchi"></a><br><sub>▶ Notte di tempesta con falchi</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-222248.mp4"><img src="docs/media/images/screenshot-20261221-222257.png" alt="Volo libero in spiaggia"></a><br><sub>▶ Volo libero in spiaggia</sub></td>
</tr>
</table>

## Requisiti

Il gioco desktop richiede solo il [.NET 10 SDK](https://dotnet.microsoft.com/download). Le altre
versioni sono facoltative:

| Versione | Progetto | MonoGame | Cosa installare oltre a .NET |
|---|---|---|---|
| Desktop (Windows, Linux, macOS) | `src/CrappyBird` | DesktopGL 3.8.6.1 | Niente |
| Browser | `src/CrappyBird.Web` | WebGL2 3.8.7-preview.1 (un'anteprima) | Workload `wasm-tools` |
| Android 9 o successivo | `src/CrappyBird.Android` | Android 3.8.6.1 | Workload `android`, Android SDK e un JDK |

I comandi sono in [Generare le versioni browser e Android](docs/03-how-to/README.it.md#generare-le-versioni-browser-e-android).

## Avvio

```bash
dotnet run --project src/CrappyBird
dotnet test
```

La prima compilazione ripristina gli strumenti di contenuto di MonoGame
(`.config/dotnet-tools.json`) e compila i font.

## Come si gioca

| | Tastiera | Mouse | Controller | Tocco |
|---|---|---|---|---|
| Sbattere le ali | Spazio, W o Su | Clic sinistro | A o RB | Tocca ovunque |
| Sganciare una bomba | S, Giù o P | Clic destro | X, B o RT | Pulsante rotondo a sinistra |
| Menu | Frecce, Invio, Esc | Passaggio, clic, rotella | Croce direzionale, A, B | Pulsanti sullo schermo, o due tocchi sulla riga |
| Pausa | Esc | — | Start | Pulsante a sinistra |
| Schermo intero | F11 o Alt+Invio | — | — | — |
| Screenshot | F2 | — | — | — |
| Registrare un video (serve ffmpeg) | F3 | — | — | — |

La tastiera è il comando predefinito; cambialo in **Opzioni**. Continua a sbattere le ali per
restare in aria e attraversa i passaggi; toccare un pilastro, il suolo o un falco chiude il
volo. La bomba conserva parte della tua velocità, quindi sganciala un po' *prima* di essere
sopra il bersaglio. I colpi perfetti valgono il doppio e ogni colpo consecutivo alza la combo;
un errore la azzera. Fuori dal parco la tua **pancia** porta solo poche bombe: mangia le
briciole di pane che fluttuano per ricaricarla.

Nelle build Debug, **F9** vince e **F10** perde il volo in corso, utile per esplorare i
capitoli successivi ([dettagli](docs/04-career-and-shop/README.it.md#modalità-debug)). Per
ricominciare, usa **Azzera carriera** nella schermata della carriera (monete e oggetti
estetici restano).

## Impara dal codice

| Capitolo | Cosa imparerai |
|---|---|
| [1. Architettura](docs/01-architecture/README.it.md) | Livelli, la regola "il Core non conosce MonoGame", pattern, cosa è cambiato rispetto al gioco precedente |
| [2. Fisica del volo](docs/02-flight-physics/README.it.md) | Game loop, battiti d'ali e gravità, bombe con resistenza, previsione, collisioni, il percorso procedurale |
| [3. Ricette](docs/03-how-to/README.it.md) | Aggiungere una schermata, un testo, una lingua, un'opzione, una regola, un bersaglio, un oggetto del negozio, un capitolo, un suono |
| [4. Carriera e negozio](docs/04-career-and-shop/README.it.md) | Tappe, duelli contro fantasmi, reputazione, storia come dati, l'economia delle monete, bilanciamento per simulazione |
| [5. Audio](docs/05-audio/README.it.md) | Come suoni e musica vengono sintetizzati senza file |

Regole garantite dalla build: i warning sono errori, niente using impliciti, tipi riferimento
nullable e **documentazione XML obbligatoria** per ogni membro pubblico.

## Release

`scripts/publish.ps1` esegue i test e crea un pacchetto autonomo per sistema in
`artifacts/release/<versione>/` ([dettagli](docs/03-how-to/README.it.md#pubblicare-una-release)).

## Contribuire e licenza

I contributi sono benvenuti: vedi [CONTRIBUTING](CONTRIBUTING.it.md). Il codice è sotto la
[Licenza MIT](LICENSE).

## Crediti

Concept originale: [Crappy Bird: Poop Bombing](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/crappy-bird-poop-bombing), dal
repository [project-ideas](https://github.com/cpzjunior/project-ideas).

Font: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) e Anonymous Pro
(Mark Simonson), entrambi sotto la SIL Open Font License (vedi `src/CrappyBird/Content/Fonts`).
Musica ed effetti sonori: originali, generati dal codice del gioco.
