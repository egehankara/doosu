// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using ManagedDoom;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Platform;
using osu.Framework.Screens;
using osu.Framework.Testing;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.UI;
using osu.Game.Rulesets.Objects;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>
    /// A map is one Doom level, played from the save in osu!'s player. Needs DOOSU_TEST_WAD set to freedoom1.wad. The
    /// song is a few seconds long, so it ends while Doom goes on.
    /// </summary>
    public partial class TestSceneLevelProgress : PlayerTestScene
    {
        [Resolved]
        private Storage storage { get; set; } = null!;

        [Resolved]
        private IRulesetConfigCache configs { get; set; } = null!;

        private string wadPath = string.Empty;

        protected override bool AllowFail => true;

        protected override Ruleset CreatePlayerRuleset() => new DoosuRuleset();

        protected override IBeatmap CreateBeatmap(RulesetInfo ruleset) => new Beatmap
        {
            BeatmapInfo = { Ruleset = ruleset, Length = 2500 },
            HitObjects = { new HitObject { StartTime = 500 } },
        };

        public override void SetUpSteps()
        {
            string? wad = Environment.GetEnvironmentVariable("DOOSU_TEST_WAD");

            if (string.IsNullOrEmpty(wad) || !File.Exists(wad) || Path.GetFileName(wad) != "freedoom1.wad")
                Assert.Ignore("Set DOOSU_TEST_WAD to freedoom1.wad to run this test.");

            AddStep("freedoom1.wad in the test's doosu folder, no saves, slot 1", () =>
            {
                wadPath = Path.Combine(WadLocator.GetFolder(storage), "freedoom1.wad");
                File.Copy(wad!, wadPath, true);
                DoomSave.DeleteAll(storage, wadPath);
                chooseSlot(1);
            });

            base.SetUpSteps();
        }

        [Test]
        public void TestNewGameStartsAtTheFirstLevel()
        {
            waitForLevel(1, 1);
            AddAssert("pistol only", () => !player.WeaponOwned[(int)WeaponType.Shotgun]);
        }

        [Test]
        public void TestExitSavesAndTheNextMapGoesOn()
        {
            waitForLevel(1, 1);

            AddStep("pick up a shotgun and shells", () =>
            {
                player.WeaponOwned[(int)WeaponType.Shotgun] = true;
                player.Ammo[(int)AmmoType.Shell] = 20;
                player.PendingWeapon = WeaponType.Shotgun;
            });
            AddUntilStep("shotgun in hand", () => player.ReadyWeapon, () => Is.EqualTo(WeaponType.Shotgun));

            AddStep("reach the exit", () => doom.Game.World.ExitLevel());
            AddUntilStep("level finished", () => screen.LevelFinished);
            AddUntilStep("map completed", () => Player.ScoreProcessor.HasCompleted.Value);

            AddAssert("saved: next level E1M2 with the shotgun and shells", () =>
            {
                var save = DoomSave.Load(storage, wadPath, 1);
                return save != null && save.Episode == 1 && save.Map == 2
                       && save.Inventory!.WeaponOwned[(int)WeaponType.Shotgun] && save.Inventory.Ammo[(int)AmmoType.Shell] == 20
                       && save.Inventory.ReadyWeapon == (int)WeaponType.Shotgun;
            });

            AddWaitStep("let Doom run on", 20);
            AddAssert("Doom did not go on to E1M2 by itself", () => doom.Game.State, () => Is.Not.EqualTo(GameState.Level));

            AddStep("play the next map", () => LoadPlayer());
            waitForLevel(1, 2);
            AddAssert("still has the shotgun and shells", () =>
                player.WeaponOwned[(int)WeaponType.Shotgun] && player.Ammo[(int)AmmoType.Shell] == 20);
            AddUntilStep("shotgun back in hand", () => player.ReadyWeapon, () => Is.EqualTo(WeaponType.Shotgun));
        }

        [Test]
        public void TestEpisodeEndShowsTheStoryFirst()
        {
            AddStep("slot 1 is at E1M8", () => new DoomSave { Episode = 1, Map = 8 }.Write(storage, wadPath, 1));
            AddStep("play it", () => LoadPlayer());
            waitForLevel(1, 8);

            AddStep("reach the exit", () => doom.Game.World.ExitLevel());
            AddUntilStep("the story shows", () => screen.StoryShowing);
            AddAssert("not finished yet", () => !screen.LevelFinished && !Player.ScoreProcessor.HasCompleted.Value);
            AddAssert("saved: the next episode, E2M1", () => DoomSave.Load(storage, wadPath, 1) is { Episode: 2, Map: 1 });

            AddStep("fire: the whole text", () => press(DoosuAction.Fire));
            AddAssert("the text is written out", () => doom.Game.Finale.Count >= doom.Game.Finale.Text.Length * Finale.TextSpeed);
            AddAssert("still the story", () => screen.StoryShowing);

            AddStep("use: on to the results", () => press(DoosuAction.Use));
            AddUntilStep("level finished", () => screen.LevelFinished);
            AddUntilStep("map completed", () => Player.ScoreProcessor.HasCompleted.Value);
        }

        private void press(DoosuAction action)
        {
            var e = new osu.Framework.Input.Events.KeyBindingPressEvent<DoosuAction>(new osu.Framework.Input.States.InputState(), action);
            screen.OnPressed(e);
        }

        [Test]
        public void TestTheScoreIsDoomsTally()
        {
            waitForLevel(1, 1);
            AddAssert("nothing found yet: low accuracy", () => Player.ScoreProcessor.Accuracy.Value, () => Is.LessThan(0.7));

            AddStep("kill every monster, take every item, find every secret", () =>
            {
                var world = doom.Game.World;
                player.KillCount = world.TotalKills;
                player.ItemCount = world.TotalItems;
                player.SecretCount = world.TotalSecrets;
            });
            AddUntilStep("100% live", () => Player.ScoreProcessor.Accuracy.Value, () => Is.EqualTo(1));
            AddAssert("a million", () => Player.ScoreProcessor.TotalScore.Value, () => Is.EqualTo(1_000_000));

            AddStep("reach the exit", () => doom.Game.World.ExitLevel());
            AddUntilStep("map completed", () => Player.ScoreProcessor.HasCompleted.Value);

            AddAssert("the score keeps the tally: SS", () =>
            {
                var score = new osu.Game.Scoring.ScoreInfo { Ruleset = new DoosuRuleset().RulesetInfo };
                Player.ScoreProcessor.PopulateScore(score);
                return score.Rank == osu.Game.Scoring.ScoreRank.X && score.TotalScore == 1_000_000
                       && DoomTally.ReadFrom(score) is { Episode: 1, Map: 1 } tally && tally.Kills == tally.TotalKills;
            });
            AddWaitStep("let Doom's tally screen run, were it shown", 20);
            AddAssert("still 100%", () => Player.ScoreProcessor.Accuracy.Value, () => Is.EqualTo(1));
        }

        [Test]
        public void TestTheAccuracyStaysTheTallysAtTheExit()
        {
            double accuracy = 0;

            waitForLevel(1, 1);
            AddStep("half the monsters", () => player.KillCount = doom.Game.World.TotalKills / 2);
            AddUntilStep("tally shown", () => Player.ScoreProcessor.Accuracy.Value, () => Is.GreaterThan(0).And.LessThan(1));
            AddStep("note it, reach the exit", () =>
            {
                accuracy = Player.ScoreProcessor.Accuracy.Value;
                doom.Game.World.ExitLevel();
            });
            AddUntilStep("map completed", () => Player.ScoreProcessor.HasCompleted.Value);
            AddAssert("still the tally's, not osu!'s 100%", () => Player.ScoreProcessor.Accuracy.Value, () => Is.EqualTo(accuracy));
        }

        [Test]
        public void TestANameGivenWhilePlayingIsKept()
        {
            waitForLevel(1, 1);
            AddStep("slot named in the settings meanwhile", () => new DoomSave { Name = "Mavi kapı" }.Write(storage, wadPath, 1));
            AddStep("reach the exit", () => doom.Game.World.ExitLevel());
            AddUntilStep("level finished", () => screen.LevelFinished);
            AddAssert("E1M2, still named", () => DoomSave.Load(storage, wadPath, 1) is { Map: 2, Name: "Mavi kapı" });
        }

        [Test]
        public void TestDyingFailsAndKeepsTheSave()
        {
            waitForLevel(1, 1);

            AddStep("die", () => player.Health = 0);
            AddUntilStep("map failed", () => Player.GameplayState.HasFailed);

            int levelTime = 0;
            AddStep("note Doom's time", () => levelTime = doom.Game.World.LevelTime);
            AddWaitStep("during osu!'s fail animation", 10);
            AddAssert("Doom stands still", () => doom.Game.World.LevelTime, () => Is.EqualTo(levelTime));
            AddAssert("no save written", () => DoomSave.Load(storage, wadPath, 1), () => Is.Null);

            AddStep("try again", () => LoadPlayer());
            waitForLevel(1, 1);
        }

        [Test]
        public void TestDoomGoesOnAfterTheSongEnds()
        {
            int levelTime = 0;

            waitForLevel(1, 1);
            // The test player's song is a minute long: skip to near its end.
            AddStep("skip to the song's last second", () => Player.GameplayClockContainer.Seek(Beatmap.Value.Track.Length - 1000));
            AddUntilStep("the song ends", () => Beatmap.Value.Track.HasCompleted);
            AddStep("note Doom's time", () => levelTime = doom.Game.World.LevelTime);
            AddUntilStep("Doom goes on", () => doom.Game.World.LevelTime > levelTime + 35);
            AddAssert("map not over", () => !Player.ScoreProcessor.HasCompleted.Value && !Player.GameplayState.HasFailed);
        }

        [Test]
        public void TestLeavingTheMapKeepsOnlyTheTimePlayed()
        {
            AddStep("slot 1 is at E1M2", () => new DoomSave { Episode = 1, Map = 2 }.Write(storage, wadPath, 1));
            AddStep("play", () => LoadPlayer());
            waitForLevel(1, 2);
            AddUntilStep("a few seconds in", () => doom.Game.World.LevelTime > 35 * 3);
            AddStep("pick up a shotgun, then quit", () =>
            {
                player.WeaponOwned[(int)WeaponType.Shotgun] = true;
                Player.Exit();
            });
            AddAssert("still E1M2 from its start, with the time played", () =>
                DoomSave.Load(storage, wadPath, 1) is { Episode: 1, Map: 2, Inventory: null } save && save.PlayTimeSeconds >= 3);

            AddStep("play the next map", () => LoadPlayer());
            waitForLevel(1, 2);
            AddAssert("the level starts again: no shotgun", () => !player.WeaponOwned[(int)WeaponType.Shotgun]);
        }

        [Test]
        public void TestANewGameLeftStaysAnEmptySlot()
        {
            waitForLevel(1, 1);
            AddUntilStep("a moment in", () => doom.Game.World.LevelTime > 35);
            AddStep("quit", () => Player.Exit());
            AddAssert("slot still empty", () => DoomSave.Load(storage, wadPath, 1), () => Is.Null);
        }

        [Test]
        public void TestEachSlotIsItsOwnGame()
        {
            waitForLevel(1, 1);
            AddStep("choose slot 2", () => chooseSlot(2));
            AddStep("play", () => LoadPlayer());
            waitForLevel(1, 1);
            AddStep("meanwhile, slot 1 is at E1M3", () => new DoomSave { Episode = 1, Map = 3 }.Write(storage, wadPath, 1));

            AddStep("reach the exit", () => doom.Game.World.ExitLevel());
            AddUntilStep("slot 2 at E1M2", () => DoomSave.Load(storage, wadPath, 2) is { Episode: 1, Map: 2 });

            AddStep("choose slot 1", () => chooseSlot(1));
            AddStep("play", () => LoadPlayer());
            waitForLevel(1, 3);
            AddAssert("slot 2 kept, slot 1 untouched", () => DoomSave.Load(storage, wadPath, 2) is { Map: 2 }
                                                             && DoomSave.Load(storage, wadPath, 1) is { Map: 3 });
        }

        /// <summary>Chooses the slot in the settings osu!'s player uses (the test's own config cache is another one).</summary>
        private void chooseSlot(int slot)
        {
            var config = (Player?.IsLoaded == true ? Player.ChildrenOfType<DoomScreen>().SingleOrDefault()?.Config : null)
                         ?? (DoosuRulesetConfigManager)configs.GetConfigFor(new DoosuRuleset())!;
            config.SetValue(DoosuRulesetSetting.SaveSlot, slot);
        }

        private void waitForLevel(int episode, int map) => AddUntilStep($"Doom is in E{episode}M{map}", () =>
            Player?.IsLoaded == true && Player.ChildrenOfType<DoomScreen>().SingleOrDefault()?.Engine is ManagedDoom.Doom d && d.State == DoomState.Game && d.Game.State == GameState.Level
            && d.Game.World.Options.Episode == episode && d.Game.World.Options.Map == map);

        private DoomScreen screen => Player.ChildrenOfType<DoomScreen>().Single();

        private ManagedDoom.Doom doom => screen.Engine!;

        private Player player => doom.Game.World.ConsolePlayer;
    }
}
