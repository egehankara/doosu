// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using ManagedDoom;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>
    /// Loads Doom's sound effects into osu!'s audio and plays the level for a while. Needs DOOSU_TEST_WAD, like
    /// <see cref="TestDoomEngine"/>.
    /// </summary>
    public partial class TestSceneDoomSound : OsuTestScene
    {
        [Resolved]
        private AudioManager audio { get; set; } = null!;

        private GameContent? content;
        private DoomSound? sound;
        private ManagedDoom.Doom? doom;

        [Test]
        public void TestSoundsLoadAndPlay()
        {
            string? wad = Environment.GetEnvironmentVariable("DOOSU_TEST_WAD");

            if (string.IsNullOrEmpty(wad) || !File.Exists(wad))
                Assert.Ignore("Set DOOSU_TEST_WAD to an IWAD to run this test.");

            var input = new DoomInput();
            int mostPlaying = 0;

            AddStep("start Doom with sound", () =>
            {
                var args = new CommandLineArgs(new[] { "-iwad", wad!, "-warp", "1", "1", "-skill", "3" });
                var config = new Config();

                content = new GameContent(args);
                sound = new DoomSound(content, audio);
                doom = new ManagedDoom.Doom(args, config, content, new DoomVideo(config, content), sound, null, input);
            });

            AddAssert("sound effects loaded", () => sound!.LoadedCount, () => Is.GreaterThan(50));

            AddStep("shoot for five seconds (the first two are the screen melt)", () =>
            {
                input.Press(DoosuAction.Fire);

                for (int i = 0; i < 35 * 5; i++)
                {
                    doom!.Update();
                    mostPlaying = Math.Max(mostPlaying, sound!.PlayingCount);
                }
            });

            AddAssert("gunshots started", () => sound!.StartedCount, () => Is.GreaterThan(3));
            AddAssert("gunshots played", () => mostPlaying, () => Is.GreaterThan(0));

            AddStep("pause", () => sound!.StopAll());
            AddAssert("everything silent", () => sound!.PlayingCount, () => Is.Zero);

            AddStep("clean up", () =>
            {
                sound!.Dispose();
                content!.Dispose();
            });
        }
    }
}
