// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.IO.Stores;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Overlays;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>
    /// The ruleset's icon. It also gets game data: osu! tells a ruleset nothing when it is picked, but the toolbar always
    /// shows this icon, so it sees doosu! being picked (or already picked when osu! starts). If there is no WAD, it starts
    /// downloading Freedoom and shows <see cref="FreedoomDialog"/> to say so. As osu! starts, it also starts
    /// <see cref="UpdateCheck"/>.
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

        [Resolved]
        private GameHost host { get; set; } = null!;

        [Resolved]
        private IRulesetConfigCache? configCache { get; set; }

        /// <summary>The logo's texture, loaded once from the ruleset's own resources and shared by every icon.</summary>
        private static Texture? logo;

        public DoosuIcon()
        {
            AutoSizeAxes = Axes.Both;
        }

        [BackgroundDependencyLoader]
        private void load(IRenderer renderer)
        {
            logo ??= new TextureStore(renderer, new TextureLoaderStore(new NamespacedResourceStore<byte[]>(
                new DllResourceStore(typeof(DoosuRuleset).Assembly), "Resources/Textures"))).Get("doosu-icon.png");

            // The skull the logo is drawn from, should the texture ever be missing.
            InternalChild = logo != null
                ? new Sprite { Texture = logo, Size = new osuTK.Vector2(20) }
                : new SpriteIcon { Icon = FontAwesome.Solid.Skull, Size = new osuTK.Vector2(20) };
        }

        /// <summary>Whether this run of osu! has been checked for a mouse setting doosu! left on last time.</summary>
        private static bool checkedMouse;

        protected override void LoadComplete()
        {
            base.LoadComplete();

            // The toolbar's icon loads as osu! starts.
            if (!checkedMouse)
            {
                checkedMouse = true;
                var config = configCache?.GetConfigFor(new DoosuRuleset()) as DoosuRulesetConfigManager;
                DoosuGameState.Set(storage, config);
                RelativeModeGuard.RestoreIfLeftOn(storage, host);

                if (config?.Get<bool>(DoosuRulesetSetting.CheckForUpdates) != false)
                    UpdateCheck.Start(notifications, host);
            }

            ruleset?.BindValueChanged(r => picked(r.NewValue?.ShortName), true);
        }

        private void picked(string? shortName)
        {
            bool newlyPicked = shortName == DoosuRuleset.SHORT_NAME && lastSeenRuleset != DoosuRuleset.SHORT_NAME;
            lastSeenRuleset = shortName;

            if (!newlyPicked || FreedoomInstall.IsDownloading)
                return;

            try
            {
                if (WadLocator.Find(storage) != null)
                    return;
            }
            catch (Exception e)
            {
                // The doosu folder cannot be read: nothing is downloaded into it (the settings say why).
                Logger.Error(e, "doosu could not look for game data");
                return;
            }

            FreedoomInstall.Start(storage, notifications);
            dialogs?.Push(new FreedoomDialog(host, storage));
        }
    }
}
