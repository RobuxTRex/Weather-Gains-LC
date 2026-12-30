namespace WeatherGains;

internal static class DebugTools
{
    /// <summary>
    /// Write a message to the output in debug mode if debugging is enabled in the configuration.
    ///
    /// If the configuration is not yet bound, debug mode is disabled, or the logger is unset, this
    /// method will not log, even though debugging may actually be enabled.
    /// </summary>
    /// <param name="msg">Message to log in debug mode.</param>
    internal static void LogDebug(string msg)
    {
        // Ensure debug mode is set - many null checks to avoid an error if this is executed BEFORE
        // the config is configured
        if (Plugin.BepConfig?.DebugEnabled?.Value != true)
            return;
        
        if (Plugin.Logger == null)
            return;
        
        // Log to output in debug mode
        Plugin.Logger.LogMessage(msg);
    }
}