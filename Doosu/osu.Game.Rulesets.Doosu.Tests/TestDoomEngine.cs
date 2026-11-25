// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using ManagedDoom;
using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Engine;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>
    /// Runs Doom without osu! for a few seconds of game time. Needs an IWAD: set DOOSU_TEST_WAD to its path.
    /// </summary>
    [TestFixture]
    public class TestDoomEngine
    {
        [Test]
        public void TestPlaysFirstLevel()
        {
            string? wad = Environment.GetEnvironmentVariable("DOOSU_TEST_WAD");

            if (string.IsNullOrEmpty(wad) || !File.Exists(wad))
                Assert.Ignore("Set DOOSU_TEST_WAD to an IWAD to run this test.");

            var args = new CommandLineArgs(new[] { "-iwad", wad!, "-warp", "1", "1", "-skill", "3", "-nosound" });
            var config = new Config();
            var input = new DoomInput();

            using var content = new GameContent(args);
            var video = new DoomVideo(config, content);
            var doom = new ManagedDoom.Doom(args, config, content, video, null, null, input);

            // Walk forward, turning a little, shooting, for five seconds.
            input.Press(DoosuAction.Forward);
            input.Press(DoosuAction.Fire);

            for (int tic = 0; tic < 35 * 5; tic++)
            {
                if (tic == 35) input.Press(DoosuAction.TurnLeft);
                if (tic == 50) input.Release(DoosuAction.TurnLeft);

                doom.Update();
            }

            Assert.That(doom.State, Is.EqualTo(DoomState.Game));
            Assert.That(doom.Game.State, Is.EqualTo(GameState.Level));
            Assert.That(doom.Game.World.ConsolePlayer.Health, Is.GreaterThan(0));

            video.Render(doom, Fixed.One);
            Assert.That(video.Pixels.Distinct().Count(), Is.GreaterThan(10), "The frame should not be blank.");

            string? output = Environment.GetEnvironmentVariable("DOOSU_TEST_FRAME");

            if (!string.IsNullOrEmpty(output))
                saveFrame(video, output);
        }

        private static void saveFrame(DoomVideo video, string path)
        {
            using var image = new Image<Rgba32>(video.Width, video.Height);

            for (int x = 0; x < video.Width; x++)
            {
                for (int y = 0; y < video.Height; y++)
                {
                    int i = 4 * (x * video.Height + y);
                    image[x, y] = new Rgba32(video.Pixels[i], video.Pixels[i + 1], video.Pixels[i + 2], 255);
                }
            }

            image.SaveAsPng(path);
        }
    }
}
