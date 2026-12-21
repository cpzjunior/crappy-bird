| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 2. Fisica del volo

Questo capitolo segue **un frame** di un volo, dalla tastiera allo schermo, e spiega la fisica
lungo la strada: battiti d'ali e gravità, bombe con resistenza dell'aria, la previsione dietro
la guida di mira, le collisioni e il percorso che si costruisce davanti agli uccelli.

## La vita di un frame

```mermaid
sequenceDiagram
    participant Game as CrappyBirdGame
    participant Scene as FlightScene
    participant Ctrl as Controlli
    participant Flight
    participant Bus as EventBus
    Game->>Scene: Update(1/60 s)
    Scene->>Ctrl: GetCommand (giocatore e rivale)
    Ctrl-->>Scene: BirdCommand (ali? bomba?)
    Scene->>Flight: Update(dt, comandi)
    Flight->>Bus: BirdFlapped, BombDropped, TargetHit, BirdCrashed...
    Bus-->>Scene: suoni, testi fluttuanti, schizzi, scosse
    Game->>Scene: Draw
```

- `CrappyBirdGame` usa un **passo temporale fisso** di 1/60 s (`IsFixedTimeStep = true`),
  quindi ogni ripetizione di un percorso è identica, e `FlightScene` non accetta mai un passo
  più lungo di 1/30 s.
- `InputState` conserva lo stato attuale e quello precedente di ogni dispositivo: un tasto
  conta come "premuto" solo nel frame in cui scende. Tenere premuto Spazio non sbatte le ali
  di continuo; ogni battito è una decisione.
- I controlli non muovono mai un uccello. Restituiscono un `BirdCommand` (`Flap`, `Drop`), e
  `Flight` decide cosa è permesso (una bomba richiede munizioni e una breve attesa).

## Battiti d'ali e gravità

L'uccello vola sempre in avanti alla velocità del volo; il giocatore controlla solo l'asse
verticale. `Bird.Step` usa l'integrazione di **Eulero semi-implicito**: prima cambia la
velocità, poi la posizione avanza con la velocità nuova.

```csharp
if (flap)
{
    velocityY = -rules.FlapSpeed;   // sostituisce la velocità invece di sommarla
}

velocityY = MathF.Min(velocityY + (rules.Gravity + gust) * dt, rules.MaxFallSpeed);
Position += new Vector2(forwardSpeed, velocityY) * dt;
```

Un battito d'ali **sostituisce** la velocità verticale (come in Flappy Bird): si sente uguale
sia che l'uccello salisse sia che cadesse, quindi il tempismo si può imparare. Con le regole
predefinite, un battito alza l'uccello di `v² / (2g) = 470² / (2 · 1500) ≈ 74` unità prima
che ricominci a cadere.

La velocità terminale (`MaxFallSpeed`) mantiene controllabile una lunga caduta, e il soffitto
è morbido: sbattere le ali in cima allo schermo non fa nulla, ma non uccide mai.

### Accelerazione

Nel volo libero la velocità può crescere col tempo: `v = v0 + a · t`
(`FlightRules.SpeedAtTime`). Il generatore del percorso lavora con le distanze, non con i
tempi, quindi usa l'equazione di Torricelli per sapere a che velocità gli uccelli arriveranno
a una porta: `v = √(v0² + 2 · a · d)` (`SpeedAtDistance`). Ricavare `t` da
`d = v0 · t + a · t² / 2` dà `TimeToReach`, usato per posizionare i falchi.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093523.png" alt="Conto alla rovescia con l'aiuto dei comandi"><br><sub>Conto alla rovescia con l'aiuto dei comandi</sub></td>
</tr>
</table>

## Bombe: cadere con la resistenza dell'aria

La bomba lascia l'uccello con la sua velocità in avanti e una piccola spinta verso il basso.
La gravità la tira giù mentre la **resistenza** porta la sua velocità orizzontale verso la
velocità del vento:

```csharp
velocityX = wind + (velocity.X - wind) * MathF.Exp(-rules.BombDrag * dt);
velocityY = MathF.Min(velocity.Y + rules.BombGravity * dt, Bomb.MaxFallSpeed);
```

`exp(-resistenza · dt)` è un **decadimento esponenziale**: il risultato non dipende dalla
dimensione del passo. Con le regole predefinite, sganciando da Y = 300 a 260 unità/s: la
caduta dura circa 0,6 s, l'uccello avanza di 160 unità in quel tempo e la bomba solo di circa
112. La bomba cade **circa 50 unità dietro l'uccello**: per colpire un bersaglio, sgancia un
po' prima di passarci sopra. Quel piccolo ritardo è tutta l'abilità del bombardamento.

### Previsione e guida di mira

`BombPath.Predict` esegue **la stessa** funzione `Bomb.Step` in anticipo, con lo stesso passo,
finché la bomba non tocca il suolo o una porta. Poiché il codice è condiviso, la previsione è
esattamente ciò che accadrà (lo verifica il test
`The_prediction_is_exactly_what_a_real_bomb_does`). La usano due clienti:

