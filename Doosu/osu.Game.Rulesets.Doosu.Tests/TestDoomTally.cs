// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using ManagedDoom;
using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Scoring;
using osu.Game.Scoring;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestDoomTally
    {
        private static DoomTally tally(int kills, int totalKills, int items, int totalItems, int secrets, int totalSecrets, int tics = 35 * 60, int episode = 1, int map = 1, bool isDoom2 = false)
            => new DoomTally(episode, map, isDoom2, kills, totalKills, items, totalItems, secrets, totalSecrets, tics);

        [Test]
        public void TestEverythingIsSS()
        {
            var t = tally(20, 20, 10, 10, 2, 2);
            Assert.That(t.Accuracy, Is.EqualTo(1));
            Assert.That(t.TotalScore, Is.EqualTo(1_000_000));
            Assert.That(DoomTally.RankFor(t.Accuracy), Is.EqualTo(ScoreRank.X));
        }

        [Test]
        public void TestTheAverageOfThreeParts()
        {
            var t = tally(10, 20, 10, 10, 0, 2);
            Assert.That(t.Accuracy, Is.EqualTo(0.5).Within(1e-9));
            Assert.That(DoomTally.RankFor(t.Accuracy), Is.EqualTo(ScoreRank.D));
        }

        [Test]
        public void TestNothingToFindIsAllFound()
        {
            // As Doom shows 100% secrets for a level with none.
            Assert.That(tally(0, 0, 0, 0, 0, 0).Accuracy, Is.EqualTo(1));
        }

        [Test]
        public void TestMoreKillsThanTheTotalIsStill100()
        {
            Assert.That(tally(25, 20, 1, 1, 1, 1).KillsPart, Is.EqualTo(1));
        }

        [TestCase(1, ScoreRank.X)]
        [TestCase(0.96, ScoreRank.S)]
        [TestCase(0.92, ScoreRank.A)]
        [TestCase(0.85, ScoreRank.B)]
        [TestCase(0.75, ScoreRank.C)]
        [TestCase(0.5, ScoreRank.D)]
        public void TestRanks(double accuracy, ScoreRank rank) => Assert.That(DoomTally.RankFor(accuracy), Is.EqualTo(rank));

        [Test]
        public void TestParTimes()
        {
            // Doom's own table, which game data (such as Freedoom's) can change: the tally shows what Doom would.
            Assert.That(tally(0, 0, 0, 0, 0, 0, episode: 2, map: 6).ParSeconds, Is.EqualTo(DoomInfo.ParTimes.Doom1[1][5]), "E2M6");
            Assert.That(tally(0, 0, 0, 0, 0, 0, map: 7, isDoom2: true).ParSeconds, Is.EqualTo(DoomInfo.ParTimes.Doom2[6]), "MAP07");
            Assert.That(tally(0, 0, 0, 0, 0, 0, map: 33, isDoom2: true).ParSeconds, Is.Null, "no MAP33 par");

            int par = DoomInfo.ParTimes.Doom1[0][0];
            Assert.That(tally(0, 0, 0, 0, 0, 0, tics: 35 * (par - 1)).UnderPar, Is.True);
            Assert.That(tally(0, 0, 0, 0, 0, 0, tics: 35 * (par + 1)).UnderPar, Is.False);
        }

        [TestCase(2, 4, false)]
        [TestCase(1, 15, true)]
        public void TestKeptInAScore(int episode, int map, bool isDoom2)
        {
            var t = tally(17, 20, 8, 12, 1, 3, tics: 35 * 95 + 3, episode: episode, map: map, isDoom2: isDoom2);
            var score = new ScoreInfo();

            t.WriteTo(score);

            Assert.That(DoomTally.ReadFrom(score), Is.EqualTo(t));
            Assert.That(score.Accuracy, Is.EqualTo(t.Accuracy));
            Assert.That(score.TotalScore, Is.EqualTo(t.TotalScore));
            Assert.That(score.Rank, Is.EqualTo(DoomTally.RankFor(t.Accuracy)));
            Assert.That(score.Statistics[HitResult.Great], Is.EqualTo(17));
            Assert.That(score.MaximumStatistics[HitResult.Great], Is.EqualTo(20));
        }

        [Test]
        public void TestAFailedScoreStaysFailed()
        {
            var score = new ScoreInfo { Rank = ScoreRank.F };
            tally(20, 20, 10, 10, 2, 2).WriteTo(score);
            Assert.That(score.Rank, Is.EqualTo(ScoreRank.F));
        }

        [Test]
        public void TestTheRulesetNamesTheResults()
        {
            var ruleset = new DoosuRuleset();

            Assert.That(ruleset.GetValidHitResults(), Is.EqualTo(new[] { HitResult.Great, HitResult.Ok, HitResult.Meh }));
            Assert.That(ruleset.GetValidHitResults().Select(r => ruleset.GetDisplayNameForHitResult(r).ToString()), Is.EqualTo(new[] { "Kills", "Items", "Secrets" }));
        }

        [Test]
        public void TestAScoreWithoutATallyHasNoStatistics() =>
            Assert.That(new DoosuRuleset().CreateStatisticsForScore(new ScoreInfo(), null!), Is.Empty);
    }
}
