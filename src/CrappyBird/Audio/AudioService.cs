using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using CrappyBird.Settings;

namespace CrappyBird.Audio;

/// <summary>Every sound effect of the game.</summary>
public enum SoundCue
{
    /// <summary>A flap of the wings.</summary>
    Flap,

    /// <summary>A bomb leaves the bird: a falling whistle.</summary>
    Drop,

    /// <summary>A bomb hits a target.</summary>
    Splat,

    /// <summary>A perfect hit (played on top of the splat).</summary>
    Perfect,

    /// <summary>A bomb lands on the ground or a gate.</summary>
    Miss,

    /// <summary>The belly is empty.</summary>
    Empty,

    /// <summary>A crumb is eaten.</summary>
    Crumb,

    /// <summary>A bird crashes.</summary>
    Crash,

    /// <summary>A countdown beep (3, 2, 1).</summary>
    Countdown,

    /// <summary>The start signal.</summary>
    Go,

    /// <summary>The finish line is crossed.</summary>
    Finish,

    /// <summary>A duel is won, or a new record is set.</summary>
    Victory,

    /// <summary>Coins are spent in the shop.</summary>
    Purchase,

    /// <summary>Menu selection moved or value changed.</summary>
    MenuMove,

    /// <summary>Menu item activated.</summary>
    MenuConfirm,

    /// <summary>Going back, or a disabled item.</summary>
    MenuBack,
}

/// <summary>
/// Plays the synthesized sound effects. Master volume goes to MonoGame's global
/// <c>SoundEffect.MasterVolume</c> (shared with the music); the effects volume is applied per sound.
/// </summary>
public sealed class AudioService : IDisposable
{
    private readonly Dictionary<SoundCue, SoundEffect> _effects = new();
    private float _sfxVolume = 1f;

    /// <summary>Synthesizes every effect. On machines without audio, the service stays silent.</summary>
    public AudioService()
    {
        try
        {
            // A flap is a short, soft "fwip": a fast falling triangle sweep.
            Add(SoundCue.Flap, ToneGenerator.Generate(620f, 300f, 0.06f, Waveform.Triangle, 0.28f));

            // The bomb whistles down in pitch, like in cartoons.
            Add(SoundCue.Drop, ToneGenerator.Generate(1300f, 700f, 0.22f, Waveform.Triangle, 0.16f));

            // Splats are noise: low "sample and hold" rates sound wet and squishy.
            Add(SoundCue.Splat, ToneGenerator.Generate(1800f, 300f, 0.14f, Waveform.Noise, 0.4f));
            Add(SoundCue.Perfect, ToneGenerator.Generate(880f, 1760f, 0.18f, Waveform.Triangle, 0.3f));
            Add(SoundCue.Miss, ToneGenerator.Generate(700f, 200f, 0.1f, Waveform.Noise, 0.22f));
            Add(SoundCue.Empty, ToneGenerator.Generate(160f, 140f, 0.12f, Waveform.Square, 0.12f));
            Add(SoundCue.Crumb, ToneGenerator.Generate(780f, 1170f, 0.07f, Waveform.Triangle, 0.3f));
            Add(SoundCue.Crash, ToneGenerator.Generate(400f, 60f, 0.45f, Waveform.Noise, 0.45f));
            Add(SoundCue.Countdown, ToneGenerator.Generate(523f, 523f, 0.12f, Waveform.Triangle, 0.3f));
            Add(SoundCue.Go, ToneGenerator.Generate(784f, 784f, 0.3f, Waveform.Triangle, 0.35f));
            Add(SoundCue.Finish, ToneGenerator.Generate(523f, 1046f, 0.35f));
            Add(SoundCue.Victory, ToneGenerator.Generate(392f, 1175f, 0.6f));
            Add(SoundCue.Purchase, ToneGenerator.Generate(988f, 1319f, 0.16f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuMove, ToneGenerator.Generate(520f, 520f, 0.03f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuConfirm, ToneGenerator.Generate(660f, 990f, 0.09f, Waveform.Triangle, 0.35f));
            Add(SoundCue.MenuBack, ToneGenerator.Generate(440f, 300f, 0.08f, Waveform.Triangle, 0.35f));
        }
        catch (Exception)
        {
            // No audio device (e.g. OpenAL missing): run silently instead of crashing.
            Dispose();
        }
    }

    /// <summary>Applies the volumes chosen in the options.</summary>
    /// <param name="settings">Current settings.</param>
    public void ApplySettings(GameSettings settings)
    {
        if (_effects.Count == 0)
        {
            return;
        }

        SoundEffect.MasterVolume = settings.MasterVolume / (float)GameSettings.MaxVolume;
        _sfxVolume = settings.SfxVolume / (float)GameSettings.MaxVolume;
    }

    /// <summary>Plays an effect.</summary>
    /// <param name="cue">Which effect.</param>
    /// <param name="pitch">-1 (one octave down) to 1 (one octave up).</param>
    /// <param name="pan">-1 (left speaker) to 1 (right speaker).</param>
    /// <param name="volume">Extra volume factor (0 to 1), e.g. quieter sounds for the rival.</param>
    public void Play(SoundCue cue, float pitch = 0f, float pan = 0f, float volume = 1f)
    {
        if (_sfxVolume <= 0f || !_effects.TryGetValue(cue, out var effect))
        {
            return;
        }

        effect.Play(_sfxVolume * Math.Clamp(volume, 0f, 1f), Math.Clamp(pitch, -1f, 1f), Math.Clamp(pan, -1f, 1f));
    }

    /// <summary>Releases the sound buffers.</summary>
    public void Dispose()
    {
        foreach (var effect in _effects.Values)
        {
            effect.Dispose();
        }

        _effects.Clear();
    }

    /// <summary>Wraps PCM bytes into a MonoGame sound.</summary>
    private void Add(SoundCue cue, byte[] pcm) =>
        _effects[cue] = new SoundEffect(pcm, ToneGenerator.SampleRate, AudioChannels.Mono);
}
