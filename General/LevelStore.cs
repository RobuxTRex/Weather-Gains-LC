/*
 * Copyright (c) 2027 "Sulphur" (sulphurmeow / RobuxTRex) and Contributors
 *
 * This project, and its source, is licensed under the MIT license.
 * See the LICENSE file in the project root for full license verbatim.
 *
 * File: LevelStore.cs
 * Authors: @sulphurmeow
 * Description: Tracks all currently indexed levels.
 */

using System.Collections.Generic;
using System.Linq;

namespace WeatherGains.General;

/// <summary>
/// Data structure of a level indexed by the mod.
/// </summary>
internal struct IndexedLevel
{
    public readonly string LevelSlug;
    public readonly string LevelName;

    public readonly string RiskDegree;

    internal IndexedLevel(string levelSlug, string levelName, string riskDegree)
    {
        this.LevelSlug = levelSlug;
        this.LevelName = levelName.Replace(" ", ""); // No spaces for configuration compatibility
        this.RiskDegree = riskDegree;
    }
}

/// <summary>
/// Internal repository tracking all present levels in the game.
///
/// This includes vanilla levels, and potentially externally sourced ones from mods,
/// i.e. LethalLevelLoader.
/// </summary>
internal static class LevelStore
{
    internal static List<IndexedLevel> Levels { get; } = new();

    /// <summary>
    /// Retrieves an IndexedLevel from the store using the level's slug.
    /// </summary>
    /// <param name="levelSlug">Slug of the level to retrieve.</param>
    /// <returns>The IndexedLevel struct for the associated level, if found.</returns>
    internal static IndexedLevel? GetLevel(string levelSlug)
    {
        foreach (var level in Levels.Where(l => l.LevelSlug == levelSlug))
            return level;

        return null;
    }

    /// <summary>
    /// Constructs an IndexedLevel struct and adds it to the level store.
    /// </summary>
    /// <param name="levelSlug">Code-friendly slug of the level.</param>
    /// <param name="levelName">User-readable name of the level.</param>
    /// <param name="riskDegree">Risk degree of the level.</param>
    internal static void IndexLevel(string levelSlug, string levelName, string riskDegree)
    {
        var level = new IndexedLevel(levelSlug, levelName, riskDegree);
        IndexLevel(level);
    }

    /// <summary>
    /// Constructs an IndexedLevel struct with the level's data and adds it to the level store.
    /// </summary>
    /// <param name="levelInstance">Level instance to add to the store.</param>
    internal static void IndexLevel(SelectableLevel levelInstance)
    {
        var level = new IndexedLevel(
            levelInstance.sceneName,
            levelInstance.PlanetName,
            levelInstance.riskLevel
        );
        IndexLevel(level);
    }

    /// <summary>
    /// Adds the level to the level store and binds it to the config.
    /// </summary>
    /// <param name="level">Level to add to the store and bind to the config.</param>
    internal static void IndexLevel(IndexedLevel level)
    {
        DebugTools.LogDebug($"Adding level slug '{level.LevelSlug}' to the level store.");
        Levels.Add(level);

        Plugin.BepConfig.RefreshModifier(level);
    }
}
