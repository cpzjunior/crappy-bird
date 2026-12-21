| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Crappy Bird: Poop Bombing

An endless-flight arcade game built with MonoGame (C#/.NET). You are a city pigeon: flap
through the obstacles, drop bombs on the people, cars and statues below, chain perfect hits
into combos and spend your coins on hats, glasses and golden feathers.

This is a **didactic game**, built with the skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): the code is fully
documented, and the [documentation](#learn-from-the-code) explains how and why it is built
this way.

## Features

- **Flappy-style flight:** gravity always pulls, each flap sets the same upward speed, and
  the world scrolls past. Obstacles come in pairs (a pillar below, a block above) with an
  opening to fly through.
- **Bombing with real physics:** a bomb leaves with the bird's speed and loses it to air
  drag, so it lands *behind* you: aim ahead. Hits are graded Perfect, Good or Hit, and hits
  in a row build a combo up to x5.
- **Career in duels:** five chapters (City Park, Downtown, Beach, Stormy Night and the
  secret Moon Base). In each duel a rival pigeon flies the same course beside you as a
  translucent ghost; the higher score wins. Earn **reputation** and ranks to open stages;
  rivals have styles and things to say, and each stage has a named champion.
- **Shop:** every flight pays coins. Buy 27 cosmetics on five shelves (feathers, hats,
  glasses, bomb styles and trails); a steady player can buy everything in two or three hours.
- **Free flight:** endless flight in any scenery, with speed, speed-up, opening size,
  unlimited bombs or a belly of five, aim guide and special rules. Beat your own record in
  each scenery.
- **Special rules:** wind, narrow gaps, hawks, night, low gravity, rush hour and chaos.
- **Options:** 5 languages (English, Português, Español, Italiano, Deutsch); master, music
  and effects volumes; keyboard, mouse or gamepad; fullscreen; 4 menu color themes; and a
  switch for motion effects (shake and lightning).
- **No art or sound files:** everything is drawn with shapes and synthesized in code.

## Screenshots

> The captures show the game in Portuguese; switch the language in **Options**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-093410.png" alt="Main menu"><br><sub>Main menu</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-093538.png" alt="Crash into a pillar"><br><sub>Crash into a pillar</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-093541.png" alt="New record and flight stats"><br><sub>New record and flight stats</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-093618.png" alt="Duel against the rival's ghost"><br><sub>Duel against the rival's ghost</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-093754.png" alt="Stormy Night: darkness and wind"><br><sub>Stormy Night: darkness and wind</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-093826.png" alt="Moon Base: low gravity"><br><sub>Moon Base: low gravity</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-093434.png" alt="Shop: glasses"><br><sub>Shop: glasses</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-093558.png" alt="Career screen"><br><sub>Career screen</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-093853.png" alt="Completed career (Legend rank)"><br><sub>Completed career (Legend rank)</sub></td>
</tr>
</table>

## Videos

> **Note:** the videos have no sound. MonoGame does not expose the mixed audio output, so the game's recorder (F3) captures only the picture.

Click an image to open the video.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261221-093905.mp4"><img src="docs/media/images/screenshot-20261221-093523.png" alt="Free flight in the City Park"></a><br><sub>▶ Free flight in the City Park</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-093942.mp4"><img src="docs/media/images/screenshot-20261221-093754.png" alt="Free flight on a Stormy Night"></a><br><sub>▶ Free flight on a Stormy Night</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-094030.mp4"><img src="docs/media/images/screenshot-20261221-093754.png" alt="Stormy Night with hawks"></a><br><sub>▶ Stormy Night with hawks</sub></td>
</tr>
</table>

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Windows, Linux or macOS (MonoGame DesktopGL)

## Run

```bash
dotnet run --project src/CrappyBird
dotnet test
```

The first build restores the MonoGame content tools (`.config/dotnet-tools.json`) and
builds the fonts.

## How to play

| | Keyboard | Mouse | Gamepad |
|---|---|---|---|
| Flap | Space, W or Up | Left click | A or RB |
| Drop a bomb | S, Down or P | Right click | X, B or RT |
| Menus | Arrows, Enter, Esc | Hover, click, wheel | D-pad, A, B |
| Pause | Esc | — | Start |
| Fullscreen | F11 or Alt+Enter | — | — |
| Screenshot | F2 | — | — |
| Record video (needs ffmpeg) | F3 | — | — |

The keyboard is the default; change it in **Options**. Keep flapping to stay in the air and
fly through the openings; touching a pillar, the ground or a hawk ends the flight. A bomb
keeps part of your speed, so drop it a little *before* you are over the target. Perfect hits
pay double and every hit in a row raises the combo; a miss resets it. Outside the park your
**belly** holds only a few bombs: eat the floating bread crumbs to refill it.

In Debug builds, **F9** wins and **F10** loses the current flight, handy for exploring the
later chapters ([details](docs/04-career-and-shop/README.md#debug-mode)). To start over, use
**Reset career** on the career screen (coins and cosmetics are kept).

## Learn from the code

| Chapter | What you will learn |
|---|---|
| [1. Architecture](docs/01-architecture/README.md) | Layers, the "Core doesn't know MonoGame" rule, patterns, what changed from the previous game |
| [2. Flight physics](docs/02-flight-physics/README.md) | Game loop, flaps and gravity, bombs with drag, prediction, collisions, the procedural course |
| [3. How-to recipes](docs/03-how-to/README.md) | Add a screen, a text, a language, an option, a rule, a target, a shop item, a chapter, a sound |
| [4. Career and shop](docs/04-career-and-shop/README.md) | Stages, ghost duels, reputation, story as data, the coin economy, balance by simulation |
| [5. Audio](docs/05-audio/README.md) | How sounds and music are synthesized without files |

Rules enforced by the build: warnings are errors, no implicit usings, nullable reference
types and **mandatory XML documentation** for every public member.

## Release

`scripts/publish.ps1` runs the tests and builds a self-contained zip per system in
`artifacts/release/<version>/` ([details](docs/03-how-to/README.md#publish-a-release)).

## Contributing and license

Contributions are welcome: see [CONTRIBUTING](CONTRIBUTING.md). The code is under the
[MIT License](LICENSE).

## Credits

Original concept: [Crappy Bird: Poop Bombing](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/crappy-bird-poop-bombing), from the
[project-ideas](https://github.com/cpzjunior/project-ideas) repository.

Fonts: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) and Anonymous Pro
(Mark Simonson), both under the SIL Open Font License (see `src/CrappyBird/Content/Fonts`).
Music and sound effects: original, generated by the game's code.
