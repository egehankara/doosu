// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;
using osu.Game.Overlays;
using osu.Game.Overlays.Dialog;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>Explains that doosu! needs Doom game data, and offers to download Freedoom.</summary>
    public partial class FreedoomDialog : PopupDialog
    {
        public FreedoomDialog(Storage storage, INotificationOverlay? notifications)
        {
            Icon = FontAwesome.Solid.Skull;
            HeaderText = "doosu! needs Doom game data";
            BodyText = "doosu! runs Doom inside osu!. Doom's levels, monsters, weapons and sounds come from a game data file "
                       + "(a WAD), which doosu! does not include.\n\n"
                       + "Freedoom is a free, open-source replacement for that data, made by the Doom community. "
                       + $"Download it (about 24 MB, from Freedoom's official release) and you are ready to play.\n\n"
                       + "If you own Doom, you can put your doom.wad or doom2.wad in the doosu folder instead.";

            Buttons = new PopupDialogButton[]
            {
                new PopupDialogOkButton
                {
                    Text = $"Download Freedoom {FreedoomDownloader.VERSION}",
                    Action = () => FreedoomInstall.Start(storage, notifications),
                },
                new PopupDialogCancelButton
                {
                    Text = "Open the doosu folder",
                    Action = () => storage.GetStorageForDirectory(WadLocator.FOLDER_NAME).PresentExternally(),
                },
                new PopupDialogCancelButton
                {
                    Text = "Not now",
                },
            };
        }
    }
}
