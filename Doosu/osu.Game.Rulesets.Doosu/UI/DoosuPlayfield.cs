// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Doosu.UI
{
    [Cached]
    public partial class DoosuPlayfield : Playfield
    {
        public readonly DoomScreen Doom;

        public readonly SongPlayer Songs = new SongPlayer();

        public DoosuPlayfield(DoosuModOptions mods = default)
        {
            Doom = new DoomScreen(mods) { RelativeSizeAxes = Axes.Both };

            AddRangeInternal(new Drawable[]
            {
                // The whole screen: the picture's shape is the Aspect ratio setting's (see DoomScreen).
                Doom,
                HitObjectContainer,
                Songs,
            });
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            Doom.MapLeft += Songs.Silence;
        }

        protected override void Update()
        {
            base.Update();

            // The level is over: the song is not started again.
            if (Doom.LevelFinished)
                Songs.Stopped = true;
        }

        // Doom draws its own crosshair-less view; osu!'s cursor would only be in the way.
        protected override GameplayCursorContainer CreateCursor() => new HiddenCursorContainer();

        private partial class HiddenCursorContainer : GameplayCursorContainer
        {
            protected override Drawable CreateCursor() => Empty();
        }
    }
}
