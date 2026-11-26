// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;
using osu.Game.Overlays.Dialog;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Localisation;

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
            HeaderText = DoosuStrings.DialogHeader;
            BodyText = DoosuStrings.DialogBody;

            Buttons = new PopupDialogButton[]
            {
                new PopupDialogOkButton
                {
                    Text = DoosuStrings.GotIt,
                },
                new PopupDialogCancelButton
                {
                    Text = DoosuStrings.LearnMore,
                    Action = () => ExternalOpener.OpenUrl(host, DoosuRuleset.PROJECT_URL),
                },
                new PopupDialogCancelButton
                {
                    Text = DoosuStrings.OpenFolder,
                    Action = () => ExternalOpener.OpenFolder(host, storage.GetStorageForDirectory(WadLocator.FOLDER_NAME)),
                },
            };
        }
    }
}
