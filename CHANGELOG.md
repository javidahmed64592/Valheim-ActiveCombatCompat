# Changelog

## Unreleased

- **Dual-wield warpikes:** Warfare's warpikes fight in ActiveCombat 0.7.0's spear stances: paired with a spear or another warpike, with a sword, axe, mace or knife in either hand, or alone in the off-hand. Stance attacks that play the weapon's own combo play the warpike's thrusts. Needs ActiveCombat 0.7.0.
- A warpike's jump attack is the first step of its combo.
- Warpike thrusts now blend with the game's attacks in a stance combo, instead of starting late after a sword or mace swing and snapping to a sword pose when the next step starts. Warfare plays them in the game's sword-swing slots; this mod moves them to the atgeir's, which no one-handed weapon uses.
- **Existing configs update themselves:** a setting still at its old default moves to the new one when the game starts; one you changed stays as you set it.

## 0.1.0

- **Warfare support:** Warfare's sledges and Great Club use ActiveCombat's sledge moveset, and its bastard swords, battlehammers, warpikes, scythes, dual scythes, dual scimitars and Yagluth's blade get weapon classes of their own, with movesets tuned in play from their own combos and Warfare's attack animations. Warfare's animations are offered in every moveset's Animation setting. Warfare's attack speeds no longer override ActiveCombat's attacks, and its Throwing and Scythes skills level like ActiveCombat's weapon skills.
- **One module per supported mod**, each used only when that mod is installed and turned on under `[Mods]`. Items or animations a supported mod renames in an update are named in the log.
