using System;
using System.Collections;

using ActiveCombat.Api;
using ActiveCombat.Movesets;

using ActiveCombatCompat.Core;

using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;

using HarmonyLib;

namespace ActiveCombatCompat.Mods.Warfare;

/// <summary>
/// <para>
/// Therzie's Warfare. Most of its weapons already match ActiveCombat's classes by skill and attack (its swords, axes,
/// maces, knives, claymores, battleaxes, fists, dual knives and atgeirs). The rest get a class here: its sledges and
/// Great Club join Sledges, and the weapons unlike any in the game get classes of their own, with movesets built
/// from Warfare's own attack animations where they fit.
/// </para>
/// <para>
/// The movesets are starting points that follow ActiveCombat's balance: sprint and jump attacks hit like a plain
/// swing, roll attacks a little less, counters 1.75 times, and animations that hit twice half per hit. Like the
/// built-in ones, each is in its own config section to tune in game.
/// </para>
/// </summary>
internal sealed class WarfareModule : CompatModule
{
    public const string Guid = "Therzie.Warfare";

    public override string Name => "Warfare";

    public override string ModGuid => Guid;

    /// <summary>
    /// Warfare's melee attack animations. Warfare plays them itself, by swapping the player's animator when it sees
    /// one of these triggers. Its throwing, staff and summoning animations are left out.
    /// </summary>
    private static readonly string[] Animations =
    [
        "OverheadSlashBattleaxe", "ChargedSlashTwoHanded", "SpinAttackNonSpear", "JumpSecondaryAttack_TW",
        "DualBladeMain0", "DualBladeMain1", "DualBladeMain2", "YagluthBlade_Secondary_TW",
        "DualAxeMain0", "DualAxeMain1", "DualAxeMain2", "DualAxeSecondary_TW",
        "DualSwordsMain0", "DualSwordsMain1", "DualSwordsMain2", "DualSwordsSecondary_TW",
        "DualHammerMain0", "DualHammerMain1", "DualHammerMain2", "DualHammerSecondary_TW",
        "DualSpearMain0", "DualSpearMain1", "DualSpearMain2", "DualSpearSecondary_TW",
        "WarpikeMain0", "WarpikeMain1", "WarpikeMain2", "WarpikeSecondary_TW",
        "FistSlamJumpAnimation_TW", "FistLeftRightComboAnimation_TW", "FistAttackSecondary_TW", "FistDoubleHit_TW",
        "RightPowerUppercut_TW",
    ];

    /// <summary>Warfare's weapons and the class each joins, built-in or added below.</summary>
    private static readonly (string Class, string[] Prefabs)[] Items =
    [
        ("Sledges",
        [
            "SledgeStagbreaker_TW", "SledgeBronze_TW", "SledgeIron_TW", "SledgeBonemass_TW", "SledgeSilver_TW",
            "SledgeBlackmetal_TW", "SledgeDemolisher_TW", "SledgeFlametal_TW", "GreatClub_TW",
        ]),
        ("BastardSwords",
        [
            "BastardFlint_TW", "BastardBone_TW", "BastardChitin_TW", "BastardSilver_TW", "BastardBlackmetal_TW",
            "BastardDvergr_TW", "BastardFlametal_TW",
        ]),
        ("Battlehammers",
        [
            "BattlehammerTrollbone_TW", "BattlehammerElder_TW", "BattlehammerIron_TW", "BattlehammerSilver_TW",
            "BattlehammerBlackmetal_TW", "BattlehammerDvergr_TW",
        ]),
        ("Warpikes",
        [
            "WarpikeBone_TW", "WarpikeElder_TW", "WarpikeChitin_TW", "WarpikeObsidian_TW", "WarpikeBlackmetal_TW",
            "WarpikeDvergr_TW", "WarpikeFlametal_TW",
        ]),
        ("Scythes", ["ScytheVampiric_TW"]),
        ("DualScythes", ["DualScytheBloodthirst_TW"]),
        ("DualSwords", ["DualSwordScimitar_TW"]),
        ("Greatblades", ["BladeYagluth_TW"]),
    ];

