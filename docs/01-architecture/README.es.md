| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 1. Arquitectura

Este capítulo explica **cómo está organizado el código y por qué**. Crappy Bird mantiene la
arquitectura de [Air Hockey Pro](https://github.com/cpzjunior/air-hockey-pro): si leíste ese
proyecto, casi todo te resultará familiar, y la última tabla resume qué cambió.

## La regla principal: el Core no conoce MonoGame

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
    subgraph Core [Core: C# puro, sin MonoGame]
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

Todo lo que está en `Core/` es C# puro. Usa `System.Numerics.Vector2`, nunca los tipos de
MonoGame. Las flechas solo apuntan **hacia** el Core, nunca hacia fuera.

Por qué importa:

- **Comprobable.** El vuelo, la CPU, la carrera y la tienda se ejecutan dentro de pruebas
  unitarias, en milisegundos, sin ventana. `CpuTests.The_master_finishes_every_stage` vuela
  recorridos completos con una paloma de la CPU.
- **Reutilizable.** Los vuelos libres y los duelos de la carrera usan la misma clase
  `Flight`; solo cambian las `FlightRules`, el escenario y el número de pájaros.
- **Simulable.** Como un vuelo es solo C#, la dificultad de cada etapa y los precios de la
  tienda se comprobaron simulando cientos de vuelos (ver el
  [capítulo 4](../04-career-and-shop/README.es.md)).

## Carpeta por carpeta

| Carpeta | Qué hay | Equivalente en aplicaciones de negocio |
|---|---|---|
| `Core/` | Reglas, pájaro, bombas, recorrido, vuelo, puntuación, viento, récords | Dominio |
| `Core/Controllers/` | La interfaz de control, los perfiles y el cerebro de la CPU | Servicios de dominio |
| `Core/Career/` | Etapas, rivales, reputación, cuadro, progreso de la carrera | Dominio (otro agregado) |
| `Core/Shop/` | Cosméticos, catálogo y precios, monedas, cartera y armario | Dominio (otro agregado) |
| `Core/Events/` | El bus de eventos y los eventos del vuelo | Eventos de dominio |
| `Scenes/` | Una clase por pantalla, la máquina de estados de pantallas, HUD y efectos | Aplicación / controladores |
| `Scenes/Career/` | Centro de la carrera, capítulos, cara a cara, cuadro, trofeo, perfil | Aplicación |
| `UI/` | El widget `Menu` que usan todas las pantallas | Componentes de UI |
| `Rendering/` | Primitivas de dibujo y texto, temas, la cámara, el arte de la paloma y del mundo | Infraestructura (salida) |
| `Input/` | Teclado, ratón, mando, pantalla táctil y texto escrito | Infraestructura (entrada) |
| `Platform/` | Lo que cambia entre escritorio, navegador y Android | Adaptadores (puertos) |
| `Audio/`, `Audio/Music/` | Efectos de sonido y música sintetizados en código | Infraestructura |
| `Localization/` | Traducciones cargadas de `Content/Lang/*.json` | Infraestructura |
| `Settings/` | Preferencias y partidas guardadas en JSON | Infraestructura (persistencia) |
| `CrappyBirdGame.cs` | Crea y conecta todo | Composition root (el `Program.cs` de una API) |

Hay un único proyecto de juego: las capas se separan por carpeta y namespace, no por
assembly. Basta para un juego de este tamaño y mantiene la compilación simple.

## Un juego, varias plataformas

`Platform/IGamePlatform.cs` enumera todo lo que cambia entre sistemas: dónde se guardan las
partidas, si el juego puede cerrarse, qué controles existen, cómo se escribe un nombre. Las
escenas hacen preguntas ("¿puedo salir?") y nunca comprueban en qué sistema están.

| Proyecto | Clase de plataforma | Partidas | Queda fuera |
|---|---|---|---|
| `src/CrappyBird` | `DesktopPlatform` | Archivos | — |
| `src/CrappyBird.Web` | `WebPlatform` | `localStorage` del navegador | Capturas, "Salir" |
| `src/CrappyBird.Android` | `AndroidPlatform` | Archivos de la aplicación | Capturas, opciones de ventana |

Los proyectos web y Android incluyen los archivos del proyecto de escritorio, en lugar de
referenciar una biblioteca, porque cada uno compila con un paquete distinto de MonoGame.

## Mundo y pantalla

El Core mide en **unidades de mundo**. Una unidad de mundo es un píxel de la pantalla
virtual fija de 1280x720, así que números como "el suelo está en Y = 640" son fáciles de
imaginar. El mundo mide exactamente una pantalla de alto y es infinito hacia la derecha.

`Rendering/FlightCamera.cs` es el único lugar que convierte posiciones del mundo en
posiciones de pantalla. La cámara sigue al pájaro del jugador en horizontal y lo mantiene en
X = 320 de la pantalla, así que el mundo pasa y tres cuartos de la pantalla muestran lo que
viene. Tras un choque en un duelo, la misma cámara sigue al rival: nada más cambia.

## Cuatro guardados, un almacén

`Settings/JsonFileStore<T>` guarda cualquier objeto como JSON en la carpeta de datos del
usuario y lo corrige (sanitiza) al cargarlo. El juego mantiene cuatro archivos, así que
reiniciar uno nunca toca los demás:

| Archivo | Clase | Contenido |
|---|---|---|
| `settings.json` | `GameSettings` | Preferencias y las últimas elecciones del vuelo libre |
| `career.json` | `CareerProgress` | Perfil, reputación, títulos, capítulos leídos, etapa en curso |
| `shop.json` | `ShopProgress` | Monedas, objetos comprados y lo que lleva la paloma |
| `records.json` | `FlightRecords` | Mejor puntuación de vuelo libre en cada escenario |

## Qué es diferente de una aplicación de negocio

| Aplicación de negocio | Este juego | Por qué |
|---|---|---|
| Las peticiones van y vienen | Un **bucle** corre 60 veces por segundo | El mundo cambia aunque nadie haga clic |
| I/O asíncrona por todas partes | Todo es **síncrono** dentro de un frame | Un frame debe terminar en unos 16 ms, de forma predecible |
| Repositorios, ORMs | Un archivo JSON por objeto (`JsonFileStore<T>`) | Datos pequeños y locales |
| Los servicios se llaman entre sí | El vuelo **publica eventos**; los demás reaccionan | Añadir una reacción nunca toca el vuelo |
| Contenedor de inyección de dependencias | Un **composition root** escrito a mano | Pocos servicios; el cableado explícito se sigue mejor |
| Los datos vienen de una base de datos | El recorrido se **genera** a partir de una semilla | Contenido infinito, idéntico para los dos pájaros de un duelo |

Un *Entity Component System* (ECS) compensaría con miles de objetos parecidos. Aquí hay uno o
dos pájaros y unas decenas de obstáculos y blancos en pantalla, así que unas pocas clases con
buenos nombres son más claras.

## Patrones, y dónde encontrarlos

| Patrón | Dónde | En una frase |
|---|---|---|
| Máquina de estados | `Scenes/SceneManager.cs`, `Core/Flight.cs` (`FlightPhase`), `FlyerStatus` | Un estado cada vez; las transiciones son explícitas |
| Observer / bus de eventos | `Core/Events/` | Quien publica no conoce a quien escucha |
| Strategy | `IBirdController`: teclado, ratón, mando, CPU | Misma interfaz, comportamientos intercambiables |
| Command | `BirdCommand` | Los controles dicen lo que quieren; el vuelo decide qué está permitido |
| Composition root | `CrappyBirdGame.LoadContent` | Todos los servicios se crean en un solo lugar |
| Value objects / records | `FlightRules`, `Rival`, `BirdLook`, `ShopItem` | Datos inmutables, modificados con `with` |
| Reglas guiadas por datos | `FlightModifiers.Apply`, `StageCatalog`, `ShopCatalog` | Las nuevas variantes son datos nuevos, no nuevos caminos de código |
| Aleatoriedad con semilla | `Course`, `Bracket`, pruebas, simulaciones | Misma semilla, mismo resultado: duelos justos y pruebas reproducibles |
| Funciones puras del tiempo | `Wind`, `Hawk.PositionAt` | Sin estado oculto: la CPU puede preguntar por el futuro |

## Qué cambió respecto a Air Hockey Pro

| Tema | Air Hockey Pro | Crappy Bird |
|---|---|---|
| Mundo | Una mesa, siempre en pantalla | Un recorrido infinito, generado delante de los pájaros y olvidado detrás |
| Movimiento | El mazo se mueve libremente en 2D | Velocidad constante hacia delante; el jugador solo aletea |
| Habilidad principal | Golpear el disco con velocidad | Pasar por los pasos y apuntar bombas que caen |
| Física | Colisiones entre círculos con subpasos | Gravedad, aleteos, bombas con resistencia del aire, colisiones círculo-rectángulo |
| CPU | Elige planes de guardia, bloqueo o ataque | Planea una altitud, predice dónde cae la bomba, esquiva halcones |
| Rival | Al otro lado de la mesa | Un fantasma que vuela el mismo recorrido; gana la puntuación más alta |
| Progresión | Reputación y capítulos | Lo mismo, más monedas y una tienda de cosméticos |

Las partes comunes (pantallas, menú, localización, audio, ajustes, cuadro de la carrera,
script de release) se **copiaron y adaptaron**, no se movieron a una biblioteca compartida.
Cada juego de la serie está pensado para leerse por sí solo, de arriba abajo, sin tener que
entender antes un segundo repositorio.

## Reglas de calidad que garantiza el build

Están en `Directory.Build.props` y `CrappyBird.csproj`:

- **Los warnings son errores** (`TreatWarningsAsErrors`).
- **Sin usings implícitos**: cada archivo enumera lo que usa.
- **Tipos de referencia anulables**: el compilador señala los posibles `null`.
- **Documentación XML obligatoria**: un tipo o miembro público sin `/// <summary>` rompe el
  build (warning `CS1591`). Los miembros privados también se documentan, por convención.

Siguiente: [2. Física del vuelo](../02-flight-physics/README.es.md)
