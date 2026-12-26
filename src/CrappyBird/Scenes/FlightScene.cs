using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using CrappyBird.Audio;
using CrappyBird.Core;
using CrappyBird.Core.Controllers;
using CrappyBird.Core.Events;
using CrappyBird.Core.Shop;
using CrappyBird.Input;
using CrappyBird.Rendering;
using CrappyBird.Settings;
using CrappyBird.UI;

namespace CrappyBird.Scenes;

/// <summary>
/// Hosts one <see cref="Flight"/>: feeds it controller commands, listens to its events for
/// sound and visual feedback, and draws it. The game rules live in Core, not here.
/// </summary>
public sealed class FlightScene : Scene
{
    private const float MaxDeltaSeconds = 1f / 30f;
    private const float StepSeconds = 1f / 60f;
    private const float OverDelaySeconds = 1.6f;
    private const int FastForwardSteps = 3;
    private const float LightRadius = 200f;
    private const float RivalAlpha = 0.55f;
    private const float NameTagSeconds = 4f;

    /// <summary>After a crash, taps are ignored this long: they were meant as flaps, not as "skip".</summary>
    private const float IgnoreTapsSeconds = 1f;

    private readonly FlightSetup _setup;
    private readonly EventBus _events = new();
    private readonly Flight _flight;
    private readonly CpuController? _rival;
    private readonly BirdCommand[] _commands;
    private readonly Menu _pauseMenu;
    private readonly List<IDisposable> _subscriptions = new();
    private readonly FlightEffects _effects = new();
    private readonly FlightCamera _camera = new();
    private readonly FlightHud _hud;

    private IBirdController _player = null!;
    private bool _paused;
    private float _time;
    private float _overElapsed;
    private float _spectatingSeconds;
    private int _lastCountdownBeep = -1;
    private FlightReward? _reward;

    /// <summary>Creates the flight described by the setup.</summary>
    /// <param name="services">Shared game services.</param>
    /// <param name="setup">Rules, scenery, rival and what happens afterwards.</param>
    public FlightScene(GameServices services, FlightSetup setup)
        : base(services)
    {
        _setup = setup;
        var flyers = setup.Rival is null ? 1 : 2;
        _flight = new Flight(setup.Rules, setup.Scenery, setup.Seed, flyers, _events);
        _commands = new BirdCommand[flyers];
        if (setup.Rival is { } rival)
        {
            _rival = new CpuController(rival.Style, new Random());
        }

        var best = setup.IsFreeFlight ? services.Records.BestOf(setup.Scenery) : 0;
        _hud = new FlightHud(services, setup, best);

        _pauseMenu = new Menu { Top = 320f, OnBack = Resume }
            .Add(new ButtonItem(() => Text.Get("pause.resume"), Resume))
            .Add(new ButtonItem(() => Text.Get("pause.options"), () => Services.Scenes.Switch(new OptionsScene(Services, this))))
            .Add(new ButtonItem(() => Text.Get("pause.quit"), () => Services.Scenes.Switch(new MainMenuScene(Services))));
    }

    /// <inheritdoc />
    public override bool PlaysMenuMusic => _paused;

    /// <summary>True while the player watches the rival finish after crashing.</summary>
    private bool Spectating => _flight.Phase == FlightPhase.Flying && !_flight.Player.IsFlying && _flight.Flyers.Count > 1;

    /// <inheritdoc />
    public override void Enter()
    {
        // Re-read on every entry: the player may have changed controls in pause → options.
        _player = BirdControllerFactory.Create(Services.Settings.Control, Input);

        _subscriptions.Add(_events.Subscribe<FlightStarted>(_ => Services.Audio.Play(SoundCue.Go)));
        _subscriptions.Add(_events.Subscribe<BirdFlapped>(flap =>
        {
            if (flap.FlyerIndex == 0)
            {
                Services.Audio.Play(SoundCue.Flap, pitch: 0.15f - 0.3f * (float)Random.Shared.NextDouble());
            }
        }));
        _subscriptions.Add(_events.Subscribe<BombDropped>(drop => Services.Audio.Play(SoundCue.Drop, volume: VolumeFor(drop.FlyerIndex))));
        _subscriptions.Add(_events.Subscribe<BellyEmpty>(empty =>
        {
            if (empty.FlyerIndex == 0)
            {
                Services.Audio.Play(SoundCue.Empty);
                _hud.FlashBelly();
            }
        }));
        _subscriptions.Add(_events.Subscribe<TargetHit>(OnTargetHit));
        _subscriptions.Add(_events.Subscribe<BombMissed>(OnBombMissed));
        _subscriptions.Add(_events.Subscribe<CrumbEaten>(OnCrumbEaten));
        _subscriptions.Add(_events.Subscribe<BirdCrashed>(OnBirdCrashed));
        _subscriptions.Add(_events.Subscribe<BirdFinished>(finished =>
        {
            if (finished.FlyerIndex == 0)
            {
                Services.Audio.Play(SoundCue.Finish);
            }
        }));
        _subscriptions.Add(_events.Subscribe<FlightOver>(OnFlightOver));
    }

