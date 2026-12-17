| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio

Crappy Bird no incluye **ningún archivo de audio**. Todos los efectos de sonido y la música
del menú se sintetizan en código al arrancar el juego y se envuelven como `SoundEffect` de
MonoGame, con la misma técnica que los juegos anteriores de la serie.

## Efectos a partir de osciladores

`ToneGenerator.Generate` construye un sonido en cuatro pasos:

1. un **oscilador** produce una onda cuyo tono se desliza de una frecuencia inicial a una
   final;
2. una **envolvente** da forma al volumen: un ataque de 4 ms (sin chasquidos) y un fundido
   lineal;
3. las muestras se multiplican por la amplitud;
4. se convierten a **PCM mono de 16 bits**, el formato que espera `SoundEffect`.

Hay tres formas de onda:

| Forma de onda | Sonido | Se usa para |
|---|---|---|
| Cuadrada | Brillante y zumbona, el pitido clásico de recreativa | Fanfarrias, el zumbido de la barriga vacía |
| Triangular | Suave y redonda, como una flauta | Aleteos, silbidos, migas, menús |
| Ruido | Valores aleatorios, cada uno mantenido un ciclo ("sample and hold") | Salpicaduras y choques |

El ruido es nuevo en este juego. Su "frecuencia" indica cada cuánto cambia el valor
aleatorio: las frecuencias bajas suenan húmedas y blandas, las altas sisean. Una semilla fija
hace que cada salpicadura suene igual en cada arranque.

## Los sonidos

| Sonido | Receta |
|---|---|
| `Flap` | Barrido triangular de 60 ms de 620 a 300 Hz: un "fuip" suave (tono aleatorio ±15%) |
| `Drop` | Triangular de 220 ms bajando de 1300 a 700 Hz: el silbido de la bomba de dibujos animados |
| `Splat` | Ruido de 140 ms de 1800 a 300 Hz: húmedo y blando |
| `Perfect` | Campanilla triangular subiendo de 880 a 1760 Hz, encima de la salpicadura |
| `Miss` | Una salpicadura de ruido corta y más baja en el suelo |
| `Empty` | Un zumbido cuadrado grave de 160 Hz |
| `Crumb` | Un blip triangular ascendente de 70 ms |
| `Crash` | Ruido de 450 ms bajando de 400 a 60 Hz |
| `Countdown`, `Go`, `Finish`, `Victory` | Tonos fijos y ascendentes |
| `Purchase` | Una campanilla brillante que sube de 988 a 1319 Hz |

Los sonidos del rival suenan al 40% del volumen, para que las acciones del jugador siempre
destaquen.

## La música

`Audio/Music/` describe canciones como datos (`Song`, `Note`) y las renderiza con
`SongRenderer`: una melodía con un vibrato suave, arpegios de acordes, un bajo y un bombo
suave, y después un filtro paso bajo, normalizado a un pico de 0,55 para que nada distorsione.

`MenuTheme` es un bucle original de 16 compases y 64 tiempos a **104 BPM en Sol mayor**, un
alegre "paseo de paloma":

- **Acordes:** G - Em - C - D en las secciones A, la progresión pop más conocida que existe,
  y una sección central más tranquila, Am7 - Bm - C - D, sin batería.
- **Bajo:** fundamental, quinta, fundamental, octava y otra vez quinta, botando como un paseo.
- **Melodía:** solo la escala pentatónica de Sol mayor (G A B D E), para que ninguna nota
  choque con los acordes, y nada por encima de G5 (784 Hz), para evitar agudos estridentes.

`MusicTests` comprueban el límite de tono, la escala, que cada nota quepa en el bucle de 64
tiempos y el pico renderizado. `MusicService` repite la pista con fundidos: suena en los
menús, se apaga durante los vuelos y continúa donde se quedó.

Volver al [README](../../README.es.md)
