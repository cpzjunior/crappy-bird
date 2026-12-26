| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. How-to recipes

Most changes touch a few known files. Each recipe lists them in order; run `dotnet test`
at the end of every one.

## Add a screen

1. Create a class in `Scenes/` that derives from `Scene`.
2. Build a `Menu` in the constructor; receive the scene to return to.
3. In `Update`, call `_menu.Update(Input, Services.Audio)`; in `Draw`, draw
   `Services.Backdrop` and then `_menu.Draw(renderer)`.
4. Open it with `Services.Scenes.Switch(new MyScene(Services, this))`.

```csharp
_menu = new Menu { Top = 300f, OnBack = () => Services.Scenes.Switch(back) }
    .Add(new ButtonItem(() => Text.Get("my.button"), DoSomething));
```

## Add a translated text

1. Add the key to **every** file in `src/CrappyBird/Content/Lang/` (en, pt-BR, es, it, de).
2. Use `Text.Get("my.key")`, or `Text.Format("my.key", value)` for texts with `{0}`.
3. Run `dotnet test`: it fails on missing keys, on keys built from enums (scenery, stage,
   rule, rank, round, persona, shop item, crash cause...), on different placeholders between
   languages and on characters outside Latin-1.

Keep menu texts short: rows have fixed widths. Long texts are drawn with
`Renderer.DrawWrapped`, which breaks lines between words.

## Add a language

Copy `en.json`, translate it and register the language in
`Localization/LanguageCatalog.cs`. Scripts beyond Latin-1 (Cyrillic, Japanese...) also need
new `CharacterRegion` entries in the `.spritefont` files and a font that covers them.

## Add an option

1. Add a property to `Settings/GameSettings.cs` and clamp it in `Sanitize`.
2. Add a method in `Scenes/GameServices.cs` that changes, applies and saves it.
3. Add a row to `Scenes/OptionsScene.cs` and translate its label.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221611.png" alt="Options"><br><sub>Options</sub></td>
</tr>
</table>

## Add a special rule

1. Add a value to `FlightModifier` in `Core/FlightModifier.cs`.
2. Map it to `FlightRules` in `FlightModifiers.Apply`. If it needs a new number, add it to
   the `FlightRules` record (with a default in `FlightRules.Default`) and use it in
   `Core/Flight.cs` or `Core/Course.cs`.
3. Translate `modifier.{Name}` and `modifier.{Name}.help`. The free flight screen lists it
   automatically.
4. To use it in the career, put it in `DowntownTraffic` or `MoonOrbits` in
   `Core/Career/Stages.cs`, or in the rules of a stage.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221645.png" alt="Free flight settings"><br><sub>Free flight settings</sub></td>
</tr>
</table>

## Add a scenery

1. Add a value to `Scenery` (`Core/Scenery.cs`) and its target mix in
   `Course.PickTargetKind`.
2. Give it colors in `Rendering/SceneryPalette.cs`, a background in
   `WorldArt.DrawBackground` and pillars in `WorldArt.DrawGate`.
3. Translate `scenery.{Name}`. Free flight lists it automatically.

## Add a kind of target

1. Add a value to `TargetKind` and its size, speed and points in `TargetSpec.Of`
   (`Core/CourseObjects.cs`).
2. Give it a weight in `Course.PickTargetKind` and a drawing in `WorldArt.DrawTarget`.
3. Points depend on the base value only, so `Scoring` needs no change.

## Add a shop item

