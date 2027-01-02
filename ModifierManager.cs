/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: ModifierManager.cs
 * Authors: @sulphurmeow
 * Description: Manages retrieving and computing quality and quantity modifiers for levels and weather types.
 */

using System.Collections.Generic;
using WeatherGains.General;

namespace WeatherGains;

/// <summary>
/// A raw quality and quantity modifier (multiplier) pair.
/// </summary>
public struct ScrapModifierRawPair(float qualityModifier, float quantityModifier)
{
    /// <summary>
    /// The multiplier for scrap quality (value).
    /// </summary>
    public float QualityModifier { get; internal set; } = qualityModifier;

    /// <summary>
    /// The multiplier for scrap quantity (amount).
    /// </summary>
    public float QuantityModifier { get; internal set; } = quantityModifier;

    /// <summary>
    /// Formats the raw modifier pair into a string in the format:
    /// {Qual}x, {Quan}x
    /// </summary>
    /// <returns>Formatted string.</returns>
    public new string ToString()
    {
        return $"{QualityModifier}x, {QuantityModifier}";
    }

    public static ScrapModifierRawPair operator *(ScrapModifierRawPair a, ScrapModifierRawPair b) =>
        new(a.QualityModifier * b.QualityModifier, a.QuantityModifier * b.QuantityModifier);
}

/// <summary>
/// Manages the logic of modifiers.
/// </summary>
public static class ModifierManager
{
    /// <summary>
    /// Default base modifiers for all weather types.
    /// </summary>
    public static readonly Dictionary<
        LevelWeatherType,
        ScrapModifierRawPair
    > DefaultWeatherModifier = new()
    {
        { LevelWeatherType.None, new ScrapModifierRawPair(1f, 1f) },
        { LevelWeatherType.DustClouds, new ScrapModifierRawPair(1f, 1f) },
        { LevelWeatherType.Rainy, new ScrapModifierRawPair(1.125f, 1.025f) },
        { LevelWeatherType.Stormy, new ScrapModifierRawPair(1.175f, 1.05f) },
        { LevelWeatherType.Foggy, new ScrapModifierRawPair(1.1f, 1f) },
        { LevelWeatherType.Flooded, new ScrapModifierRawPair(1.2f, 1f) },
        { LevelWeatherType.Eclipsed, new ScrapModifierRawPair(1.35f, 1.15f) },
    };

    /// <summary>
    /// Default base modifiers for all vanilla risk levels.
    /// Some modded levels may have altered risk levels, which will always have a value of 1.
    /// </summary>
    public static readonly Dictionary<string, ScrapModifierRawPair> DefaultLevelModifier = new()
    {
        { "D--", new ScrapModifierRawPair(0.9f, 1f) },
        { "D-", new ScrapModifierRawPair(0.925f, 1f) },
        { "D", new ScrapModifierRawPair(0.95f, 1f) },
        { "D+", new ScrapModifierRawPair(0.975f, 1f) },
        { "C-", new ScrapModifierRawPair(1f, 1f) },
        { "C", new ScrapModifierRawPair(1f, 1f) },
        { "C+", new ScrapModifierRawPair(1f, 1f) },
        { "B-", new ScrapModifierRawPair(1.01f, 1.01f) },
        { "B", new ScrapModifierRawPair(1.02f, 1.02f) },
        { "B+", new ScrapModifierRawPair(1.03f, 1.03f) },
        { "A-", new ScrapModifierRawPair(1.04f, 1.04f) },
        { "A", new ScrapModifierRawPair(1.05f, 1.05f) },
        { "A+", new ScrapModifierRawPair(1.06f, 1.06f) },
        { "S-", new ScrapModifierRawPair(1.07f, 1.07f) },
        { "S", new ScrapModifierRawPair(1.08f, 1.08f) },
        { "S+", new ScrapModifierRawPair(1.09f, 1.09f) },
        { "S++", new ScrapModifierRawPair(1.1f, 1.1f) },
    };

    /// <summary>
    /// Retrieves the complete quantity and quality modifiers for the currently active provided level.
    /// </summary>
    /// <param name="level">The currently active level.</param>
    /// <returns>The complete modifier pair.</returns>
    public static ScrapModifierRawPair GetModifierPairForLevel(SelectableLevel level)
    {
        return new ScrapModifierRawPair
        {
            QualityModifier = GetModifierForLevel(level, ScrapModifierType.Quality),
            QuantityModifier = GetModifierForLevel(level, ScrapModifierType.Quantity),
        };
    }

