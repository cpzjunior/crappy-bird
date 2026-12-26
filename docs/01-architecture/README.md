| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Architecture

This chapter explains **how the code is organized and why**. Crappy Bird keeps the
architecture of [Air Hockey Pro](https://github.com/cpzjunior/air-hockey-pro): if you read
that project, most of this will feel familiar, and the last table lists what changed.

## The one rule: Core does not know MonoGame

```mermaid
flowchart TD
    Program --> CrappyBirdGame
    CrappyBirdGame -->|creates| Services[GameServices]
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
    subgraph Core [Core: pure C#, no MonoGame]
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

Everything in `Core/` is plain C#. It uses `System.Numerics.Vector2`, never MonoGame's
types. The arrows only point **into** Core, never out of it.

Why it matters:

- **Testable.** The flight, the CPU, the career and the shop run inside unit tests, in
  milliseconds, without a window. `CpuTests.The_master_finishes_every_stage` flies whole
  courses with a CPU pigeon.
- **Reusable.** Free flights and career duels use the same `Flight` class; only the
  `FlightRules`, the scenery and the number of birds change.
- **Simulatable.** Because a flight is just C#, the difficulty of every stage and the prices
  of the shop were checked by simulating hundreds of flights (see
  [chapter 4](../04-career-and-shop/README.md)).

## Folder by folder

| Folder | What lives there | Business-app equivalent |
|---|---|---|
| `Core/` | Rules, bird, bombs, course, flight, scoring, wind, records | Domain |
| `Core/Controllers/` | The controller interface, CPU profiles and the CPU brain | Domain services |
| `Core/Career/` | Stages, rivals, reputation, bracket, career progress | Domain (another aggregate) |
| `Core/Shop/` | Cosmetics, catalog and prices, coins, wallet and wardrobe | Domain (another aggregate) |
| `Core/Events/` | The event bus and the flight events | Domain events |
| `Scenes/` | One class per screen, the scene state machine, HUD and effects | Application / controllers |
| `Scenes/Career/` | Career hub, chapters, face-off, bracket, trophy, profile | Application |
| `UI/` | The `Menu` widget used by every screen | UI components |
| `Rendering/` | Drawing primitives and text, themes, the camera, pigeon and world art | Infrastructure (output) |
| `Input/` | Keyboard, mouse, gamepad, touch and typed text | Infrastructure (input) |
| `Platform/` | What changes between desktop, browser and Android | Adapters (ports) |
| `Audio/`, `Audio/Music/` | Sound effects and music synthesized in code | Infrastructure |
| `Localization/` | Translations loaded from `Content/Lang/*.json` | Infrastructure |
| `Settings/` | Preferences and saves as JSON | Infrastructure (persistence) |
| `CrappyBirdGame.cs` | Creates and wires everything | Composition root (`Program.cs` of an API) |

There is a single game project: layers are separated by folder and namespace, not by
assembly. That is enough for a game this size and keeps the build simple.

## One game, several platforms

`Platform/IGamePlatform.cs` lists everything that changes between systems: where the saves go,
whether the game can quit, which controls exist, how a name is typed. Scenes ask it questions
("can I quit?") and never check which system they run on.

| Project | Platform class | Saves | Left out |
|---|---|---|---|
| `src/CrappyBird` | `DesktopPlatform` | Files | — |
| `src/CrappyBird.Web` | `WebPlatform` | The browser's `localStorage` | Captures, "Quit" |
| `src/CrappyBird.Android` | `AndroidPlatform` | Files of the app | Captures, window options |

The web and Android projects include the source files of the desktop project, instead of
referencing a library, because each one compiles against a different MonoGame package.

## World and screen

Core measures in **world units**. One world unit is one pixel of the fixed 1280x720
virtual screen, so numbers like "the ground is at Y = 640" are easy to picture. The world
is exactly one screen tall and endless to the right.

`Rendering/FlightCamera.cs` is the only place that converts world positions into screen
positions. The camera follows the player's bird horizontally and keeps it at X = 320 on the
screen, so the world scrolls past and three quarters of the screen show what is coming.
After a crash in a duel, the same camera follows the rival instead: nothing else changes.

## Four saves, one store

`Settings/JsonFileStore<T>` saves any object as JSON in the user's application data folder
and sanitizes it when loading. The game keeps four files, so resetting one never touches
the others:

| File | Class | Content |
|---|---|---|
| `settings.json` | `GameSettings` | Preferences and the last free flight choices |
| `career.json` | `CareerProgress` | Profile, reputation, titles, chapters read, stage in progress |
| `shop.json` | `ShopProgress` | Coins, items bought and what the pigeon wears |
| `records.json` | `FlightRecords` | Best free flight score in each scenery |

## What is different from a business application

| Business application | This game | Why |
|---|---|---|
| Requests come and go | A **loop** runs 60 times per second | The world changes even when nobody clicks |
| Async I/O everywhere | Everything is **synchronous** inside a frame | A frame must finish in about 16 ms, predictably |
| Repositories, ORMs | One JSON file per object (`JsonFileStore<T>`) | Tiny, local data |
| Services call each other | The flight **publishes events**; others react | Adding a reaction never touches the flight |
| Dependency injection container | A hand-written **composition root** | Few services; explicit wiring is easier to follow |
| Data comes from a database | The course is **generated** from a seed | Endless content, identical for both birds of a duel |

An *Entity Component System* (ECS) would pay off with thousands of similar objects. Here
there are one or two birds and a few dozen obstacles and targets on screen, so a few
well-named classes are clearer.

## Patterns, and where to find them

| Pattern | Where | In one sentence |
|---|---|---|
| State machine | `Scenes/SceneManager.cs`, `Core/Flight.cs` (`FlightPhase`), `FlyerStatus` | One state at a time; transitions are explicit |
| Observer / event bus | `Core/Events/` | Publishers don't know their listeners |
| Strategy | `IBirdController`: keyboard, mouse, gamepad, CPU | Same interface, interchangeable behaviors |
| Command | `BirdCommand` | Controllers say what they want; the flight decides what is allowed |
| Composition root | `CrappyBirdGame.LoadContent` | All services are created in one place |
| Value objects / records | `FlightRules`, `Rival`, `BirdLook`, `ShopItem` | Immutable data, changed with `with` |
| Data-driven rules | `FlightModifiers.Apply`, `StageCatalog`, `ShopCatalog` | New variants are new data, not new code paths |
| Seeded randomness | `Course`, `Bracket`, tests, simulations | Same seed, same result: duels are fair and tests are reproducible |
| Pure functions of time | `Wind`, `Hawk.PositionAt` | No hidden state: the CPU can ask about the future |

## What changed from Air Hockey Pro

| Topic | Air Hockey Pro | Crappy Bird |
|---|---|---|
| World | One table, always on screen | An endless course generated ahead of the birds and forgotten behind them |
| Movement | A mallet moves freely in 2D | Constant forward speed; the player only flaps |
| Main skill | Hitting the puck with speed | Flying through openings and aiming falling bombs |
| Physics | Circle collisions with sub-steps | Gravity, flaps, bombs with air drag, circle-rectangle collisions |
| CPU | Chooses guard, block or attack plans | Plans an altitude, predicts bomb landings, dodges hawks |
| Opponent | Across the table | A ghost flying the same course; the higher score wins |
| Progression | Reputation and chapters | The same, plus coins and a cosmetics shop |

The shared parts (scenes, menu, localization, audio, settings, career bracket, release
script) were **copied and adapted**, not moved to a shared library. Each game of the series
is meant to be read on its own, from top to bottom, without a second repository to
understand first.

## Quality rules enforced by the build

They live in `Directory.Build.props` and `CrappyBird.csproj`:

- **Warnings are errors** (`TreatWarningsAsErrors`).
- **No implicit usings**: every file lists what it uses.
- **Nullable reference types**: the compiler flags possible `null`s.
- **Mandatory XML documentation**: a public type or member without `/// <summary>` breaks
  the build (warning `CS1591`). Private members are documented too, by convention.

Next: [2. Flight physics](../02-flight-physics/README.md)
