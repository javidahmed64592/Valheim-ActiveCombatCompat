# Changelog

## 0.3.0

- **Settings apply live:** saving the config file applies the moveset changes straight away, in game or on a server, without a restart or a command. On a server, synced settings reach every player. `[Mods]` still takes effect after a restart, and the log says so when you change it.
- Needs ActiveCombat 0.9.0.

## 0.2.0

- **Dual-wield warpikes:** Warfare's warpikes fight in ActiveCombat 0.7.0's spear stances: paired with a spear or another warpike, with a sword, axe, mace or knife in either hand, or alone in the off-hand, using their own thrusts. They blend with the game's attacks in a combo: Warfare plays them in the game's sword-swing slots, so this mod moves them to the atgeir's, which no one-handed weapon uses. Needs ActiveCombat 0.7.0.
- A warpike's jump attack is the first step of its combo.
- **Existing configs update themselves:** a setting still at its old default moves to the new one when the game starts; one you changed stays as you set it.

## 0.1.0

- **Warfare support:** Warfare's sledges and Great Club use ActiveCombat's sledge moveset, and its bastard swords, battlehammers, warpikes, scythes, dual scythes, dual scimitars and Yagluth's blade get weapon classes of their own, with movesets tuned in play from their own combos and Warfare's attack animations. Warfare's animations are offered in every moveset's Animation setting. Warfare's attack speeds no longer override ActiveCombat's attacks, and its Throwing and Scythes skills level like ActiveCombat's weapon skills.
- **One module per supported mod**, each used only when that mod is installed and turned on under `[Mods]`. Items or animations a supported mod renames in an update are named in the log.