    /// <inheritdoc />
    public override void Exit()
    {
        foreach (var subscription in _subscriptions)
        {
            subscription.Dispose();
        }

        _subscriptions.Clear();
        Services.SetMouseVisible(true);
    }

    /// <inheritdoc />
    public override void Update(float deltaSeconds)
    {
        var dt = MathF.Min(deltaSeconds, MaxDeltaSeconds);
        Services.SetMouseVisible(_paused || Services.Settings.Control != ControlScheme.Mouse);

        if (_paused)
        {
            _pauseMenu.Update(Input, Services.Audio);
            return;
        }

        if (Input.Pause || PauseButtonTapped())
        {
            Pause();
            if (_paused)
            {
                return;
            }
        }

        if (GameInfo.IsDebugBuild && _flight.Phase != FlightPhase.Over && (Input.DebugForceWin || Input.DebugForceLoss))
        {
            _flight.ForceEnd(Input.DebugForceWin);
        }

        if (Spectating)
        {
            _spectatingSeconds += dt;
            var tapsCount = !Input.UsingTouch || _spectatingSeconds > IgnoreTapsSeconds;
            if (Input.Confirm || (Input.LeftClicked && tapsCount))
            {
                SkipToEnd();
            }
        }

        // After a crash in a duel, the rest of the race runs faster: nobody wants to wait.
        var steps = Spectating ? FastForwardSteps : 1;
        for (var i = 0; i < steps; i++)
        {
            Step(dt);
        }

        _time += dt;
        BeepCountdown();
        UpdateCamera();
        var player = _flight.Player;
        _effects.Update(
            dt,
            Services.PlayerLook.Trail,
            player.IsFlying && _flight.Phase == FlightPhase.Flying ? player.Bird.Position : null,
            _setup.Scenery == Scenery.StormyNight,
            Services.Settings.VisualEffects);
        _hud.Update(dt);

        if (_flight.Phase == FlightPhase.Over && _flight.Result is { } result && _reward is { } reward)
        {
            _overElapsed += dt;
            if (_overElapsed > OverDelaySeconds)
            {
                Services.Scenes.Switch(_setup.OnFinished(result, reward));
            }
        }
    }

    /// <inheritdoc />
    public override void Draw(Renderer renderer)
    {
        _camera.Shake = _effects.ShakeOffset;
        var scenery = _setup.Scenery;

        WorldArt.DrawBackground(renderer, scenery, _camera.Left, _time);
        if (scenery == Scenery.StormyNight)
        {
            DrawRain(renderer);
        }

        foreach (var gate in _flight.Gates)
        {
            if (_camera.IsVisible(gate.Left, gate.Right))
            {
                WorldArt.DrawGate(renderer, scenery, _camera, gate, _time);
            }
        }

        WorldArt.DrawGround(renderer, scenery, _camera);
        WorldArt.DrawFinishLine(renderer, _camera, _flight.FinishX, Text.Get("flight.finish"));
        _effects.DrawSplats(renderer, _camera);

        foreach (var target in _flight.Targets)
        {
            if (_camera.IsVisible(target.X - target.Width, target.X + target.Width))
            {
                WorldArt.DrawTarget(renderer, scenery, _camera, target, _time, SplatColor(target.SplattedBy ?? 0));
            }
        }

        foreach (var crumb in _flight.Crumbs)
        {
            if (!crumb.IsEaten && _camera.IsVisible(crumb.Position.X, crumb.Position.X))
            {
                WorldArt.DrawCrumb(renderer, _camera.ToScreen(crumb.Position), _time);
            }
        }

        foreach (var hawk in _flight.Hawks)
        {
            if (_camera.IsVisible(hawk.Position.X - 30f, hawk.Position.X + 60f))
            {
                WorldArt.DrawHawk(renderer, scenery, _camera.ToScreen(hawk.Position), _time);
            }
        }

        DrawAimGuide(renderer);
        DrawBombs(renderer);
        _effects.DrawTrail(renderer, _camera, BirdArt.ColorsOf(Services.PlayerLook.Plumage, _time).Wing);
        DrawBirds(renderer);
        _effects.DrawTexts(renderer, _camera);

        if (_flight.Rules.Darkness)
        {
            var followed = Followed().Bird.Position;
            _effects.DrawDarkness(renderer, _camera.ToScreen(followed), LightRadius);
        }

        _hud.Draw(renderer, _flight, Spectating);
        DrawTouchControls(renderer);

        if (GameInfo.IsDebugBuild)
        {
            renderer.DrawText(renderer.UiFont, Text.Get("debug.hint"), new Vector2(1260f, 700f), renderer.Theme.Accent * 0.7f, TextAlign.Right, 0.45f);
        }

        if (_paused)
        {
            ScreenDrawing.Dim(renderer);
            renderer.DrawText(renderer.TitleFont, Text.Get("pause.title"), new Vector2(640f, 180f), renderer.Theme.Text, TextAlign.Center, 0.8f);
            _pauseMenu.Draw(renderer);
        }
    }

