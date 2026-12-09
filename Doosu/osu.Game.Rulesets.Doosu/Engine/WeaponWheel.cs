// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using ManagedDoom;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Picks the next or previous weapon for the mouse wheel: only weapons the player has, with enough ammo to fire.
    /// </summary>
    public static class WeaponWheel
    {
        private static readonly WeaponType[] order =
        {
            WeaponType.Fist, WeaponType.Chainsaw, WeaponType.Pistol, WeaponType.Shotgun, WeaponType.SuperShotgun,
            WeaponType.Chaingun, WeaponType.Missile, WeaponType.Plasma, WeaponType.Bfg,
        };

        /// <summary>The weapon <paramref name="step"/> places on (1 next, -1 previous), or null if there is no other.</summary>
        public static WeaponType? Next(Player player, GameMode mode, int step)
        {
            var current = player.PendingWeapon != WeaponType.NoChange ? player.PendingWeapon : player.ReadyWeapon;
            int at = System.Array.IndexOf(order, current);

            for (int i = 1; i < order.Length; i++)
            {
                var weapon = order[((at + step * i) % order.Length + order.Length) % order.Length];

                if (weapon != current && usable(player, mode, weapon))
                    return weapon;
            }

            return null;
        }

        private static bool usable(Player player, GameMode mode, WeaponType weapon)
        {
            if (!player.WeaponOwned[(int)weapon])
                return false;
            if (mode == GameMode.Shareware && weapon is WeaponType.Plasma or WeaponType.Bfg)
                return false;

            var ammo = DoomInfo.WeaponInfos[(int)weapon].Ammo;
            if (ammo == AmmoType.NoAmmo)
                return true;

            int need = weapon switch
            {
                WeaponType.Bfg => DoomInfo.DeHackEdConst.BfgCellsPerShot,
                WeaponType.SuperShotgun => 2,
                _ => 1,
            };
            return player.Ammo[(int)ammo] >= need;
        }
    }
}