    /// <summary>Warfare's own skills, which get ActiveCombat's progression like the game's weapon skills.</summary>
    private static readonly string[] SkillNames = ["Throwing", "Scythes"];

    public override void Load(ConfigFile config, Harmony harmony)
    {
        WarnMissingAnimations();
        ActiveCombatApi.AddAnimations(Animations);
        foreach (WeaponClassDefinition definition in Classes())
        {
            ActiveCombatApi.AddWeaponClass(config, definition);
        }

        foreach ((string weaponClass, string[] prefabs) in Items)
        {
            SetWeaponClass(weaponClass, prefabs);
        }

        foreach (string skill in SkillNames)
        {
            ActiveCombatApi.AddCombatSkill(SkillOf(skill));
        }

        WarfareAttackSpeed.Patch(harmony);
        WarfareAnimationHosts.Patch(harmony);
    }

    /// <summary>
    /// Warns about animations in <see cref="Animations"/> that Warfare doesn't play (renamed or removed in an update):
    /// an attack set to one wouldn't play its animation. Warfare's animation manager lists them in its
    /// AllExternalAnimations once its Awake has run.
    /// </summary>
    private static void WarnMissingAnimations()
    {
        Type manager = Chainloader.PluginInfos.TryGetValue(Guid, out PluginInfo warfare) && warfare.Instance != null
            ? warfare.Instance.GetType().Assembly.GetType("KG_Managers.AnimationReplaceManager")
            : null;
        if (AccessTools.Field(manager, "AllExternalAnimations")?.GetValue(null) is not IDictionary known)
        {
            ActiveCombatCompatPlugin.Log.LogWarning("Couldn't find Warfare's animation list to check its animations against.");
            return;
        }

        string[] missing = Array.FindAll(Animations, animation => !known.Contains(animation));
        if (missing.Length > 0)
        {
            ActiveCombatCompatPlugin.Log.LogWarning($"Warfare has no animations named {string.Join(", ", missing)}; "
                + "moveset attacks set to them won't swing.");
        }
    }

    /// <summary>The skill type Warfare's skill manager gives a skill: the absolute stable hash of its English name.</summary>
    private static Skills.SkillType SkillOf(string englishName)
    {
        return (Skills.SkillType)Math.Abs(englishName.GetStableHashCode());
    }