    /// <summary>Opens the pause menu, unless the flight is over or already paused.</summary>
    public void Pause()
    {
        if (_paused || _flight.Phase == FlightPhase.Over)
        {
            return;
        }

        _paused = true;
        _pauseMenu.Select(0);
        Services.Audio.Play(SoundCue.MenuBack);
    }

    /// <summary>True on the frame a finger taps the pause button.</summary>
    private bool PauseButtonTapped()
    {
        foreach (var touch in Input.Touches)
        {
            if (touch.Started && TouchLayout.IsOnPause(touch.Position))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>The pause button and, when the fingers fly the bird, the bomb button.</summary>
    private void DrawTouchControls(Renderer renderer)
    {
        var touchFlies = Services.Settings.Control == ControlScheme.Touch;
        if ((!touchFlies && !Input.UsingTouch) || _flight.Phase == FlightPhase.Over)
        {
            return;
        }

        var theme = renderer.Theme;
        renderer.FillCircle(TouchLayout.Pause, TouchLayout.PauseRadius, theme.Panel * 0.7f);
        renderer.FillRect(TouchLayout.Pause.X - 9f, TouchLayout.Pause.Y - 10f, 6f, 20f, theme.Text);
        renderer.FillRect(TouchLayout.Pause.X + 3f, TouchLayout.Pause.Y - 10f, 6f, 20f, theme.Text);

        var player = _flight.Player;
        if (!touchFlies || !player.IsFlying)
        {
            return;
        }

        // Translucent, as the city goes on behind it; fainter with nothing to drop.
        var loaded = _flight.Rules.UnlimitedAmmo || player.Ammo > 0;
        renderer.FillCircle(TouchLayout.Bomb, TouchLayout.BombRadius, Color.White * (loaded ? 0.35f : 0.12f));
        renderer.FillCircle(TouchLayout.Bomb, TouchLayout.BombRadius - 5f, Color.Black * (loaded ? 0.4f : 0.2f));

        // A drop, much larger than the real bombs, in the color of the player's own.
        var color = BirdArt.BombColors(Services.PlayerLook.Bomb, _time).Main * (loaded ? 1f : 0.35f);
        for (var i = 0; i < 4; i++)
        {
            renderer.FillCircle(TouchLayout.Bomb + new Vector2(0f, 10f - i * 11f), 22f - i * 5.5f, color);
        }
    }

    /// <summary>Asks every controller for a command and advances the simulation by one step.</summary>
    private void Step(float dt)
    {
        _commands[0] = _player.GetCommand(_flight, 0, dt);
        if (_rival is not null)
        {
            _commands[1] = _rival.GetCommand(_flight, 1, dt);
        }

        _flight.Update(dt, _commands);
    }

    /// <summary>
    /// Runs the rest of the race at once, after the player crashed and chose not to watch.
    /// The result is the same as watching: the simulation does not care how fast it runs.
    /// </summary>
    private void SkipToEnd()
    {
        // A duel lasts well under two minutes; the limit only guards against an endless loop.
        for (var i = 0; i < 60 * 180 && _flight.Phase != FlightPhase.Over; i++)
        {
            Step(StepSeconds);
        }
    }

    /// <summary>The bird the camera follows: the player, or the rival while spectating.</summary>
    private Flyer Followed() => Spectating ? _flight.Flyers[1] : _flight.Player;

    /// <summary>Keeps the followed bird at its place on the screen.</summary>
    private void UpdateCamera() => _camera.Follow(Followed().Bird.Position.X);

    /// <summary>A beep at 3, 2 and 1 during the countdown.</summary>
    private void BeepCountdown()
    {
        if (_flight.Phase != FlightPhase.Countdown)
        {
            return;
        }

        var remaining = (int)MathF.Ceiling(Flight.CountdownSeconds - _flight.PhaseElapsed);
        if (remaining != _lastCountdownBeep && remaining is >= 1 and <= 3)
        {
            _lastCountdownBeep = remaining;
            Services.Audio.Play(SoundCue.Countdown);
        }
    }

    /// <summary>Splat sound, a floating text with the points and the splat color.</summary>
    private void OnTargetHit(TargetHit hit)
    {
        var player = hit.FlyerIndex == 0;
        Services.Audio.Play(SoundCue.Splat, volume: VolumeFor(hit.FlyerIndex));
        if (hit.Grade == BombGrade.Perfect && player)
        {
            Services.Audio.Play(SoundCue.Perfect);
        }

        var grade = hit.Grade switch
        {
            BombGrade.Perfect => Text.Get("hit.perfect"),
            BombGrade.Good => Text.Get("hit.good"),
            _ => Text.Get("hit.hit"),
        };
        var combo = hit.ComboMultiplier > 1 ? $" x{hit.ComboMultiplier}" : string.Empty;
        var color = player ? (hit.Grade == BombGrade.Perfect ? Services.Renderer.Theme.Accent : Color.White) : Services.Renderer.Theme.Rival;
        _effects.AddText(hit.Position, $"+{hit.Points} {grade}{combo}", color, player ? 0.75f : 0.55f);
        if (hit.Kind == TargetKind.Vip && player)
        {
            _effects.AddText(hit.Position - new System.Numerics.Vector2(0f, 30f), Text.Get("hit.vip"), Services.Renderer.Theme.Accent, 0.8f);
        }

        _hud.Pulse(hit.FlyerIndex);
    }

    /// <summary>A soft splat on the ground; losing a combo is announced.</summary>
    private void OnBombMissed(BombMissed miss)
    {
        Services.Audio.Play(SoundCue.Miss, volume: VolumeFor(miss.FlyerIndex) * 0.8f);
        _effects.AddSplat(miss.Position, SplatColor(miss.FlyerIndex));
        if (miss.FlyerIndex == 0 && miss.LostCombo >= 2)
        {
            _effects.AddText(miss.Position, Text.Get("hit.comboLost"), Services.Renderer.Theme.Bad, 0.6f);
        }
    }

    /// <summary>A crunchy blip and "+5".</summary>
    private void OnCrumbEaten(CrumbEaten crumb)
    {
        if (crumb.FlyerIndex != 0)
        {
            return;
        }

        Services.Audio.Play(SoundCue.Crumb);
        var text = _flight.Rules.UnlimitedAmmo ? $"+{Scoring.CrumbPoints}" : $"+{Scoring.CrumbPoints}  +1 {Text.Get("flight.bombShort")}";
        _effects.AddText(crumb.Position, text, new Color(255, 230, 160), 0.55f);
    }

    /// <summary>Crash sound, a big shake and a puff of feathers for the player.</summary>
    private void OnBirdCrashed(BirdCrashed crash)
    {
        Services.Audio.Play(SoundCue.Crash, volume: VolumeFor(crash.FlyerIndex));
        if (crash.FlyerIndex == 0)
        {
            _effects.Shake(12f, Services.Settings.VisualEffects);
            _effects.AddText(crash.Position, Text.Get($"crash.{crash.Cause}"), Services.Renderer.Theme.Bad, 0.8f);
        }
        else
        {
            _effects.AddText(crash.Position, Text.Get("flight.rivalCrashed"), Services.Renderer.Theme.Rival, 0.6f);
        }
    }

    /// <summary>
    /// Pays the coins, records a free flight best and saves both; the scene switches to the
    /// result a moment later.
    /// </summary>
    private void OnFlightOver(FlightOver result)
    {
        var coins = Coins.ForFlight(result.Player, result.PlayerWon);
        Services.Shop.Earn(coins);
        Services.SaveShop();

        var previousBest = Services.Records.BestOf(_setup.Scenery);
        var newRecord = false;
        if (_setup.IsFreeFlight)
        {
            newRecord = Services.Records.Submit(_setup.Scenery, result.Player.Score);
            Services.SaveRecords();
        }

        _reward = new FlightReward(coins, newRecord, previousBest);
        Services.Audio.Play(result.PlayerWon || newRecord ? SoundCue.Victory : SoundCue.Finish);
    }

    /// <summary>The rival's sounds are quieter, so the player's own actions stand out.</summary>
    private static float VolumeFor(int flyerIndex) => flyerIndex == 0 ? 1f : 0.4f;

    /// <summary>Splat color of a bird's bombs (its bomb style).</summary>
    private Color SplatColor(int flyerIndex)
    {
        var style = flyerIndex == 0 ? Services.PlayerLook.Bomb : _setup.Rival?.Look.Bomb ?? BombStyle.Classic;
        return BirdArt.BombColors(style, _time).Main;
    }

    /// <summary>Every falling bomb, in its owner's style.</summary>
    private void DrawBombs(Renderer renderer)
    {
        foreach (var bomb in _flight.Bombs)
        {
            var style = bomb.OwnerIndex == 0 ? Services.PlayerLook.Bomb : _setup.Rival?.Look.Bomb ?? BombStyle.Classic;
            var alpha = bomb.OwnerIndex == 0 ? 1f : RivalAlpha + 0.2f;
            BirdArt.DrawBomb(renderer, _camera.ToScreen(bomb.Position), style, _time, alpha);
        }
    }

    /// <summary>The rival first, as a translucent ghost with its name, then the player on top.</summary>
    private void DrawBirds(Renderer renderer)
    {
        if (_setup.Rival is { } rival && _flight.Flyers.Count > 1)
        {
            var bird = _flight.Flyers[1].Bird;
            var position = _camera.ToScreen(bird.Position);
            BirdArt.DrawBird(renderer, position, bird.Tilt, bird.SinceFlap, rival.Look, _time, RivalAlpha);

            // The name tag helps at the start; later both birds share the same X and it would
            // only cover the player's own bird.
            if (_flight.Time < NameTagSeconds)
            {
                renderer.DrawText(renderer.UiFont, rival.Name, position - new Vector2(0f, 46f), renderer.Theme.Rival * 0.8f, TextAlign.Center, 0.45f);
            }
        }

        var player = _flight.Player.Bird;
        BirdArt.DrawBird(renderer, _camera.ToScreen(player.Position), player.Tilt, player.SinceFlap, Services.PlayerLook, _time);
    }

    /// <summary>
    /// The aim guide: a marker on the ground where a bomb dropped right now would land, found
    /// by running the bomb physics ahead of time (<see cref="BombPath"/>).
    /// </summary>
    private void DrawAimGuide(Renderer renderer)
    {
        var player = _flight.Player;
        if (!_flight.Rules.AimGuide || !player.IsFlying || _flight.Phase != FlightPhase.Flying)
        {
            return;
        }

        var landing = BombPath.PredictDrop(player.Bird, _flight.Rules, _flight.WindSpeed, _flight.Gates);
        if (landing.HitsGate)
        {
            return;
        }

        var center = _camera.ToScreen(new System.Numerics.Vector2(landing.X, FlightWorld.GroundY - 4f));
        var color = renderer.Theme.Accent * 0.75f;
        renderer.FillEllipse(center, 16f, 5f, color);
        renderer.FillEllipse(center, 11f, 3f, SceneryPalette.Of(_setup.Scenery).Ground);
        renderer.FillRect(center.X - 1f, center.Y - 14f, 2f, 10f, color);
    }

    /// <summary>Slanted rain streaks falling over the stormy night.</summary>
    private void DrawRain(Renderer renderer)
    {
        var color = new Color(170, 180, 220) * 0.35f;
        for (var i = 0; i < 70; i++)
        {
            var h = WorldArt.Hash(i);
            var x = (h % 1400 - _camera.Left * 0.9f - _time * 120f) % 1400f;
            if (x < 0f)
            {
                x += 1400f;
            }

            var y = (h / 1400 % 720 + _time * 700f) % 720f;
            renderer.DrawLine(new Vector2(x, y), new Vector2(x - 6f, y + 18f), color, 1.5f);
        }
    }

    /// <summary>Leaves the pause menu.</summary>
    private void Resume() => _paused = false;
}
