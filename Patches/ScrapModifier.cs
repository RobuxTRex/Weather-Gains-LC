/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: ScrapModifier.cs
 * Authors: @sulphurmeow
 * Description: Applies the scrap quality and quantity modifiers to active levels from the product of
 *              the base (weather) and compound (level) modifiers.
 */

using HarmonyLib;
using WeatherGains.Compatability;

namespace WeatherGains.Patches;

/// <summary>
/// Patches the RoundManager class to modify the amount of scrap spawned.
/// </summary>
[HarmonyPatch(typeof(RoundManager))]
public class ScrapModifier
{
    /// <summary>
    /// The currently applied modifier.
    /// </summary>
    public static ScrapModifierRawPair ActiveModifier { get; private set; } = new(1f, 1f);

    /// <summary>
    /// Applies the modifier to this level.
    /// </summary>
    [HarmonyPatch("SpawnScrapInLevel")]
    [HarmonyAfter(WeatherRegistryCompat.WeatherRegistryGuid)] // Resets the fucking multiplier!!
    [HarmonyPriority(Priority.Last)]
    [HarmonyPrefix]
    private static void SpawnScrapInLevelPrefix(RoundManager __instance)
    {
        // Get the modifiers for this level.
        var modifiers = ModifierManager.GetModifierPairForLevel(__instance.currentLevel);

        /*
         * It seems WeatherRegistry also has its own multiplier.
         * The WeatherGains modifier will simply compound on top of the already present modifier, since
         * WeatherRegistry also checks for other mods', e.g. BrutalCompany.
        */
        if (WeatherRegistryCompat.IsPresent)
        {
            // At this point, every other mods' modifiers should have been applied.
            var currentModifier = new ScrapModifierRawPair(
                __instance.scrapValueMultiplier,
                __instance.scrapAmountMultiplier
            );

            // Apply the currently active modifiers with WeatherGains'.
            modifiers *= currentModifier;

            Plugin.Logger.LogInfo(
                "The WeatherRegistry mod was detected! The modifiers in WeatherGains' config have been "
                    + "multiplied by the ones set by WeatherRegistry."
            );
        }

        // Apply the modifiers to the level.
        ActiveModifier = modifiers;
        __instance.scrapAmountMultiplier = modifiers.QuantityModifier * 0.4f; // Well done Zeekers?
        __instance.scrapValueMultiplier = modifiers.QualityModifier;

        // Log to output.
        Plugin.Logger.LogMessage(
            "Successfully applied a quality and quantity modifier of "
                + $"{ActiveModifier} to {__instance.currentLevel.PlanetName}."
        );

        DebugTools.LogDebug(
            $"{__instance.currentLevel.PlanetName} new modifier: "
                + $"{__instance.scrapValueMultiplier}x, {__instance.scrapAmountMultiplier}x."
        );
    }

    /// <summary>
    /// Removes the active modifier applied to this level.
    /// This is executed last in case another mod patches this and divides the multiplier by its own
    /// amount, which would corrupt the value.
    /// </summary>
    [HarmonyPatch("SpawnScrapInLevel")]
    [HarmonyAfter(WeatherRegistryCompat.WeatherRegistryGuid)]
    [HarmonyPriority(Priority.First)]
    [HarmonyPostfix]
    private static void SpawnScrapInLevelPostfix(RoundManager __instance)
    {
        if (WeatherRegistryCompat.IsPresent)
            Plugin.Logger.LogInfo(
                "If WeatherRegistry's values are weird, check your config for both plugins!"
            );
    }
}
