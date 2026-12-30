using BepInEx.Configuration;

namespace WeatherGains;

public class BepConfig
{
    private const int Version = 3;

    private const string GeneralSectionLabel = "General";
    private const string DebugSectionLabel = "Debug";
    
    internal ConfigEntry<bool>
        PluginEnabled,
        DebugEnabled;

    internal ConfigEntry<int> ConfigVersion;

    public BepConfig(ConfigFile config)
    {
        config.SaveOnConfigSet = true;
        
        // Bind and save new config
        BindConfig(config);
        config.Save();
    }

    private void BindConfig(ConfigFile config)
    {
        // GENERAL
        
        // enabled
        PluginEnabled = config.Bind(
            new ConfigDefinition(GeneralSectionLabel, "Enabled"),
            true,
            new ConfigDescription(
                "Determines whether the plugin will apply scrap modifiers. " +
                "If disabled, the plugin will not function."
                )
        );
        
        // debug_mode
        DebugEnabled = config.Bind(
            new ConfigDefinition(GeneralSectionLabel, "Debug"),
            false,
            new ConfigDescription(
                "Logs developer information for debugging. " +
                "If you don't explicitly need this, don't enable it!"
                )
        );
        
        // DEBUG
        
        // config_version
        ConfigVersion = config.Bind(
            new ConfigDefinition(DebugSectionLabel, "Edition"),
            Version,
            new ConfigDescription(
                "The version of this config - used for migrating older versions safely. " +
                "!! DO NOT MODIFY !!", 
                new AcceptableValueRange<int>(2, 3)
                )
        );
    }
}