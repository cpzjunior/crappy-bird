| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. Flight physics

This chapter follows **one frame** of a flight, from the keyboard to the screen, and explains
the physics on the way: flaps and gravity, bombs with air drag, the prediction behind the aim
guide, collisions, and the course that builds itself in front of the birds.

## The life of a frame

```mermaid
sequenceDiagram
    participant Game as CrappyBirdGame
    participant Scene as FlightScene
    participant Ctrl as Controllers
    participant Flight
    participant Bus as EventBus
    Game->>Scene: Update(1/60 s)
    Scene->>Ctrl: GetCommand (player and rival)
    Ctrl-->>Scene: BirdCommand (flap? drop?)
    Scene->>Flight: Update(dt, commands)
    Flight->>Bus: BirdFlapped, BombDropped, TargetHit, BirdCrashed...
    Bus-->>Scene: sounds, floating texts, splats, shake
    Game->>Scene: Draw
```

- `CrappyBirdGame` runs a **fixed time step** of 1/60 s (`IsFixedTimeStep = true`), so every
  replay of a course is identical, and `FlightScene` never accepts a step longer than 1/30 s.
- `InputState` keeps the current and the previous snapshot of every device: a key counts as
  "pressed" only on the frame it goes down. Holding Space does not flap repeatedly; every
  flap is a decision.
- Controllers never move a bird. They return a `BirdCommand` (`Flap`, `Drop`), and `Flight`
  decides what is allowed (a bomb needs ammo and a short cooldown).

## Flaps and gravity

The bird always flies forward at the flight's speed; the player only controls the vertical
axis. `Bird.Step` uses **semi-implicit Euler** integration: first the velocity changes, then
the position moves with the new velocity.

```csharp
if (flap)
{
    velocityY = -rules.FlapSpeed;   // replaces the speed instead of adding to it
}

velocityY = MathF.Min(velocityY + (rules.Gravity + gust) * dt, rules.MaxFallSpeed);
Position += new Vector2(forwardSpeed, velocityY) * dt;
```

A flap **replaces** the vertical speed (as in Flappy Bird): it feels the same whether the
bird was rising or falling, so timing is learnable. With the default rules a flap lifts the
bird `v² / (2g) = 470² / (2 · 1500) ≈ 74` units before it starts to fall again.

The terminal speed (`MaxFallSpeed`) keeps a long fall controllable, and the ceiling is soft:
flapping at the top of the screen does nothing, but never kills.

### Speed-up

In free flight the forward speed can grow with time: `v = v0 + a · t` (`FlightRules.SpeedAtTime`).
The course generator works with distances, not times, so it uses Torricelli's equation to
know how fast the birds will be at a gate: `v = √(v0² + 2 · a · d)` (`SpeedAtDistance`).
Solving `d = v0 · t + a · t² / 2` for `t` gives `TimeToReach`, used to place the hawks.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221650.png" alt="Countdown with the controls hint"><br><sub>Countdown with the controls hint</sub></td>
</tr>
</table>

## Bombs: falling with air drag

A bomb leaves the bird with the bird's forward speed and a small downward push. Gravity
pulls it down while **drag** pulls its horizontal speed toward the wind speed:

```csharp
velocityX = wind + (velocity.X - wind) * MathF.Exp(-rules.BombDrag * dt);
velocityY = MathF.Min(velocity.Y + rules.BombGravity * dt, Bomb.MaxFallSpeed);
```

`exp(-drag · dt)` is an **exponential decay**: the result does not depend on the size of the
step. Worked numbers with the default rules, dropping from Y = 300 at 260 units/s: the fall
takes about 0.6 s, the bird moves 160 units forward in that time, and the bomb only about
112. The bomb lands **about 50 units behind the bird**: to hit a target, drop a little before
flying over it. That small lag is the whole skill of bombing.

### Prediction and the aim guide

`BombPath.Predict` runs the **same** `Bomb.Step` function ahead of time, with the same step
size, until the bomb reaches the ground or a gate. Because the code is shared, the
prediction is exactly what will happen (the test `The_prediction_is_exactly_what_a_real_bomb_does`
checks it). Two clients use it:

- the **aim guide** of the park and of free flight, a marker on the ground where a bomb
  dropped right now would land;
- the **CPU**, which drops a bomb when the predicted landing point (plus its own aiming
  error) falls on a target, taking into account where the target will have walked by then.

## Hits, grades and combos

A bomb that enters a target's box hits it. `Scoring.Grade` measures the distance from the
middle as a fraction of half the target's width, so a car and a person are equally fair:

| Distance from the middle | Grade | Points |
|---|---|---|
| up to 30% | Perfect | base × 2 |
| up to 65% | Good | base × 1.5 |
| up to the edge | Hit | base |

Hits in a row multiply the points by 1, 2, 3, 4 and then 5. A bomb that lands on the ground
or on a gate resets the combo. Base points: person 25, car 15, statue 10, VIP 60 (rare). The
total score is **one point per meter** (20 units), plus bombs, plus 5 per crumb.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221707.png" alt="End of a flight and its stats"><br><sub>End of a flight and its stats</sub></td>
</tr>
</table>

## Collisions

- **Ground:** the bird crashes when its circle touches `GroundY`.
- **Gates:** a circle against two rectangles. The test clamps the circle's center to the
  rectangle and compares the distance to that closest point with the radius.
- **Hawks:** circle against circle, with 80% of the hawk's radius: a feather touching a wing
  tip should not end a run.
- **Crumbs:** circle against circle; a crumb gives 5 points and one bomb, if the belly has room.

No physics sub-steps are needed here (Air Hockey Pro needed four): the fastest bird moves
about 7 units per step and its radius is 17, and a bomb moves at most 16 units per step
toward targets at least 42 units tall. Nothing can jump through anything.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-221704.png" alt="Crash into a pillar"><br><sub>Crash into a pillar</sub></td>
</tr>
</table>

## A course that builds itself

`Course` generates gates, targets, crumbs and hawks **a little ahead** of the birds and
forgets them **a little behind**, so an endless flight uses constant memory. Every random
choice comes from one seeded `Random`, in a fixed order: the same seed always builds the
same course, which is how both birds of a duel meet exactly the same obstacles.

The generator never places a gate out of reach. The height of the next opening may change
at most by what a bird can climb in the time between the two gates:

```text
SustainedClimbSpeed = FlapSpeed - Gravity × 0.2 s / 2 = 470 - 150 = 320 units/s
MaxHeightChange     = min(GapSize, SustainedClimbSpeed × seconds × 0.45)
```

The 0.45 is a safety factor for human reflexes. Targets get lanes on open ground only, never
under a pillar, and walk back and forth inside them.

### Hawks and wind: functions of time

A hawk's position is a pure function of the flight time: `x = spawnX - speed · t`. The
generator chooses `spawnX = meetX + speed · TimeToReach(meetX)`, so the hawk crosses a point
before the middle of the stretch exactly when the birds get there, leaving time to get back
in line for the next gate. Wind is two sine waves multiplied together; it pushes bombs
sideways and its gusts lift or sink the birds. Being functions of time, both are identical
in every replay, and the CPU can ask where a hawk *will be*.

## Events and reactions

| Event | Reaction in `FlightScene` |
|---|---|
| `FlightStarted` | "GO!" and the start signal |
| `BirdFlapped` | A soft "fwip" (player only) |
| `BombDropped` / `BellyEmpty` | A falling whistle / a dull buzz and a blinking belly |
| `TargetHit` | Splat, "+60 PERFECT x3" floating text, score pulse |
| `BombMissed` | A splat on the ground; "Combo lost" if there was one |
| `CrumbEaten` | A crunchy blip and "+5 +1 bomb" |
| `BirdCrashed` | Crash noise, shake, the cause; in a duel the camera follows the rival |
| `FlightOver` | Coins and records are saved; the result screen follows |

Darkness is drawn by `FlightEffects.DrawDarkness`: SpriteBatch has no masks, so the dark area
is drawn as horizontal bands that leave a circle of light around the player.

Next: [3. How-to recipes](../03-how-to/README.md)
