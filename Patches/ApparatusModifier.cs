/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: ApparatusModifier.cs
 * Authors: @sulphurmeow
 * Description: Applies the scrap quality modifier to the apparatus, if present.
 */

using HarmonyLib;

namespace WeatherGains.Patches;

/// <summary>
/// Applies the quality modifier to the apparatus item.
/// </summary>
[HarmonyPatch(typeof(LungProp))]
public class ApparatusModifier
{
    [HarmonyPatch("DisconnectFromMachinery")]
    [HarmonyPrefix]
    [HarmonyPriority(Priority.First)]
    private static void DisconnectFromMachineryPrefix(LungProp __instance)
    {
        // Retrieve the value modifier for this level.
        var modifier = ModifierManager.GetModifierForLevel(
            __instance.roundManager.currentLevel,
            ScrapModifierType.Quality
        );

        // Apply the quality modifier to the apparatus.
        var value = __instance.scrapValue * modifier;
        __instance.SetScrapValue((int)value);

        DebugTools.LogDebug($"Applied quality modifier to apparatus: {value}");
    }
}
