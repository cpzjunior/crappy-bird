| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 5. Audio

Crappy Bird ships **no audio files**. Every sound effect and the menu music are synthesized
in code when the game starts and wrapped as MonoGame `SoundEffect`s, with the same technique
as the previous games of the series.

## Effects from oscillators

`ToneGenerator.Generate` builds a sound in four steps:

1. an **oscillator** produces a wave whose pitch slides from a start to an end frequency;
2. an **envelope** shapes the volume: a 4 ms attack (no clicks) and a linear fade-out;
3. the samples are multiplied by the amplitude;
4. they are converted to **16-bit mono PCM**, the format `SoundEffect` expects.

Three wave shapes are available:

| Waveform | Sound | Used for |
|---|---|---|
| Square | Bright and buzzy, the classic arcade bleep | Fanfares, the empty-belly buzz |
| Triangle | Soft and round, like a flute | Flaps, whistles, crumbs, menus |
| Noise | Random values, each held for one cycle ("sample and hold") | Splats and crashes |

Noise is new in this game. Its "frequency" says how often the random value changes: low
rates sound wet and squishy, high rates hiss. A fixed seed makes every splat identical on
every start.

## The cues

| Cue | Recipe |
|---|---|
| `Flap` | 60 ms triangle sweep from 620 down to 300 Hz: a soft "fwip" (random pitch ±15%) |
| `Drop` | 220 ms triangle falling from 1300 to 700 Hz: the cartoon bomb whistle |
| `Splat` | 140 ms noise from 1800 down to 300 Hz: wet and squishy |
| `Perfect` | Rising triangle chime from 880 to 1760 Hz, on top of the splat |
| `Miss` | A short, quieter noise splat on the ground |
| `Empty` | A dull 160 Hz square buzz |
| `Crumb` | A 70 ms rising triangle blip |
| `Crash` | 450 ms noise falling from 400 to 60 Hz |
| `Countdown`, `Go`, `Finish`, `Victory` | Steady and rising tones |
| `Purchase` | A bright rising chime from 988 to 1319 Hz |

The rival's sounds play at 40% volume, so the player's own actions always stand out.

## The music

`Audio/Music/` describes songs as data (`Song`, `Note`) and renders them with `SongRenderer`:
a lead with a gentle vibrato, broken-chord arpeggios, a bass and a soft kick drum, then a
low-pass filter, normalized to a 0.55 peak so nothing distorts.

`MenuTheme` is an original 16-bar, 64-beat loop at **104 BPM in G major**, a cheerful
"pigeon strut":

- **Chords:** G - Em - C - D in the A sections, the most familiar pop progression there is,
  and a quieter Am7 - Bm - C - D middle section without drums.
- **Bass:** root, fifth, root, octave and fifth again, bouncing like a walk.
- **Melody:** only the G major pentatonic scale (G A B D E), so no note can clash with the
  chords, and nothing above G5 (784 Hz), so there are no piercing highs.

`MusicTests` check the pitch limit, the scale, that every note fits in the 64-beat loop and
the rendered peak level. `MusicService` loops the track with fades: it plays on menus,
fades out during flights and resumes where it stopped.

Back to the [README](../../README.md)