    /// <summary>The classes for Warfare's weapons that are unlike any in the game.</summary>
    private static WeaponClassDefinition[] Classes()
    {
        return
        [
            // Two-handed swords that swing like battleaxes, with a slow charged slash as their secondary. Sprint, roll and
            // jump attacks are steps of their combo, and the counter is Warfare's spin.
            new("BastardSwords")
            {
                Sprint = new MovesetEntry("battleaxe_attack1") { Damage = 1f, Stamina = 1.2f, Range = 1.1f, Windup = 1.2f, Speed = 1.2f },
                Roll = new MovesetEntry("battleaxe_attack1") { Damage = 0.9f, Stamina = 1f },
                Jump = new MovesetEntry("battleaxe_attack2") { Damage = 1f, Stamina = 1.2f },
                Counter = new MovesetEntry("SpinAttackNonSpear") { Damage = 1.75f, Stamina = 1f, Angle = 360f },
                TestKitPrefab = "BastardBone_TW",
            },

            // Two-handed hammers that swing like greatswords, with a spin as their secondary. The sprint attack is the
            // first step of their combo, and the counter their spin.
            new("Battlehammers")
            {
                Sprint = new MovesetEntry("greatsword0") { Damage = 1f, Stamina = 1.2f, Range = 1.1f, Windup = 1.3f, Speed = 1.3f },
                Roll = new MovesetEntry("greatsword1") { Damage = 0.9f, Stamina = 1.1f },
                Jump = new MovesetEntry("JumpSecondaryAttack_TW") { Damage = 1f, Stamina = 1.3f, Type = MovesetAttackType.Area },
                Counter = new MovesetEntry("SpinAttackNonSpear") { Damage = 1.75f, Stamina = 1f, Stagger = 2f, Angle = 360f },
                TestKitPrefab = "BattlehammerIron_TW",
            },

            // One-handed polearms with their own three-step combo. Dual wielded as spears, so they pair with a spear,
            // another warpike or a blade, and fight alone in the off-hand; stance steps that play the weapon's own
            // combo play the warpike's.
            new("Warpikes")
            {
                DualWieldAs = "Spears",
                Sprint = new MovesetEntry("WarpikeMain1") { Damage = 1f, Stamina = 1.2f, Range = 1.2f, Windup = 1.2f },
                Roll = new MovesetEntry("WarpikeMain2") { Damage = 0.9f, Stamina = 0.9f },
                Jump = new MovesetEntry("WarpikeMain0") { Damage = 1f, Stamina = 1.1f },
                Counter = new MovesetEntry("WarpikeMain0") { Damage = 1.75f, Stamina = 1f },
                TestKitPrefab = "WarpikeBone_TW",
            },

            // A two-handed scythe: greatsword sweeps from its own combo, with the atgeir's spin as its counter.
            new("Scythes")
            {
                Sprint = new MovesetEntry("greatsword1") { Damage = 1f, Stamina = 1.2f, Range = 1.1f, Windup = 1.3f, Speed = 1.3f },
                Roll = new MovesetEntry("greatsword1") { Damage = 0.9f, Stamina = 1.1f },
                Jump = new MovesetEntry("greatsword2") { Damage = 1f, Stamina = 1.2f },
                Counter = new MovesetEntry("atgeir_secondary") { Damage = 1.5f, Stamina = 1f, Angle = 360f, Windup = 1.5f, Speed = 1.2f },
                TestKitPrefab = "ScytheVampiric_TW",
            },

            // A scythe in each hand, using Warfare's dual axe and dual hammer attacks; the two-hit ones do half per hit.
            new("DualScythes")
            {
                Sprint = new MovesetEntry("DualAxeSecondary_TW") { Damage = 0.5f, Stamina = 1.2f, Windup = 1.3f },
                Roll = new MovesetEntry("DualHammerSecondary_TW") { Damage = 0.45f, Stamina = 1f },
                Jump = new MovesetEntry("DualAxeMain2") { Damage = 1f, Stamina = 1.2f },
                Counter = new MovesetEntry("DualAxeSecondary_TW") { Damage = 0.875f, Stamina = 1f },
                TestKitPrefab = "DualScytheBloodthirst_TW",
            },

            // A scimitar in each hand, using Warfare's dual sword attacks; the two-hit ones do half per hit.
            new("DualSwords")
            {
                Sprint = new MovesetEntry("DualSwordsMain2") { Damage = 1f, Stamina = 1.1f, Range = 1.2f, Windup = 1.2f },
                Roll = new MovesetEntry("DualSwordsMain0") { Damage = 0.9f, Stamina = 1f, Speed = 1.2f },
                Jump = new MovesetEntry("DualSwordsSecondary_TW") { Damage = 0.5f, Stamina = 1.2f, Type = MovesetAttackType.Vertical },
                Counter = new MovesetEntry("DualSwordsMain1") { Damage = 1.75f, Stamina = 1f },
                TestKitPrefab = "DualSwordScimitar_TW",
            },

            // Yagluth's blade, with Warfare's own three-step combo and a battleaxe thrust out of a sprint.
            new("Greatblades")
            {
                Sprint = new MovesetEntry("battleaxe_secondary") { Damage = 1f, Stamina = 1.2f, Range = 1.1f, Windup = 1.2f },
                Roll = new MovesetEntry("DualBladeMain1") { Damage = 0.9f, Stamina = 1.1f },
                Jump = new MovesetEntry("DualBladeMain2") { Damage = 1f, Stamina = 1.2f },
                Counter = new MovesetEntry("DualBladeMain1") { Damage = 1.75f, Stamina = 1f },
                TestKitPrefab = "BladeYagluth_TW",
            },
        ];
    }
}
