using System;
// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using ManagedDoom;
using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.Doosu.Scoring;
using osu.Game.Rulesets.Mods;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestMods
    {
        [Test]
        public void TestNoModsNoArguments()
        {
            var o = DoosuModOptions.From(null);
            Assert.That(o.Arguments, Is.Empty);
            Assert.That(o.CountsForBests, Is.True);
        }

        [Test]
        public void TestArguments()
        {
            var o = DoosuModOptions.From(new Mod[] { new DoosuModFastMonsters(), new DoosuModRespawn(), new DoosuModPistolStart() });
            Assert.That(o.Arguments, Is.EquivalentTo(new[] { "-fast", "-respawn" }));
            Assert.That(o.PistolStart, Is.True);
            Assert.That(o.CountsForBests, Is.True);

            Assert.That(DoosuModOptions.From(new Mod[] { new DoosuModNoMonsters() }).Arguments, Is.EquivalentTo(new[] { "-nomonsters" }));
        }

        [Test]
        public void TestEasyModsDoNotCountForBests()
        {
            Assert.That(DoosuModOptions.From(new Mod[] { new DoosuModNoFail() }).CountsForBests, Is.False);
            Assert.That(DoosuModOptions.From(new Mod[] { new DoosuModNoMonsters() }).CountsForBests, Is.False);
            Assert.That(DoosuModOptions.From(new Mod[] { new DoosuModSuddenDeath() }).CountsForBests, Is.True);
        }

        [Test]
        public void TestRulesetListsAllMods()
        {
            var r = new DoosuRuleset();
            Assert.That(r.GetModsFor(ModType.DifficultyIncrease).Count(), Is.EqualTo(7));
            Assert.That(r.GetModsFor(ModType.DifficultyReduction).Count(), Is.EqualTo(5));
            Assert.That(r.GetModsFor(ModType.Fun).Count(), Is.EqualTo(5));
            Assert.That(r.GetModsFor(ModType.Conversion).Count(), Is.EqualTo(1));
        }

        [Test]
        public void TestEveryModIsShown()
        {
            // osu! hides mods that have no implementation.
            Assert.That(DoosuMods.DIFFICULTY_INCREASE.Concat(DoosuMods.DIFFICULTY_REDUCTION).Concat(DoosuMods.FUN).Concat(DoosuMods.CONVERSION).All(m => m.HasImplementation), Is.True);
        }

        [Test]
        public void TestSuddenDeathFailsOnDamage()
        {
            var h = new DoosuHealthProcessor { FailOnDamage = true };
            h.SetFromDoom(100);
            h.SetFromDoom(100);
            Assert.That(h.HasFailed, Is.False);
            h.SetFromDoom(99);
            Assert.That(h.HasFailed, Is.True);
        }

        [Test]
        public void TestPickupIsNotDamage()
        {
            var h = new DoosuHealthProcessor { FailOnDamage = true };
            h.SetFromDoom(50);
            h.SetFromDoom(75);
            Assert.That(h.HasFailed, Is.False);
        }

        [Test]
        public void TestRestartIsNotDamage()
        {
            var h = new DoosuHealthProcessor { FailOnDamage = true };
            h.SetFromDoom(150);
            h.LevelRestarted();
            h.SetFromDoom(100);
            Assert.That(h.HasFailed, Is.False);
        }

        [Test]
        public void TestWithoutSuddenDeathDamageDoesNotFail()
        {
            var h = new DoosuHealthProcessor();
            h.SetFromDoom(100);
            h.SetFromDoom(10);
            Assert.That(h.HasFailed, Is.False);
            h.SetFromDoom(0);
            Assert.That(h.HasFailed, Is.True);
        }

        [Test]
        public void TestScoreMultiplier()
        {
            var t = new DoomTally(1, 1, false, 10, 10, 10, 10, 1, 1, 35 * 60);
            Assert.That(t.TotalScoreWith(1.12), Is.EqualTo(1_120_000));
            Assert.That(t.TotalScoreWith(0.5), Is.EqualTo(500_000));
        }

        [Test]
        public void TestScoreProcessorUsesMultiplier()
        {
            var processor = new osu.Game.Rulesets.Doosu.Scoring.DoosuScoreProcessor(new DoosuRuleset());
            processor.Mods.Value = new osu.Game.Rulesets.Mods.Mod[] { new DoosuModFastMonsters() };
            processor.SetTally(new DoomTally(1, 1, false, 10, 10, 10, 10, 1, 1, 35 * 60));
            Assert.That(processor.TotalScore.Value, Is.EqualTo(1_120_000));
        }

        [Test]
        public void TestEasierSkillCostsScore()
        {
            // 7 stars is Nightmare (5): Difficulty Adjust's I'm Too Young to Die (1) is 4 skills below, ×0.8⁴.
            var processor = new DoosuScoreProcessor(new DoosuRuleset());
            processor.ApplyBeatmap(new osu.Game.Beatmaps.Beatmap<Objects.DoomRun>
            {
                BeatmapInfo = { StarRating = 7 },
                HitObjects = { new Objects.DoomRun() },
            });
            processor.SetTally(new DoomTally(1, 1, false, 10, 10, 10, 10, 1, 1, 35 * 60, 1));
            Assert.That(processor.TotalScore.Value, Is.EqualTo(409_600));

            var score = new osu.Game.Scoring.ScoreInfo();
            processor.PopulateScore(score);
            Assert.That(score.TotalScore, Is.EqualTo(409_600));

            Assert.That(DoomSkill.ScoreMultiplier(3, 3), Is.EqualTo(1));
            Assert.That(DoomSkill.ScoreMultiplier(5, 3), Is.EqualTo(1));
            Assert.That(DoomSkill.ScoreMultiplier(2, 3), Is.EqualTo(0.8));
        }

        private static TicCmd tic(DoomInput input, params DoosuAction[] held)
        {
            foreach (var a in held)
                input.Press(a);
            var cmd = new TicCmd();
            input.BuildTicCmd(cmd);
            return cmd;
        }

        [Test]
        public void TestMirror()
        {
            Assert.That(tic(new DoomInput { Mirror = true }, DoosuAction.StrafeRight).SideMove, Is.LessThan(0));
            Assert.That(tic(new DoomInput { Mirror = true }, DoosuAction.TurnLeft).AngleTurn, Is.LessThan(0));
        }

        [Test]
        public void TestMoonwalk() => Assert.That(tic(new DoomInput { Moonwalk = true }, DoosuAction.Forward).ForwardMove, Is.LessThan(0));

        [Test]
        public void TestDrunkSwaysWithoutInput() => Assert.That(tic(new DoomInput { Drunk = true }).AngleTurn, Is.Not.Zero);

        [Test]
        public void TestTurboRunsFaster()
            => Assert.That(tic(new DoomInput { Turbo = true }, DoosuAction.Forward).ForwardMove, Is.EqualTo(2 * tic(new DoomInput(), DoosuAction.Forward).ForwardMove));

        [Test]
        public void TestFunAndCheatModsDoNotCountForBests()
        {
            foreach (var mod in DoosuMods.FUN.Concat(new Mod[] { new DoosuModGodMode(), new DoosuModInfiniteAmmo(), new DoosuModAllWeapons() }))
                Assert.That(DoosuModOptions.From(new[] { mod }).CountsForBests, Is.False, mod.Name);
        }

        [Test]
        public void TestRateModsScoreMore()
        {
            Assert.That(DoosuRateScore.For(new DoosuModDoubleTime().SpeedChange.Value), Is.EqualTo(1.12).Within(1e-9));
            Assert.That(DoosuRateScore.For(new DoosuModNightcore().SpeedChange.Value), Is.EqualTo(1.12).Within(1e-9));
            Assert.That(DoosuModOptions.From(new Mod[] { new DoosuModDoubleTime() }).CountsForBests, Is.True);
        }
        [Test]
        public void TestModSettings()
        {
            var da = new DoosuModDifficultyAdjust();
            da.Skill.Value = DoosuSkillChoice.Nightmare;
            Assert.That(DoosuModOptions.From(new Mod[] { da }).Skill, Is.EqualTo(5));
            Assert.That(DoosuModOptions.From(new Mod[] { da }).CountsForBests, Is.True);
            Assert.That(DoosuModOptions.From(Array.Empty<Mod>()).Skill, Is.Null);

            var unload = new DoosuModUnload();
            unload.AmmoPerShot.Value = 5;
            Assert.That(DoosuModOptions.From(new Mod[] { unload }).UnloadAmmo, Is.EqualTo(5));

            var perfect = DoosuModOptions.From(new Mod[] { new DoosuModPerfect() });
            Assert.That(perfect.Perfect && perfect.CountsForBests, Is.True);
        }

        [Test]
        public void TestTurboSpeedSetting()
            => Assert.That(tic(new DoomInput { Turbo = true, TurboSpeed = 2.5 }, DoosuAction.Forward).ForwardMove, Is.EqualTo((int)(2.5 * tic(new DoomInput(), DoosuAction.Forward).ForwardMove)));

        [Test]
        public void TestDrunkStrengthSetting()
        {
            int weak = Math.Abs((int)tic(new DoomInput { Drunk = true, DrunkStrength = 0.5 }).AngleTurn);
            int strong = Math.Abs((int)tic(new DoomInput { Drunk = true, DrunkStrength = 2 }).AngleTurn);
            Assert.That(strong, Is.GreaterThan(weak));
        }
    }
}
