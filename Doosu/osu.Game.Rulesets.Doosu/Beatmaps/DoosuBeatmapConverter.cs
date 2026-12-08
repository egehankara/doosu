// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.Timing;
using osu.Framework.Lists;
using osu.Game.Rulesets.Doosu.Objects;
using osu.Game.Rulesets.Objects;

namespace osu.Game.Rulesets.Doosu.Beatmaps
{
    /// <summary>
    /// Any beatmap becomes one <see cref="DoomRun"/>, from the start of the song to the end of its last object, which stands
    /// for a Doom level: the map is over when the level's exit is reached, not when the song ends.
    /// </summary>
    public class DoosuBeatmapConverter : BeatmapConverter<DoomRun>
    {
        public DoosuBeatmapConverter(IBeatmap beatmap, Ruleset ruleset)
            : base(beatmap, ruleset)
        {
        }

        public override bool CanConvert() => Beatmap.HitObjects.Any();

        protected override Beatmap<DoomRun> ConvertBeatmap(IBeatmap original, CancellationToken cancellationToken)
        {
            var beatmap = base.ConvertBeatmap(original, cancellationToken);

            // Doom never stops for the song's breaks: osu! shows no break overlay and no letterbox.
            beatmap.Breaks = new SortedList<BreakPeriod>(Comparer<BreakPeriod>.Default);
            beatmap.LetterboxInBreaks = false;

            return beatmap;
        }

        protected override IEnumerable<DoomRun> ConvertHitObject(HitObject original, IBeatmap beatmap, CancellationToken cancellationToken)
        {
            if (original != beatmap.HitObjects[0])
                yield break;

            double end = beatmap.HitObjects.Max(h => h.GetEndTime());

            // From the very start of the song, not its first note: otherwise osu! counts down to that note with its skip
            // button, and skipping (Space) would jump the song ahead while Doom has been playing all along.
            double start = Math.Min(0, original.StartTime);

            // No samples: osu! would play them when the level's exit is reached (the song's own hitsounds are SongPlayer's).
            yield return new DoomRun
            {
                StartTime = start,
                Duration = end - start,
            };
        }
    }
}
