/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: RedLocustBeesModifier.cs
 * Authors: @sulphurmeow
 * Description: Applies the scrap quality modifier to spawned bee hives using a HarmonyX transpiler.
 */

using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using WeatherGains.Patches;

namespace WeatherGains.Transpilers;

/// <summary>
/// Applies the quality modifier to spawned bees (known as RedLocustBees).
/// </summary>
[HarmonyPatch(typeof(RedLocustBees))]
public class RedLocustBeesModifier
{
    public static float GetHiveQualityModifier()
    {
        DebugTools.LogDebug($"Active modifier: {ScrapModifier.PreviousModifier.QualityModifier}");
        return ScrapModifier.PreviousModifier.QualityModifier;
    }

    [HarmonyPatch("SpawnHiveNearEnemy")]
    [HarmonyPriority(Priority.First)]
    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions
    )
    {
        // Convert the IL instructions into a list.
        var codes = new List<CodeInstruction>(instructions);

        // Retrieve the method info for the quality modifier getter.
        var modifier = AccessTools.Method(
            typeof(RedLocustBeesModifier),
            nameof(GetHiveQualityModifier)
        );
        // This is for all practical purposes unreachable. But why not!
        if (modifier is null)
        {
            Plugin.Logger.LogWarning(
                "Unable to find the quality modifier property from the static getter! "
                    + "Please report this on GitHub!"
            );

            return codes;
        }

        // Search for the instruction we want to append our logic to.
        var found = FindIndex(codes, out var index);
        if (!found)
        {
            Plugin.Logger.LogWarning(
                "Unable to find index to inject IL into bee transpiler! "
                    + "This means that bees will not be impacted by quality modifiers."
            );

            return codes;
        }

        // Inject the quality modifier logic into the IL.
        var injectedInstructions = new List<CodeInstruction>
        {
            // Access local variable hiveScrapValue.
            new(OpCodes.Ldloc_S, (byte)0x04), // Pushes the hiveScrapValue onto the stack as an int32.
            new(OpCodes.Conv_R4), // Converts hiveScrapValue into a float32.
            // Inject static QualityModifier property.
            new(OpCodes.Call, modifier), // Injects value modifier into IL; pushes float32 onto the stack.
            // Perform the multiplication operation - produces a float32.
            new(OpCodes.Mul), // Performs: hiveScrapValue * modifier (float32)
            // Load the calculation result back into hiveScrapValue.
            new(OpCodes.Conv_I4), // Converts the result back into an int32 - truncates value towards zero.
            new(OpCodes.Stloc_S, (byte)0x04), // Pops the calculation result back into hiveScrapValue.
        };

        // Redirect branches targeting original instructions to the injected instructions.
        injectedInstructions[0].labels.AddRange(codes[index].labels);
        codes[index].labels.Clear();

        codes.InsertRange(index, injectedInstructions);

        return codes;
    }

    /// <summary>
    /// Crawls the provided IL instructions for the target injection index.
    /// </summary>
    /// <param name="codes">IL instructions to crawl.</param>
    /// <param name="index">The index to inject at; -1 if not found.</param>
    /// <returns>Whether the target index was found.</returns>
    private static bool FindIndex(List<CodeInstruction> codes, out int index)
    {
        for (var i = 0; i <= codes.Count - 3; i++)
        {
            if (
                codes[i].opcode != OpCodes.Ldc_I4
                || codes[i + 1].opcode != OpCodes.Callvirt
                || codes[i + 2].opcode != OpCodes.Stloc_S
            )
                continue;

            index = i + 3;
            return true;
        }

        index = -1;
        return false;
    }
}
