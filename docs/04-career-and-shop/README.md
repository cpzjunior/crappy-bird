| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Career and shop

The career tells the story of a city pigeon who rises from the park fountain to the moon.
The shop turns every flight into coins and cosmetics. This chapter explains how both are
designed, and how the numbers were checked.

## Five stages, five sets of rules

Each stage changes the rules, not only the rivals, so it feels like a new level
(`StageCatalog.Get`):

| Stage | Rules | Course |
|---|---|---|
| City Park | slow (230), wide openings (240), **unlimited bombs**, aim guide | 6000 units (300 m) |
| Downtown | faster (250), openings of 225, belly of 5; **rush hour** in some duels | 7000 units |
| Beach | 265, openings of 215, **sea wind**, seagulls (hawks) | 8000 units |
| Stormy Night | 280, openings of 210, belly of 4, **darkness**, strong wind, hawks | 8500 units |
| Moon Base | **low gravity** (floaty flaps, slow bombs); meteors or the dark side | 9000 units |

The park is the tutorial: endless bombs and the aim guide let a new player learn the drop lag
without pressure. From downtown on, the belly makes every bomb a decision.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093558.png" alt="Career screen"><br><sub>Career screen</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093754.png" alt="Stormy Night: darkness and wind"><br><sub>Stormy Night: darkness and wind</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093826.png" alt="Moon Base: low gravity"><br><sub>Moon Base: low gravity</sub></td>
</tr>
</table>

## Duels against a ghost

A career duel is a `Flight` with two birds on the same seeded course. Both fly at the same
forward speed, so they are always side by side; the rival is drawn as a translucent
**ghost** and never collides with the player. Targets are shared: whoever hits first takes
the points. The duel ends when both birds crashed or crossed the finish line. The winner is
the higher score; on a tie, the longer distance; on a perfect tie, the player.

If the player crashes, the camera follows the rival at triple speed (Enter skips to the
end). The result is the same either way: the simulation does not care how fast it runs.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093615.png" alt="Rival introduction"><br><sub>Rival introduction</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093618.png" alt="Duel against the rival's ghost"><br><sub>Duel against the rival's ghost</sub></td>
</tr>
</table>

## Bracket

Eight pigeons, single elimination: quarterfinal, semifinal, final. The player is seeded
first, so the weakest rival comes first and the champion only in the final. Duels between
two CPUs are decided by rating without being simulated. Everything random comes from the
bracket's seed: a save stores only stage, seed and duels won, and `Bracket.Restore`
rebuilds the rest.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093607.png" alt="City Park bracket"><br><sub>City Park bracket</sub></td>
</tr>
</table>

## Reputation and ranks

Reputation only grows, so a player stuck on a stage can still progress by replaying earlier
ones. `Reputation.ForDuel` gives, times the stage multiplier (park 1, downtown 2, beach 3,
stormy night 5, moon 8):

| Item | Reputation |
|---|---|
| Win in the quarterfinal / semifinal / final | 10 / 15 / 20 |
| Sharpshooter (at least 3 hits and 75% of bombs on target) | 5 |
| Title (winning the final) | 25 |
| Loss (people saw you fly) | 2 |

Stages open at 0, 60, 180, 400 and 700 reputation; the Moon Base also needs an invitation:
the Stormy Night title. Winning the park once gives 70 to 85 reputation, enough for
downtown. Ranks: Fledgling, Park Regular (50), Rooftop Rebel (150), Sky Ace (350), Master
Bomber (700) and Legend (1200).

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093853.png" alt="Completed career (Legend rank)"><br><sub>Completed career (Legend rank)</sub></td>
</tr>
</table>

## Story as data

The story lives in the translation files, in five languages: `chapter.{Stage}.title/text`
(shown once, with a typewriter effect), `epilogue.{Stage}` (on the trophy screen),
`persona.*`, `line.*` and `boss.*`.

Ordinary rivals have one of four personas, each bending the CPU profile and choosing what
the rival says (four lines per moment, never the same line twice in a row):

