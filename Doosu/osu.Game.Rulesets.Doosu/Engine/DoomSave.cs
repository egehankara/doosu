// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ManagedDoom;
using osu.Framework.Logging;
using osu.Framework.Platform;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// One of the <see cref="SLOT_COUNT"/> save slots (one set per IWAD), as many as Doom's own Save menu has. Each is a game
    /// of its own: the level to play next and what the player carries into its start, written when a level is finished. A
    /// map starts that level from its start, and so does trying again after dying.
    /// </summary>
    public class DoomSave
    {
        /// <summary>As many slots as Doom's own menus have.</summary>
        public const int SLOT_COUNT = 6;

        /// <summary>The longest name a slot can have, as in Doom.</summary>
        public const int MAX_NAME_LENGTH = 24;

        /// <summary>The name the player gave the slot, or null to show its level instead.</summary>
        public string? Name { get; set; }

        public int Episode { get; set; } = 1;

        public int Map { get; set; } = 1;

        /// <summary>What the player carries into the level, or null to start it with the pistol, as a new game does.</summary>
        public DoomInventory? Inventory { get; set; }

        /// <summary>When the slot was last written, or null for a slot that was never played.</summary>
        public DateTimeOffset? SavedAt { get; set; }

        /// <summary>How long Doom has been played in this slot.</summary>
        public double PlayTimeSeconds { get; set; }

        /// <summary>The level's name in Doom, such as "E1M2" or "MAP02".</summary>
        public string LevelName(bool isDoom2) => isDoom2 ? $"MAP{Map:00}" : $"E{Episode}M{Map}";

        /// <summary>What -warp needs to start the game in this level.</summary>
        public string[] WarpArguments(bool isDoom2) => isDoom2
            ? new[] { "-warp", Map.ToString() }
            : new[] { "-warp", Episode.ToString(), Map.ToString() };

        private const string folder_name = "saves";

        private static readonly JsonSerializerOptions json_options = new JsonSerializerOptions { WriteIndented = true };

        private static readonly HashSet<string> cleaned_folders = new HashSet<string>();

        /// <summary>The folder with this IWAD's slots, such as saves/freedoom1.</summary>
        private static string folderFor(Storage storage, string iwadPath)
        {
            string saves = Path.Combine(WadLocator.GetFolder(storage), folder_name);
            string game = Path.GetFileNameWithoutExtension(iwadPath).ToLowerInvariant();
            string folder = Path.Combine(saves, game);
            Directory.CreateDirectory(folder);

            // Before slots, there was one save per IWAD (saves/freedoom1.json): it becomes the first slot.
            string single = Path.Combine(saves, game + ".json");
            string first = Path.Combine(folder, "slot1.json");

            if (File.Exists(single) && !File.Exists(first))
            {
                // It has no date of its own: the file's is when it was saved.
                var modified = new DateTimeOffset(File.GetLastWriteTimeUtc(single));
                File.Move(single, first);

                try
                {
                    var save = JsonSerializer.Deserialize<DoomSave>(File.ReadAllText(first));

                    if (save != null && save.SavedAt == null)
                    {
                        save.SavedAt = modified;
                        File.WriteAllText(first, JsonSerializer.Serialize(save, json_options));
                    }
                }
                catch (Exception e)
                {
                    Logger.Error(e, $"doosu could not date its old save {first}");
                }
            }

            // Doom's own saved games (.dsg), kept for a while by an earlier version, are no longer used. Looked for once per
            // folder, as the settings read the slots every second.
            lock (cleaned_folders)
            {
                if (cleaned_folders.Add(folder))
                {
                    foreach (string state in Directory.EnumerateFiles(folder, "*.dsg"))
                        File.Delete(state);
                }
            }

            return folder;
        }

        private static void checkSlot(int slot)
        {
            if (slot < 1 || slot > SLOT_COUNT)
                throw new ArgumentOutOfRangeException(nameof(slot), slot, $"Slots are 1 to {SLOT_COUNT}.");
        }

        private static string pathFor(Storage storage, string iwadPath, int slot)
        {
            checkSlot(slot);
            return Path.Combine(folderFor(storage, iwadPath), $"slot{slot}.json");
        }

        /// <summary>The save in this slot of this IWAD, or null if it is empty (a new game).</summary>
        public static DoomSave? Load(Storage storage, string iwadPath, int slot)
        {
            string path = pathFor(storage, iwadPath, slot);

            if (!File.Exists(path))
                return null;

            try
            {
                return JsonSerializer.Deserialize<DoomSave>(File.ReadAllText(path));
            }
            catch (Exception e)
            {
                // Kept aside, so the slot's next save does not write over what may still be saved in it.
                Logger.Error(e, $"doosu could not read its save {path}, kept as {path}.bad");

                try
                {
                    File.Move(path, path + ".bad", true);
                }
                catch (Exception moveError)
                {
                    Logger.Error(moveError, $"doosu could not keep its save {path} aside");
                }

                return null;
            }
        }

        public void Write(Storage storage, string iwadPath, int slot)
        {
            string path = pathFor(storage, iwadPath, slot);
            string temporary = path + ".part";

            // Written beside it, then renamed, so a half-written save never replaces a good one.
            File.WriteAllText(temporary, JsonSerializer.Serialize(this, json_options));
            File.Move(temporary, path, true);
        }

        /// <summary>Empties a slot.</summary>
        public static void Delete(Storage storage, string iwadPath, int slot) => File.Delete(pathFor(storage, iwadPath, slot));

        /// <summary>Empties every slot of this IWAD.</summary>
        public static void DeleteAll(Storage storage, string iwadPath)
        {
            for (int slot = 1; slot <= SLOT_COUNT; slot++)
                Delete(storage, iwadPath, slot);
        }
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
