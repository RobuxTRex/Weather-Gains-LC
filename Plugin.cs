using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace WeatherGains;

[BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
public class Plugin : BaseUnityPlugin
{
    internal static BepConfig BepConfig { get; private set; } = null!;
    internal new static ManualLogSource Logger { get; private set; } = null!;
    
    private static Harmony Harmony { get; } = new(PluginInfo.Guid);
    
    private void Awake()
    {
        Logger = base.Logger;

        BepConfig = new BepConfig(base.Config);
        
        DebugTools.LogDebug($"{PluginInfo.Name} configuration version {BepConfig.ConfigVersion.Value} bound!");
        
        // Disable the plugin if not enabled in config
        if (!BepConfig.PluginEnabled.Value)
        {
            Logger.LogMessage($"{PluginInfo.Name} is disabled; unloading!");
            return;
        }
        
        Patch();
        
        Logger.LogMessage($"{PluginInfo.Name} is loaded!");
    }

    private static void Patch()
    {
        DebugTools.LogDebug("Applying HarmonyX patches...");
        Harmony.PatchAll();
        DebugTools.LogDebug($"Successfully applied HarmonyX patches to HID '{Harmony.Id}'!");
    }
}
