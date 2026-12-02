using System.Collections.Generic;

using ActiveCombat.Api;

using BepInEx.Configuration;

using HarmonyLib;

namespace ActiveCombatCompat.Core;

/// <summary>
/// <para>
/// ActiveCombat support for one other mod: which of its weapons belong to which weapon class, the classes and
/// animations it needs, and any patches to make the two mods work together.
/// </para>
/// <para>
/// To support another mod, add a folder under Mods/ with a subclass of this, add it to
/// <see cref="CompatModules.All"/>, and give the plugin a soft dependency on the mod's GUID.
/// </para>
/// </summary>
internal abstract class CompatModule
{
    /// <summary>The supported mod's name, used for its on/off setting and in the log.</summary>
    public abstract string Name { get; }

    /// <summary>The supported mod's BepInEx plugin GUID. The module loads only when a plugin with it is installed.</summary>
    public abstract string ModGuid { get; }

    /// <summary>
    /// Registers everything with ActiveCombat's API. Runs in this plugin's Awake, after the supported mod's, and
    /// before ActiveCombat binds its movesets, so added animations reach every moveset's Animation setting.
    /// </summary>
    /// <param name="config">This plugin's config file, where the module's weapon classes keep their movesets.</param>
    /// <param name="harmony">For any patches the module needs.</param>
    public abstract void Load(ConfigFile config, Harmony harmony);

    /// <summary>Every item prefab the module gave a class, checked once the game's items are loaded.</summary>
    public List<string> Prefabs { get; } = [];

    /// <summary>Gives each item prefab the weapon class, and remembers it to check it exists.</summary>
    protected void SetWeaponClass(string weaponClass, IEnumerable<string> prefabs)
    {
        foreach (string prefab in prefabs)
        {
            ActiveCombatApi.SetWeaponClass(prefab, weaponClass);
            Prefabs.Add(prefab);
        }
    }
}
