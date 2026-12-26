using System;
using Microsoft.Xna.Framework;
using CrappyBird.Audio;
using CrappyBird.Core;
using CrappyBird.Core.Career;
using CrappyBird.Core.Shop;
using CrappyBird.Input;
using CrappyBird.Localization;
using CrappyBird.Platform;
using CrappyBird.Rendering;
using CrappyBird.Settings;

namespace CrappyBird.Scenes;

/// <summary>
/// Everything a scene may use, created once in <see cref="CrappyBirdGame"/> (the composition root).
/// Scenes receive this object instead of reaching for globals, which keeps dependencies visible.
/// Methods that change settings also apply and save them, so scenes stay simple.
/// </summary>
public sealed class GameServices
{
    private readonly CrappyBirdGame _game;
    private readonly JsonFileStore<GameSettings> _settingsStore;
    private readonly JsonFileStore<CareerProgress> _careerStore;
    private readonly JsonFileStore<ShopProgress> _shopStore;
    private readonly JsonFileStore<FlightRecords> _recordsStore;

    /// <summary>Wires the services together.</summary>
    /// <param name="game">The MonoGame game (window, fullscreen, exit).</param>
    /// <param name="platform">What this system can do.</param>
    /// <param name="settings">Loaded settings.</param>
    /// <param name="settingsStore">Persists the settings.</param>
    /// <param name="career">Loaded career progress.</param>
    /// <param name="careerStore">Persists the career progress.</param>
    /// <param name="shop">Loaded coins and wardrobe.</param>
    /// <param name="shopStore">Persists the coins and wardrobe.</param>
    /// <param name="records">Loaded free flight records.</param>
    /// <param name="recordsStore">Persists the records.</param>
    /// <param name="localizer">Translations.</param>
    /// <param name="audio">Sound effects.</param>
    /// <param name="music">Menu music.</param>
    /// <param name="renderer">Drawing.</param>
    /// <param name="input">Input snapshot.</param>
    /// <param name="scenes">Scene state machine.</param>
    public GameServices(
        CrappyBirdGame game,
        IGamePlatform platform,
        GameSettings settings,
        JsonFileStore<GameSettings> settingsStore,
        CareerProgress career,
        JsonFileStore<CareerProgress> careerStore,
        ShopProgress shop,
        JsonFileStore<ShopProgress> shopStore,
        FlightRecords records,
        JsonFileStore<FlightRecords> recordsStore,
        Localizer localizer,
        AudioService audio,
        MusicService music,
        Renderer renderer,
        InputState input,
        SceneManager scenes)
    {
        _game = game;
        Platform = platform;
        _settingsStore = settingsStore;
        _careerStore = careerStore;
        _shopStore = shopStore;
        _recordsStore = recordsStore;
        Settings = settings;
        Career = career;
        Shop = shop;
        Records = records;
        Localizer = localizer;
        Audio = audio;
        Music = music;
        Renderer = renderer;
        Input = input;
        Scenes = scenes;
        Backdrop = new Backdrop(renderer.Width, renderer.Height);

        if (platform.DefaultControl == ControlScheme.Touch)
        {
            input.ExpectTouch();
        }
    }

    /// <summary>What this system can do.</summary>
    public IGamePlatform Platform { get; }

    /// <summary>Player preferences.</summary>
    public GameSettings Settings { get; }

    /// <summary>Career progress.</summary>
    public CareerProgress Career { get; }

    /// <summary>Coins and wardrobe.</summary>
    public ShopProgress Shop { get; }

    /// <summary>Best free flight scores.</summary>
    public FlightRecords Records { get; }

    /// <summary>Translations.</summary>
    public Localizer Localizer { get; }

    /// <summary>Sound effects.</summary>
    public AudioService Audio { get; }

    /// <summary>Menu music.</summary>
    public MusicService Music { get; }

    /// <summary>Drawing.</summary>
    public Renderer Renderer { get; }

    /// <summary>Input snapshot.</summary>
    public InputState Input { get; }

    /// <summary>Scene state machine.</summary>
    public SceneManager Scenes { get; }

