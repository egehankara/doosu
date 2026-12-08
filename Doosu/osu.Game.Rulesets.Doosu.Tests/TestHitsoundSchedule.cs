// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Game.Audio;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Objects;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestHitsoundSchedule
    {
        [Test]
        public void TestPlaysEachHitsoundOnceAtItsTime()
        {
            var schedule = new HitsoundSchedule(new Beatmap
            {
                HitObjects =
                {
                    circle(1000, HitSampleInfo.HIT_NORMAL),
                    circle(2000, HitSampleInfo.HIT_NORMAL, HitSampleInfo.HIT_WHISTLE),
                    circle(3000, HitSampleInfo.HIT_CLAP),
                },
            });

            int count = 0;
            schedule.PlayUpTo(500, _ => { count++; return null; });
            Assert.That(count, Is.Zero, "Nothing before the first.");

            schedule.PlayUpTo(2050, _ => { count++; return null; });
            Assert.That(count, Is.EqualTo(2), "Only the second one (normal and whistle) is recent: the first is long gone (skipped, not played late).");

            count = 0;
            schedule.PlayUpTo(2060, _ => { count++; return null; });
            Assert.That(count, Is.Zero, "Not played twice.");

            count = 0;
            schedule.PlayUpTo(3000, _ => { count++; return null; });
            Assert.That(count, Is.EqualTo(1));

            count = 0;
            schedule.PlayUpTo(1950, _ => { count++; return null; });
            schedule.PlayUpTo(2000, _ => { count++; return null; });
            Assert.That(count, Is.EqualTo(2), "After going back, the second one (two samples) plays again.");
        }

        /// <summary>The song plays again (it loops): hitsounds at its very end and very start are not lost at the wrap.</summary>
        [Test]
        public void TestLoopKeepsHitsoundsAtBothEnds()
        {
            var schedule = new HitsoundSchedule(new Beatmap
            {
                HitObjects =
                {
                    circle(0, HitSampleInfo.HIT_NORMAL),
                    circle(10, HitSampleInfo.HIT_NORMAL),
                    circle(1000, HitSampleInfo.HIT_NORMAL),
                    circle(1995, HitSampleInfo.HIT_CLAP),
                },
            });

            int count = 0;
            schedule.PlayUpTo(0, _ => { count++; return null; });
            schedule.PlayUpTo(16, _ => { count++; return null; });
            schedule.PlayUpTo(1000, _ => { count++; return null; });
            schedule.PlayUpTo(1990, _ => { count++; return null; });
            Assert.That(count, Is.EqualTo(3), "first pass, up to just before the last one");

            count = 0;
            schedule.PlayUpTo(12, _ => { count++; return null; });
            Assert.That(count, Is.EqualTo(3), "at the wrap: the last one (at 1995), then 0 and 10");
        }

        private static HitObject circle(double time, params string[] samples)
        {
            var hitObject = new HitObject { StartTime = time };

            foreach (string sample in samples)
                hitObject.Samples.Add(new HitSampleInfo(sample));

            return hitObject;
        }
    }
}
