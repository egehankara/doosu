// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Doosu.Objects
{
    /// <summary>
    /// The whole map as one object: staying alive in Doom until it ends counts as a hit.
    /// </summary>
    public class DoomRun : HitObject, IHasDuration
    {
        public double Duration { get; set; }

        public double EndTime
        {
            get => StartTime + Duration;
            set => Duration = value - StartTime;
        }

        public override Judgement CreateJudgement() => new Judgement();

        protected override HitWindows CreateHitWindows() => HitWindows.Empty;
    }
}
