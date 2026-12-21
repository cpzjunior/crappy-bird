| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Carrera y tienda

La carrera cuenta la historia de una paloma de ciudad que va de la fuente del parque a la
luna. La tienda convierte cada vuelo en monedas y cosméticos. Este capítulo explica cómo se
diseñaron ambos y cómo se comprobaron los números.

## Cinco etapas, cinco conjuntos de reglas

Cada etapa cambia las reglas, no solo los rivales, para que parezca un nivel nuevo
(`StageCatalog.Get`):

| Etapa | Reglas | Recorrido |
|---|---|---|
| Parque de la ciudad | lento (230), pasos anchos (240), **bombas ilimitadas**, guía de puntería | 6000 unidades (300 m) |
| Centro de la ciudad | más rápido (250), pasos de 225, barriga de 5; **hora punta** en algunos duelos | 7000 unidades |
| Playa | 265, pasos de 215, **viento del mar**, gaviotas (halcones) | 8000 unidades |
| Noche de tormenta | 280, pasos de 210, barriga de 4, **oscuridad**, viento fuerte, halcones | 8500 unidades |
| Base lunar | **gravedad baja** (aleteos flotantes, bombas lentas); meteoritos o la cara oculta | 9000 unidades |

El parque es el tutorial: las bombas infinitas y la guía de puntería dejan que un jugador
nuevo aprenda el retraso de la caída sin presión. Desde el centro, la barriga convierte cada
bomba en una decisión.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093558.png" alt="Pantalla de la carrera"><br><sub>Pantalla de la carrera</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093754.png" alt="Noche de tormenta: oscuridad y viento"><br><sub>Noche de tormenta: oscuridad y viento</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093826.png" alt="Base lunar: gravedad baja"><br><sub>Base lunar: gravedad baja</sub></td>
</tr>
</table>

## Duelos contra un fantasma

Un duelo de la carrera es un `Flight` con dos pájaros en el mismo recorrido con semilla.
Ambos vuelan a la misma velocidad hacia delante, así que siempre van a la par; el rival se
dibuja como un **fantasma** translúcido y nunca choca con el jugador. Los blancos son
compartidos: quien acierta primero se lleva los puntos. El duelo termina cuando los dos
pájaros chocaron o cruzaron la meta. Gana la puntuación más alta; si empatan, la mayor
distancia; en un empate perfecto, el jugador.

Si el jugador choca, la cámara sigue al rival a triple velocidad (Enter salta al final). El
resultado es el mismo de las dos maneras: a la simulación no le importa lo rápido que corra.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093615.png" alt="Presentación del rival"><br><sub>Presentación del rival</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093618.png" alt="Duelo contra el fantasma del rival"><br><sub>Duelo contra el fantasma del rival</sub></td>
</tr>
</table>

## Cuadro

Ocho palomas, eliminación directa: cuartos de final, semifinal y final. El jugador es el
primer cabeza de serie, así que el rival más débil llega primero y el campeón solo en la
final. Los duelos entre dos CPU se deciden por nota, sin simularlos. Todo lo aleatorio sale
de la semilla del cuadro: la partida guardada solo almacena etapa, semilla y duelos ganados,
y `Bracket.Restore` reconstruye el resto.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093607.png" alt="Cuadro del Parque de la ciudad"><br><sub>Cuadro del Parque de la ciudad</sub></td>
</tr>
</table>

## Reputación y rangos

La reputación solo crece, así que un jugador atascado en una etapa aún puede avanzar
repitiendo las anteriores. `Reputation.ForDuel` da, por el multiplicador de la etapa (parque
1, centro 2, playa 3, noche de tormenta 5, luna 8):

| Concepto | Reputación |
|---|---|
| Victoria en cuartos / semifinal / final | 10 / 15 / 20 |
| Puntería (al menos 3 aciertos y el 75% de las bombas en el blanco) | 5 |
| Título (ganar la final) | 25 |
| Derrota (la gente te vio volar) | 2 |

Las etapas se abren con 0, 60, 180, 400 y 700 de reputación; la Base lunar también exige una
invitación: el título de la Noche de tormenta. Ganar el parque una vez da de 70 a 85 de
reputación, suficiente para el centro. Rangos: Polluelo, Habitual del parque (50), Rebelde de
los tejados (150), As del cielo (350), Maestro bombardero (700) y Leyenda (1200).

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093853.png" alt="Carrera completa (rango Leyenda)"><br><sub>Carrera completa (rango Leyenda)</sub></td>
</tr>
</table>

## La historia como datos

La historia vive en los archivos de traducción, en cinco idiomas: `chapter.{Etapa}.title/text`
(se muestra una vez, con efecto de máquina de escribir), `epilogue.{Etapa}` (en la pantalla
del trofeo), `persona.*`, `line.*` y `boss.*`.

