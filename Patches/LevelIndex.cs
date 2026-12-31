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
    private static void Awake(StartOfRound __instance)
    {
        var moons = __instance.levels;
        foreach (var moon in moons)
        {
            // Ensure we do not index the company building!
            if (moon.maxScrap < 1 || !moon.planetHasTime)
                continue;
            
            DebugTools.LogDebug($"Found indexable level: {moon.PlanetName}.");
            LevelStore.IndexLevel(moon);
        }
    }
    
}
