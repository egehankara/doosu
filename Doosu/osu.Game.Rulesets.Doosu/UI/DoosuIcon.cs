// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;
using osu.Game.Overlays;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>
    /// The ruleset's icon. It also asks for game data: osu! tells a ruleset nothing when it is picked, but the toolbar
    /// always shows this icon, so it sees doosu! being picked (or already picked when osu! starts), and if there is no
    /// WAD it shows <see cref="FreedoomDialog"/>.
    /// </summary>
    public partial class DoosuIcon : CompositeDrawable
    {
        /// <summary>
        /// The ruleset last seen picked, shared by every icon (there are many, in many places), so the dialog shows once
        /// each time doosu! is picked and not again whenever another icon appears.
        /// </summary>
        private static string? lastSeenRuleset;

        [Resolved]
        private IBindable<RulesetInfo>? ruleset { get; set; }

        [Resolved]
        private IDialogOverlay? dialogs { get; set; }

        [Resolved]
        private INotificationOverlay? notifications { get; set; }

        [Resolved]
        private Storage storage { get; set; } = null!;

        public DoosuIcon()
        {
            AutoSizeAxes = Axes.Both;
            InternalChild = new SpriteIcon
            {
                Icon = FontAwesome.Solid.Skull,
                Size = new osuTK.Vector2(20),
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            ruleset?.BindValueChanged(r => picked(r.NewValue?.ShortName), true);
        }

        private void picked(string? shortName)
        {
            bool newlyPicked = shortName == DoosuRuleset.SHORT_NAME && lastSeenRuleset != DoosuRuleset.SHORT_NAME;
            lastSeenRuleset = shortName;

            if (!newlyPicked || dialogs == null || FreedoomInstall.IsDownloading || WadLocator.Find(storage) != null)
                return;

            dialogs.Push(new FreedoomDialog(storage, notifications));
        }
    }
}
