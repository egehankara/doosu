// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Doosu.UI
{
    public partial class DoosuPlayfield : Playfield
    {
        public DoosuPlayfield()
        {
            AddRangeInternal(new Drawable[]
            {
                // Doom's 320x200 picture was made for 4:3 screens, where its pixels are taller than wide.
                new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    FillMode = FillMode.Fit,
                    FillAspectRatio = 4f / 3,
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Child = new DoomScreen { RelativeSizeAxes = Axes.Both },
                },
                HitObjectContainer,
            });
        }

        // Doom draws its own crosshair-less view; osu!'s cursor would only be in the way.
        protected override GameplayCursorContainer CreateCursor() => new HiddenCursorContainer();

        private partial class HiddenCursorContainer : GameplayCursorContainer
        {
            protected override Drawable CreateCursor() => Empty();
        }
    }
}
