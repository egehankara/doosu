// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Concurrent;
using ManagedDoom;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Rulesets.Doosu.Configuration;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// osu!'s storage and doosu!'s settings, for places that cannot be given them (the ruleset's song select details).
    /// The toolbar's icon, which loads as osu! starts, hands them over.
    /// </summary>
    public static class DoosuGameState
    {
        private static Storage? storage;

        private static DoosuRulesetConfigManager? config;

        private static readonly ConcurrentDictionary<string, bool> is_doom2 = new ConcurrentDictionary<string, bool>();

        public static void Set(Storage storage, DoosuRulesetConfigManager? config)
        {
            DoosuGameState.storage = storage;
            DoosuGameState.config = config;
        }

        /// <summary>The level the chosen slot plays next (such as "E1M2"), or null when that is not known (no game data yet).</summary>
        public static string? NextLevel()
        {
            if (storage == null)
                return null;

            try
            {
                string? iwad = WadLocator.Find(storage, config?.Get<string>(DoosuRulesetSetting.GameData));

                if (iwad == null)
                    return null;

                int slot = Math.Clamp(config?.Get<int>(DoosuRulesetSetting.SaveSlot) ?? 1, 1, DoomSave.SLOT_COUNT);
                var save = DoomSave.Load(storage, iwad, slot) ?? new DoomSave();

                return save.LevelName(is_doom2.GetOrAdd(iwad, path =>
                {
                    using (var wad = new Wad(path))
                        return wad.GameMode == GameMode.Commercial;
                }));
            }
            catch (Exception e)
            {
                Logger.Log($"doosu could not tell the next level: {e.Message}");
                return null;
            }
        }
    }
}
