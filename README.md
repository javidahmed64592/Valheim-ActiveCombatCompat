[![CI](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-activecombatcompat/ci.yml?branch=main&style=flat-square&label=CI&logo=github)](https://github.com/javidahmed64592/valheim-activecombatcompat/actions/workflows/ci.yml)
[![Package](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-activecombatcompat/package.yml?branch=main&style=flat-square&label=Package&logo=github)](https://github.com/javidahmed64592/valheim-activecombatcompat/actions/workflows/package.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

# ActiveCombatCompat

Makes ActiveCombat's movesets and dual wielding work with weapons from other mods, starting with Therzie's Warfare: its weapons get classes, attacks and animations of their own.

[ActiveCombat](https://thunderstore.io/c/valheim/p/Aestelwen/ActiveCombat/) gives every weapon class its own sprint, roll, jump and counter attacks, and lets you dual wield one-handed weapons. It recognises a weapon by its skill and attack, so weapons from other mods that are unlike any in the game get none of that. This mod fills the gap for the mods it supports. Each one is used only when it's installed, so you can install this alongside any of them.

## Supported Mods

### Warfare

Most of [Warfare](https://thunderstore.io/c/valheim/p/Therzie/Warfare/)'s weapons already work with ActiveCombat: its swords, axes, maces, knives, claymores, battleaxes, fists, dual knives, atgeirs and lances. One-handed swords, axes, maces, knives and spears can be dual wielded like the game's. This mod adds the rest:

| Warfare weapons | Moveset |
| --------------- | ------- |
| Sledges and the Great Club | ActiveCombat's sledge moveset |
| Bastard swords | Their own combo's swings out of a sprint, roll or jump, and a spinning counter |
| Battlehammers | Greatsword swings, Warfare's leaping slam in the air, and a spinning counter |
| Warpikes | Warfare's own warpike thrusts for every attack, and dual wielded as spears |
| Vampiric scythe | Its own combo's sweeps, and a spinning counter |
| Bloodthirst dual scythes | Warfare's dual axe and dual hammer attacks |
| Dual scimitars | Warfare's dual sword attacks |
| Yagluth's blade | Warfare's own blade combo, and a thrust out of a sprint |

Warpikes fight in ActiveCombat's spear stances: paired with a spear or another warpike, with a sword, axe, mace or knife in either hand, or alone in the off-hand. Stance attacks that play the weapon's own combo play the warpike's thrusts, mirrored from the left hand.

Warfare's attack animations are also offered in every moveset's Animation setting, for the game's weapons too.

Warfare speeds up some of its weapons' attacks. That still applies to their own attacks, but not to ActiveCombat's moveset and stance attacks, which use their own speeds. Warfare's Throwing and Scythes skills level like ActiveCombat's weapon skills.

## Configuration

Settings are in `BepInEx/config/javidahmed64592.activecombatcompat.cfg`.
Settings marked "(Synced with server)" use the server's values when the server has the mod installed.
Changes saved to the file apply straight away, in game or on a server, apart from `[Mods]`; a server sends its synced settings to every player.

- `[Mods]` turns each supported mod's support on or off. A change takes effect after a restart.
- Each added weapon class has a section per attack, such as `[Moveset.Warpikes.Sprint]`, with the same settings as ActiveCombat's own movesets.

ActiveCombat's `activecombat_testkit` command also gives one weapon of each added class.

## Compatibility

- Needs ActiveCombat 0.9.0 or later. Every player and the server need this mod, as they do ActiveCombat.
- The movesets were tuned in play, using steps of each weapon's own combo where they fit. Every attack's animation, damage and stamina can still be changed in the config.
- This mod has not been tested with a gamepad, only with keyboard and mouse.

## Uninstalling

Nothing is saved to your world or character. Without this mod, the supported mods' weapons attack as they did before.

## Adding Support for Another Mod

Each supported mod is a module in its own folder under [`Mods/`](Mods/), registering with [ActiveCombat's API](https://github.com/javidahmed64592/Valheim-ActiveCombat/blob/main/Api/ActiveCombatApi.cs). To add one:

1. Add `Mods/<Mod>/<Mod>Module.cs` with a subclass of [`CompatModule`](Core/CompatModule.cs) that gives the mod's weapons classes, adds any classes and animations it needs, and patches anything that clashes.
2. Add it to `CompatModules.All` in [`Core/CompatModules.cs`](Core/CompatModules.cs).
3. Give the plugin a soft dependency on the mod's GUID in [`Plugin.cs`](Plugin.cs), so the mod loads first.

ActiveCombat isn't on NuGet, so this repo builds against a copy of its DLL in `lib/`. Update it when ActiveCombat's API changes.

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
