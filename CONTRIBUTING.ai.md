Contribute only changes that improve Crappy Bird's gameplay, correctness, clarity, accessibility or value as a didactic codebase.

Preserve the project's purpose: a small, fully documented MonoGame endless-flight bombing game of a didactic series, that people learn from by reading its code and docs.

When editing:

* Keep `Core/` free of MonoGame references; communicate between systems through `EventBus` events.
* Document every public member with `/// <summary>` (CS1591 is an error), write every `using` explicitly, and keep the build free of warnings.
* Run `dotnet build` and `dotnet test`; add or update tests in `tests/` for changes in `Core/`.
* Write code comments in English that explain why, not only what.
* Keep flight physics in `Core/Bird.cs`, `Core/Bomb.cs` and `Core/Flight.cs` (flaps, gravity, bomb drag, collisions) and cover changes with `FlightTests`; course generation lives in `Core/Course.cs` and is covered by `CourseTests`.
* Add every new UI text key to all five files in `src/CrappyBird/Content/Lang/` (en, pt-BR, es, it, de), using Latin-1 characters only and short strings that fit fixed-width buttons.
* Add story texts (chapters, rival lines, champion lines, epilogues) and shop item names to every language; tests check enum-derived keys.
* Keep documentation in sync across `.md`, `.es.md`, `.it.md`, `.pt-BR.md` and `.ai.md`; if a translation is not possible, update English and state it in the pull request.
* Back balance and shop price changes with simulation results rather than intuition (`Simulation.Run` in the tests; `ShopTests` checks the economy).
* Add no images, sounds, music or fonts without redistribution rights; art stays primitive and audio stays synthesized by code.
* Keep `<Version>` in the csproj and `GameInfo.Version` equal when preparing a release (`scripts/publish.ps1` checks this).

For significant changes (new modes, stages or architecture changes), open an issue first and check consistency with the docs in `docs/`.

Contributions are distributed under the MIT License. The maintainer has final editorial authority.