Los rivales normales tienen una de cuatro personas, que ajustan el perfil de la CPU y eligen
lo que dice el rival (cuatro frases por momento, nunca la misma dos veces seguidas):

| Persona | Vuela así |
|---|---|
| Vuelo prudente | Mayor margen de seguridad, menos bombas |
| Temerario | Vuela bajo en cada paso para bombardear antes |
| Francotirador | Ventana de puntería estrecha: pocas bombas, casi todas perfectas |
| Glotón | Se desvía por cada miga |

Cada etapa termina con un campeón con nombre y frases fijas, porque llevan la trama: el Viejo
Gus, Don Pidgeone, Sandy Shades, Nightwing y el Comandante Coo.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093603.png" alt="Capítulo 1: El rey de la fuente"><br><sub>Capítulo 1: El rey de la fuente</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093658.png" alt="Capítulo 2: La Liga de los Tejados"><br><sub>Capítulo 2: La Liga de los Tejados</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093720.png" alt="Capítulo 3: Verano en el paseo"><br><sub>Capítulo 3: Verano en el paseo</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093743.png" alt="Capítulo 4: La Carrera de Medianoche"><br><sub>Capítulo 4: La Carrera de Medianoche</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093816.png" alt="Capítulo 5: La gravedad es opcional"><br><sub>Capítulo 5: La gravedad es opcional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093655.png" alt="Campeón: Parque de la ciudad"><br><sub>Campeón: Parque de la ciudad</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093717.png" alt="Campeón: Centro de la ciudad"><br><sub>Campeón: Centro de la ciudad</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093739.png" alt="Campeón: Playa"><br><sub>Campeón: Playa</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093807.png" alt="Campeón: Noche de tormenta"><br><sub>Campeón: Noche de tormenta</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093846.png" alt="Campeón: Base lunar"><br><sub>Campeón: Base lunar</sub></td>
</tr>
</table>

## La economía de monedas

Cada vuelo paga `puntos / 10` monedas, más 20 por una victoria en duelo (`Coins.ForFlight`).
Una sola regla para todos los modos hace que la economía sea fácil de entender. La tienda
vende 27 objetos en cinco secciones (más 5 básicos gratis), por **12.500 monedas** en total.

El objetivo era "un jugador constante compra toda la tienda en pocas horas". Los números:

- un jugador constante (la CPU `Challenger`) gana **de 60 a 95 monedas por vuelo** en los
  duelos de la carrera y en vuelos libres de 8000 unidades;
- un vuelo dura unos 30 segundos, más unos 15 segundos de menús;
- 12.500 / 75 ≈ 167 vuelos × 45 s ≈ **2 horas**, más para un principiante.

`ShopTests.The_whole_shop_can_be_bought_in_a_few_hours` repite este cálculo con vuelos
simulados y falla si un cambio de precios lo saca del rango de 1 a 4 horas. Reiniciar la
carrera nunca quita monedas ni objetos: se guardan en un archivo aparte.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093434.png" alt="Tienda: gafas"><br><sub>Tienda: gafas</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093450.png" alt="Tienda: plumas"><br><sub>Tienda: plumas</sub></td>
</tr>
</table>

## Equilibrio por simulación

La dificultad se validó por simulación (`Simulation.Run`). Cada CPU de referencia voló 18
duelos por etapa (6 semillas × el rival más débil, uno intermedio y el campeón):

| Etapa | Victorias de Rookie | Victorias de Challenger | Victorias de Master |
|---|---|---|---|
| Parque de la ciudad | 12/18 | 16/18 | 18/18 |
| Centro de la ciudad | 2/18 | 9/18 | 13/18 |
| Playa | 3/18 | 7/18 | 13/18 |
| Noche de tormenta | 5/18 | 10/18 | 14/18 |
| Base lunar | 3/18 | 6/18 | 14/18 |

El parque lo puede ganar un principiante; desde el centro, un jugador constante gana más o
menos la mitad de los duelos, y la luna exige precisión. La CPU no ve la oscuridad de la
noche de tormenta, y la barriga de cuatro limita a todos, por eso esa etapa queda cerca de la
playa. Los valores son un buen punto de partida: las pruebas reales de juego deben afinarlos.

Vuelos en solitario en un recorrido estándar de 8000 unidades (30 vuelos cada uno): Rookie
los termina todos con 560 puntos de media y un 47% de puntería, Challenger 937 con un 75%,
Master 1254 con un 93%. Con halcones, caos o gravedad baja, Master sigue terminando de 27 a
30 de 30.

## Modo debug

Los builds Debug (el valor por defecto de `dotnet run`) activan **F9** (ganar) y **F10**
(perder). Terminan el vuelo mediante los eventos normales, así que cuadro, reputación,
monedas y trofeo se comportan como en un vuelo real. Los builds Release las excluyen
(`GameInfo.IsDebugBuild`).

Siguiente: [5. Audio](../05-audio/README.es.md)
