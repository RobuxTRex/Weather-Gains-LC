using System.Collections.Generic;
using BepInEx.Configuration;
using WeatherGains.General;

namespace WeatherGains;

/// <summary>
/// The quality and quantity modifiers (multipliers) applied to the base weather type modifier,
/// per level, for scrap amount and value.
/// </summary>
internal struct LevelModifierGroup
{
    /// <summary>
    /// The multiplier to the base weather type modifier for scrap quality (value).
    /// </summary>
    internal ConfigEntry<float> QualityModifier { get; set; }
    
    /// <summary>
    /// The multiplier to the base weather type modifier for scrap quantity (amount).
    /// </summary>
    internal ConfigEntry<float> QuantityModifier { get; set; }
}

internal enum LevelModifierType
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
    internal ConfigEntry<bool>
        PluginEnabled,
        DebugEnabled;

    internal ConfigEntry<int> ConfigVersion;

    internal Dictionary<IndexedLevel, LevelModifierGroup> LevelModifiers = [];
    
    private const int Version = 3;

    private const string DebugSectionLabel = "Debug";
    private const string GeneralSectionLabel = "General";
    private const string LevelSectionLabel = "Levels";

    private const string QualityModifierDescription = "Modifier for the value of scrap spawned on this level.";
    private const string QuantityModifierDescription = "Modifier for the amount of scrap spawned on this level.";
                                                      
    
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
        DebugTools.LogDebug($"Binding indexed level {level.levelSlug} to config!");
        // Ensure we aren't inserting a duplicate level entry
        if (LevelModifiers.ContainsKey(level))
            return;
        
        // Bind for quantity and quality modifiers for this level
        LevelModifiers[level] = new LevelModifierGroup
        {
            QualityModifier = BindModifier(level, LevelModifierType.Quality),
            QuantityModifier = BindModifier(level, LevelModifierType.Quantity)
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
                "Determines whether the plugin will apply scrap modifiers. " +
                "If disabled, the plugin will not function."
            )
        );
        
        // debug_mode
        DebugEnabled = _config.Bind(
            new ConfigDefinition(GeneralSectionLabel, "Debug"),
            false,
            new ConfigDescription(
                "Logs developer information for debugging. " +
                "If you don't explicitly need this, don't enable it!"
            )
        );
        
        // DEBUG
        
        // config_version
        ConfigVersion = _config.Bind(
            new ConfigDefinition(DebugSectionLabel, "Edition"),
            Version,
            new ConfigDescription(
                "The version of this config - used for migrating older versions safely. " +
                "!! DO NOT MODIFY !!", 
                new AcceptableValueRange<int>(2, 3)
            )
        );
    }

    private ConfigEntry<float> BindModifier(
        IndexedLevel indexedLevel, 
        LevelModifierType type
    )
    {
        var baseDescription =
            type == LevelModifierType.Quality ? QualityModifierDescription : QuantityModifierDescription;
        
        return _config.Bind(
            new ConfigDefinition(LevelSectionLabel, $"{indexedLevel.levelName}_{type}_Modifier"),
            1f, // TODO: this will be changed to the default for the indexedLevel.riskDegree
            new ConfigDescription(
                baseDescription + "\nThis is a multiplier on top of that for the active weather.",
                new AcceptableValueRange<float>(0.1f, 10f)
            )
        );
    }
    
}
