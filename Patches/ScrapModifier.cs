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
    /// The last modifier to be applied.
    /// This may or may not be actively in effect.
    /// </summary>
    public static ScrapModifierRawPair PreviousModifier { get; private set; } = ActiveModifier;

    /// <summary>
    /// Applies the modifier to this level.
    /// This is executed first so any other mods' modifiers can be calculated correctly.
    /// </summary>
    [HarmonyPatch("SpawnScrapInLevel")]
    [HarmonyPrefix]
    [HarmonyPriority(Priority.First)]
    private static void SpawnScrapInLevelPrefix(RoundManager __instance)
    {
        // Get the modifiers for this level.
        var modifiers = ModifierManager.GetModifierPairForLevel(__instance.currentLevel);

        // Apply the modifiers to the level.
        ActiveModifier = modifiers;
        PreviousModifier = modifiers;
        __instance.scrapAmountMultiplier *= modifiers.QuantityModifier;
        __instance.scrapValueMultiplier *= modifiers.QualityModifier;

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
    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    private static void SpawnScrapInLevelPostfix(RoundManager __instance)
    {
        // Remove the modifiers from this level.
        __instance.scrapAmountMultiplier /= ActiveModifier.QuantityModifier;
        __instance.scrapValueMultiplier /= ActiveModifier.QualityModifier;

        ActiveModifier = new ScrapModifierRawPair(1f, 1f);

        // Log to output.
        Plugin.Logger.LogMessage(
            $"Successfully removed modifiers from {__instance.currentLevel.PlanetName}."
        );

        DebugTools.LogDebug(
            $"{__instance.currentLevel.PlanetName} new modifier: "
                + $"{__instance.scrapValueMultiplier}x, {__instance.scrapAmountMultiplier}x."
        );
    }
}
