using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CrappyBird.Audio;
using CrappyBird.Core;
using CrappyBird.Core.Career;
using CrappyBird.Core.Events;
using CrappyBird.Core.Shop;
using CrappyBird.Localization;
using CrappyBird.Settings;
using Xunit;

namespace CrappyBird.Tests;

public class EventBusTests
{
    private sealed record Ping(int Value);

    [Fact]
    public void Subscribers_receive_events_until_disposed()
    {
        var bus = new EventBus();
        var received = new List<int>();
        var subscription = bus.Subscribe<Ping>(ping => received.Add(ping.Value));

        bus.Publish(new Ping(1));
        subscription.Dispose();
        bus.Publish(new Ping(2));

        Assert.Equal(new[] { 1 }, received);
    }

    [Fact]
    public void Publishing_without_subscribers_is_a_no_op()
    {
        new EventBus().Publish(new Ping(1));
    }
}

public class LocalizationTests
{
    private static string LangFile(string code) => Path.Combine(AppContext.BaseDirectory, "Lang", $"{code}.json");

    private static IReadOnlyDictionary<string, string> Table(string code)
    {
        using var stream = File.OpenRead(LangFile(code));
        return Localizer.ParseTable(stream);
    }

    private static Localizer LoadLocalizer(string code) =>
        Localizer.Load(language => File.OpenRead(LangFile(language)), code);

    /// <summary>The sprite fonts contain Basic Latin and Latin-1 only (see Content/Fonts/*.spritefont).</summary>
    private static bool IsSupportedByFont(char character) =>
        character is >= ' ' and <= '~' or >= '\u00A0' and <= '\u00FF';

    [Fact]
    public void Every_language_has_exactly_the_same_keys_as_english()
    {
        var englishKeys = Table(LanguageCatalog.English.Code).Keys.OrderBy(k => k).ToArray();

        foreach (var language in LanguageCatalog.All)
        {
            Assert.Equal(englishKeys, Table(language.Code).Keys.OrderBy(k => k).ToArray());
        }
    }

    [Fact]
    public void Every_key_built_from_game_data_exists()
    {
        // Many keys are built at runtime from enum names (e.g. $"stage.{stage}"), so a typo or
        // a new enum value would only show up as [missing.key] on screen. This test lists them all.
        var keys = new List<string>();
        foreach (var stage in Enum.GetValues<CareerStage>())
        {
            keys.AddRange(new[] { $"stage.{stage}", $"stage.{stage}.description", $"chapter.{stage}.title", $"chapter.{stage}.text", $"epilogue.{stage}" });

            var champion = StageCatalog.CreateRivals(stage, new Random(1)).Single(rival => rival.IsBoss);
            keys.AddRange(new[] { $"boss.{champion.BossId}.intro", $"boss.{champion.BossId}.win", $"boss.{champion.BossId}.lose" });
        }

        foreach (var persona in Enum.GetValues<RivalPersona>())
        {
            keys.Add($"persona.{persona}");
            keys.Add($"persona.{persona}.help");

            // Four lines per moment, so rivals rarely repeat themselves (see CareerText.LinesPerMoment).
            for (var i = 0; i < 4; i++)
            {
                keys.AddRange(new[] { $"line.{persona}.intro.{i}", $"line.{persona}.win.{i}", $"line.{persona}.lose.{i}" });
            }
        }

        keys.AddRange(Enum.GetValues<Scenery>().Select(s => $"scenery.{s}"));
        keys.AddRange(Enum.GetValues<FlightModifier>().SelectMany(m => new[] { $"modifier.{m}", $"modifier.{m}.help" }));
        keys.AddRange(Enum.GetValues<CareerRank>().Select(r => $"rank.{r}"));
        keys.AddRange(Enum.GetValues<RoundKind>().Select(r => $"round.{r}"));
        keys.AddRange(Enum.GetValues<SizeOption>().Select(s => $"size.{s}"));
        keys.AddRange(Enum.GetValues<FlightSpeed>().Select(s => $"speed.{s}"));
        keys.AddRange(Enum.GetValues<ThemeId>().Select(t => $"theme.{t}"));
        keys.AddRange(Enum.GetValues<CrashCause>().Select(c => $"crash.{c}"));
        keys.AddRange(Enum.GetValues<ShopCategory>().Select(c => $"shelf.{c}"));
        keys.AddRange(ShopCatalog.All.Select(item => $"item.{item.Id}"));
        keys.AddRange(Enum.GetValues<ControlScheme>().Select(c => $"control.help.{c.ToString().ToLowerInvariant()}"));

        var table = Table(LanguageCatalog.English.Code);
        var missing = keys.Where(key => !table.ContainsKey(key)).ToArray();

        Assert.True(missing.Length == 0, "Missing keys: " + string.Join(", ", missing));
    }

