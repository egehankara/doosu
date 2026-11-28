// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Game.Overlays.Dialog;
using osu.Game.Rulesets.Doosu.Localisation;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>Asks before deleting a save slot, with osu!'s hold-to-confirm button, as it cannot be undone.</summary>
    public partial class DeleteSaveDialog : DangerousActionDialog
    {
        public DeleteSaveDialog(int slot, string title, string wadName, Action delete)
        {
            HeaderText = DoosuStrings.DeleteSaveHeader;
            BodyText = DoosuStrings.DeleteSaveBody(slot, title, wadName);
            DangerousAction = delete;
        }
    }
}
