// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Game.Rulesets.Objects.Drawables;

namespace osu.Game.Rulesets.Doosu.Objects.Drawables
{
    /// <summary>
    /// Draws nothing: Doom itself is on screen. Gives the hit once the map is over (dying fails the map before that).
    /// </summary>
    public partial class DrawableDoomRun : DrawableHitObject<DoomRun>
    {
        public DrawableDoomRun(DoomRun hitObject)
            : base(hitObject)
        {
        }

        protected override void CheckForResult(bool userTriggered, double timeOffset)
        {
            if (timeOffset >= 0)
                ApplyMaxResult();
        }
    }
}
