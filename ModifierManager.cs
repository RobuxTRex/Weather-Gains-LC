using System.Collections.Generic;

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
}

/// <summary>
/// Manages the logic of modifiers.
/// </summary>
public static class ModifierManager
{
    /// <summary>
    /// Default base modifiers for all weather types.
    /// </summary>
    public static readonly Dictionary<LevelWeatherType, ScrapModifierRawPair> DefaultWeatherModifier =
        new ()
        {
            { LevelWeatherType.None, new ScrapModifierRawPair(1f, 1f) },
            { LevelWeatherType.DustClouds, new ScrapModifierRawPair(1f, 1f) },
            { LevelWeatherType.Rainy, new ScrapModifierRawPair(1.125f, 1.025f) },
            { LevelWeatherType.Stormy, new ScrapModifierRawPair(1.175f, 1.05f) },
            { LevelWeatherType.Foggy, new ScrapModifierRawPair(1.1f, 1f) },
            { LevelWeatherType.Flooded, new ScrapModifierRawPair(1.2f, 1f) },
            { LevelWeatherType.Eclipsed, new ScrapModifierRawPair(1.35f, 1.15f) }
        };
    
    /// <summary>
    /// Default base modifiers for all vanilla risk levels.
    /// Some modded levels may have altered risk levels, which will always have a value of 1.
    /// </summary>
    public static readonly Dictionary<string, ScrapModifierRawPair> DefaultLevelModifier =
        new ()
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
}
