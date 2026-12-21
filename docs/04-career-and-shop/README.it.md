| 🇺🇸 [en](README.md) | 🇪🇸 [es](README.es.md) | 🇮🇹 [it](README.it.md) | 🇧🇷 [pt-BR](README.pt-BR.md) | 🤖 [ai](README.ai.md) |
|---|---|---|---|---|

# 4. Carriera e negozio

La carriera racconta la storia di un piccione di città che dalla fontana del parco arriva
fino alla luna. Il negozio trasforma ogni volo in monete e oggetti estetici. Questo capitolo
spiega come sono stati progettati entrambi e come sono stati verificati i numeri.

## Cinque tappe, cinque insiemi di regole

Ogni tappa cambia le regole, non solo i rivali, così sembra un livello nuovo
(`StageCatalog.Get`):

| Tappa | Regole | Percorso |
|---|---|---|
| Parco cittadino | lento (230), passaggi larghi (240), **bombe illimitate**, guida di mira | 6000 unità (300 m) |
| Centro città | più veloce (250), passaggi da 225, pancia da 5; **ora di punta** in alcuni duelli | 7000 unità |
| Spiaggia | 265, passaggi da 215, **vento di mare**, gabbiani (falchi) | 8000 unità |
| Notte di tempesta | 280, passaggi da 210, pancia da 4, **buio**, vento forte, falchi | 8500 unità |
| Base lunare | **gravità bassa** (battiti leggeri, bombe lente); meteore o il lato oscuro | 9000 unità |

Il parco è il tutorial: bombe infinite e guida di mira permettono a un nuovo giocatore di
imparare il ritardo della caduta senza pressione. Dal centro in poi, la pancia rende ogni
bomba una decisione.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093558.png" alt="Schermata della carriera"><br><sub>Schermata della carriera</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093754.png" alt="Notte di tempesta: buio e vento"><br><sub>Notte di tempesta: buio e vento</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093826.png" alt="Base lunare: gravità bassa"><br><sub>Base lunare: gravità bassa</sub></td>
</tr>
</table>

## Duelli contro un fantasma

Un duello della carriera è un `Flight` con due uccelli sullo stesso percorso con seme.
Entrambi volano alla stessa velocità in avanti, quindi sono sempre affiancati; il rivale è
disegnato come un **fantasma** traslucido e non si scontra mai con il giocatore. I bersagli
sono condivisi: chi colpisce per primo prende i punti. Il duello finisce quando entrambi gli
uccelli si sono schiantati o hanno tagliato il traguardo. Vince il punteggio più alto; in
caso di parità, la distanza maggiore; in caso di parità perfetta, il giocatore.

Se il giocatore si schianta, la telecamera segue il rivale a velocità tripla (Invio salta
alla fine). Il risultato è lo stesso in entrambi i casi: alla simulazione non importa quanto
velocemente gira.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093615.png" alt="Presentazione del rivale"><br><sub>Presentazione del rivale</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093618.png" alt="Duello contro il fantasma del rivale"><br><sub>Duello contro il fantasma del rivale</sub></td>
</tr>
</table>

## Tabellone

Otto piccioni, eliminazione diretta: quarti di finale, semifinale e finale. Il giocatore è la
prima testa di serie, quindi il rivale più debole arriva per primo e il campione solo in
finale. I duelli tra due CPU sono decisi dal punteggio di forza, senza simularli. Tutto ciò
che è casuale viene dal seme del tabellone: il salvataggio conserva solo tappa, seme e duelli
vinti, e `Bracket.Restore` ricostruisce il resto.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093607.png" alt="Tabellone del Parco cittadino"><br><sub>Tabellone del Parco cittadino</sub></td>
</tr>
</table>

## Reputazione e gradi

La reputazione cresce soltanto, quindi un giocatore bloccato in una tappa può comunque
avanzare rigiocando quelle precedenti. `Reputation.ForDuel` assegna, moltiplicato per il
moltiplicatore della tappa (parco 1, centro 2, spiaggia 3, notte di tempesta 5, luna 8):

| Voce | Reputazione |
|---|---|
| Vittoria ai quarti / in semifinale / in finale | 10 / 15 / 20 |
| Mira infallibile (almeno 3 colpi e il 75% delle bombe a segno) | 5 |
| Titolo (vincere la finale) | 25 |
| Sconfitta (la gente ti ha visto volare) | 2 |

Le tappe si aprono con 0, 60, 180, 400 e 700 di reputazione; la Base lunare richiede anche un
invito: il titolo della Notte di tempesta. Vincere il parco una volta dà da 70 a 85 di
reputazione, abbastanza per il centro. Gradi: Pulcino, Habitué del parco (50), Ribelle dei
tetti (150), Asso del cielo (350), Maestro bombardiere (700) e Leggenda (1200).

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093853.png" alt="Carriera completata (grado Leggenda)"><br><sub>Carriera completata (grado Leggenda)</sub></td>
</tr>
</table>

## La storia come dati

La storia vive nei file di traduzione, in cinque lingue: `chapter.{Tappa}.title/text`
(mostrato una volta, con effetto macchina da scrivere), `epilogue.{Tappa}` (nella schermata
del trofeo), `persona.*`, `line.*` e `boss.*`.

