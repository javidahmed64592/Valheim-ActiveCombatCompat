# Active Combat Compat

Makes ActiveCombat's movesets and dual wielding work with weapons from other mods, starting with Therzie's Warfare: its weapons get classes, attacks and animations of their own.

A Valheim mod made with BepInEx, Harmony and Jotunn.

## Before you change something

- The standards and pitfalls for all the mods are in the [ModKit guide](https://github.com/javidahmed64592/Valheim-ModKit/tree/main/docs/source/guide), usually also next to this repository in `../Valheim-ModKit/docs/source/guide/`. Read `standards.rst` before adding code, and `pitfalls.rst` before touching multiplayer, saving, keys or screens.
- [docs/design.md](docs/design.md) says how this mod works and why. Keep it true when you change the mod.
- Look facts about the game up in its files (`modkit`, `../valheim-decompiled`) instead of guessing.

## Commands

```sh
dotnet build -c Release                             # Needs VALHEIM_DIR and BEPINEX_PROFILE_DIR
dotnet format --verify-no-changes                   # A build doesn't report every style error that CI does
dotnet test tests/Tests.csproj                      # Unit tests; they run without the game
```

The `ci-local` skill runs what CI runs.

## Rules

- Files that all mods share, such as `Directory.Build.props`, are changed in ModKit's `mod-template/` first. CI warns when a copy here differs.
- Every change that players notice gets a line under `## Unreleased` in `CHANGELOG.md`.
- Never commit anything from the game: no assets, no decompiled code.
- `lib/ActiveCombat.dll` is a copy of ActiveCombat's build. When its API changes, update the copy and the required version in `Plugin.cs` and `manifest.json`.
- Don't play the same Warfare animation twice in a row in a moveset or stance: most of them can't restart themselves (see the design).
- A weapon from another mod is looked up by its prefab name. Check the names in that mod's files, not on its wiki.
