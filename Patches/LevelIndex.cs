/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: LevelIndex.cs
 * Authors: @sulphurmeow
 * Description: Indexes all loaded levels in the game.
 */

using HarmonyLib;
using WeatherGains.General;

namespace WeatherGains.Patches;

/// <summary>
/// Indexes all loaded levels from the StartOfRound class.
/// </summary>
[HarmonyPatch(typeof(StartOfRound))]
public class LevelIndex
{
    [HarmonyPatch("Awake")]
    [HarmonyPrefix]
    [HarmonyPriority(Priority.Last)]
    private static void Awake(StartOfRound __instance)
    {
        var moons = __instance.levels;
        foreach (var moon in moons)
        {
            // Ensure we do not index the company building!
            if (moon.maxScrap < 1 || !moon.planetHasTime)
            {
                DebugTools.LogDebug($"Skipped inapplicable level: {moon.PlanetName}.");
                continue;
            }

            DebugTools.LogDebug($"Found indexable level: {moon.PlanetName}.");
            LevelStore.IndexLevel(moon);
        }
    }
}
