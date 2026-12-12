// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Extensions;
using osu.Framework.Platform;
using osu.Framework.Testing;
using osu.Game.Beatmaps;
using osu.Game.Database;
using osu.Game.Graphics.Containers;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.Doosu.Objects;
using osu.Game.Rulesets.Doosu.UI;
using osu.Game.Rulesets.Mods;
using osu.Game.Storyboards;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>
    /// When the beatmap's song ends, it plays again (on doosu!'s own track, osu!'s clock left alone), hitsounds and all.
    /// A two-second song with three hitsounds is made and imported into the test library for it. Needs DOOSU_TEST_WAD set
    /// to freedoom1.wad.
    /// </summary>
    public partial class TestSceneSongRepeats : PlayerTestScene
    {
        [Resolved]
        private Storage storage { get; set; } = null!;

        [Resolved]
        private BeatmapManager beatmaps { get; set; } = null!;

        [Resolved]
        private IRulesetConfigCache configs { get; set; } = null!;

        private BeatmapInfo? song;

        protected override Ruleset CreatePlayerRuleset() => new DoosuRuleset();

        protected override WorkingBeatmap CreateWorkingBeatmap(IBeatmap beatmap, Storyboard? storyboard = null) => beatmaps.GetWorkingBeatmap(song);

        public override void SetUpSteps()
        {
            string? wad = Environment.GetEnvironmentVariable("DOOSU_TEST_WAD");

            if (string.IsNullOrEmpty(wad) || !File.Exists(wad) || Path.GetFileName(wad) != "freedoom1.wad")
                Assert.Ignore("Set DOOSU_TEST_WAD to freedoom1.wad to run this test.");

            AddStep("freedoom1.wad in the test's doosu folder", () =>
                File.Copy(wad!, Path.Combine(WadLocator.GetFolder(storage), "freedoom1.wad"), true));

            AddStep("import a short song with hitsounds", () =>
            {
                var imported = beatmaps.Import(new ImportTask(new MemoryStream(makeSong()), "doosu-test-song.osz")).GetResultSafely();
                song = imported!.PerformRead(s => s.Beatmaps.Single().Detach());

                var config = (DoosuRulesetConfigManager)configs.GetConfigFor(new DoosuRuleset())!;
                config.SetValue(DoosuRulesetSetting.Music, DoosuMusic.BeatmapSong);
                config.SetValue(DoosuRulesetSetting.Hitsounds, true);
            });

            base.SetUpSteps();
        }

        [Test]
        public void TestSongPlaysAgain()
        {
            double gameplayTimeAtEnd = 0;

            AddUntilStep("Doom running", () => songs != null && Player.ChildrenOfType<DoomScreen>().Single().Engine != null);
            AddUntilStep("the song ends and plays again", () => songs!.Repeating);
            AddAssert("its three hitsounds played the first time", () => songs!.HitsoundsReached, () => Is.GreaterThanOrEqualTo(3));
            AddStep("note the gameplay time", () => gameplayTimeAtEnd = Player.GameplayClockContainer.CurrentTime);
            AddUntilStep("with its hitsounds again", () => songs!.HitsoundsReached, () => Is.GreaterThanOrEqualTo(6));
            AddAssert("osu!'s clock left at the end, not sought back", () => Player.GameplayClockContainer.CurrentTime, () => Is.GreaterThanOrEqualTo(gameplayTimeAtEnd));
            AddAssert("map not over", () => !Player.ScoreProcessor.HasCompleted.Value && !Player.GameplayState.HasFailed);
        }

        [Test]
        public void TestNightcoreBeatFollowsTheSongPlayedAgain()
        {
            AddStep("play with Nightcore", () => LoadPlayer(new Mod[] { new DoosuModNightcore() }));
            AddUntilStep("the song ends and plays again", () => songs?.Repeating == true);
            AddAssert("the beat follows it", () =>
            {
                var beat = Player.ChildrenOfType<ModNightcore<DoomRun>.NightcoreBeatContainer>().Single();
                var source = (IBeatSyncProvider)typeof(BeatSyncedContainer).GetProperty("BeatSyncSource", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(beat)!;
                return source.Clock == songs!.RepeatTrack;
            });
        }

        private SongPlayer? songs => Player?.IsLoaded == true ? Player.ChildrenOfType<SongPlayer>().SingleOrDefault() : null;

        /// <summary>A beatmap with a two-second song and three hit circles with hitsounds, as an .osz.</summary>
        private static byte[] makeSong()
        {
            const int rate = 44100;
            int samples = rate * 2;

            using var wav = new MemoryStream();
            using (var writer = new BinaryWriter(wav, Encoding.ASCII, true))
            {
                writer.Write("RIFF"u8);
                writer.Write(36 + samples * 2);
                writer.Write("WAVE"u8);
                writer.Write("fmt "u8);
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(rate);
                writer.Write(rate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write("data"u8);
                writer.Write(samples * 2);

                for (int i = 0; i < samples; i++)
                    writer.Write((short)(Math.Sin(i * 2 * Math.PI * 440 / rate) * 3000));
            }

            const string osu = @"osu file format v14

[General]
AudioFilename: song.wav
Mode: 0

[Metadata]
Title:doosu test song
Artist:doosu
Creator:doosu
Version:test

[Difficulty]
HPDrainRate:5
CircleSize:4
OverallDifficulty:5
ApproachRate:5
SliderMultiplier:1.4
SliderTickRate:1

[TimingPoints]
0,500,4,1,0,100,1,0

[HitObjects]
256,192,300,1,0,0:0:0:0:
256,192,800,1,2,0:0:0:0:
256,192,1300,1,8,0:0:0:0:
";

            using var osz = new MemoryStream();
            using (var zip = new ZipArchive(osz, ZipArchiveMode.Create, true))
            {
                using (var entry = zip.CreateEntry("song.wav").Open())
                    entry.Write(wav.ToArray());

                using (var entry = zip.CreateEntry("doosu - test (doosu) [test].osu").Open())
                    entry.Write(Encoding.UTF8.GetBytes(osu));
            }

            return osz.ToArray();
        }
    }
}
