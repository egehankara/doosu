// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using osu.Framework.Platform;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Finds the game data (an IWAD such as freedoom1.wad or doom2.wad) in the "doosu" folder of osu!'s data folder.
    /// </summary>
    public static class WadLocator
    {
        public const string FOLDER_NAME = "doosu";

        // Preferred first, as ManagedDoom orders them.
        private static readonly string[] known_iwads =
        {
            "doom2.wad", "plutonia.wad", "tnt.wad", "doom.wad", "doom1.wad", "freedoom2.wad", "freedoom1.wad",
        };

        /// <summary>The folder WADs go in, created if missing.</summary>
        public static string GetFolder(Storage storage)
        {
            string folder = storage.GetFullPath(FOLDER_NAME, true);
            Directory.CreateDirectory(folder);
            return folder;
        }

        /// <summary>The IWAD to play, or null when there is none.</summary>
        public static string? Find(Storage storage)
        {
            string folder = GetFolder(storage);

            var wads = Directory.EnumerateFiles(folder)
                                .Where(f => Path.GetExtension(f).Equals(".wad", StringComparison.OrdinalIgnoreCase))
                                .ToArray();

            foreach (string name in known_iwads)
            {
                string? match = wads.FirstOrDefault(f => Path.GetFileName(f).Equals(name, StringComparison.OrdinalIgnoreCase));

                if (match != null)
                    return match;
            }

            return null;
        }
    }
}