I rivali comuni hanno una di quattro persone, che piegano il profilo della CPU e scelgono
cosa dice il rivale (quattro battute per momento, mai la stessa due volte di fila):

| Persona | Vola così |
|---|---|
| Volo prudente | Margine di sicurezza maggiore, meno bombe |
| Spericolato | Vola basso in ogni passaggio per bombardare prima |
| Cecchino | Finestra di mira stretta: poche bombe, quasi tutte perfette |
| Goloso | Fa qualsiasi deviazione per una briciola |

Ogni tappa finisce con un campione con nome e battute fisse, perché portano avanti la trama:
il Vecchio Gus, Don Pidgeone, Sandy Shades, Nightwing e il Comandante Coo.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093603.png" alt="Capitolo 1: Il re della fontana"><br><sub>Capitolo 1: Il re della fontana</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093658.png" alt="Capitolo 2: La Lega dei Tetti"><br><sub>Capitolo 2: La Lega dei Tetti</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093720.png" alt="Capitolo 3: Estate sul lungomare"><br><sub>Capitolo 3: Estate sul lungomare</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093743.png" alt="Capitolo 4: La Corsa di Mezzanotte"><br><sub>Capitolo 4: La Corsa di Mezzanotte</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093816.png" alt="Capitolo 5: La gravità è facoltativa"><br><sub>Capitolo 5: La gravità è facoltativa</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093655.png" alt="Campione: Parco cittadino"><br><sub>Campione: Parco cittadino</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093717.png" alt="Campione: Centro città"><br><sub>Campione: Centro città</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093739.png" alt="Campione: Spiaggia"><br><sub>Campione: Spiaggia</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093807.png" alt="Campione: Notte di tempesta"><br><sub>Campione: Notte di tempesta</sub></td>
</tr>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093846.png" alt="Campione: Base lunare"><br><sub>Campione: Base lunare</sub></td>
</tr>
</table>

## L'economia delle monete

Ogni volo paga `punti / 10` monete, più 20 per la vittoria in un duello (`Coins.ForFlight`).
Una sola regola per tutte le modalità rende l'economia facile da capire. Il negozio vende 27
oggetti in cinque reparti (più 5 base gratuiti), per **12.500 monete** in totale.

L'obiettivo era "un giocatore costante compra tutto il negozio in poche ore". I numeri:

- un giocatore costante (la CPU `Challenger`) guadagna **da 60 a 95 monete per volo** nei
  duelli della carriera e nei voli liberi da 8000 unità;
- un volo dura circa 30 secondi, più circa 15 secondi di menu;
- 12.500 / 75 ≈ 167 voli × 45 s ≈ **2 ore**, di più per un principiante.

`ShopTests.The_whole_shop_can_be_bought_in_a_few_hours` ripete questo calcolo con voli
simulati e fallisce se un cambio di prezzi lo porta fuori dall'intervallo da 1 a 4 ore.
Azzerare la carriera non toglie mai monete né oggetti: sono salvati in un file separato.

<table>
<tr>
<td align="center"><img src="../media/images/screenshot-20261221-093434.png" alt="Negozio: occhiali"><br><sub>Negozio: occhiali</sub></td>
<td align="center"><img src="../media/images/screenshot-20261221-093450.png" alt="Negozio: piume"><br><sub>Negozio: piume</sub></td>
</tr>
</table>

## Bilanciamento per simulazione

La difficoltà è stata convalidata per simulazione (`Simulation.Run`). Ogni CPU di
riferimento ha volato 18 duelli per tappa (6 semi × il rivale più debole, uno intermedio e il
campione):

| Tappa | Vittorie di Rookie | Vittorie di Challenger | Vittorie di Master |
|---|---|---|---|
| Parco cittadino | 12/18 | 16/18 | 18/18 |
| Centro città | 2/18 | 9/18 | 13/18 |
| Spiaggia | 3/18 | 7/18 | 13/18 |
| Notte di tempesta | 5/18 | 10/18 | 14/18 |
| Base lunare | 3/18 | 6/18 | 14/18 |

Il parco è alla portata di un principiante; dal centro in poi, un giocatore costante vince
circa metà dei duelli, e la luna richiede precisione. La CPU non vede il buio della notte di
tempesta, e la pancia da quattro limita tutti, ed è per questo che quella tappa resta vicina
alla spiaggia. I valori sono un buon punto di partenza: le prove di gioco reali dovranno
rifinirli.

Voli in solitaria su un percorso standard da 8000 unità (30 voli ciascuno): Rookie li finisce
tutti con 560 punti di media e il 47% di precisione, Challenger 937 con il 75%, Master 1254
con il 93%. Con falchi, caos o gravità bassa, Master ne finisce ancora da 27 a 30 su 30.

## Modalità debug

Le build Debug (il predefinito di `dotnet run`) attivano **F9** (vinci) e **F10** (perdi).
Chiudono il volo attraverso gli eventi normali, quindi tabellone, reputazione, monete e
trofeo si comportano come in un volo vero. Le build Release le escludono
(`GameInfo.IsDebugBuild`).

Avanti: [5. Audio](../05-audio/README.it.md)