    [Fact]
    public void Placeholders_are_the_same_in_every_language()
    {
        // A translation that forgets "{0}" would hide a number; one with an extra "{1}" would crash.
        var english = Table(LanguageCatalog.English.Code);
        foreach (var language in LanguageCatalog.All)
        {
            var table = Table(language.Code);
            foreach (var (key, text) in english)
            {
                for (var i = 0; i < 4; i++)
                {
                    var placeholder = "{" + i + "}";
                    Assert.True(text.Contains(placeholder) == table[key].Contains(placeholder), $"{language.Code} {key} {placeholder}");
                }
            }
        }
    }

    [Fact]
    public void Every_displayed_text_fits_the_font_character_set()
    {
        var texts = LanguageCatalog.All.SelectMany(language => Table(language.Code).Values)
            .Concat(LanguageCatalog.All.Select(language => language.NativeName))
            .Concat(NamePools.All)
            .Concat(Enum.GetValues<CareerStage>().Select(stage => StageCatalog.CreateRivals(stage, new Random(1))[^1].Name));

        foreach (var text in texts)
        {
            var unsupported = text.Where(c => !IsSupportedByFont(c)).ToArray();
            Assert.True(unsupported.Length == 0, $"'{text}' has unsupported characters: {new string(unsupported)}");
        }
    }

    [Fact]
    public void Translates_and_switches_language_at_runtime()
    {
        var localizer = LoadLocalizer("en");
        Assert.Equal("Free flight", localizer.Get("menu.freeFlight"));

        localizer.SetLanguage("pt-BR");

        Assert.Equal("Voo livre", localizer.Get("menu.freeFlight"));
        Assert.Equal("COMBO x3", localizer.Format("flight.combo", 3));
        Assert.Equal("Elige tu idioma", localizer.GetIn("es", "language.choose"));
    }

    [Fact]
    public void Unknown_key_is_shown_in_brackets()
    {
        Assert.Equal("[nope]", LoadLocalizer("en").Get("nope"));
    }

    [Fact]
    public void Unknown_language_falls_back_to_english()
    {
        Assert.Equal(LanguageCatalog.English, LoadLocalizer("xx").Current);
    }
}

