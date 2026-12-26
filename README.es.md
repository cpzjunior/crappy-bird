| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# Crappy Bird: Poop Bombing

Un juego arcade de vuelo infinito hecho con MonoGame (C#/.NET). Eres una paloma de ciudad:
aletea entre los obstáculos, suelta bombas sobre la gente, los coches y las estatuas de
abajo, encadena aciertos perfectos en combos y gasta tus monedas en sombreros, gafas y
plumas doradas.

Es un **juego didáctico**, hecho con la skill
[create-didactic-monogame](https://github.com/cpzjunior/skills/tree/main/game-development/create-didactic-monogame): el código está
totalmente documentado y la [documentación](#aprende-del-código) explica cómo y por qué está
construido así.

## Características

- **Vuelo al estilo Flappy Bird:** la gravedad siempre tira, cada aleteo da la misma
  velocidad hacia arriba y el mundo pasa a tu lado. Los obstáculos vienen en pares (un pilar
  abajo, un bloque arriba) con un paso entre ellos.
- **Bombardeo con física de verdad:** la bomba sale con la velocidad del pájaro y la pierde
  por la resistencia del aire, así que cae *detrás* de ti: apunta por delante. Los aciertos
  son Perfecto, Bien o Acierto, y los aciertos seguidos forman un combo de hasta x5.
- **Carrera en duelos:** cinco capítulos (Parque de la ciudad, Centro, Playa, Noche de
  tormenta y la secreta Base lunar). En cada duelo, una paloma rival vuela el mismo recorrido
  a tu lado como un fantasma translúcido; gana la puntuación más alta. Gana **reputación** y
  rangos para desbloquear etapas; los rivales tienen estilos y cosas que decir, y cada etapa
  tiene un campeón con nombre.
- **Tienda:** cada vuelo paga monedas. Compra 27 cosméticos en cinco secciones (plumas,
  sombreros, gafas, estilos de bomba y estelas); un jugador constante compra todo en dos o
  tres horas.
- **Vuelo libre:** vuelo infinito en cualquier escenario, con velocidad, aceleración, tamaño
  de los pasos, bombas ilimitadas o barriga de cinco, guía de puntería y reglas especiales.
  Supera tu récord en cada escenario.
- **Reglas especiales:** viento, pasos estrechos, halcones, noche, gravedad baja, hora punta
  y caos.
- **Opciones:** 5 idiomas (English, Português, Español, Italiano, Deutsch); volumen general,
  de música y de efectos; teclado, ratón o mando; pantalla completa; 4 temas de colores del
  menú; y un interruptor para los efectos de movimiento (temblor y relámpagos).
- **Sin archivos de arte ni de sonido:** todo se dibuja con formas y se sintetiza en código.

## Capturas de pantalla

> Las capturas muestran el juego en inglés; cambia el idioma en **Opciones**.

<table>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221607.png" alt="Menú principal"><br><sub>Menú principal</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221704.png" alt="Choque contra un pilar"><br><sub>Choque contra un pilar</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221707.png" alt="Fin del vuelo y estadísticas"><br><sub>Fin del vuelo y estadísticas</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221948.png" alt="Duelo contra el fantasma del rival"><br><sub>Duelo contra el fantasma del rival</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221655.png" alt="Noche de tormenta: oscuridad y viento"><br><sub>Noche de tormenta: oscuridad y viento</sub></td>
<td align="center"><img src="docs/media/images/screenshot-20261221-221636.png" alt="Tienda: gafas"><br><sub>Tienda: gafas</sub></td>
</tr>
<tr>
<td align="center"><img src="docs/media/images/screenshot-20261221-221720.png" alt="Pantalla de la carrera"><br><sub>Pantalla de la carrera</sub></td>
</tr>
</table>

## Vídeos

> **Nota:** los vídeos no tienen sonido. MonoGame no expone la mezcla de audio, así que el grabador del juego (F3) captura solo la imagen.

Haz clic en una imagen para abrir el vídeo.

<table>
<tr>
<td align="center"><a href="docs/media/videos/video-20261222-074624.mp4"><img src="docs/media/images/screenshot-20261222-074636.png" alt="Carrera: cuartos del Parque de la ciudad contra Mona Wing"></a><br><sub>▶ Carrera: cuartos del Parque de la ciudad contra Mona Wing</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-222207.mp4"><img src="docs/media/images/screenshot-20261221-221655.png" alt="Noche de tormenta con halcones"></a><br><sub>▶ Noche de tormenta con halcones</sub></td>
<td align="center"><a href="docs/media/videos/video-20261221-222248.mp4"><img src="docs/media/images/screenshot-20261221-222257.png" alt="Vuelo libre en la Playa"></a><br><sub>▶ Vuelo libre en la Playa</sub></td>
</tr>
</table>

## Requisitos

El juego de escritorio solo necesita el [.NET 10 SDK](https://dotnet.microsoft.com/download). Las
otras versiones son opcionales:

| Versión | Proyecto | MonoGame | Qué instalar además de .NET |
|---|---|---|---|
| Escritorio (Windows, Linux, macOS) | `src/CrappyBird` | DesktopGL 3.8.6.1 | Nada |
| Navegador | `src/CrappyBird.Web` | WebGL2 3.8.7-preview.1 (versión preliminar) | Workload `wasm-tools` |
| Android 9 o posterior | `src/CrappyBird.Android` | Android 3.8.6.1 | Workload `android`, Android SDK y un JDK |

Los comandos están en [Generar las versiones de navegador y Android](docs/03-how-to/README.es.md#generar-las-versiones-de-navegador-y-android).

## Ejecutar

```bash
dotnet run --project src/CrappyBird
dotnet test
```

La primera compilación restaura las herramientas de contenido de MonoGame
(`.config/dotnet-tools.json`) y compila las fuentes.

## Cómo jugar

| | Teclado | Ratón | Mando | Táctil |
|---|---|---|---|---|
| Aletear | Espacio, W o Arriba | Clic izquierdo | A o RB | Toca en cualquier lugar |
| Soltar una bomba | S, Abajo o P | Clic derecho | X, B o RT | Botón redondo a la izquierda |
| Menús | Flechas, Enter, Esc | Pasar, clic, rueda | Cruceta, A, B | Botones en la pantalla, o dos toques en la fila |
| Pausa | Esc | — | Start | Botón a la izquierda |
| Pantalla completa | F11 o Alt+Enter | — | — | — |
| Captura de pantalla | F2 | — | — | — |
| Grabar vídeo (requiere ffmpeg) | F3 | — | — | — |

El teclado es el control por defecto; cámbialo en **Opciones**. Sigue aleteando para
mantenerte en el aire y pasa por los pasos; tocar un pilar, el suelo o un halcón termina el
vuelo. La bomba conserva parte de tu velocidad, así que suéltala un poco *antes* de estar
sobre el blanco. Los aciertos perfectos valen el doble y cada acierto seguido sube el combo;
un fallo lo reinicia. Fuera del parque tu **barriga** solo lleva unas pocas bombas: come las
migas de pan que flotan para recargarla.

En las compilaciones Debug, **F9** gana y **F10** pierde el vuelo actual, útil para explorar
los capítulos siguientes ([detalles](docs/04-career-and-shop/README.es.md#modo-debug)). Para
empezar de nuevo, usa **Reiniciar carrera** en la pantalla de la carrera (las monedas y los
cosméticos se conservan).

## Aprende del código

| Capítulo | Qué vas a aprender |
|---|---|
| [1. Arquitectura](docs/01-architecture/README.es.md) | Capas, la regla "el Core no conoce MonoGame", patrones, qué cambió respecto al juego anterior |
| [2. Física del vuelo](docs/02-flight-physics/README.es.md) | Game loop, aleteos y gravedad, bombas con resistencia, predicción, colisiones, el recorrido procedural |
| [3. Recetas](docs/03-how-to/README.es.md) | Añadir una pantalla, un texto, un idioma, una opción, una regla, un blanco, un objeto de la tienda, un capítulo, un sonido |
| [4. Carrera y tienda](docs/04-career-and-shop/README.es.md) | Etapas, duelos contra fantasmas, reputación, historia como datos, la economía de monedas, equilibrio por simulación |
| [5. Audio](docs/05-audio/README.es.md) | Cómo se sintetizan los sonidos y la música sin archivos |

Reglas garantizadas por el build: los warnings son errores, sin usings implícitos, tipos de
referencia anulables y **documentación XML obligatoria** en cada miembro público.

## Release

`scripts/publish.ps1` ejecuta las pruebas y genera un paquete autocontenido por sistema en
`artifacts/release/<versión>/` ([detalles](docs/03-how-to/README.es.md#publicar-una-release)).

## Contribuir y licencia

Las contribuciones son bienvenidas: mira [CONTRIBUTING](CONTRIBUTING.es.md). El código está
bajo la [Licencia MIT](LICENSE).

## Créditos

Concepto original: [Crappy Bird: Poop Bombing](https://github.com/cpzjunior/project-ideas/tree/main/game-concepts/beginner/crappy-bird-poop-bombing), del
repositorio [project-ideas](https://github.com/cpzjunior/project-ideas).

Fuentes: [Archivo Black](https://github.com/Omnibus-Type/ArchivoBlack) y Anonymous Pro
(Mark Simonson), ambas bajo la SIL Open Font License (ver `src/CrappyBird/Content/Fonts`).
Música y efectos de sonido: originales, generados por el código del juego.
