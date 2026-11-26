// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using ManagedDoom;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Platform;
using osu.Framework.Testing;
using osu.Game.Beatmaps;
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

            AddStep("freedoom1.wad in the test's doosu folder, no save", () =>
            {
                wadPath = Path.Combine(WadLocator.GetFolder(storage), "freedoom1.wad");
                File.Copy(wad!, wadPath, true);
                DoomSave.Delete(storage, wadPath);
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
                var save = DoomSave.Load(storage, wadPath);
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
        public void TestDyingFailsAndKeepsTheSave()
        {
            waitForLevel(1, 1);

            AddStep("die", () => player.Health = 0);
            AddUntilStep("map failed", () => Player.GameplayState.HasFailed);
            AddAssert("no save written", () => DoomSave.Load(storage, wadPath), () => Is.Null);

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
            // It starts again as soon as it ends.
            AddUntilStep("the song ends and starts again", () => songs.Restarts >= 1);
            AddStep("note Doom's time", () => levelTime = doom.Game.World.LevelTime);
            AddUntilStep("Doom goes on", () => doom.Game.World.LevelTime > levelTime + 35);
            AddAssert("map not over", () => !Player.ScoreProcessor.HasCompleted.Value && !Player.GameplayState.HasFailed);

            AddAssert("the song plays from the start", () => Beatmap.Value.Track.IsRunning && Beatmap.Value.Track.CurrentTime < Beatmap.Value.Track.Length / 2);
        }

        private void waitForLevel(int episode, int map) => AddUntilStep($"Doom is in E{episode}M{map}", () =>
            Player?.IsLoaded == true && Player.ChildrenOfType<DoomScreen>().SingleOrDefault()?.Engine is ManagedDoom.Doom d && d.State == DoomState.Game && d.Game.State == GameState.Level
            && d.Game.World.Options.Episode == episode && d.Game.World.Options.Map == map);

        private DoomScreen screen => Player.ChildrenOfType<DoomScreen>().Single();

        private SongPlayer songs => Player.ChildrenOfType<SongPlayer>().Single();

        private ManagedDoom.Doom doom => screen.Engine!;

        private Player player => doom.Game.World.ConsolePlayer;
    }
}
