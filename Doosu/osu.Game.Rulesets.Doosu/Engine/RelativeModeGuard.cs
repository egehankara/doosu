// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using osu.Framework.Input.Handlers.Mouse;
using osu.Framework.Logging;
using osu.Framework.Platform;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// doosu! switches osu!'s "High precision mouse" on while Doom is played, and back off after. If osu! closes in the
    /// middle of it (a crash, or being closed while playing), osu! may save it switched on. A marker file says it was
    /// doosu!'s doing, so the next time osu! starts it is switched back off.
    /// </summary>
    public static class RelativeModeGuard
    {
        private const string marker_name = "high-precision-mouse-switched-on";

        private static string markerPath(Storage storage) => Path.Combine(WadLocator.GetFolder(storage), marker_name);

        public static void SwitchedOn(Storage storage)
        {
            try
            {
                File.WriteAllText(markerPath(storage), "doosu! switched osu!'s High precision mouse on, and will switch it back off.");
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not write its mouse marker");
            }
        }

        public static void SwitchedBack(Storage storage)
        {
            try
            {
                File.Delete(markerPath(storage));
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not delete its mouse marker");
            }
        }

        /// <summary>Called when osu! starts: switches the setting back off if doosu! left it on last time.</summary>
        public static void RestoreIfLeftOn(Storage storage, GameHost host)
        {
            if (!File.Exists(markerPath(storage)))
                return;

            var mouse = host.AvailableInputHandlers.OfType<MouseHandler>().FirstOrDefault();

            if (mouse != null)
            {
                mouse.UseRelativeMode.Value = false;
                Logger.Log("doosu: switched High precision mouse back off, as osu! closed while doosu! had it on");
            }

            SwitchedBack(storage);
        }
    }
}
