// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using osu.Framework.Logging;
using osu.Framework.Platform;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>The best a level was finished with: the highest accuracy (Doom's tally) and the fastest time, each on its own.</summary>
    public class LevelBest
    {
        public double Accuracy { get; set; }

        public int Tics { get; set; }

        [JsonIgnore]
        public double Seconds => Tics / 35.0;
    }

    /// <summary>What finishing a level did to its bests.</summary>
    /// <param name="Tally">The finished level's tally.</param>
    /// <param name="Previous">The level's bests before, or null if it was never finished before.</param>
    public record DoomBestsResult(DoomTally Tally, LevelBest? Previous)
    {
        public bool NewBestAccuracy => Previous != null && Tally.Accuracy > Previous.Accuracy;

        public bool NewBestTime => Previous != null && Tally.Tics < Previous.Tics;
    }

    /// <summary>
    /// Personal bests per level and skill, for each game data (IWAD) on its own and shared by the save slots: kept in
    /// bests/&lt;iwad&gt;.json in the doosu folder. Only finished levels count.
    /// </summary>
    public static class DoomBests
    {
        private const string folder_name = "bests";

        private static readonly JsonSerializerOptions json_options = new JsonSerializerOptions { WriteIndented = true };

        private static readonly object write_lock = new object();

        /// <summary>The last level finished in this run of osu!, for the results screen to tell a new best.</summary>
        public static DoomBestsResult? Latest { get; private set; }

        private static string pathFor(Storage storage, string iwadPath)
        {
            string folder = Path.Combine(WadLocator.GetFolder(storage), folder_name);
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, Path.GetFileNameWithoutExtension(iwadPath).ToLowerInvariant() + ".json");
        }

        /// <summary>Every level's bests for this game data, by <see cref="DoomTally.BestsKey"/> (level and skill).</summary>
        public static Dictionary<string, LevelBest> LoadAll(Storage storage, string iwadPath) => tryLoadAll(storage, iwadPath) ?? new Dictionary<string, LevelBest>();

        /// <summary>
        /// Every level's bests; a file that cannot be read is kept aside as .bad and counts as none. Null if it could not
        /// even be kept aside: it must not be written over.
        /// </summary>
        private static Dictionary<string, LevelBest>? tryLoadAll(Storage storage, string iwadPath)
        {
            string path = pathFor(storage, iwadPath);

            if (!File.Exists(path))
                return new Dictionary<string, LevelBest>();

            try
            {
                var all = JsonSerializer.Deserialize<Dictionary<string, LevelBest>>(File.ReadAllText(path)) ?? new Dictionary<string, LevelBest>();

                // Bests from before skills were kept by level alone, and were all played on Hurt Me Plenty.
                foreach (string key in all.Keys.Where(k => !k.Contains(' ')).ToArray())
                {
                    all.TryAdd($"{key} skill {DoomSkill.DEFAULT}", all[key]);
                    all.Remove(key);
                }

                return all;
            }
            catch (Exception e)
            {
                Logger.Error(e, $"doosu could not read its bests {path}, kept as {path}.bad");

                try
                {
                    File.Move(path, path + ".bad", true);
                    return new Dictionary<string, LevelBest>();
                }
                catch (Exception moveError)
                {
                    Logger.Error(moveError, $"doosu could not keep its bests {path} aside");
                    return null;
                }
            }
        }

        /// <summary>The level's bests, or null if it was never finished.</summary>
        public static LevelBest? Load(Storage storage, string iwadPath, string bestsKey) =>
            LoadAll(storage, iwadPath).TryGetValue(bestsKey, out var best) ? best : null;

        /// <summary>Counts a finished level: keeps whichever of its accuracy and time is better than before.</summary>
        public static DoomBestsResult Record(Storage storage, string iwadPath, DoomTally tally)
        {
            lock (write_lock)
            {
                var all = tryLoadAll(storage, iwadPath) ?? throw new IOException("doosu could not read its bests, and does not write over them");
                all.TryGetValue(tally.BestsKey, out var previous);

                all[tally.BestsKey] = new LevelBest
                {
                    Accuracy = Math.Max(tally.Accuracy, previous?.Accuracy ?? 0),
                    Tics = previous == null ? tally.Tics : Math.Min(tally.Tics, previous.Tics),
                };

                string path = pathFor(storage, iwadPath);
                string temporary = path + ".part";
                File.WriteAllText(temporary, JsonSerializer.Serialize(all, json_options));
                File.Move(temporary, path, true);

                return Latest = new DoomBestsResult(tally, previous);
            }
        }
    }
}
