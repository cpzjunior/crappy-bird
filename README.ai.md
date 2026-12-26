# AI Index

Machine-oriented semantic index for retrieval agents.

## About the Project

Crappy Bird: Poop Bombing is a single-player endless-flight arcade game written in C# with MonoGame (DesktopGL, .NET 10). It is a didactic game built with the skill create-didactic-monogame (https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame), so its code is fully documented and its documentation explains design decisions, not only usage.

The player is a city pigeon that flies forward at a constant speed and only controls flaps (Flappy Bird style), passes through openings between pairs of obstacles, drops bombs with air drag on walking people, cars, statues and rare VIPs, and builds combos with graded hits (Perfect, Good, Hit). The game has a five-chapter career of ghost duels (City Park, Downtown, Beach, Stormy Night, secret Moon Base) with brackets, reputation, ranks, personas and named champions; a free flight mode with personal records per scenery; special rules (wind, narrow gaps, hawks, night, low gravity, rush hour, chaos); a cosmetics shop paid with coins earned by flying (feathers, hats, glasses, bomb styles, trails); options for language, audio, controls, display and menu themes; and sound effects and menu music synthesized in code instead of audio files.

The game implements the concept "Crappy Bird: Poop Bombing" from the project-ideas repository: https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/crappy-bird-poop-bombing

## Project Facts

