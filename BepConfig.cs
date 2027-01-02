/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: BepConfig.cs
 * Authors: @sulphurmeow
 * Description: Manages the plugin's configuration file, including binding fields, retrieving values,
 *              and providing a reliable abstraction for other components of the plugin.
 */

using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using WeatherGains.General;

namespace WeatherGains;

/// <summary>
/// A quality and quantity modifier (multiplier) pair in the form of configuration entries.
/// </summary>
internal struct ScrapModifierConfigPair
{
    /// <summary>
    /// The multiplier for scrap quality (value).
    /// </summary>
    internal ConfigEntry<float> QualityModifier { get; set; }

    /// <summary>
    /// The multiplier for scrap quantity (amount).
    /// </summary>
    internal ConfigEntry<float> QuantityModifier { get; set; }

    /// <summary>
    /// Unwraps the value present in each config entry in the pair and returns the values as a raw pair.
    /// </summary>
    /// <returns>The unboxed raw modifier pair.</returns>
    internal ScrapModifierRawPair ToRawPair()
    {
        return new ScrapModifierRawPair
        {
            QualityModifier = this.QualityModifier.Value,
            QuantityModifier = this.QuantityModifier.Value,
        };
    }
}

internal enum ScrapModifierType
{
    /// <summary>
    /// Modifier that impacts the quality of scrap.
    /// </summary>
    Quality,

    /// <summary>
    /// Modifier that impacts the quantity of scrap.
    /// </summary>
    Quantity,
}

internal class BepConfig
{
    internal ConfigEntry<bool> PluginEnabled,
        DebugEnabled;

    internal ConfigEntry<int> ConfigVersion;

    internal readonly Dictionary<IndexedLevel, ScrapModifierConfigPair> LevelModifiers = [];
    internal readonly Dictionary<string, ScrapModifierConfigPair> WeatherModifiers = [];

    private const int Version = 3;

    private const string GeneralSectionLabel = "General";
    private const string DebugSectionLabel = "Debug";
    private const string WeatherSectionLabel = "Weather";
    private const string LevelSectionLabel = "Levels";

    private readonly ConfigFile _config;

    internal BepConfig(ConfigFile config)
    {
        this._config = config;

        // Bind and save new config
        _config.SaveOnConfigSet = true;
        BindConfig();
        _config.Save();
    }

    /// <summary>
    /// Writes and rebinds scrap modifiers to the config for each active level.
    /// </summary>
    internal void RefreshModifiers()
    {
        var levels = LevelStore.Levels;

        // Create a config modifier pair for each active level
        foreach (var level in levels)
            RefreshModifier(level);

        _config.Save();
    }

    /// <summary>
    /// Writes and rebinds scrap modifiers to the config for a singular active level.
    /// </summary>
    internal void RefreshModifier(IndexedLevel level)
    {
        DebugTools.LogDebug($"Binding indexed level {level.LevelSlug} to config!");
        // Ensure we aren't inserting a duplicate level entry
        if (LevelModifiers.ContainsKey(level))
            return;

        // Retrieve the default modifier for this level; 1/1 if not found
        var exists = ModifierManager.DefaultLevelModifier.TryGetValue(
            level.RiskDegree,
            out var defaultModifier
        );
        if (!exists)
            defaultModifier = new ScrapModifierRawPair(1f, 1f);

        // Bind for quantity and quality modifiers for this level
        LevelModifiers[level] = new ScrapModifierConfigPair
        {
            QualityModifier = BindLevelModifier(
                level,
                ScrapModifierType.Quality,
                defaultModifier.QualityModifier
            ),
            QuantityModifier = BindLevelModifier(
                level,
                ScrapModifierType.Quantity,
                defaultModifier.QuantityModifier
            ),
        };
    }

    private void BindConfig()
    {
        // GENERAL

        // enabled
        PluginEnabled = _config.Bind(
            new ConfigDefinition(GeneralSectionLabel, "Enabled"),
            true,
            new ConfigDescription(
                "Determines whether the plugin will apply scrap modifiers. "
                    + "If disabled, the plugin will not function."
            )
        );

        // debug_mode
        DebugEnabled = _config.Bind(
            new ConfigDefinition(GeneralSectionLabel, "Debug"),
            false,
            new ConfigDescription(
                "Logs developer information for debugging. "
                    + "If you don't explicitly need this, don't enable it!"
            )
        );

        // DEBUG

        // config_version
        ConfigVersion = _config.Bind(
            new ConfigDefinition(DebugSectionLabel, "Edition"),
            Version,
            new ConfigDescription(
                "The version of this config - used for migrating older versions safely. "
                    + "!! DO NOT MODIFY !!",
                new AcceptableValueList<int>(3)
            )
        );

        // WEATHER

        // Bind base modifiers for each weather type
        foreach (LevelWeatherType weather in Enum.GetValues(typeof(LevelWeatherType)))
        {
            // Gets the default modifier for this weather type; (1f, 1f) if non-vanilla.
            // This check is generally unnecessary, but it's best to play it safe!
            var defaultModifierExists = ModifierManager.DefaultWeatherModifier.TryGetValue(
                weather,
                out var defaultModifier
            );
            if (!defaultModifierExists)
                defaultModifier = new ScrapModifierRawPair(1f, 1f);

            BindWeather(weather.ToString(), defaultModifier);
        }
    }

    /// <summary>
    /// Binds the weather type's modifier values in the config.
    /// </summary>
    /// <param name="weatherName">The name of the weather type.</param>
    /// <param name="defaultModifier">The default values of the config entries.</param>
    internal ScrapModifierConfigPair BindWeather(
        string weatherName,
        ScrapModifierRawPair defaultModifier
    ) =>
        WeatherModifiers[weatherName] = new ScrapModifierConfigPair()
        {
            QualityModifier = BindWeatherModifier(
                weatherName,
                ScrapModifierType.Quality,
                defaultModifier.QualityModifier
            ),
            QuantityModifier = BindWeatherModifier(
                weatherName,
                ScrapModifierType.Quantity,
                defaultModifier.QuantityModifier
            ),
        };

    private ConfigEntry<float> BindLevelModifier(
        IndexedLevel indexedLevel,
        ScrapModifierType type,
        float defaultValue
    )
    {
        var typeString = type == ScrapModifierType.Quality ? "value" : "amount";

        return _config.Bind(
            new ConfigDefinition(LevelSectionLabel, $"{indexedLevel.LevelName}_{type}_Modifier"),
            defaultValue,
            new ConfigDescription(
                $"Modifier for the {typeString} of scrap spawned on this level."
                    + "\nThis is a multiplier on top of that for the active weather.",
                new AcceptableValueRange<float>(0.1f, 10f)
            )
        );
    }

    private ConfigEntry<float> BindWeatherModifier(
        string weather,
        ScrapModifierType type,
        float defaultValue
    )
    {
        // TODO: code reusability here?
        var typeString = type == ScrapModifierType.Quality ? "value" : "amount";

        return _config.Bind(
            new ConfigDefinition(WeatherSectionLabel, $"{weather}_{type}_Base_Modifier"),
            defaultValue,
            new ConfigDescription(
                $"Base modifier for the {typeString} of scrap spawned when this weather is active.",
                new AcceptableValueRange<float>(0.1f, 10f)
            )
        );
    }
}
