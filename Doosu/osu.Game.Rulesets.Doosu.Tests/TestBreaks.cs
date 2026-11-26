// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.Timing;
using osu.Game.Rulesets.Objects;
using osu.Game.Tests.Beatmaps;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestBreaks
    {
        [Test]
        public void TestNoBreaksInDoosu()
        {
            var beatmap = new Beatmap
            {
                BeatmapInfo = { Ruleset = new DoosuRuleset().RulesetInfo },
                HitObjects = { new HitObject { StartTime = 1000 }, new HitObject { StartTime = 20000 } },
                LetterboxInBreaks = true,
            };
            beatmap.Breaks.Add(new BreakPeriod(2000, 18000));

            var playable = new TestWorkingBeatmap(beatmap).GetPlayableBeatmap(new DoosuRuleset().RulesetInfo);

            Assert.That(playable.Breaks, Is.Empty);
            Assert.That(playable.LetterboxInBreaks, Is.False);
            Assert.That(beatmap.Breaks, Has.Count.EqualTo(1), "The beatmap itself keeps its break.");
        }
    }
}
