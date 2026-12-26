| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Ricette

La maggior parte delle modifiche tocca pochi file noti. Ogni ricetta li elenca in ordine;
esegui `dotnet test` alla fine di ciascuna.

## Aggiungere una schermata

1. Crea una classe in `Scenes/` che derivi da `Scene`.
2. Costruisci un `Menu` nel costruttore; ricevi la schermata a cui tornare.
3. In `Update`, chiama `_menu.Update(Input, Services.Audio)`; in `Draw`, disegna
   `Services.Backdrop` e poi `_menu.Draw(renderer)`.
4. Aprila con `Services.Scenes.Switch(new MiaSchermata(Services, this))`.

```csharp
_menu = new Menu { Top = 300f, OnBack = () => Services.Scenes.Switch(back) }
    .Add(new ButtonItem(() => Text.Get("my.button"), DoSomething));
```

## Aggiungere un testo tradotto

1. Aggiungi la chiave a **tutti** i file di `src/CrappyBird/Content/Lang/` (en, pt-BR, es, it,
   de).
2. Usa `Text.Get("my.key")`, oppure `Text.Format("my.key", valore)` per i testi con `{0}`.
3. Esegui `dotnet test`: fallisce con chiavi mancanti, con chiavi costruite dagli enum
   (scenario, tappa, regola, grado, turno, persona, oggetto del negozio, causa dello
   schianto...), con segnaposto diversi tra le lingue e con caratteri fuori da Latin-1.

Tieni brevi i testi dei menu: le righe hanno larghezza fissa. I testi lunghi si disegnano
con `Renderer.DrawWrapped`, che va a capo tra le parole.

## Aggiungere una lingua

Copia `en.json`, traducilo e registra la lingua in `Localization/LanguageCatalog.cs`. Gli
alfabeti oltre Latin-1 (cirillico, giapponese...) richiedono anche nuove voci
`CharacterRegion` nei file `.spritefont` e un font che li copra.

## Aggiungere un'opzione

1. Aggiungi una proprietà in `Settings/GameSettings.cs` e limitala in `Sanitize`.
2. Aggiungi un metodo in `Scenes/GameServices.cs` che la cambi, la applichi e la salvi.
3. Aggiungi una riga in `Scenes/OptionsScene.cs` e traducine l'etichetta.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221611.png" alt="Opzioni"><br><sub>Opzioni</sub></td>
</tr>
</table>

## Aggiungere una regola speciale

1. Aggiungi un valore a `FlightModifier` in `Core/FlightModifier.cs`.
2. Traducilo in `FlightRules` in `FlightModifiers.Apply`. Se serve un numero nuovo,
   aggiungilo al record `FlightRules` (con un valore predefinito in `FlightRules.Default`) e
   usalo in `Core/Flight.cs` o `Core/Course.cs`.
3. Traduci `modifier.{Nome}` e `modifier.{Nome}.help`. La schermata del volo libero la
   mostra da sola.
4. Per usarla nella carriera, mettila in `DowntownTraffic` o `MoonOrbits` in
   `Core/Career/Stages.cs`, oppure nelle regole di una tappa.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221645.png" alt="Impostazioni del volo libero"><br><sub>Impostazioni del volo libero</sub></td>
</tr>
</table>

## Aggiungere uno scenario

1. Aggiungi un valore a `Scenery` (`Core/Scenery.cs`) e il suo mix di bersagli in
   `Course.PickTargetKind`.
2. Dagli i colori in `Rendering/SceneryPalette.cs`, uno sfondo in `WorldArt.DrawBackground`
   e i pilastri in `WorldArt.DrawGate`.
3. Traduci `scenery.{Nome}`. Il volo libero lo mostra da solo.

## Aggiungere un tipo di bersaglio

1. Aggiungi un valore a `TargetKind` e dimensioni, velocità e punti in `TargetSpec.Of`
   (`Core/CourseObjects.cs`).
2. Dagli un peso in `Course.PickTargetKind` e un disegno in `WorldArt.DrawTarget`.
3. I punti dipendono solo dal valore base, quindi `Scoring` non cambia.

## Aggiungere un oggetto al negozio

1. Aggiungi un valore all'enum del suo reparto in `Core/Shop/Cosmetics.cs` (`Hat`,
   `Eyewear`...).
2. Dagli un prezzo nel dizionario del reparto in `Core/Shop/ShopCatalog.cs`.
3. Disegnalo in `Rendering/BirdArt.cs` (cappelli in `DrawHat`, occhiali in `DrawEyewear`...).
4. Traduci `item.{Reparto}.{Nome}`.
5. `ShopTests.The_whole_shop_can_be_bought_in_a_few_hours` verifica che il prezzo totale
   rientri ancora nell'economia (vedi il [capitolo 4](../04-career-and-shop/README.it.md#leconomia-delle-monete)).