    /// <summary>
    /// A hint about which key to press, or its touch version ("tap...") while the player is
    /// using a finger.
    /// </summary>
    /// <param name="key">Translation key; the touch version is <c>key.touch</c>.</param>
    public string Hint(string key) => Localizer.Get(HintKey(key));

    /// <summary>The translation key that <see cref="Hint"/> uses, for texts with a value inside.</summary>
    /// <param name="key">Translation key.</param>
    public string HintKey(string key) => Input.UsingTouch ? key + ".touch" : key;

    /// <summary>Animated background shared by the menus, so it doesn't restart between screens.</summary>
    public Backdrop Backdrop { get; }

    /// <summary>What the player's pigeon wears.</summary>
    public BirdLook PlayerLook => Shop.Look;

    /// <summary>
    /// Color of the player's name and texts: the plumage's body color, brightened so it reads
    /// well on every theme.
    /// </summary>
    public Color PlayerColor => Color.Lerp(BirdArt.ColorsOf(Shop.Look.Plumage, 0f).Body, new Color(120, 230, 255), 0.45f);

    /// <summary>A random seed for new career brackets and courses.</summary>
    public static int NewSeed() => Random.Shared.Next();

    /// <summary>Changes the language and saves it.</summary>
    /// <param name="languageCode">Culture code.</param>
    public void SetLanguage(string languageCode)
    {
        Settings.Language = languageCode;
        Localizer.SetLanguage(languageCode);
        SaveSettings();
    }

    /// <summary>Changes the three volumes, applies and saves them.</summary>
    /// <param name="master">Overall volume.</param>
    /// <param name="music">Music volume.</param>
    /// <param name="sfx">Effects volume.</param>
    public void SetVolumes(int master, int music, int sfx)
    {
        Settings.MasterVolume = Math.Clamp(master, 0, GameSettings.MaxVolume);
        Settings.MusicVolume = Math.Clamp(music, 0, GameSettings.MaxVolume);
        Settings.SfxVolume = Math.Clamp(sfx, 0, GameSettings.MaxVolume);
        Audio.ApplySettings(Settings);
        Music.ApplySettings(Settings);
        SaveSettings();
    }

    /// <summary>Changes the control scheme and saves it.</summary>
    /// <param name="scheme">New device.</param>
    public void SetControl(ControlScheme scheme)
    {
        Settings.Control = scheme;
        SaveSettings();
    }

    /// <summary>Changes the theme, applies and saves it.</summary>
    /// <param name="theme">New theme.</param>
    public void SetTheme(ThemeId theme)
    {
        Settings.Theme = theme;
        Renderer.Theme = ThemeCatalog.Get(theme);
        SaveSettings();
    }

    /// <summary>Turns motion effects on or off and saves it.</summary>
    /// <param name="enabled">True to enable screen shake, trails and lightning flashes.</param>
    public void SetVisualEffects(bool enabled)
    {
        Settings.VisualEffects = enabled;
        SaveSettings();
    }

    /// <summary>Switches between window and fullscreen and saves it.</summary>
    /// <param name="fullscreen">True for fullscreen.</param>
    public void SetFullscreen(bool fullscreen)
    {
        Settings.Fullscreen = fullscreen;
        _game.SetFullscreen(fullscreen);
        SaveSettings();
    }

    /// <summary>Saves the current settings (used after editing the free flight options).</summary>
    public void SaveSettings() => _settingsStore.Save(Settings);

    /// <summary>Saves the career progress.</summary>
    public void SaveCareer() => _careerStore.Save(Career);

    /// <summary>Saves the coins and wardrobe.</summary>
    public void SaveShop() => _shopStore.Save(Shop);

    /// <summary>Saves the free flight records.</summary>
    public void SaveRecords() => _recordsStore.Save(Records);

    /// <summary>Shows or hides the mouse cursor.</summary>
    /// <param name="visible">True to show it.</param>
    public void SetMouseVisible(bool visible) => _game.IsMouseVisible = visible;

    /// <summary>Closes the game.</summary>
    public void Quit() => Platform.Quit(_game);
}