    /// <summary>
    /// Retrieves the complete modifier for an active level for a given type.
    /// This includes the base (weather) modifier and compound (level) modifier.
    /// </summary>
    /// <param name="level">The currently active level.</param>
    /// <param name="type">The type of modifier to retrieve.</param>
    /// <returns>The complete modifier; defaults to 1f if inapplicable.</returns>
    public static float GetModifierForLevel(SelectableLevel level, ScrapModifierType type)
    {
        DebugTools.LogDebug(
            $"Attempting to get the {type.ToString()} modifier for {level.PlanetName}"
        );

        // Retrieve the base modifier for the currently active weather.
        var weatherName = level.currentWeather.ToString().Replace(" ", "");
        var baseSuccess = GetRawModifier(
            weatherName,
            type,
            Plugin.BepConfig.WeatherModifiers,
            out var baseModifier
        );
        // Bind and load the custom weather to the config if not already loaded.
        if (!baseSuccess)
        {
            DebugTools.LogDebug(
                $"Custom weather type {weatherName} not already loaded - binding it!"
            );

            var modifierPair = Plugin
                .BepConfig.BindWeather(weatherName, new ScrapModifierRawPair(1f, 1f))
                .ToRawPair();

            baseModifier =
                type == ScrapModifierType.Quality
                    ? modifierPair.QualityModifier
                    : modifierPair.QuantityModifier;
        }

        DebugTools.LogDebug($"Retrieved a base modifier of {baseModifier}");

        // Retrieve the compound modifier for the currently active level.
        var compoundSuccess = false;
        var compoundModifier = 1f;

        // Get the level - if either of these checks fail, we default.
        var indexedLevel = LevelStore.GetLevel(level.sceneName);
        DebugTools.LogDebug($"Indexed level: {indexedLevel}");
        if (indexedLevel is not null)
            compoundSuccess = GetRawModifier<IndexedLevel>(
                indexedLevel.GetValueOrDefault(), // Safe - not null at this point.
                type,
                Plugin.BepConfig.LevelModifiers,
                out compoundModifier
            );

        DebugTools.LogDebug(
            $"Successful retrieval of compound modifier? {compoundSuccess}, value: {compoundModifier}"
        );

        // If we've retrieved both modifiers now, calculate and return the final modifier.
        if (compoundSuccess)
        {
            var modifier = baseModifier * compoundModifier;
            DebugTools.LogDebug($"{level.PlanetName} {type.ToString()} modifier: {modifier}");
            return modifier;
        }

        // Get the default modifier for this level's hazard level, if possible.
        var hazardSuccess = DefaultLevelModifier.TryGetValue(
            level.riskLevel,
            out var hazardModifierRawPair
        );
        // If successful, apply the correct modifier.
        // If not successful, it'll just stick with 1f.
        if (hazardSuccess)
            compoundModifier =
                type == ScrapModifierType.Quality
                    ? hazardModifierRawPair.QualityModifier
                    : hazardModifierRawPair.QuantityModifier;

        DebugTools.LogDebug(
            "Successful retrieval of default compound modifier? "
                + $"{hazardSuccess}, value: {compoundModifier}, hazard: {level.riskLevel}"
        );

        // Calculate and return the final modifier.
        var finalModifier = baseModifier * compoundModifier;
        DebugTools.LogDebug($"{level.PlanetName} {type.ToString()} modifier: {finalModifier}");
        return finalModifier;
    }

    /// <summary>
    /// Abstraction to retrieve the raw modifier of a specific condition in a modifier dictionary.
    /// </summary>
    /// <param name="condition">The condition that separates modifiers in the dictionary - the key.</param>
    /// <param name="type">The type of modifier to retrieve.</param>
    /// <param name="modifiers">The dictionary of conditions and modifier pairs from the config.</param>
    /// <param name="modifier">The retrieved modifier - will always be 1f on failure.</param>
    /// <typeparam name="TK">The type of condition.</typeparam>
    /// <returns>Whether the retrieval succeeded or not.</returns>
    private static bool GetRawModifier<TK>(
        TK condition,
        ScrapModifierType type,
        Dictionary<TK, ScrapModifierConfigPair> modifiers,
        out float modifier
    )
    {
        // Set the modifier value in case of failure.
        modifier = 1f;

        // Retrieve the condition from the modifiers dictionary, if present.
        var conditionExists = modifiers.TryGetValue(condition, out var modifierConfigPair); // Is it possible we could have a modded condition that isn't already indexed?
        if (!conditionExists)
            return false;

        // Unbox the config entries from the pair into raw float values.
        var modifierRawPair = modifierConfigPair.ToRawPair();

        // And unbox the correct modifier type from the pair!
        modifier =
            type == ScrapModifierType.Quality
                ? modifierRawPair.QualityModifier
                : modifierRawPair.QuantityModifier;

        return true;
    }
}
