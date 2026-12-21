| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. Física del vuelo

Este capítulo sigue **un frame** de un vuelo, del teclado a la pantalla, y explica la física
por el camino: aleteos y gravedad, bombas con resistencia del aire, la predicción detrás de la
guía de puntería, las colisiones y el recorrido que se construye delante de los pájaros.

## La vida de un frame

```mermaid
sequenceDiagram
    participant Game as CrappyBirdGame
    participant Scene as FlightScene
    participant Ctrl as Controles
    participant Flight
    participant Bus as EventBus
    Game->>Scene: Update(1/60 s)
    Scene->>Ctrl: GetCommand (jugador y rival)
    Ctrl-->>Scene: BirdCommand (¿aletear? ¿soltar?)
    Scene->>Flight: Update(dt, comandos)
    Flight->>Bus: BirdFlapped, BombDropped, TargetHit, BirdCrashed...
    Bus-->>Scene: sonidos, textos flotantes, salpicaduras, temblor
    Game->>Scene: Draw
```

- `CrappyBirdGame` usa un **paso de tiempo fijo** de 1/60 s (`IsFixedTimeStep = true`), así que
  cada repetición de un recorrido es idéntica, y `FlightScene` nunca acepta un paso mayor que
  1/30 s.
- `InputState` guarda el estado actual y el anterior de cada dispositivo: una tecla solo
  cuenta como "pulsada" en el frame en que baja. Mantener pulsado Espacio no aletea sin parar;
  cada aleteo es una decisión.
- Los controles nunca mueven un pájaro. Devuelven un `BirdCommand` (`Flap`, `Drop`), y
  `Flight` decide qué está permitido (una bomba necesita munición y una breve espera).

## Aleteos y gravedad

El pájaro siempre vuela hacia delante a la velocidad del vuelo; el jugador solo controla el
eje vertical. `Bird.Step` usa integración de **Euler semiimplícito**: primero cambia la
velocidad y luego la posición avanza con la velocidad nueva.

```csharp
if (flap)
{
    velocityY = -rules.FlapSpeed;   // reemplaza la velocidad en lugar de sumarla
}

velocityY = MathF.Min(velocityY + (rules.Gravity + gust) * dt, rules.MaxFallSpeed);
Position += new Vector2(forwardSpeed, velocityY) * dt;
```

Un aleteo **reemplaza** la velocidad vertical (como en Flappy Bird): se siente igual si el
pájaro subía o caía, así que el momento justo se puede aprender. Con las reglas por defecto,
un aleteo eleva al pájaro `v² / (2g) = 470² / (2 · 1500) ≈ 74` unidades antes de que vuelva a
caer.

La velocidad terminal (`MaxFallSpeed`) mantiene controlable una caída larga, y el techo es
blando: aletear en lo alto de la pantalla no hace nada, pero nunca mata.

### Aceleración

En el vuelo libre la velocidad puede crecer con el tiempo: `v = v0 + a · t`
(`FlightRules.SpeedAtTime`). El generador del recorrido trabaja con distancias, no con
tiempos, así que usa la ecuación de Torricelli para saber a qué velocidad llegarán los
pájaros a una puerta: `v = √(v0² + 2 · a · d)` (`SpeedAtDistance`). Despejar `t` en
`d = v0 · t + a · t² / 2` da `TimeToReach`, que sirve para colocar los halcones.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093523.png" alt="Cuenta atrás con la ayuda de controles"><br><sub>Cuenta atrás con la ayuda de controles</sub></td>
</tr>
</table>

## Bombas: caer con resistencia del aire

La bomba sale del pájaro con su velocidad hacia delante y un pequeño empujón hacia abajo. La
gravedad tira de ella hacia abajo mientras la **resistencia** lleva su velocidad horizontal
hacia la velocidad del viento:

```csharp
velocityX = wind + (velocity.X - wind) * MathF.Exp(-rules.BombDrag * dt);
velocityY = MathF.Min(velocity.Y + rules.BombGravity * dt, Bomb.MaxFallSpeed);
```

`exp(-resistencia · dt)` es un **decaimiento exponencial**: el resultado no depende del tamaño
del paso. Con las reglas por defecto, soltando desde Y = 300 a 260 unidades/s: la caída dura
unos 0,6 s, el pájaro avanza 160 unidades en ese tiempo y la bomba solo unas 112. La bomba cae
**unas 50 unidades detrás del pájaro**: para acertar a un blanco, suéltala un poco antes de
pasar por encima. Ese pequeño retraso es toda la habilidad del bombardeo.

### Predicción y la guía de puntería

`BombPath.Predict` ejecuta **la misma** función `Bomb.Step` por adelantado, con el mismo paso,
hasta que la bomba llega al suelo o a una puerta. Como el código es compartido, la predicción
es exactamente lo que va a ocurrir (lo comprueba la prueba
`The_prediction_is_exactly_what_a_real_bomb_does`). La usan dos clientes:

