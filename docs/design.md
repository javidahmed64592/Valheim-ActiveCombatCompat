# Active Combat Compat: Design

What the mod is meant to be, how its parts fit together, and what was decided on the way. How each part works in detail is in the comments of its class.

## Aim

Weapons from other mods should fight as well with ActiveCombat as the game's own: the right moveset, dual wielding, and their own animations where those fit.

It's separate from ActiveCombat, so that ActiveCombat doesn't have to follow other mods' updates.

## How It Works

1. ActiveCombat recognises a weapon by its skill and first attack. Many modded weapons already match that way and need nothing here.
2. For the rest, each supported mod has **a module** (`Mods/<Mod>/`) that uses ActiveCombat's `ActiveCombatApi`: it adds weapon classes with their movesets, says which weapons belong to which class, and adds animations and skills.
3. A module only loads when its mod is installed and its switch under `[Mods]` is on. The README says how to add one.
4. Patches that keep the two mods out of each other's way live in the module as well.

A module checks that the weapons and animations it names still exist, and logs the ones that don't.

## Warfare

- **Classes:** sledges and the Great Club join Sledges. Bastard swords, battlehammers, warpikes, scythes, dual scythes, dual swords and great blades get classes of their own.
- **Animations:** Warfare plays its own by swapping the player's animator controller for one where the game's `swing_longsword` clips are replaced. A swap keeps the state that is playing, and those states can't restart themselves, so the same state twice in a row gets stuck or starts part-way. That's why `WarfareAnimationHosts` moves the warpikes' clips to the atgeir states. Warfare's other sets still use the sword's states.
- **Attack speed:** Warfare sets the animation speed on every physics tick for about 40 weapons. `WarfareAttackSpeed` skips that while an ActiveCombat attack plays.
- **Throwing axes** are in Warfare's files, but the mod doesn't register them, so they have no class.

## Saved Data

Nothing in worlds or characters. Everyone needs the mod (`EveryoneMustHaveMod`), as they need ActiveCombat.

## Decisions

- **Unusual weapons get their own classes**, and use Warfare's animations wherever they fit, in stances too.
- **Warpikes count as spears for dual wielding:** paired with a spear or another warpike, with a blade, or alone in the off-hand.
- **Movesets follow ActiveCombat's balance:** sprint and jump attacks hit like a plain swing, roll attacks a little less, counters 1.75 times as hard, and attacks that hit twice do half each time.
- **Movesets are tuned in the config first**, in play, and become the defaults in one go.
- **A changed default reaches existing configs**, but a value the player changed stays (`ConfigMigration`).

## Good to Know

- `lib/ActiveCombat.dll` is a copy of ActiveCombat's own build. Update it when the API changes, and raise the required version in both `Plugin.cs` and `manifest.json`.

## Ideas, Not Planned

- Stances that use Warfare's dual sword, dual hammer and dual axe animations
- More supported mods
