using System.Reflection;

using ActiveCombat.Api;

using HarmonyLib;

namespace ActiveCombatCompat.Mods.Warfare;

/// <summary>
/// <para>
/// Warfare speeds up or slows down the attacks of about 40 of its weapons by setting the animation speed every
/// physics tick while the player attacks. That would also override the speeds ActiveCombat gives its moveset and
/// stance attacks, and stretch an attack ActiveCombat swapped in by the weapon's factor.
/// </para>
/// <para>
/// So Warfare's speed patch is skipped while an ActiveCombat attack plays, and still runs for the weapon's own attacks.
/// </para>
/// </summary>
internal static class WarfareAttackSpeed
{
    /// <summary>Warfare's patch on CharacterAnimEvent.CustomFixedUpdate.</summary>
    private const string SpeedPatch = "Warfare.WarfarePlugin+AttackSpeedSystem";

    public static void Patch(Harmony harmony)
    {
        MethodInfo prefix = AccessTools.Method(AccessTools.TypeByName(SpeedPatch), "Prefix");
        if (prefix == null)
        {
            ActiveCombatCompatPlugin.Log.LogWarning($"Couldn't find Warfare's attack speed patch ({SpeedPatch}), so Warfare "
                + "may change the speed of ActiveCombat's attacks with its weapons.");
            return;
        }

        _ = harmony.Patch(prefix, prefix: new HarmonyMethod(typeof(WarfareAttackSpeed), nameof(SkipDuringActiveCombatAttacks)));
    }

    /// <summary>Before Warfare's prefix, whose only argument is the CharacterAnimEvent.</summary>
    private static bool SkipDuringActiveCombatAttacks(CharacterAnimEvent __0)
    {
        return __0 == null || !ActiveCombatApi.IsMovesetAttack(__0.m_character);
    }
}
