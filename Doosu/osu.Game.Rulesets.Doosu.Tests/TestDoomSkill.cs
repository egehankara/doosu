// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Globalization;
using System.Linq;
using NUnit.Framework;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Mods;
using osu.Game.Scoring;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestDoomSkill
    {
        [TestCase(-1, 3)]
        [TestCase(0, 1)]
        [TestCase(1.99, 1)]
        [TestCase(2, 2)]
        [TestCase(2.69, 2)]
        [TestCase(2.7, 3)]
        [TestCase(3.99, 3)]
        [TestCase(4, 4)]
        [TestCase(6.49, 4)]
        [TestCase(6.5, 5)]
        [TestCase(10, 5)]
        public void TestStarsPickTheSkill(double stars, int skill) => Assert.That(DoomSkill.ForStars(stars), Is.EqualTo(skill));

        [Test]
        public void TestSongSelectShowsTheSkill()
        {
            var attribute = new DoosuRuleset().GetBeatmapAttributesForDisplay(new BeatmapInfo { StarRating = 5.2 }, System.Array.Empty<Mod>()).First();
            Assert.That(attribute.AdjustedValue, Is.EqualTo(4));
            Assert.That(attribute.Label.ToString(), Does.Contain("Ultra-Violence"));
        }

        [Test]
        public void TestTheScoreKeepsTheSkill()
        {
            var score = new ScoreInfo();
            new DoomTally(2, 5, false, 1, 2, 3, 4, 0, 1, 700, 4).WriteTo(score);
            var read = DoomTally.ReadFrom(score)!.Value;
            Assert.That(read.Skill, Is.EqualTo(4));
            Assert.That(read.LevelName, Is.EqualTo("E2M5"));

            new DoomTally(1, 12, true, 1, 2, 3, 4, 0, 1, 700, 5).WriteTo(score);
            read = DoomTally.ReadFrom(score)!.Value;
            Assert.That((read.Skill, read.LevelName), Is.EqualTo((5, "MAP12")));
        }
    }
}
