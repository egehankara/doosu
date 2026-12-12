// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using ManagedDoom;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Audio.Track;
using osu.Framework.Platform;
using osu.Framework.Testing;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.Doosu.UI;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>
    /// The mods in a real level. Needs DOOSU_TEST_WAD set to freedoom1.wad.
    /// </summary>
    public partial class TestSceneModsInPlay : PlayerTestScene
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

            AddStep("freedoom1.wad, no saves, slot 1", () =>
            {
                wadPath = Path.Combine(WadLocator.GetFolder(storage), "freedoom1.wad");
                if (!File.Exists(wadPath))
                    File.Copy(wad!, wadPath);
                DoomSave.DeleteAll(storage, wadPath);
                ((DoosuRulesetConfigManager)configs.GetConfigFor(new DoosuRuleset())!).SetValue(DoosuRulesetSetting.SaveSlot, 1);
            });

            base.SetUpSteps();
        }

        private static Mod[] allMods => DoosuMods.DIFFICULTY_INCREASE.Concat(DoosuMods.DIFFICULTY_REDUCTION).Concat(DoosuMods.FUN).Concat(DoosuMods.CONVERSION).ToArray();

        [TestCaseSource(nameof(modNames))]
        public void TestEachModPlays(string acronym)
        {
            playWith(allMods.Single(m => m.Acronym == acronym));
            AddUntilStep("Doom runs a few seconds", () => doom.Game.World.LevelTime > 35 * 2);
            AddAssert("not failed", () => !Player.GameplayState.HasFailed);
            AddStep("reach the exit", () => doom.Game.World.ExitLevel());
            AddUntilStep("map completed", () => Player.ScoreProcessor.HasCompleted.Value);
            AddAssert("saved at E1M2", () => DoomSave.Load(storage, wadPath, 1) is { Episode: 1, Map: 2 });
        }

        // Perfect fails this exit on purpose: TestPerfect covers it.
        private static string[] modNames => allMods.Where(m => m is not DoosuModPerfect).Select(m => m.Acronym).ToArray();

        [Test]
        public void TestPerfect()
        {
            playWith(new DoosuModPerfect());
            AddUntilStep("Doom runs a few seconds", () => doom.Game.World.LevelTime > 35 * 2);
            AddStep("reach the exit with nothing", () => doom.Game.World.ExitLevel());
            AddUntilStep("map failed", () => Player.GameplayState.HasFailed);
            AddAssert("not completed, not saved at E1M2", () => !Player.ScoreProcessor.HasCompleted.Value && DoomSave.Load(storage, wadPath, 1) is not { Map: 2 });
        }

        [Test]
        public void TestPerfectPasses()
        {
            playWith(new DoosuModPerfect());
            AddUntilStep("Doom runs", () => doom.Game.World.LevelTime > 35);
            AddStep("kill every monster, take every item, find every secret", () =>
            {
                var world = doom.Game.World;
                player.KillCount = world.TotalKills;
                player.ItemCount = world.TotalItems;
                player.SecretCount = world.TotalSecrets;
            });
            AddStep("reach the exit", () => doom.Game.World.ExitLevel());
            AddUntilStep("map completed", () => Player.ScoreProcessor.HasCompleted.Value);
            AddAssert("not failed, saved at E1M2", () => !Player.GameplayState.HasFailed && DoomSave.Load(storage, wadPath, 1) is { Map: 2 });
        }

        [Test]
        public void TestDoubleTimeSpeedsUpDoom()
        {
            Stopwatch? watch = null;
            int startTic = 0;

            playWith(new DoosuModDoubleTime());
            AddUntilStep("Doom runs", () => doom.Game.World.LevelTime > 35);
            AddStep("start timing", () =>
            {
                startTic = doom.Game.World.LevelTime;
                watch = Stopwatch.StartNew();
            });
            AddUntilStep("two seconds pass", () => watch!.Elapsed.TotalSeconds >= 2);
            // Generous: frames in tests are uneven.
            AddAssert("about 1.5 times Doom's 35 tics a second", () => (doom.Game.World.LevelTime - startTic) / (watch!.Elapsed.TotalSeconds * 35),
                () => Is.EqualTo(1.5).Within(0.3));
        }

        [Test]
        public void TestDoubleTimeSpeedsUpDoomMusic()
        {
            // The settings osu!'s player uses (the test's own config cache is another one).
            AddStep("Doom's music", () => screen.Config!.SetValue(DoosuRulesetSetting.Music, DoosuMusic.DoomMusic));
            playWith(new DoosuModDoubleTime());
            AddUntilStep("Doom's music plays 1.5 times as fast", () => screen.Music?.Track is Track track ? track.AggregateTempo.Value * track.AggregateFrequency.Value : 0,
                () => Is.EqualTo(1.5).Within(0.001));
            AddStep("the beatmap's song again", () => screen.Config!.SetValue(DoosuRulesetSetting.Music, DoosuMusic.BeatmapSong));
        }

        [Test]
        public void TestAllWeaponsAreNotKept()
        {
            playWith(new DoosuModAllWeapons(), new DoosuModInfiniteAmmo());
            AddAssert("the screen has the mods", () => screen.Mods.AllWeapons && screen.Mods.InfiniteAmmo);
            AddUntilStep("every weapon", () => player.WeaponOwned[(int)WeaponType.Chaingun] && player.WeaponOwned[(int)WeaponType.Bfg]);
            AddUntilStep("full ammo", () => player.Ammo[(int)AmmoType.Clip] == player.MaxAmmo[(int)AmmoType.Clip]);
            AddStep("reach the exit", () => doom.Game.World.ExitLevel());
            AddUntilStep("map completed", () => Player.ScoreProcessor.HasCompleted.Value);
            AddAssert("save: E1M2 with nothing from the cheats", () =>
                DoomSave.Load(storage, wadPath, 1) is { Map: 2 } save && (save.Inventory == null || !save.Inventory.WeaponOwned[(int)WeaponType.Chaingun]));

            playWith();
            AddUntilStep("E1M2", () => doom.Game.World.Options.Map == 2);
            AddAssert("pistol only, ammo as before", () => !player.WeaponOwned[(int)WeaponType.Chaingun] && !player.WeaponOwned[(int)WeaponType.Bfg]
                                                           && player.Ammo[(int)AmmoType.Clip] < player.MaxAmmo[(int)AmmoType.Clip]);
        }

        [Test]
        public void TestGodMode()
        {
            playWith(new DoosuModGodMode());
            AddUntilStep("god mode on", () => (player.Cheats & CheatFlags.GodMode) != 0);
            AddStep("take hits", () => { for (int i = 0; i < 5; i++) doom.Game.World.ThingInteraction.DamageMobj(player.Mobj!, null, null, 100); });
            AddWaitStep("a moment", 5);
            AddAssert("alive", () => player.Health > 0 && !Player.GameplayState.HasFailed);
        }

        [Test]
        public void TestInfiniteAmmo()
        {
            playWith(new DoosuModInfiniteAmmo());
            AddStep("fire", () => press(DoosuAction.Fire));
            AddUntilStep("a second of firing", () => doom.Game.World.LevelTime > 35 * 2);
            AddAssert("clip still full", () => player.Ammo[(int)AmmoType.Clip], () => Is.EqualTo(player.MaxAmmo[(int)AmmoType.Clip]));
            AddStep("stop", () => release(DoosuAction.Fire));
        }

        [Test]
        public void TestUnload()
        {
            int levelTime = 0;

            playWith(new DoosuModUnload());
            AddStep("fire for a second", () =>
            {
                levelTime = doom.Game.World.LevelTime;
                press(DoosuAction.Fire);
            });
            AddUntilStep("a second later", () => doom.Game.World.LevelTime > levelTime + 35);
            AddStep("stop", () => release(DoosuAction.Fire));
            // The pistol fires about 2.5 times a second in Doom, a bullet each: 50 would last 20 seconds.
            AddAssert("the clip is gone fast", () => player.Ammo[(int)AmmoType.Clip], () => Is.LessThan(50 - 9));
        }

        [Test]
        public void TestWeaponWheel()
        {
            playWith();
            AddStep("give a shotgun and shells", () =>
            {
                player.WeaponOwned[(int)WeaponType.Shotgun] = true;
                player.Ammo[(int)AmmoType.Shell] = 10;
            });
            AddStep("wheel down", () => press(DoosuAction.NextWeapon));
            AddUntilStep("shotgun in hand", () => player.ReadyWeapon, () => Is.EqualTo(WeaponType.Shotgun));
            AddStep("wheel up", () => press(DoosuAction.PreviousWeapon));
            AddUntilStep("pistol back", () => player.ReadyWeapon, () => Is.EqualTo(WeaponType.Pistol));
        }

        private void playWith(params Mod[] mods)
        {
            AddStep($"play with {(mods.Length == 0 ? "no mods" : string.Join(", ", mods.Select(m => m.Acronym)))}", () =>
            {
                LoadPlayer(mods);
            });
            AddUntilStep("Doom is in a level", () =>
                Player?.IsLoaded == true && Player.ChildrenOfType<DoomScreen>().SingleOrDefault()?.Engine is ManagedDoom.Doom d && d.State == DoomState.Game && d.Game.State == GameState.Level);
        }

        private void press(DoosuAction action) =>
            screen.OnPressed(new osu.Framework.Input.Events.KeyBindingPressEvent<DoosuAction>(new osu.Framework.Input.States.InputState(), action));

        private void release(DoosuAction action) =>
            screen.OnReleased(new osu.Framework.Input.Events.KeyBindingReleaseEvent<DoosuAction>(new osu.Framework.Input.States.InputState(), action));

        private DoomScreen screen => Player.ChildrenOfType<DoomScreen>().Single();

        private ManagedDoom.Doom doom => screen.Engine!;

        private ManagedDoom.Player player => doom.Game.World.ConsolePlayer;
    }
}