* Build and run: `dotnet run --project src/CrappyBird`. Tests: `dotnet test`.
* Solution: `CrappyBird.sln` with one game project (`src/CrappyBird`) and one xUnit project (`tests/CrappyBird.Tests`).
* Shared build rules in `Directory.Build.props`: net10.0, nullable enabled, implicit usings disabled, warnings as errors. The game project also generates XML documentation, so every public member needs a `/// <summary>` (CS1591).
* Layer rule: `Core/` is pure C# (System.Numerics) and never references MonoGame. Other folders (Scenes, UI, Rendering, Input, Audio, Localization, Settings) may depend on Core.
* Coordinates: one world unit is one pixel of the 1280x720 virtual screen; the ground is at Y 640, the soft ceiling at Y 40, the world is endless to the right; `Rendering/FlightCamera.cs` keeps the followed bird at screen X 320.
* Physics: fixed 1/60 s step; a flap replaces the vertical speed with -FlapSpeed (470); gravity 1500; terminal speed 720; bombs inherit the bird's forward speed and lose it with exponential drag (1.2/s), landing about 50 units behind the bird; `BombPath.Predict` runs the same step function for the aim guide and the CPU; no sub-steps are needed.
* Scoring: one point per meter (20 units), target base points (person 25, car 15, statue 10, VIP 60) times accuracy (Perfect x2 within 30% of half width, Good x1.5 within 65%) times combo (1 to 5); crumbs give 5 points and one bomb.
* Course: generated ahead and forgotten behind from one seeded Random; openings never change height by more than `SustainedClimbSpeed × seconds × 0.45`; hawks and wind are pure functions of time.
* Saves (`JsonFileStore<T>`, sanitized on load): settings.json, career.json, shop.json, records.json.
* Code, comments and XML documentation are written in English. Human documentation exists in en, es, it and pt-BR, following the `README.{locale}.md` naming pattern.
* Game texts live in `src/CrappyBird/Content/Lang/{en,pt-BR,es,it,de}.json`; every language must have the same keys and placeholders, every key built from enums must exist, and only Latin-1 characters are allowed (enforced by tests).
* Debug builds enable F9 (win flight) and F10 (lose flight) for testing the career.
* F2 saves a PNG screenshot and F3 starts and stops an MP4 recording (needs ffmpeg on the PATH), in Debug and Release builds; see `docs/03-how-to`.
* Media: in-game screenshots (PNG, 1280x720) in `docs/media/images/` and gameplay videos (MP4, H.264, 1280x720, 60 fps) in `docs/media/videos/`, shown in the README and chapters 2 to 4. The UI in them is in English. Screenshots 20261221-222257 and 20261222-074636 are stills extracted from the videos. The videos have no audio track: MonoGame does not expose the mixed audio output, so the recorder captures only frames.
* Platforms: desktop (`src/CrappyBird`), browser (`src/CrappyBird.Web`) and Android (`src/CrappyBird.Android`) share the source files; differences are behind `Platform/IGamePlatform.cs`. The last two are not in the solution and need .NET workloads. With touch, menus draw a directional pad, a confirm and a back button (`Rendering/TouchLayout.cs`, `UI/Menu.cs`) and a tap only selects a row; a second tap activates it. `IGamePlatform.Quit` closes the game (Android asks first and ends its process, because MonoGame's `Exit` only sends it to the background).
* Releases: `scripts/publish.ps1` (PowerShell 7.4+) checks that the csproj `<Version>` matches `GameInfo.Version`, runs the tests and writes one self-contained Release package per runtime (Windows, Linux and macOS, x64 and ARM64) to `artifacts/release/<version>/`.
* License: MIT (`LICENSE`). Contribution rules for agents: `CONTRIBUTING.ai.md`; for humans: `CONTRIBUTING.md` and its locales.

## Content Index

Each entry provides:

* `slug`: canonical chapter identifier.
* `topics`: semantic retrieval terms.
* `thesis`: the chapter's central idea in compressed form.
* `source`: path to the chapter's AI representation.

Open the chapter `README.ai.md` for deeper semantic context.

---

CB-01 slug: architecture topics: game-architecture, monogame, csharp, clean-architecture, layering, pure-core, dependency-rule, composition-root, event-bus, observer-pattern, strategy-pattern, command-pattern, state-machine, records, data-driven-rules, world-units, camera, seeded-randomness, procedural-generation, persistence, copy-vs-shared-library, build-rules thesis: the game separates pure rules (Core, no MonoGame) from presentation and infrastructure by folder inside one project; dependencies only point into Core, making flight, CPU, career and shop testable and simulatable; world units equal virtual pixels and one camera converts them; four JSON saves keep settings, career, shop and records independent; it keeps the architecture of Air Hockey Pro and copies shared parts instead of using a shared library.
source: docs/01-architecture/README.ai.md

CB-02 slug: flight-physics topics: game-loop, fixed-time-step, input-snapshots, bird-command, semi-implicit-euler, gravity, flap-impulse, terminal-velocity, speed-ramp, torricelli, air-drag, exponential-decay, projectile-prediction, aim-guide, hit-grading, combo, circle-rectangle-collision, tunneling-analysis, procedural-course, reachability, hawks, wind, pure-functions-of-time, events, darkness-mask thesis: each frame controllers return flap and drop commands and the flight moves birds with semi-implicit Euler; a flap replaces the vertical speed so timing is learnable; bombs keep the bird's speed and lose it to exponential drag, so they land behind the bird and must be dropped early; prediction reuses the same step function, feeding the aim guide and the CPU; the seeded course keeps every opening within climbing reach; hawks and wind are functions of time; events drive sound and visual feedback.
source: docs/02-flight-physics/README.ai.md

CB-03 slug: how-to topics: add-scene, add-translation, add-language, add-option, add-flight-modifier, add-scenery, add-target-kind, add-shop-item, tune-difficulty, simulation, rival-persona, champion, story-chapter, add-sound, change-music, publish-release thesis: common changes are recipes over a few known files; texts go to all five language files and tests check static and enum-derived keys and placeholders; modifiers, sceneries, targets, shop items, personas, champions and chapters are data; difficulty and prices are validated by simulating CPU flights; releases use scripts/publish.ps1.
source: docs/03-how-to/README.ai.md

CB-04 slug: career-and-shop topics: career-mode, stages, level-design, ghost-duel, shared-targets, spectating, bracket, seeding, seed-based-save, reputation, ranks, unlock-rules, invitation, narrative, chapters, personas, dialogue, champions, epilogues, coin-economy, cosmetics-shop, prices, balance-simulation, debug-mode thesis: five stages change rules (speed, openings, belly, wind, hawks, darkness, gravity), not only rivals; career duels are two birds on the same seeded course, the higher score wins; reputation opens stages and ranks and the moon needs the stormy night title; the story is data in translation keys; coins are score/10 plus 20 per duel victory and the 12,500-coin shop is designed to be bought in about two hours, checked by a test; difficulty was validated by simulation.
source: docs/04-career-and-shop/README.ai.md

CB-05 slug: audio topics: procedural-audio, sound-synthesis, oscillators, square-wave, triangle-wave, sample-and-hold-noise, envelope, pcm-16-bit, music-composition, g-major-pentatonic, low-pass-filter, looping, fades, listening-comfort thesis: all sounds and the menu music are synthesized at startup; flaps, whistles and blips are triangle sweeps, splats and crashes are seeded sample-and-hold noise; the music is a 104 BPM G major "pigeon strut" with a bouncing bass, a pentatonic melody, nothing above G5 and soft timbres, protected by tests.
source: docs/05-audio/README.ai.md
