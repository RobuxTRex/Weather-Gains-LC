/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: WeatherRegistry.cs
 * Authors: @sulphurmeow
 * Description: Improves compatability with the WeatherRegistry mod by integrating the modifiers
 *              into its own multiplier system.
 */

using BepInEx.Bootstrap;

namespace WeatherGains.Compatability;

internal static class WeatherRegistryCompat
{
    /// <summary>
    /// The plugin GUID for the WeatherRegistry plugin.
    /// </summary>
    internal const string WeatherRegistryGuid = "mrov-WeatherRegistry";

    /// <summary>
    /// Whether the WeatherRegistry mod is currently present.
    /// </summary>
    internal static bool IsPresent => Chainloader.PluginInfos.ContainsKey(WeatherRegistryGuid);
}
