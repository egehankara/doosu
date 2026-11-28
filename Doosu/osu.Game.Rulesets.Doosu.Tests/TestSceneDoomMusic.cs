// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using ManagedDoom;
using ManagedDoom.Audio;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>Plays Doom's music through osu!'s tracks. Needs DOOSU_TEST_WAD, like <see cref="TestDoomEngine"/>.</summary>
    public partial class TestSceneDoomMusic : OsuTestScene
    {
        [Resolved]
        private AudioManager audio { get; set; } = null!;

        private GameContent? content;
        private DoomMusic? music;
        private bool paused;

        [Test]
        public void TestBeginningThenWholeSong()
        {
            string? wad = Environment.GetEnvironmentVariable("DOOSU_TEST_WAD");

            if (string.IsNullOrEmpty(wad) || !File.Exists(wad))
                Assert.Ignore("Set DOOSU_TEST_WAD to an IWAD to run this test.");

            double beforeHandover = 0;

            AddStep("start E1M1's music", () =>
            {
                paused = false;
                content = new GameContent(new CommandLineArgs(new[] { "-iwad", wad! }));
                music = new DoomMusic(content, audio);
                music.StartMusic(Bgm.E1M1, true);
            });

            AddUntilStep("beginning plays", () => music!.IsPlaying);
            AddAssert("only the beginning so far", () => music!.IsPlayingWholeSong, () => Is.False);

            AddUntilStep("whole song takes over", () =>
            {
                if (!music!.IsPlayingWholeSong)
                    beforeHandover = music.CurrentTime;

                return music.IsPlayingWholeSong;
            });

            AddAssert("continued from where the beginning was", () => music!.CurrentTime, () => Is.GreaterThanOrEqualTo(beforeHandover - 50));

            AddStep("pause", () => paused = true);
            AddUntilStep("stopped", () => !music!.IsPlaying);
            AddStep("resume", () => paused = false);
            AddUntilStep("playing again", () => music!.IsPlaying);

            // The map is over (results, or left): the music stops for good, even with Doom still asking for it.
            AddStep("silence", () => music!.Silence());
            AddAssert("stopped", () => !music!.IsPlaying);
            AddStep("Doom asks for another song", () => music!.StartMusic(Bgm.E1M2, true));
            AddWaitStep("give it time", 10);
            AddAssert("still silent", () => !music!.IsPlaying);

            AddStep("clean up", () =>
            {
                music!.Dispose();
                content!.Dispose();
            });
        }

        protected override void Update()
        {
            base.Update();
            music?.Update(paused);
        }
    }
}
