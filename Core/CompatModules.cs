using System;
using System.Collections.Generic;
using System.Linq;

using ActiveCombatCompat.Mods.Warfare;

using BepInEx.Bootstrap;
using BepInEx.Configuration;

using HarmonyLib;

using Jotunn.Managers;

namespace ActiveCombatCompat.Core;

/// <summary>Every supported mod, each loaded when it's installed and its setting under [Mods] is on.</summary>
internal static class CompatModules
{
    /// <summary>One module per supported mod.</summary>
    public static readonly CompatModule[] All =
    [
        new WarfareModule(),
    ];

    public static void Load(ConfigFile config, Harmony harmony)
    {
        foreach (CompatModule module in All)
        {
            ConfigEntry<bool> enabled = config.Bind("Mods", module.Name, true,
                $"Makes ActiveCombat work with {module.Name}'s weapons when {module.Name} is installed. Takes effect after a restart.");
            ConfigReload.NeedsRestart(enabled);
            if (!Chainloader.PluginInfos.TryGetValue(module.ModGuid, out BepInEx.PluginInfo info))
            {
                ActiveCombatCompatPlugin.Log.LogInfo($"{module.Name} isn't installed, so its support is skipped.");
                continue;
            }

            if (!enabled.Value)
            {
                ActiveCombatCompatPlugin.Log.LogInfo($"{module.Name} support is turned off in the config.");
                continue;
            }

            try
            {
                module.Load(config, harmony);
                Loaded.Add(module);
                ActiveCombatCompatPlugin.Log.LogInfo($"Loaded support for {module.Name} {info.Metadata.Version}.");
            }
            catch (Exception e)
            {
                ActiveCombatCompatPlugin.Log.LogError($"{module.Name} support failed to load, so it may be incomplete: {e}");
            }
        }

        if (Loaded.Count > 0)
        {
            ItemManager.OnItemsRegistered += CheckPrefabs;
        }
    }

    private static readonly List<CompatModule> Loaded = [];

    /// <summary>
    /// Once the game's items are loaded, warns about items a module gave a class that don't exist, as when the
    /// supported mod renames or removes them in an update. Runs once.
    /// </summary>
    private static void CheckPrefabs()
    {
        ItemManager.OnItemsRegistered -= CheckPrefabs;
        foreach (CompatModule module in Loaded)
        {
            List<string> missing = [.. module.Prefabs.Where(prefab => ObjectDB.instance.GetItemPrefab(prefab) == null)];
            if (missing.Count > 0)
            {
                ActiveCombatCompatPlugin.Log.LogWarning($"{module.Name} has no items named {string.Join(", ", missing)}, "
                    + "so they keep the class their skill and attack give them.");
            }
            else
            {
                ActiveCombatCompatPlugin.Log.LogInfo($"Found all {module.Prefabs.Count} {module.Name} items given a weapon class.");
            }
        }
    }
}
