using System.Collections;
using System.Collections.Generic;
using System.Reflection;

using HarmonyLib;

using UnityEngine;

namespace ActiveCombatCompat.Mods.Warfare;

/// <summary>
/// <para>
/// Warfare plays its attack animations by swapping the player's animator controller for one where the game's three
/// sword swings are replaced by its own, and swapping back for any other attack. A swap keeps the animator's state, so
/// mixing Warfare's animations with the game's in a stance combo went wrong. A main sword or mace swing followed by an
/// off-hand warpike thrust is the same animator state, which can't restart itself, so the thrust began with the end of
/// its own clip. And when the next step started, the swap back put the sword's clip into the thrust as it blended out,
/// so the thrust snapped to a sword pose.
/// </para>
/// <para>
/// So the warpike's three thrusts are hosted in the atgeir's three attack states instead, which no one-handed weapon
/// uses. Their controller then plays every other attack as the game does, so it stays in place until an atgeir attack
/// needs its own animations back. The atgeir states can restart themselves too, and blend out after the whole clip.
/// </para>
/// </summary>
internal static class WarfareAnimationHosts
{
    private const string Manager = "KG_Managers.AnimationReplaceManager";

    /// <summary>Warfare's animations, the game's clips they replace, and the triggers of those clips' states.</summary>
    private static readonly (string Animation, string Clip, string Trigger)[] Warpikes =
    [
        ("WarpikeMain0", "2Hand-Spear-Attack1", "atgeir_attack0"),
        ("WarpikeMain1", "2Hand-Spear-Attack9", "atgeir_attack1"),
        ("WarpikeMain2", "2Hand-Spear-Attack3", "atgeir_attack2"),
    ];

    private static readonly HashSet<string> HostTriggers = [];

    private static FieldInfo _controllers;
    private static FieldInfo _animations;
    private static FieldInfo _vanilla;
    private static AnimatorOverrideController _hosted;
    private static bool _done;

    public static void Patch(Harmony harmony)
    {
        System.Type manager = AccessTools.TypeByName(Manager);
        _controllers = AccessTools.Field(manager, "Controllers");
        _animations = AccessTools.Field(manager, "AllExternalAnimations");
        _vanilla = AccessTools.Field(manager, "VanillaController");
        if (_controllers == null || _animations == null || _vanilla == null)
        {
            ActiveCombatCompatPlugin.Log.LogWarning($"Couldn't find Warfare's animation manager ({Manager}), so its "
                + "warpike attacks may cut short when mixed with the game's in a stance.");
            return;
        }

        foreach ((string _, string _, string trigger) in Warpikes)
        {
            _ = HostTriggers.Add(trigger);
        }

        // After Warfare builds its controllers when the first player starts (its postfix has the highest priority).
        _ = harmony.Patch(AccessTools.Method(typeof(Player), nameof(Player.Start)),
            postfix: new HarmonyMethod(typeof(WarfareAnimationHosts), nameof(AfterPlayerStart)) { priority = Priority.Last });
        _ = harmony.Patch(AccessTools.Method(typeof(ZSyncAnimation), nameof(ZSyncAnimation.RPC_SetTrigger)),
            prefix: new HarmonyMethod(typeof(WarfareAnimationHosts), nameof(BeforeSetTrigger)));
    }

    /// <summary>Once Warfare has built its controllers: moves the warpike's animations into the atgeir's states.</summary>
    private static void AfterPlayerStart()
    {
        if (_done || _controllers.GetValue(null) is not IDictionary controllers || !controllers.Contains(Warpikes[0].Animation))
        {
            return;
        }

        _done = true;
        RuntimeAnimatorController vanilla = _vanilla.GetValue(null) as RuntimeAnimatorController;
        RuntimeAnimatorController game = vanilla is AnimatorOverrideController over ? over.runtimeAnimatorController : vanilla;
        if (game == null || _animations.GetValue(null) is not IDictionary animations)
        {
            return;
        }

        AnimatorOverrideController hosted = new(game) { name = "ActiveCombatCompat.Warpikes" };
        List<KeyValuePair<AnimationClip, AnimationClip>> overrides = [];
        hosted.GetOverrides(overrides);
        int replaced = 0;
        for (int i = 0; i < overrides.Count; i++)
        {
            foreach ((string animation, string clip, string _) in Warpikes)
            {
                if (overrides[i].Key.name == clip && animations[animation] is AnimationClip own)
                {
                    overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(overrides[i].Key, own);
                    replaced++;
                }
            }
        }

        if (replaced != Warpikes.Length)
        {
            ActiveCombatCompatPlugin.Log.LogWarning("Couldn't find the warpike's or the atgeir's animations, so Warfare's warpike "
                + "attacks may cut short when mixed with the game's in a stance.");
            return;
        }

        hosted.ApplyOverrides(overrides);
        foreach ((string animation, string _, string trigger) in Warpikes)
        {
            controllers[animation] = new KeyValuePair<RuntimeAnimatorController, string>(hosted, trigger);
        }

        _hosted = hosted;
    }

    /// <summary>
    /// Before any animation trigger, on every client: an atgeir attack after a warpike's needs the game's own
    /// animations back. Other triggers play as the game's under the warpike's controller, and Warfare's own
    /// animations swap controllers as Warfare does.
    /// </summary>
    private static void BeforeSetTrigger(ZSyncAnimation __instance, string name)
    {
        Animator animator = __instance.m_animator;
        if (_hosted == null || animator == null || animator.runtimeAnimatorController != _hosted || !HostTriggers.Contains(name)
            || _vanilla.GetValue(null) is not RuntimeAnimatorController vanilla)
        {
            return;
        }

        animator.runtimeAnimatorController = vanilla;
        animator.Update(0f);
    }
}