- la **guía de puntería** del parque y del vuelo libre, una marca en el suelo donde caería
  una bomba soltada ahora;
- la **CPU**, que suelta una bomba cuando el punto previsto (más su propio error de
  puntería) cae sobre un blanco, teniendo en cuenta dónde habrá caminado el blanco para
  entonces.

## Aciertos, notas y combos

Una bomba que entra en la caja de un blanco lo acierta. `Scoring.Grade` mide la distancia al
centro como fracción de la mitad del ancho del blanco, así que un coche y una persona son
igual de justos:

| Distancia al centro | Nota | Puntos |
|---|---|---|
| hasta el 30% | Perfecto | base × 2 |
| hasta el 65% | Bien | base × 1,5 |
| hasta el borde | Acierto | base |

Los aciertos seguidos multiplican los puntos por 1, 2, 3, 4 y luego 5. Una bomba que cae en el
suelo o en una puerta reinicia el combo. Puntos base: persona 25, coche 15, estatua 10, VIP 60
(raro). La puntuación total es **un punto por metro** (20 unidades), más las bombas, más 5 por
miga.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093541.png" alt="Nuevo récord y estadísticas del vuelo"><br><sub>Nuevo récord y estadísticas del vuelo</sub></td>
</tr>
</table>

## Colisiones

- **Suelo:** el pájaro choca cuando su círculo toca `GroundY`.
- **Puertas:** un círculo contra dos rectángulos. La prueba lleva el centro del círculo al
  interior del rectángulo y compara la distancia a ese punto más cercano con el radio.
- **Halcones:** círculo contra círculo, con el 80% del radio del halcón: una pluma que roza la
  punta de un ala no debería acabar con la partida.
- **Migas:** círculo contra círculo; una miga da 5 puntos y una bomba, si cabe en la barriga.

Aquí no hacen falta subpasos de física (Air Hockey Pro necesitaba cuatro): el pájaro más
rápido avanza unas 7 unidades por paso y su radio es 17, y una bomba avanza como mucho 16
unidades por paso hacia blancos de al menos 42 unidades de alto. Nada puede atravesar nada.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093538.png" alt="Choque contra un pilar"><br><sub>Choque contra un pilar</sub></td>
</tr>
</table>

## Un recorrido que se construye solo

`Course` genera puertas, blancos, migas y halcones **un poco por delante** de los pájaros y
los olvida **un poco por detrás**, así que un vuelo infinito usa memoria constante. Cada
elección aleatoria sale de un único `Random` con semilla, en un orden fijo: la misma semilla
siempre construye el mismo recorrido, y así los dos pájaros de un duelo encuentran
exactamente los mismos obstáculos.

El generador nunca coloca una puerta fuera de alcance. La altura del siguiente paso puede
cambiar como mucho lo que un pájaro puede subir en el tiempo entre las dos puertas:

```text
SustainedClimbSpeed = FlapSpeed - Gravity × 0,2 s / 2 = 470 - 150 = 320 unidades/s
MaxHeightChange     = min(GapSize, SustainedClimbSpeed × segundos × 0,45)
```

El 0,45 es un margen de seguridad para los reflejos humanos. Los blancos reciben carriles
solo en terreno abierto, nunca bajo un pilar, y caminan de un lado a otro dentro de ellos.

### Halcones y viento: funciones del tiempo

La posición de un halcón es una función pura del tiempo de vuelo: `x = spawnX - velocidad · t`.
El generador elige `spawnX = meetX + velocidad · TimeToReach(meetX)`, así que el halcón cruza
un punto anterior a la mitad del tramo justo cuando llegan los pájaros, dejando tiempo para
volver a alinearse con la siguiente puerta. El viento son dos ondas senoidales multiplicadas;
empuja las bombas de lado y sus ráfagas suben o bajan a los pájaros. Al ser funciones del
tiempo, ambos son idénticos en cada repetición, y la CPU puede preguntar dónde *estará* un
halcón.

## Eventos y reacciones

| Evento | Reacción en `FlightScene` |
|---|---|
| `FlightStarted` | "¡YA!" y la señal de salida |
| `BirdFlapped` | Un "fuip" suave (solo del jugador) |
| `BombDropped` / `BellyEmpty` | Un silbido que baja / un zumbido grave y la barriga parpadeando |
| `TargetHit` | Splat, texto flotante "+60 PERFECTO x3", pulso en el marcador |
| `BombMissed` | Una salpicadura en el suelo; "Combo perdido" si lo había |
| `CrumbEaten` | Un blip crujiente y "+5 +1 bomba" |
| `BirdCrashed` | Ruido de choque, temblor, la causa; en un duelo la cámara sigue al rival |
| `FlightOver` | Se guardan monedas y récords; llega la pantalla de resultado |

La oscuridad la dibuja `FlightEffects.DrawDarkness`: SpriteBatch no tiene máscaras, así que
la zona oscura se dibuja en franjas horizontales que dejan un círculo de luz alrededor del
jugador.

Siguiente: [3. Recetas](../03-how-to/README.es.md)