- la **guida di mira** del parco e del volo libero, un segno a terra dove cadrebbe una bomba
  sganciata adesso;
- la **CPU**, che sgancia una bomba quando il punto previsto (più il suo errore di mira)
  cade su un bersaglio, tenendo conto di dove il bersaglio avrà camminato nel frattempo.

## Colpi, voti e combo

Una bomba che entra nella scatola di un bersaglio lo colpisce. `Scoring.Grade` misura la
distanza dal centro come frazione di metà della larghezza del bersaglio, così un'auto e una
persona sono ugualmente giuste:

| Distanza dal centro | Voto | Punti |
|---|---|---|
| fino al 30% | Perfetto | base × 2 |
| fino al 65% | Bene | base × 1,5 |
| fino al bordo | Colpito | base |

I colpi consecutivi moltiplicano i punti per 1, 2, 3, 4 e poi 5. Una bomba che cade a terra o
su una porta azzera la combo. Punti base: persona 25, auto 15, statua 10, VIP 60 (raro). Il
punteggio totale è **un punto per metro** (20 unità), più le bombe, più 5 per briciola.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093541.png" alt="Nuovo record e statistiche del volo"><br><sub>Nuovo record e statistiche del volo</sub></td>
</tr>
</table>

## Collisioni

- **Suolo:** l'uccello si schianta quando il suo cerchio tocca `GroundY`.
- **Porte:** un cerchio contro due rettangoli. Il test porta il centro del cerchio dentro il
  rettangolo e confronta la distanza da quel punto più vicino con il raggio.
- **Falchi:** cerchio contro cerchio, con l'80% del raggio del falco: una piuma che sfiora la
  punta di un'ala non dovrebbe chiudere la partita.
- **Briciole:** cerchio contro cerchio; una briciola dà 5 punti e una bomba, se nella pancia
  c'è posto.

Qui non servono sotto-passi di fisica (Air Hockey Pro ne usava quattro): l'uccello più veloce
avanza di circa 7 unità per passo e il suo raggio è 17, e una bomba avanza al massimo di 16
unità per passo verso bersagli alti almeno 42 unità. Niente può attraversare niente.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093538.png" alt="Schianto contro un pilastro"><br><sub>Schianto contro un pilastro</sub></td>
</tr>
</table>

## Un percorso che si costruisce da solo

`Course` genera porte, bersagli, briciole e falchi **un po' davanti** agli uccelli e li
dimentica **un po' dietro**, quindi un volo infinito usa memoria costante. Ogni scelta casuale
viene da un unico `Random` con seme, in un ordine fisso: lo stesso seme costruisce sempre lo
stesso percorso, ed è così che i due uccelli di un duello incontrano esattamente gli stessi
ostacoli.

Il generatore non mette mai una porta fuori portata. L'altezza del passaggio successivo può
cambiare al massimo di quanto un uccello riesce a salire nel tempo tra le due porte:

```text
SustainedClimbSpeed = FlapSpeed - Gravity × 0,2 s / 2 = 470 - 150 = 320 unità/s
MaxHeightChange     = min(GapSize, SustainedClimbSpeed × secondi × 0,45)
```

Lo 0,45 è un margine di sicurezza per i riflessi umani. I bersagli ricevono corsie solo su
terreno aperto, mai sotto un pilastro, e ci camminano avanti e indietro.

### Falchi e vento: funzioni del tempo

La posizione di un falco è una funzione pura del tempo di volo: `x = spawnX - velocità · t`.
Il generatore sceglie `spawnX = meetX + velocità · TimeToReach(meetX)`, così il falco
attraversa un punto prima della metà del tratto esattamente quando arrivano gli uccelli,
lasciando il tempo di rimettersi in linea per la porta successiva. Il vento è il prodotto di
due onde sinusoidali; spinge le bombe di lato e le sue raffiche alzano o abbassano gli
uccelli. Essendo funzioni del tempo, entrambi sono identici in ogni ripetizione, e la CPU può
chiedere dove *sarà* un falco.

## Eventi e reazioni

| Evento | Reazione in `FlightScene` |
|---|---|
| `FlightStarted` | "VIA!" e il segnale di partenza |
| `BirdFlapped` | Un "fuip" morbido (solo del giocatore) |
| `BombDropped` / `BellyEmpty` | Un fischio che scende / un ronzio grave e la pancia che lampeggia |
| `TargetHit` | Splat, testo fluttuante "+60 PERFETTO x3", impulso sul punteggio |
| `BombMissed` | Uno schizzo a terra; "Combo persa" se ce n'era una |
| `CrumbEaten` | Un blip croccante e "+5 +1 bomba" |
| `BirdCrashed` | Rumore di schianto, scossa, la causa; in un duello la telecamera segue il rivale |
| `FlightOver` | Monete e record vengono salvati; arriva la schermata dei risultati |

Il buio è disegnato da `FlightEffects.DrawDarkness`: SpriteBatch non ha maschere, quindi la
zona scura è disegnata a fasce orizzontali che lasciano un cerchio di luce attorno al
giocatore.

Avanti: [3. Ricette](../03-how-to/README.it.md)
