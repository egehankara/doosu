// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;
using osu.Game.Overlays.Dialog;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>
    /// Shown while Freedoom downloads for the first time: says what it is, and that a WAD of one's own can go in the
    /// doosu folder instead.
    /// </summary>
    public partial class FreedoomDialog : PopupDialog
    {
        public FreedoomDialog(GameHost host, Storage storage)
        {
            Icon = FontAwesome.Solid.Skull;
            HeaderText = "doosu! comes with Freedoom";
            BodyText = "To be played, Doom needs a game data file (a .wad) with its levels, monsters and sounds. "
                       + "doosu! uses Freedoom by default: free, open-source game data made by the Doom community. "
                       + "It is downloading now (about 24 MB, see the notifications), and you can play once it is done.\n\n"
                       + "If you own Doom on Steam or GOG, you can put the doom.wad or doom2.wad from its game folder in the "
                       + "doosu folder instead, and doosu! will use it.";

            Buttons = new PopupDialogButton[]
            {
                new PopupDialogOkButton
                {
                    Text = "Got it",
                },
                new PopupDialogCancelButton
                {
                    Text = "Learn more",
                    Action = () => host.OpenUrlExternally(DoosuRuleset.PROJECT_URL),
                },
                new PopupDialogCancelButton
                {
                    Text = "Open the doosu folder",
                    Action = () => storage.GetStorageForDirectory(WadLocator.FOLDER_NAME).PresentExternally(),
                },
            };
        }
    }
}