public class JsonFileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "crappy-bird-tests-" + Guid.NewGuid());

    private string FilePath(string name) => Path.Combine(_directory, name);

    private FileSaves Storage() => new(new SaveFolder(_directory, IsTemporary: false));

    private JsonFileStore<GameSettings> SettingsStore() =>
        new(Storage(), "settings.json", settings => settings.Sanitize(LanguageCatalog.Codes));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public void Missing_file_returns_defaults_without_language()
    {
        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(80, settings.MasterVolume);
    }

    [Fact]
    public void Settings_round_trip()
    {
        var store = SettingsStore();
        var original = new GameSettings
        {
            Language = "de",
            MasterVolume = 30,
            MusicVolume = 10,
            Control = ControlScheme.Gamepad,
            Theme = ThemeId.Sunset,
            VisualEffects = false,
        };
        original.FreeFlight.Scenery = Scenery.Moon;
        original.FreeFlight.Modifier = FlightModifier.Hawks;
        original.FreeFlight.GapSize = SizeOption.Large;
        original.FreeFlight.UnlimitedBombs = true;
        store.Save(original);

        var loaded = store.Load();

        Assert.Equal("de", loaded.Language);
        Assert.Equal(30, loaded.MasterVolume);
        Assert.Equal(10, loaded.MusicVolume);
        Assert.Equal(ControlScheme.Gamepad, loaded.Control);
        Assert.Equal(ThemeId.Sunset, loaded.Theme);
        Assert.False(loaded.VisualEffects);
        Assert.Equal(Scenery.Moon, loaded.FreeFlight.Scenery);
        Assert.Equal(FlightModifier.Hawks, loaded.FreeFlight.Modifier);
        Assert.Equal(SizeOption.Large, loaded.FreeFlight.GapSize);
        Assert.True(loaded.FreeFlight.UnlimitedBombs);
    }

    [Fact]
    public void Corrupted_file_falls_back_to_defaults()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), "{ not json");

        Assert.Equal(80, SettingsStore().Load().SfxVolume);
    }

    [Fact]
    public void Out_of_range_values_are_sanitized()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(
            FilePath("settings.json"),
            """{ "Language": "klingon", "MasterVolume": 400, "SfxVolume": -3, "FreeFlight": { "Modifier": 99, "GapSize": 7, "Scenery": 42 } }""");

        var settings = SettingsStore().Load();

        Assert.Null(settings.Language);
        Assert.Equal(100, settings.MasterVolume);
        Assert.Equal(0, settings.SfxVolume);
        Assert.Equal(FlightModifier.None, settings.FreeFlight.Modifier);
        Assert.Equal(SizeOption.Medium, settings.FreeFlight.GapSize);
        Assert.Equal(Scenery.Park, settings.FreeFlight.Scenery);
    }

    [Fact]
    public void Career_round_trip_keeps_profile_reputation_titles_chapters_and_run()
    {
        var store = new JsonFileStore<CareerProgress>(Storage(), "career.json", career => career.Sanitize());
        var career = new CareerProgress { Profile = new PlayerProfile("Pidge"), Reputation = 95 };
        career.Titles.Add(CareerStage.Park);
        career.SeenChapters.Add(CareerStage.Downtown);
        career.CurrentRun = new StageRun { Stage = CareerStage.Downtown, Seed = 42, RoundsWon = 1 };
        store.Save(career);

        var loaded = store.Load();

        Assert.Equal(new PlayerProfile("Pidge"), loaded.Profile);
        Assert.Equal(95, loaded.Reputation);
        Assert.Equal(new[] { CareerStage.Park }, loaded.Titles);
        Assert.Equal(new[] { CareerStage.Downtown }, loaded.SeenChapters);
        Assert.Equal(42, loaded.CurrentRun!.Seed);
        Assert.Equal(1, loaded.CurrentRun.RoundsWon);
    }

    [Fact]
    public void Saves_of_version_1_2_still_load()
    {
        Directory.CreateDirectory(_directory);
        File.WriteAllText(FilePath("settings.json"), """
            {
              "Language": "pt-BR", "MasterVolume": 80, "MusicVolume": 60, "SfxVolume": 80,
              "Control": "Mouse", "Fullscreen": true, "Theme": "Sunset", "VisualEffects": true,
              "FreeFlight": { "Scenery": "Beach", "Speed": "Fast", "GapSize": "Large", "Modifier": "Hawks" }
            }
            """);
        File.WriteAllText(FilePath("career.json"), """
            {
              "Profile": { "Name": "Ana" }, "Reputation": 40, "Titles": [ "Park" ],
              "SeenChapters": [ "Park", "Downtown" ],
              "CurrentRun": { "Stage": "Downtown", "Seed": 1840211, "RoundsWon": 1 }, "Rank": "Rookie"
            }
            """);
        File.WriteAllText(FilePath("shop.json"), """
            {
              "Coins": 600, "TotalEarned": 1000, "Owned": [ "Hat.TopHat" ],
              "Look": { "Plumage": "Gray", "Hat": "TopHat", "Eyewear": "None", "Bomb": "Classic", "Trail": "None" }
            }
            """);
        File.WriteAllText(FilePath("records.json"), """{ "BestScores": { "Park": 321, "StormyNight": 88 } }""");

        var settings = SettingsStore().Load();
        var career = new JsonFileStore<CareerProgress>(Storage(), "career.json", progress => progress.Sanitize()).Load();
        var shop = new JsonFileStore<ShopProgress>(Storage(), "shop.json", progress => progress.Sanitize()).Load();
        var records = new JsonFileStore<FlightRecords>(Storage(), "records.json", best => best.Sanitize()).Load();

        Assert.Equal(ControlScheme.Mouse, settings.Control);
        Assert.Equal(ThemeId.Sunset, settings.Theme);
        Assert.Equal(FlightModifier.Hawks, settings.FreeFlight.Modifier);
        Assert.Equal(new PlayerProfile("Ana"), career.Profile);
        Assert.Equal(new[] { CareerStage.Park }, career.Titles);
        Assert.Equal(1840211, career.CurrentRun!.Seed);
        Assert.Equal(600, shop.Coins);
        Assert.Equal(Hat.TopHat, shop.Look.Hat);
        Assert.Equal(88, records.BestOf(Scenery.StormyNight));
    }

    [Fact]
    public void Shop_round_trip_keeps_coins_items_and_look()
    {
        var store = new JsonFileStore<ShopProgress>(Storage(), "shop.json", shop => shop.Sanitize());
        var shop = new ShopProgress();
        shop.Earn(1000);
        shop.Buy(ShopCatalog.Find("Hat.TopHat")!);
        store.Save(shop);

        var loaded = store.Load();

        Assert.Equal(600, loaded.Coins);
        Assert.Equal(1000, loaded.TotalEarned);
        Assert.Equal(Hat.TopHat, loaded.Look.Hat);
        Assert.True(loaded.Owns(ShopCatalog.Find("Hat.TopHat")!));
    }

    [Fact]
    public void Records_round_trip()
    {
        var store = new JsonFileStore<FlightRecords>(Storage(), "records.json", records => records.Sanitize());
        var records = new FlightRecords();
        records.Submit(Scenery.Beach, 1234);
        store.Save(records);

        Assert.Equal(1234, store.Load().BestOf(Scenery.Beach));
    }
}