| Persona | Flies like this |
|---|---|
| Careful flyer | Bigger safety margin, fewer bombs |
| Daredevil | Flies low in every opening to bomb sooner |
| Sniper | Narrow aim window: few bombs, almost all perfect |
| Glutton | Goes out of its way for every crumb |

Each stage ends with a named champion with fixed lines, because they carry the plot: Old
Gus, Don Pidgeone, Sandy Shades, Nightwing and Commander Coo.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093603.png" alt="Chapter 1: King of the Fountain"><br><sub>Chapter 1: King of the Fountain</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093658.png" alt="Chapter 2: The Rooftop League"><br><sub>Chapter 2: The Rooftop League</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093720.png" alt="Chapter 3: Summer on the Boardwalk"><br><sub>Chapter 3: Summer on the Boardwalk</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093743.png" alt="Chapter 4: The Midnight Run"><br><sub>Chapter 4: The Midnight Run</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093816.png" alt="Chapter 5: Gravity Is Optional"><br><sub>Chapter 5: Gravity Is Optional</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093655.png" alt="City Park champion"><br><sub>City Park champion</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093717.png" alt="Downtown champion"><br><sub>Downtown champion</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093739.png" alt="Beach champion"><br><sub>Beach champion</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093807.png" alt="Stormy Night champion"><br><sub>Stormy Night champion</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093846.png" alt="Moon Base champion"><br><sub>Moon Base champion</sub></td>
</tr>
</table>

## The coin economy

Every flight pays `score / 10` coins, plus 20 for a duel victory (`Coins.ForFlight`). One rule
for every mode keeps the economy easy to reason about. The shop sells 27 items on five
shelves (5 more are free basics), for **12,500 coins** in total.

The target was "a steady player buys the whole shop in a few hours". The numbers:

- a steady player (the `Challenger` CPU) earns **60 to 95 coins per flight** in career duels
  and 8000-unit free flights;
- a flight lasts about 30 seconds, plus about 15 seconds of menus;
- 12,500 / 75 ≈ 167 flights × 45 s ≈ **2 hours**, more for a beginner.

`ShopTests.The_whole_shop_can_be_bought_in_a_few_hours` repeats this calculation with
simulated flights and fails if a price change pushes it outside 1 to 4 hours. Resetting the
career never takes coins or items away: they are saved in a separate file.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093434.png" alt="Shop: glasses"><br><sub>Shop: glasses</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093450.png" alt="Shop: feathers"><br><sub>Shop: feathers</sub></td>
</tr>
</table>

## Balance by simulation

The difficulty was validated by simulation (`Simulation.Run`). Each reference CPU flew 18
duels per stage (6 seeds × the weakest rival, a middle one and the champion):

| Stage | Rookie wins | Challenger wins | Master wins |
|---|---|---|---|
| City Park | 12/18 | 16/18 | 18/18 |
| Downtown | 2/18 | 9/18 | 13/18 |
| Beach | 3/18 | 7/18 | 13/18 |
| Stormy Night | 5/18 | 10/18 | 14/18 |
| Moon Base | 3/18 | 6/18 | 14/18 |

The park is beatable by a beginner; from downtown on, a steady player wins about half of the
duels, and the moon needs precision. The CPU does not see the darkness of the stormy night,
and its belly of four limits everyone, which is why that stage scores close to the beach.
The values are a reasonable start: real playtests should fine-tune them.

Solo flights on a standard 8000-unit course (30 flights each): the Rookie finishes all and
scores 560 on average with 47% accuracy, the Challenger 937 with 75%, the Master 1254 with
93%. With hawks, chaos or low gravity, the Master still finishes 27 to 30 of 30.

## Debug mode

Debug builds (the default of `dotnet run`) enable **F9** (win) and **F10** (lose). They end
the flight through the normal events, so bracket, reputation, coins and trophy behave as in
a real flight. Release builds exclude them (`GameInfo.IsDebugBuild`).

Next: [5. Audio](../05-audio/README.md)
