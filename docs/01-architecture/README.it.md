| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Architettura

Questo capitolo spiega **come è organizzato il codice e perché**. Crappy Bird mantiene
l'architettura di [Air Hockey Pro](https://github.com/cpzjunior/air-hockey-pro): se hai letto
quel progetto, quasi tutto ti sembrerà familiare, e l'ultima tabella elenca cosa è cambiato.

## La regola principale: il Core non conosce MonoGame

```mermaid
flowchart TD
    Program --> CrappyBirdGame
    CrappyBirdGame -->|crea| Services[GameServices]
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
    subgraph Core [Core: C# puro, senza MonoGame]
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

Tutto ciò che sta in `Core/` è C# puro. Usa `System.Numerics.Vector2`, mai i tipi di
MonoGame. Le frecce puntano solo **verso** il Core, mai verso l'esterno.

Perché è importante:

- **Testabile.** Il volo, la CPU, la carriera e il negozio girano dentro i test unitari, in
  millisecondi, senza finestra. `CpuTests.The_master_finishes_every_stage` vola percorsi
  interi con un piccione della CPU.
- **Riutilizzabile.** I voli liberi e i duelli della carriera usano la stessa classe
  `Flight`; cambiano solo le `FlightRules`, lo scenario e il numero di uccelli.
- **Simulabile.** Poiché un volo è solo C#, la difficoltà di ogni tappa e i prezzi del
  negozio sono stati verificati simulando centinaia di voli (vedi il
  [capitolo 4](../04-career-and-shop/README.it.md)).

## Cartella per cartella

| Cartella | Cosa contiene | Equivalente in un'applicazione gestionale |
|---|---|---|
| `Core/` | Regole, uccello, bombe, percorso, volo, punteggio, vento, record | Dominio |
| `Core/Controllers/` | L'interfaccia di controllo, i profili e il cervello della CPU | Servizi di dominio |
| `Core/Career/` | Tappe, rivali, reputazione, tabellone, progressi della carriera | Dominio (un altro aggregato) |
| `Core/Shop/` | Oggetti estetici, catalogo e prezzi, monete, portafoglio e guardaroba | Dominio (un altro aggregato) |
| `Core/Events/` | Il bus degli eventi e gli eventi del volo | Eventi di dominio |
| `Scenes/` | Una classe per schermata, la macchina a stati delle schermate, HUD ed effetti | Applicazione / controller |
| `Scenes/Career/` | Centro della carriera, capitoli, faccia a faccia, tabellone, trofeo, profilo | Applicazione |
| `UI/` | Il widget `Menu` usato da tutte le schermate | Componenti di UI |
| `Rendering/` | Primitive di disegno e testo, temi, la telecamera, la grafica del piccione e del mondo | Infrastruttura (output) |
| `Input/` | Tastiera, mouse, controller, tocco e testo digitato | Infrastruttura (input) |
| `Platform/` | Ciò che cambia tra desktop, browser e Android | Adattatori (porte) |
| `Audio/`, `Audio/Music/` | Effetti sonori e musica sintetizzati nel codice | Infrastruttura |
| `Localization/` | Traduzioni caricate da `Content/Lang/*.json` | Infrastruttura |
| `Settings/` | Preferenze e salvataggi in JSON | Infrastruttura (persistenza) |
| `CrappyBirdGame.cs` | Crea e collega tutto | Composition root (il `Program.cs` di un'API) |
## Un gioco, più piattaforme

`Platform/IGamePlatform.cs` elenca tutto ciò che cambia tra i sistemi: dove vanno i salvataggi,
se il gioco può chiudersi, quali controlli esistono, come si scrive un nome. Le scene fanno
domande ("posso uscire?") e non controllano mai su quale sistema si trovano.

| Progetto | Classe di piattaforma | Salvataggi | Resta fuori |
|---|---|---|---|
| `src/CrappyBird` | `DesktopPlatform` | File | — |
| `src/CrappyBird.Web` | `WebPlatform` | `localStorage` del browser | Catture, "Esci" |
| `src/CrappyBird.Android` | `AndroidPlatform` | File dell'applicazione | Catture, opzioni della finestra |

I progetti web e Android includono i file del progetto desktop, invece di fare riferimento a
una libreria, perché ognuno compila con un pacchetto MonoGame diverso.


C'è un solo progetto di gioco: i livelli sono separati per cartella e namespace, non per
assembly. Basta per un gioco di queste dimensioni e mantiene semplice la build.

## Mondo e schermo

Il Core misura in **unità di mondo**. Un'unità di mondo è un pixel dello schermo virtuale
fisso di 1280x720, quindi numeri come "il suolo è a Y = 640" sono facili da immaginare. Il
mondo è alto esattamente uno schermo ed è infinito verso destra.

`Rendering/FlightCamera.cs` è l'unico posto che converte le posizioni del mondo in posizioni
dello schermo. La telecamera segue in orizzontale l'uccello del giocatore e lo tiene a
X = 320 sullo schermo, così il mondo scorre e tre quarti dello schermo mostrano cosa arriva.
Dopo uno schianto in un duello, la stessa telecamera segue il rivale: nient'altro cambia.

## Quattro salvataggi, un archivio

`Settings/JsonFileStore<T>` salva qualsiasi oggetto come JSON nella cartella dati
dell'utente e lo corregge (sanitizza) al caricamento. Il gioco tiene quattro file, quindi
azzerarne uno non tocca mai gli altri:

| File | Classe | Contenuto |
|---|---|---|
| `settings.json` | `GameSettings` | Preferenze e le ultime scelte del volo libero |
| `career.json` | `CareerProgress` | Profilo, reputazione, titoli, capitoli letti, tappa in corso |
| `shop.json` | `ShopProgress` | Monete, oggetti comprati e ciò che indossa il piccione |
| `records.json` | `FlightRecords` | Miglior punteggio del volo libero in ogni scenario |

## Cosa cambia rispetto a un'applicazione gestionale

| Applicazione gestionale | Questo gioco | Perché |
|---|---|---|
| Le richieste vanno e vengono | Un **ciclo** gira 60 volte al secondo | Il mondo cambia anche se nessuno clicca |
| I/O asincrono ovunque | Tutto è **sincrono** dentro un frame | Un frame deve finire in circa 16 ms, in modo prevedibile |
| Repository, ORM | Un file JSON per oggetto (`JsonFileStore<T>`) | Dati piccoli e locali |
| I servizi si chiamano a vicenda | Il volo **pubblica eventi**; gli altri reagiscono | Aggiungere una reazione non tocca mai il volo |
| Container di dependency injection | Una **composition root** scritta a mano | Pochi servizi; il collegamento esplicito è più facile da seguire |
| I dati arrivano da un database | Il percorso viene **generato** da un seme | Contenuto infinito, identico per i due uccelli di un duello |

Un *Entity Component System* (ECS) converrebbe con migliaia di oggetti simili. Qui ci sono uno
o due uccelli e qualche decina di ostacoli e bersagli sullo schermo, quindi poche classi con
buoni nomi sono più chiare.

## Pattern, e dove trovarli

| Pattern | Dove | In una frase |
|---|---|---|
| Macchina a stati | `Scenes/SceneManager.cs`, `Core/Flight.cs` (`FlightPhase`), `FlyerStatus` | Uno stato alla volta; le transizioni sono esplicite |
| Observer / bus degli eventi | `Core/Events/` | Chi pubblica non conosce chi ascolta |
| Strategy | `IBirdController`: tastiera, mouse, controller, CPU | Stessa interfaccia, comportamenti intercambiabili |
| Command | `BirdCommand` | I controlli dicono cosa vogliono; il volo decide cosa è permesso |
| Composition root | `CrappyBirdGame.LoadContent` | Tutti i servizi vengono creati in un solo posto |
| Value object / record | `FlightRules`, `Rival`, `BirdLook`, `ShopItem` | Dati immutabili, modificati con `with` |
| Regole guidate dai dati | `FlightModifiers.Apply`, `StageCatalog`, `ShopCatalog` | Le nuove varianti sono dati nuovi, non nuovi percorsi di codice |
| Casualità con seme | `Course`, `Bracket`, test, simulazioni | Stesso seme, stesso risultato: duelli giusti e test riproducibili |
| Funzioni pure del tempo | `Wind`, `Hawk.PositionAt` | Nessuno stato nascosto: la CPU può chiedere del futuro |

## Cosa è cambiato rispetto ad Air Hockey Pro

| Argomento | Air Hockey Pro | Crappy Bird |
|---|---|---|
| Mondo | Un tavolo, sempre sullo schermo | Un percorso infinito, generato davanti agli uccelli e dimenticato dietro di loro |
| Movimento | La racchetta si muove liberamente in 2D | Velocità costante in avanti; il giocatore sbatte solo le ali |
| Abilità principale | Colpire il disco con velocità | Attraversare i passaggi e mirare bombe che cadono |
| Fisica | Collisioni tra cerchi con sotto-passi | Gravità, battiti d'ali, bombe con resistenza dell'aria, collisioni cerchio-rettangolo |
| CPU | Sceglie piani di guardia, blocco o attacco | Pianifica un'altitudine, prevede dove cade la bomba, schiva i falchi |
| Avversario | Dall'altra parte del tavolo | Un fantasma che vola lo stesso percorso; vince il punteggio più alto |
| Progressione | Reputazione e capitoli | Lo stesso, più monete e un negozio di oggetti estetici |

Le parti comuni (schermate, menu, localizzazione, audio, impostazioni, tabellone della
carriera, script di release) sono state **copiate e adattate**, non spostate in una libreria
condivisa. Ogni gioco della serie è pensato per essere letto da solo, dall'alto in basso,
senza dover capire prima un secondo repository.

## Regole di qualità garantite dalla build

Si trovano in `Directory.Build.props` e `CrappyBird.csproj`:

- **I warning sono errori** (`TreatWarningsAsErrors`).
- **Niente using impliciti**: ogni file elenca ciò che usa.
- **Tipi riferimento nullable**: il compilatore segnala i possibili `null`.
- **Documentazione XML obbligatoria**: un tipo o un membro pubblico senza `/// <summary>`
  rompe la build (warning `CS1591`). Anche i membri privati sono documentati, per
  convenzione.

Avanti: [2. Fisica del volo](../02-flight-physics/README.it.md)
