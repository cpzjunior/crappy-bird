| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 3. Recetas

La mayoría de los cambios tocan pocos archivos conocidos. Cada receta los enumera en orden;
ejecuta `dotnet test` al final de cada una.

## Añadir una pantalla

1. Crea una clase en `Scenes/` que herede de `Scene`.
2. Construye un `Menu` en el constructor; recibe la pantalla a la que volver.
3. En `Update`, llama a `_menu.Update(Input, Services.Audio)`; en `Draw`, dibuja
   `Services.Backdrop` y después `_menu.Draw(renderer)`.
4. Ábrela con `Services.Scenes.Switch(new MiPantalla(Services, this))`.

```csharp
_menu = new Menu { Top = 300f, OnBack = () => Services.Scenes.Switch(back) }
    .Add(new ButtonItem(() => Text.Get("my.button"), DoSomething));
```

## Añadir un texto traducido

1. Añade la clave a **todos** los archivos de `src/CrappyBird/Content/Lang/` (en, pt-BR, es,
   it, de).
2. Usa `Text.Get("my.key")`, o `Text.Format("my.key", valor)` para textos con `{0}`.
3. Ejecuta `dotnet test`: falla con claves que faltan, con claves construidas a partir de
   enums (escenario, etapa, regla, rango, ronda, persona, objeto de la tienda, causa del
   choque...), con marcadores distintos entre idiomas y con caracteres fuera de Latin-1.

Mantén cortos los textos de menú: las filas tienen ancho fijo. Los textos largos se dibujan
con `Renderer.DrawWrapped`, que corta las líneas entre palabras.

## Añadir un idioma

Copia `en.json`, tradúcelo y registra el idioma en `Localization/LanguageCatalog.cs`. Los
alfabetos más allá de Latin-1 (cirílico, japonés...) también necesitan nuevas entradas
`CharacterRegion` en los archivos `.spritefont` y una fuente que los cubra.

## Añadir una opción

1. Añade una propiedad en `Settings/GameSettings.cs` y limítala en `Sanitize`.
2. Añade un método en `Scenes/GameServices.cs` que la cambie, la aplique y la guarde.
3. Añade una fila en `Scenes/OptionsScene.cs` y traduce su etiqueta.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221611.png" alt="Opciones"><br><sub>Opciones</sub></td>
</tr>
</table>

## Añadir una regla especial

1. Añade un valor a `FlightModifier` en `Core/FlightModifier.cs`.
2. Tradúcelo a `FlightRules` en `FlightModifiers.Apply`. Si necesita un número nuevo, añádelo
   al record `FlightRules` (con un valor por defecto en `FlightRules.Default`) y úsalo en
   `Core/Flight.cs` o `Core/Course.cs`.
3. Traduce `modifier.{Nombre}` y `modifier.{Nombre}.help`. La pantalla de vuelo libre la
   muestra sola.
4. Para usarla en la carrera, ponla en `DowntownTraffic` o `MoonOrbits` en
   `Core/Career/Stages.cs`, o en las reglas de una etapa.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221645.png" alt="Ajustes del vuelo libre"><br><sub>Ajustes del vuelo libre</sub></td>
</tr>
</table>

## Añadir un escenario

1. Añade un valor a `Scenery` (`Core/Scenery.cs`) y su mezcla de blancos en
   `Course.PickTargetKind`.
2. Dale colores en `Rendering/SceneryPalette.cs`, un fondo en `WorldArt.DrawBackground` y
   pilares en `WorldArt.DrawGate`.
3. Traduce `scenery.{Nombre}`. El vuelo libre lo muestra solo.

## Añadir un tipo de blanco

1. Añade un valor a `TargetKind` y su tamaño, velocidad y puntos en `TargetSpec.Of`
   (`Core/CourseObjects.cs`).
2. Dale un peso en `Course.PickTargetKind` y un dibujo en `WorldArt.DrawTarget`.
3. Los puntos dependen solo del valor base, así que `Scoring` no cambia.

## Añadir un objeto a la tienda

