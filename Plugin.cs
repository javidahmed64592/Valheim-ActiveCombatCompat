using System.Collections;

using ActiveCombat;

using ActiveCombatCompat.Core;
using ActiveCombatCompat.Mods.Warfare;

using BepInEx;
using BepInEx.Logging;

using HarmonyLib;

using Jotunn.Utils;

namespace ActiveCombatCompat;

/// <summary>
/// Makes ActiveCombat work with other mods' weapons. Each supported mod is a <see cref="CompatModule"/> in its own
/// folder under Mods/, and loads only when that mod is installed; see <see cref="CompatModules"/>.
/// </summary>
/// <remarks>
/// Every supported mod also needs a soft dependency here, so BepInEx loads it first and its weapons, animations and
/// skills exist when its module runs.
/// </remarks>
[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[BepInDependency(Jotunn.Main.ModGuid)]
[BepInDependency(ActiveCombatPlugin.PluginGUID, "0.9.0")]
[BepInDependency(WarfareModule.Guid, BepInDependency.DependencyFlags.SoftDependency)]
[NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.Minor)]
public class ActiveCombatCompatPlugin : BaseUnityPlugin
{
    public const string PluginGUID = "javidahmed64592.activecombatcompat";
    public const string PluginName = "Active Combat Compat";
    public const string PluginVersion = "0.3.0";

    internal static ManualLogSource Log { get; private set; }

    private Harmony _harmony;

    private void Awake()
    {
        Log = Logger;
        ConfigMigration.ReadSavedDefaults(Config);
        _harmony = new Harmony(PluginGUID);
        CompatModules.Load(Config, _harmony);
    }

    /// <summary>
    /// A frame after every plugin's Start, when ActiveCombat has bound the added weapon classes' settings: moves those
    /// still at an old default to the new one, then watches the config file.
    /// </summary>
    private IEnumerator Start()
    {
        yield return null;
        ConfigMigration.MoveOldDefaults(Config);
        ConfigReload.Watch(this, Logger);
    }

    private void OnDestroy()
    {
        ConfigReload.Stop();
        _harmony?.UnpatchSelf();
    }
}