public class SaveFolderTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "crappy-bird-folders-" + Guid.NewGuid());

    private string Place(string name) => Path.Combine(_root, name);

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public void The_first_place_that_works_is_used_and_nothing_is_left_behind()
    {
        var folder = SaveFolder.Choose(new[] { () => Place("first"), () => Place("second") }, Place("temporary"));

        Assert.Equal(new SaveFolder(Path.Combine(Place("first"), SaveFolder.FolderName), IsTemporary: false), folder);
        Assert.Empty(Directory.GetFileSystemEntries(folder.FullPath));
        Assert.False(Directory.Exists(Place("second")));
    }

    [Fact]
    public void Empty_failing_and_unusable_places_are_skipped()
    {
        Directory.CreateDirectory(_root);
        File.WriteAllText(Place("file"), "a file cannot hold a folder");

        var folder = SaveFolder.Choose(
            new Func<string>[]
            {
                () => string.Empty,
                () => throw new UnauthorizedAccessException(),
                () => throw new IOException(),
                () => Place("file"),
                () => Place("home"),
            },
            Place("temporary"));

        Assert.False(folder.IsTemporary);
        Assert.StartsWith(Place("home"), folder.FullPath, StringComparison.Ordinal);
    }

    [Fact]
    public void Without_any_place_saves_are_temporary_but_still_work()
    {
        var folder = SaveFolder.Choose(new[] { () => string.Empty }, Place("temporary"));
        var store = new JsonFileStore<GameSettings>(new FileSaves(folder), "settings.json");

        store.Save(new GameSettings { MusicVolume = 10 });

        Assert.True(folder.IsTemporary);
        Assert.Equal(10, store.Load().MusicVolume);
    }
}

public class ToneGeneratorTests
{
    [Fact]
    public void Generates_16_bit_mono_pcm_of_the_requested_length()
    {
        var buffer = ToneGenerator.Generate(440f, 440f, 0.1f);

        Assert.Equal((int)(ToneGenerator.SampleRate * 0.1f) * 2, buffer.Length);
    }

    [Theory]
    [InlineData(Waveform.Triangle)]
    [InlineData(Waveform.Square)]
    [InlineData(Waveform.Noise)]
    public void Samples_stay_within_the_requested_amplitude(Waveform waveform)
    {
        var buffer = ToneGenerator.Generate(300f, 900f, 0.2f, waveform, amplitude: 0.5f);

        for (var i = 0; i < buffer.Length; i += 2)
        {
            var sample = (short)(buffer[i] | (buffer[i + 1] << 8));
            Assert.InRange(Math.Abs((int)sample), 0, (int)(short.MaxValue * 0.5f) + 1);
        }
    }

    [Fact]
    public void Noise_is_the_same_every_time()
    {
        // Effects are synthesized at every start; a fixed seed keeps them identical.
        Assert.Equal(
            ToneGenerator.Generate(1000f, 300f, 0.1f, Waveform.Noise),
            ToneGenerator.Generate(1000f, 300f, 0.1f, Waveform.Noise));
    }
}