1. Añade un valor al enum de su sección en `Core/Shop/Cosmetics.cs` (`Hat`, `Eyewear`...).
2. Dale un precio en el diccionario de la sección en `Core/Shop/ShopCatalog.cs`.
3. Dibújalo en `Rendering/BirdArt.cs` (sombreros en `DrawHat`, gafas en `DrawEyewear`...).
4. Traduce `item.{Sección}.{Nombre}`.
5. `ShopTests.The_whole_shop_can_be_bought_in_a_few_hours` comprueba que el precio total
   sigue encajando en la economía (ver el [capítulo 4](../04-career-and-shop/README.es.md#la-economía-de-monedas)).

## Ajustar la dificultad de una etapa

`StageCatalog.Get` en `Core/Career/Stages.cs` define las reglas de cada etapa (velocidad,
tamaño de los pasos, barriga, viento, halcones, longitud del recorrido). `Bands` define los
rivales del más débil al más fuerte (tiempo de reacción, ruido de vuelo, margen de
seguridad, error de puntería, ganas de bombardear).

Valida con una simulación en lugar de con intuición: vuela muchos duelos entre las CPU de
referencia (`CpuProfile.Rookie`, `Challenger`, `Master`) y los rivales de la etapa. El
auxiliar `Simulation.Run` en `tests/CrappyBird.Tests/CpuTests.cs` ejecuta un vuelo completo
en pocos milisegundos:

```csharp
var stage = StageCatalog.Get(CareerStage.Beach);
var rival = StageCatalog.CreateRivals(CareerStage.Beach, new Random(1))[^1];
var result = Simulation.Run(stage.RulesAgainst(rival), stage.Scenery, seed: 7, CpuProfile.Master, rival.Style);
```

Los valores actuales y sus resultados están en el [capítulo 4](../04-career-and-shop/README.es.md#equilibrio-por-simulación).

## Crear una persona, un campeón o un capítulo

- **Persona:** añade un valor a `RivalPersona`, ajusta el perfil en
  `StageCatalog.CreateStyle` y traduce `persona.{Nombre}`, `persona.{Nombre}.help` y cuatro
  frases por momento (`line.{Nombre}.intro.0-3`, `line.{Nombre}.win.0-3`,
  `line.{Nombre}.lose.0-3`, según `CareerText.LinesPerMoment`).
- **Campeón:** decláralo en `Champions` (id, nombre, persona, aspecto) con las frases
  `boss.{id}.intro/win/lose`.
- **Capítulo:** añade `chapter.{Etapa}.title`, `chapter.{Etapa}.text` y `epilogue.{Etapa}`.
  Una etapa nueva también necesita `Bands`, reglas en `StageCatalog.Get` y una entrada en
  `Reputation.Multiplier`.

## Añadir un sonido

Añade un `SoundCue`, sintetízalo en el constructor de `AudioService` con
`ToneGenerator.Generate` y reprodúcelo con `Services.Audio.Play`, normalmente desde un
manejador de eventos de `FlightScene`. El ruido (`Waveform.Noise`) va bien para salpicaduras
y choques.

## Cambiar la música

Edita las notas en `Audio/Music/MenuTheme.cs`. `MusicTests` protegen las reglas: nada por
encima de G5, una melodía en la escala pentatónica de Sol mayor y un bucle completo de 64
tiempos.

## Capturar pantallas y vídeo

Ambos funcionan en builds Debug y Release. Las capturas van a `Imágenes/Crappy Bird/`
y los vídeos a `Vídeos/Crappy Bird/`.

- **F2** guarda un PNG de la pantalla virtual de 1280x720, sin las barras negras, sea cual
  sea el tamaño de la ventana.
- **F3** inicia y detiene una grabación MP4 (H.264, 60 fps). Un punto rojo parpadeante
  aparece en la ventana mientras se graba; no sale en el vídeo.

Un mensaje corto en la parte inferior de la ventana confirma que cada captura se guardó, o
explica un fallo (ffmpeg no encontrado, archivo no guardado). Igual que el punto
rojo, se dibuja solo en la ventana y nunca sale en las capturas ni en los vídeos.

La grabación necesita [ffmpeg](https://ffmpeg.org) en el `PATH` (en Windows:
`winget install Gyan.FFmpeg` y vuelve a abrir la terminal). Sin él, F3 no hace nada.

Cómo funciona (`Rendering/FrameCapture.cs`): después de `Renderer.EndFrame`, el frame sigue
en el `RenderTarget2D` del renderer. La captura llama a `SaveAsPng` sobre él; el grabador lo
copia con `GetData` y escribe los píxeles en bruto en la entrada estándar de un proceso
`ffmpeg`, que los codifica. A tener en cuenta:

- El vídeo no tiene sonido: MonoGame no expone la mezcla de audio. Usa OBS Studio cuando un
  tráiler necesite sonido.
- Leer la GPU en cada frame cuesta unos milisegundos, y el juego espera si ffmpeg se
  retrasa. No se pierde ningún frame, pero en una máquina lenta el juego va más lento
  mientras graba.
- Cerrar el juego detiene la grabación y deja igualmente un archivo reproducible.

> **Nota:** los vídeos no tienen sonido. MonoGame no expone la mezcla de audio, así que el grabador del juego (F3) captura solo la imagen.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221607.png" alt="Menú principal"><br><sub>Menú principal</sub></td>
<td align="center"><a href="../media/videos/video-20261222-074624.mp4"><img src="../media/images/screenshot-20261222-074636.png" alt="Carrera: cuartos del Parque de la ciudad contra Mona Wing"></a><br><sub>▶ Carrera: cuartos del Parque de la ciudad contra Mona Wing</sub></td>
</tr>
</table>

## Generar las versiones de navegador y Android

Las dos compilan los mismos archivos del juego de escritorio; cada proyecto solo añade un punto
de entrada y una clase de plataforma. No están en la solución, porque necesitan herramientas
extra y el juego de escritorio no.

### Navegador

**Usa:** el proyecto `src/CrappyBird.Web`, .NET compilado a WebAssembly y una versión preliminar
de MonoGame, la primera con soporte web.

**Instala**, solo una vez (`dotnet-serve` es un pequeño servidor web para probar):

```bash
dotnet workload restore src/CrappyBird.Web/CrappyBird.Web.csproj
dotnet tool install -g dotnet-serve
```

**Genera y prueba:**

```bash
dotnet publish src/CrappyBird.Web -c Release -o artifacts/web
dotnet serve -d artifacts/web/wwwroot -p 8080
```

Abre `http://localhost:8080`. Abrir `index.html` desde el disco no funciona. Para publicar, sube el
contenido de `artifacts/web/wwwroot` a itch.io o GitHub Pages tal cual. Las partidas se guardan en
el navegador del jugador.

### Android

**Usa:** el proyecto `src/CrappyBird.Android`, el MonoGame estable, el Android SDK y un JDK. Visual
Studio no es necesario.

**Instala**, solo una vez. El segundo comando descarga el Android SDK y el JDK en `C:\android` y
acepta las licencias de Android; los dos últimos le dicen al build dónde están. En Linux y macOS,
cambia las carpetas y define las dos variables en tu shell.

```powershell
dotnet workload install android
dotnet build src/CrappyBird.Android -t:InstallAndroidDependencies -f net10.0-android "-p:AndroidSdkDirectory=C:\android\sdk" "-p:JavaSdkDirectory=C:\android\jdk" -p:AcceptAndroidSDKLicenses=True
[Environment]::SetEnvironmentVariable('ANDROID_HOME', 'C:\android\sdk', 'User')
[Environment]::SetEnvironmentVariable('JAVA_HOME', 'C:\android\jdk', 'User')
```

Después, abre una terminal nueva. Si usas Visual Studio, su carga de trabajo de desarrollo de .NET
MAUI sustituye este paso.

**Genera y prueba**, con un teléfono conectado (depuración USB activada) o un emulador abierto:

```bash
dotnet build src/CrappyBird.Android -t:Run
```

Para obtener un `.apk` y copiarlo al teléfono, usa `./scripts/publish.ps1 -Android`
([Publicar una release](#publicar-una-release)).

Para admitir otro sistema, implementa `Platform/IGamePlatform.cs` en un proyecto como estos.

## Publicar una release

`scripts/publish.ps1` genera los paquetes que descargan los jugadores. Funciona con
PowerShell 7.4+ (Windows, Linux o macOS):

1. Cambia la versión en **dos** lugares: `<Version>` en `CrappyBird.csproj` y
   `GameInfo.Version` (visible en el menú). El script se detiene si no coinciden.
2. Ejecuta `./scripts/publish.ps1` en la raíz del repositorio. Ejecuta las pruebas, publica un
   build Release autocontenido por sistema (el jugador no necesita .NET) y empaqueta cada uno en
   `artifacts/release/<versión>/`.
3. Crea la etiqueta `v<versión>` (por ejemplo `v1.2.0`) en GitHub y adjunta los paquetes a la release.

Por defecto se publican todos los sistemas de escritorio que admite MonoGame: Windows, Linux y
macOS, cada uno en x64 y ARM64. Elige menos con `-Runtimes win-x64, linux-x64`. Los builds
Release no incluyen las teclas de debug (F9/F10). Los paquetes de Windows son `.zip`; los de
Linux y macOS son `.tar.gz`, que conserva el permiso para ejecutar el juego. El build de macOS
no está notarizado por Apple, así que la primera vez el jugador debe autorizarlo en los
ajustes de privacidad y seguridad del sistema.

El script viene de la skill y encuentra solo el proyecto, el nombre y la versión. `-Web` añade
la versión de navegador en `.zip` y `-Android` añade un `.apk`, firmado con la clave de debug
del ordenador que lo genera: el teléfono solo actualiza el juego si el `.apk` nuevo tiene la
misma clave.

Siguiente: [4. Carrera y tienda](../04-career-and-shop/README.es.md)