## Regolare la difficoltà di una tappa

`StageCatalog.Get` in `Core/Career/Stages.cs` definisce le regole di ogni tappa (velocità,
dimensione dei passaggi, pancia, vento, falchi, lunghezza del percorso). `Bands` definisce i
rivali dal più debole al più forte (tempo di reazione, rumore di volo, margine di sicurezza,
errore di mira, voglia di bombardare).

Convalida con una simulazione invece che a intuito: fai volare molti duelli tra le CPU di
riferimento (`CpuProfile.Rookie`, `Challenger`, `Master`) e i rivali della tappa. L'helper
`Simulation.Run` in `tests/CrappyBird.Tests/CpuTests.cs` esegue un volo intero in pochi
millisecondi:

```csharp
var stage = StageCatalog.Get(CareerStage.Beach);
var rival = StageCatalog.CreateRivals(CareerStage.Beach, new Random(1))[^1];
var result = Simulation.Run(stage.RulesAgainst(rival), stage.Scenery, seed: 7, CpuProfile.Master, rival.Style);
```

I valori attuali e i loro risultati sono nel [capitolo 4](../04-career-and-shop/README.it.md#bilanciamento-per-simulazione).

## Creare una persona, un campione o un capitolo

- **Persona:** aggiungi un valore a `RivalPersona`, piega il profilo in
  `StageCatalog.CreateStyle` e traduci `persona.{Nome}`, `persona.{Nome}.help` e quattro
  battute per momento (`line.{Nome}.intro.0-3`, `line.{Nome}.win.0-3`,
  `line.{Nome}.lose.0-3`, secondo `CareerText.LinesPerMoment`).
- **Campione:** dichiaralo in `Champions` (id, nome, persona, aspetto) con le battute
  `boss.{id}.intro/win/lose`.
- **Capitolo:** aggiungi `chapter.{Tappa}.title`, `chapter.{Tappa}.text` e `epilogue.{Tappa}`.
  Una tappa nuova richiede anche `Bands`, regole in `StageCatalog.Get` e una voce in
  `Reputation.Multiplier`.

## Aggiungere un suono

Aggiungi un `SoundCue`, sintetizzalo nel costruttore di `AudioService` con
`ToneGenerator.Generate` e riproducilo con `Services.Audio.Play`, di solito da un gestore di
eventi in `FlightScene`. Il rumore (`Waveform.Noise`) va bene per schizzi e schianti.

## Cambiare la musica

Modifica le note in `Audio/Music/MenuTheme.cs`. I `MusicTests` proteggono le regole: niente
sopra G5, una melodia sulla scala pentatonica di Sol maggiore e un ciclo completo di 64
battiti.

## Catturare screenshot e video

Entrambi funzionano nelle build Debug e Release. Gli screenshot vanno in `Immagini/Crappy Bird/`
e i video in `Video/Crappy Bird/`.

- **F2** salva un PNG dello schermo virtuale 1280x720, senza le bande nere, qualunque sia la
  dimensione della finestra.
- **F3** avvia e ferma una registrazione MP4 (H.264, 60 fps). Un punto rosso lampeggiante
  appare sulla finestra durante la registrazione; non finisce nel video.

Un breve messaggio in fondo alla finestra conferma che ogni cattura è stata salvata, o
spiega un errore (ffmpeg non trovato, file non salvato). Come il punto rosso, viene disegnato
solo sulla finestra e non compare mai negli screenshot o nei video.

La registrazione richiede [ffmpeg](https://ffmpeg.org) nel `PATH` (su Windows:
`winget install Gyan.FFmpeg`, poi riapri il terminale). Senza, F3 non fa nulla.

Come funziona (`Rendering/FrameCapture.cs`): dopo `Renderer.EndFrame`, il frame resta nel
`RenderTarget2D` del renderer. Lo screenshot chiama `SaveAsPng` su di esso; il registratore
lo copia con `GetData` e scrive i pixel grezzi sullo standard input di un processo `ffmpeg`,
che li codifica. Da sapere:

- Il video è muto: MonoGame non espone il mix audio. Usa OBS Studio quando un trailer ha
  bisogno del suono.
- Leggere la GPU a ogni frame costa qualche millisecondo, e il gioco aspetta se ffmpeg resta
  indietro. Nessun frame va perso, ma su una macchina lenta il gioco rallenta durante la
  registrazione.
- Chiudere il gioco ferma la registrazione e lascia comunque un file riproducibile.

> **Nota:** i video non hanno audio. MonoGame non espone il mix audio, quindi il registratore del gioco (F3) cattura solo l'immagine.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221607.png" alt="Menu principale"><br><sub>Menu principale</sub></td>
<td align="center"><a href="../media/videos/video-20261222-074624.mp4"><img src="../media/images/screenshot-20261222-074636.png" alt="Carriera: quarti del Parco cittadino contro Mona Wing"></a><br><sub>▶ Carriera: quarti del Parco cittadino contro Mona Wing</sub></td>
</tr>
</table>

## Generare le versioni browser e Android

Entrambe compilano gli stessi file del gioco desktop; ogni progetto aggiunge solo un punto di
ingresso e una classe di piattaforma. Non sono nella solution, perché richiedono strumenti
extra e il gioco desktop no.

### Browser

**Usa:** il progetto `src/CrappyBird.Web`, .NET compilato in WebAssembly e un'anteprima di
MonoGame, la prima con supporto web.

**Installa**, una sola volta (`dotnet-serve` è un piccolo server web per le prove):

```bash
dotnet workload restore src/CrappyBird.Web/CrappyBird.Web.csproj
dotnet tool install -g dotnet-serve
```

**Genera e prova:**

```bash
dotnet publish src/CrappyBird.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Apri `http://localhost:8080`. Aprire `index.html` dal disco non funziona. Per pubblicare, carica il
contenuto di `artifacts/web/wwwroot` su itch.io o GitHub Pages così com'è. I salvataggi restano nel
browser del giocatore.

### Android

**Usa:** il progetto `src/CrappyBird.Android`, il MonoGame stabile, l'Android SDK e un JDK. Visual
Studio non è necessario.

**Installa**, una sola volta. Il secondo comando scarica l'Android SDK e il JDK in `C:\android` e
accetta le licenze di Android; gli ultimi due dicono al build dove si trovano. Su Linux e macOS,
cambia le cartelle e definisci le due variabili nella tua shell.

```powershell
dotnet workload install android
dotnet build src/CrappyBird.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Poi apri un nuovo terminale. Se usi Visual Studio, il suo carico di lavoro per lo sviluppo .NET MAUI
sostituisce questo passo.

**Genera e prova**, con un telefono collegato (debug USB attivo) o un emulatore aperto:

```bash
dotnet build src/CrappyBird.Android -t:Run
```

Per avere un `.apk` da copiare sul telefono, usa `./scripts/publish.ps1 -Android`
([Pubblicare una release](#pubblicare-una-release)).

Per supportare un altro sistema, implementa `Platform/IGamePlatform.cs` in un progetto come
questi.

## Pubblicare una release

`scripts/publish.ps1` crea i pacchetti che i giocatori scaricano. Funziona con PowerShell 7.4+
(Windows, Linux o macOS):

1. Cambia la versione in **due** punti: `<Version>` in `CrappyBird.csproj` e
   `GameInfo.Version` (mostrata nel menu). Lo script si ferma se non coincidono.
2. Esegui `./scripts/publish.ps1` dalla radice del repository. Esegue i test, pubblica una
   build Release autonoma per ogni sistema (il giocatore non ha bisogno di .NET) e crea
   un pacchetto per ciascuna in `artifacts/release/<versione>/`.
3. Crea il tag `v<versione>` (per esempio `v1.2.0`) su GitHub e allega i pacchetti alla release.

Per impostazione predefinita si pubblicano tutti i sistemi desktop supportati da MonoGame:
Windows, Linux e macOS, ciascuno in x64 e ARM64. Scegline meno con
`-Runtimes win-x64, linux-x64`. Le build Release non includono i tasti di debug (F9/F10). I
pacchetti per Windows sono `.zip`; quelli per Linux e macOS sono `.tar.gz`, che conserva il
permesso di eseguire il gioco. La build per macOS non è autenticata da Apple, quindi al primo
avvio il giocatore deve autorizzarla nelle impostazioni di privacy e sicurezza del sistema.

Lo script viene dalla skill e trova da solo il progetto, il nome e la versione. `-Web`
aggiunge la versione browser in `.zip` e `-Android` aggiunge un `.apk`, firmato con la chiave
di debug del computer che lo genera: il telefono aggiorna il gioco solo se il nuovo `.apk` ha
la stessa chiave.

Avanti: [4. Carriera e negozio](../04-career-and-shop/README.it.md)
