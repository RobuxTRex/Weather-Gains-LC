/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: Plugin.cs
 * Authors: @sulphurmeow
 * Description: Main class and entry point for the plugin. Handles initialisation and patching.
 */

using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using WeatherGains.Compatability;

namespace WeatherGains;

[BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
[BepInDependency(
    WeatherRegistryCompat.WeatherRegistryGuid,
    BepInDependency.DependencyFlags.SoftDependency
)]
[BepInIncompatibility("DarthLilo.WeatherBonuses")]
[BepInIncompatibility("com.github.fredolx.meteomultiplier")]
public class Plugin : BaseUnityPlugin
{
    internal static BepConfig BepConfig { get; private set; } = null!;
    internal static new ManualLogSource Logger { get; private set; } = null!;

    private static Harmony Harmony { get; } = new(PluginInfo.Guid);

    private void Awake()
    {
        Logger = base.Logger;

        BepConfig = new BepConfig(base.Config);

        DebugTools.LogDebug(
            $"{PluginInfo.Name} configuration version {BepConfig.ConfigVersion.Value} bound!"
        );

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