1. Add a value to the enum of its shelf in `Core/Shop/Cosmetics.cs` (`Hat`, `Eyewear`...).
2. Give it a price in the shelf's dictionary in `Core/Shop/ShopCatalog.cs`.
3. Draw it in `Rendering/BirdArt.cs` (hats in `DrawHat`, glasses in `DrawEyewear`...).
4. Translate `item.{Shelf}.{Name}`.
5. `ShopTests.The_whole_shop_can_be_bought_in_a_few_hours` checks that the total price
   still fits the economy (see [chapter 4](../04-career-and-shop/README.md#the-coin-economy)).

## Tune the difficulty of a stage

`StageCatalog.Get` in `Core/Career/Stages.cs` defines the rules of each stage (speed, opening
size, belly, wind, hawks, course length). `Bands` defines the rivals from weakest to
strongest (reaction time, flight noise, safety margin, aim error, eagerness to bomb).

Validate with a simulation instead of intuition: fly many duels between the reference CPUs
(`CpuProfile.Rookie`, `Challenger`, `Master`) and the stage's rivals. The helper
`Simulation.Run` in `tests/CrappyBird.Tests/CpuTests.cs` runs a whole flight in a few
milliseconds:

```csharp
var stage = StageCatalog.Get(CareerStage.Beach);
var rival = StageCatalog.CreateRivals(CareerStage.Beach, new Random(1))[^1];
var result = Simulation.Run(stage.RulesAgainst(rival), stage.Scenery, seed: 7, CpuProfile.Master, rival.Style);
```

The current values and their results are in [chapter 4](../04-career-and-shop/README.md#balance-by-simulation).

## Create a rival persona, a champion or a chapter

- **Persona:** add a `RivalPersona` value, bend the profile in `StageCatalog.CreateStyle` and
  translate `persona.{Name}`, `persona.{Name}.help` and four lines per moment
  (`line.{Name}.intro.0-3`, `line.{Name}.win.0-3`, `line.{Name}.lose.0-3`, matching
  `CareerText.LinesPerMoment`).
- **Champion:** declare it in `Champions` (id, name, persona, outfit) with
  `boss.{id}.intro/win/lose` lines.
- **Chapter:** add `chapter.{Stage}.title`, `chapter.{Stage}.text` and `epilogue.{Stage}`. A
  new stage also needs `Bands`, `StageCatalog.Get` rules and a `Reputation.Multiplier` entry.

## Add a sound

Add a `SoundCue`, synthesize it in the `AudioService` constructor with
`ToneGenerator.Generate` and play it with `Services.Audio.Play`, usually from an event
handler in `FlightScene`. Noise (`Waveform.Noise`) is good for splats and crashes.

## Change the music

Edit the notes in `Audio/Music/MenuTheme.cs`. `MusicTests` guard the rules: nothing above
G5, a melody on the G major pentatonic scale and a complete 64-beat loop.

## Capture screenshots and video

Both work in Debug and Release builds. Screenshots go to `Pictures/Crappy Bird/` and
videos to `Videos/Crappy Bird/`.

- **F2** saves a PNG of the 1280x720 virtual screen, without the letterbox bars, whatever
  the window size.
- **F3** starts and stops an MP4 recording (H.264, 60 fps). A blinking red dot shows on the
  window while recording; it is not in the video.

A short message at the bottom of the window confirms that each capture was saved, or
explains a failure (ffmpeg not found, file not saved). Like the red dot, it is drawn on the
window only and never appears in screenshots or videos.

Recording needs [ffmpeg](https://ffmpeg.org) on the `PATH` (on Windows:
`winget install Gyan.FFmpeg`, then reopen the terminal). Without it, F3 does nothing.

How it works (`Rendering/FrameCapture.cs`): after `Renderer.EndFrame`, the frame still sits
in the renderer's `RenderTarget2D`. The screenshot calls `SaveAsPng` on it; the recorder
copies it with `GetData` and writes the raw pixels to the standard input of an `ffmpeg`
process, which encodes them. Things to know:

- The video is silent: MonoGame does not expose the mixed audio. Use OBS Studio when a
  trailer needs sound.
- Reading the GPU every frame costs a few milliseconds, and the game waits if ffmpeg falls
  behind. Frames are never dropped, but a slow machine plays slower while recording.
- Closing the game stops the recording and still leaves a playable file.

> **Note:** the videos have no sound. MonoGame does not expose the mixed audio output, so the game's recorder (F3) captures only the picture.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221607.png" alt="Main menu"><br><sub>Main menu</sub></td>
<td align="center"><a href="../media/videos/video-20261222-074624.mp4"><img src="../media/images/screenshot-20261222-074636.png" alt="Career: City Park quarterfinal against Mona Wing"></a><br><sub>▶ Career: City Park quarterfinal against Mona Wing</sub></td>
</tr>
</table>

## Build the browser and Android versions

Both compile the same source files as the desktop game; each project only adds an entry point
and one platform class. They are not in the solution, because they need extra tools and the
desktop game does not.

### Browser

**Uses:** the project `src/CrappyBird.Web`, .NET compiled to WebAssembly, and a preview of
MonoGame, the first with web support.

**Install**, only once (`dotnet-serve` is a small web server for testing):

```bash
dotnet workload restore src/CrappyBird.Web/CrappyBird.Web.csproj
dotnet tool install -g dotnet-serve
```

**Build and test:**

```bash
dotnet publish src/CrappyBird.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Open `http://localhost:8080`. Opening `index.html` from the disk does not work. To publish, send
the content of `artifacts/web/wwwroot` to itch.io or GitHub Pages as it is. Saves stay in the
player's browser.

### Android

**Uses:** the project `src/CrappyBird.Android`, the stable MonoGame, the Android SDK and a JDK.
Visual Studio is not required.

**Install**, only once. The second command downloads the Android SDK and the JDK to `C:\android`
and accepts the Android licenses; the last two tell the build where they are. On Linux and macOS,
change the folders and set the two variables in your shell.

```powershell
dotnet workload install android
dotnet build src/CrappyBird.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Open a new terminal afterwards. If you use Visual Studio, its ".NET Multi-platform App UI
development" workload replaces this step.

**Build and test**, with a phone connected (USB debugging on) or an emulator open:

```bash
dotnet build src/CrappyBird.Android -t:Run
```

To get an `.apk` to copy to the phone, use `./scripts/publish.ps1 -Android`
([Publish a release](#publish-a-release)).

To support another system, implement `Platform/IGamePlatform.cs` in a new project like these.

## Publish a release

`scripts/publish.ps1` builds the packages players download. It runs on PowerShell 7.4+
(Windows, Linux or macOS):

1. Change the version in **two** places: `<Version>` in `CrappyBird.csproj` and
   `GameInfo.Version` (shown on the menu). The script stops if they disagree.
2. Run `./scripts/publish.ps1` from the repository root. It runs the tests, publishes a
   self-contained Release build per system (players do not need .NET) and packs each one into
   `artifacts/release/<version>/`.
3. Create the `v<version>` tag (for example `v1.2.0`) on GitHub and attach the packages to the release.

The default is every desktop system MonoGame supports: Windows, Linux and macOS, each for x64
and ARM64. Choose fewer with `-Runtimes win-x64, linux-x64`. Release builds do not include the
debug keys (F9/F10). Windows packages are `.zip`; Linux and macOS ones are `.tar.gz`, which
keeps the permission to run the game. The macOS build is not notarized by Apple, so on the
first launch the player has to allow it in the system's privacy and security settings.

The script comes from the skill and finds the project, the name and the version by itself.
`-Web` adds the browser version as a `.zip` and `-Android` adds an `.apk`, signed with the
debug key of the computer that builds it: a phone only updates the game if the new `.apk` has
the same key.

Next: [4. Career and shop](../04-career-and-shop/README.md)
