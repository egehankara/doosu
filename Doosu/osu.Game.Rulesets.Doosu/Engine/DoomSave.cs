// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using ManagedDoom;
using osu.Framework.Logging;
using osu.Framework.Platform;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Where the player is in a game (one per IWAD): the level to play next and what they carry into it. Written when a level
    /// is finished; a map starts from it, and so does trying again after dying.
    /// </summary>
    public class DoomSave
    {
        public int Episode { get; set; } = 1;

        public int Map { get; set; } = 1;

        /// <summary>What the player carries into the level, or null to start it with the pistol, as a new game does.</summary>
        public DoomInventory? Inventory { get; set; }

        /// <summary>The level's name in Doom, such as "E1M2" or "MAP02".</summary>
        public string LevelName(bool isDoom2) => isDoom2 ? $"MAP{Map:00}" : $"E{Episode}M{Map}";

        /// <summary>What -warp needs to start the game in this level.</summary>
        public string[] WarpArguments(bool isDoom2) => isDoom2
            ? new[] { "-warp", Map.ToString() }
            : new[] { "-warp", Episode.ToString(), Map.ToString() };

        private const string folder_name = "saves";

        private static readonly JsonSerializerOptions json_options = new JsonSerializerOptions { WriteIndented = true };

        private static string pathFor(Storage storage, string iwadPath)
        {
            string folder = Path.Combine(WadLocator.GetFolder(storage), folder_name);
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, Path.GetFileNameWithoutExtension(iwadPath).ToLowerInvariant() + ".json");
        }

        /// <summary>The save for this IWAD, or null if there is none (a new game).</summary>
        public static DoomSave? Load(Storage storage, string iwadPath)
        {
            string path = pathFor(storage, iwadPath);

            if (!File.Exists(path))
                return null;

            try
            {
                return JsonSerializer.Deserialize<DoomSave>(File.ReadAllText(path));
            }
            catch (Exception e)
            {
                Logger.Error(e, $"doosu could not read its save {path}");
                return null;
            }
        }

        public void Write(Storage storage, string iwadPath)
        {
            string path = pathFor(storage, iwadPath);
            string temporary = path + ".part";

            // Written beside it, then renamed, so a half-written save never replaces a good one.
            File.WriteAllText(temporary, JsonSerializer.Serialize(this, json_options));
            File.Move(temporary, path, true);
        }

        public static void Delete(Storage storage, string iwadPath) => File.Delete(pathFor(storage, iwadPath));
    }

    /// <summary>A player's weapons, ammo, health and armour, as carried from one level to the next.</summary>
    public class DoomInventory
    {
        public int Health { get; set; }

        public int ArmorPoints { get; set; }

        public int ArmorType { get; set; }

        public bool Backpack { get; set; }

        public int ReadyWeapon { get; set; }

        public bool[] WeaponOwned { get; set; } = Array.Empty<bool>();

        public int[] Ammo { get; set; } = Array.Empty<int>();

        public int[] MaxAmmo { get; set; } = Array.Empty<int>();

        public static DoomInventory From(Player player) => new DoomInventory
        {
            Health = player.Health,
            ArmorPoints = player.ArmorPoints,
            ArmorType = player.ArmorType,
            Backpack = player.Backpack,
            ReadyWeapon = (int)player.ReadyWeapon,
            WeaponOwned = player.WeaponOwned.ToArray(),
            Ammo = player.Ammo.ToArray(),
            MaxAmmo = player.MaxAmmo.ToArray(),
        };

        /// <summary>Gives a player who has just entered a level what they carried in.</summary>
        public void ApplyTo(Player player)
        {
            player.Health = Health;

            if (player.Mobj != null)
                player.Mobj.Health = Health;

            player.ArmorPoints = ArmorPoints;
            player.ArmorType = ArmorType;
            player.Backpack = Backpack;

            Array.Copy(WeaponOwned, player.WeaponOwned, Math.Min(WeaponOwned.Length, player.WeaponOwned.Length));
            Array.Copy(Ammo, player.Ammo, Math.Min(Ammo.Length, player.Ammo.Length));
            Array.Copy(MaxAmmo, player.MaxAmmo, Math.Min(MaxAmmo.Length, player.MaxAmmo.Length));

            // A new level starts with the pistol up: switch to the weapon that was in hand, as choosing it would.
            var weapon = (WeaponType)ReadyWeapon;

            if (weapon != player.ReadyWeapon && ReadyWeapon >= 0 && ReadyWeapon < player.WeaponOwned.Length && player.WeaponOwned[ReadyWeapon])
                player.PendingWeapon = weapon;
        }
    }
}
