// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Diagnostics;
using System.IO;
using ManagedDoom;
using System.Linq;
using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>Synthesises Doom songs into WAVs. Needs DOOSU_TEST_WAD, like <see cref="TestDoomEngine"/>.</summary>
    [TestFixture]
    public class TestDoomMusic
    {
        /// <summary>
        /// The original Doom and Doom II keep their music as MUS (Freedoom's is MIDI), which needs no game data to test: a
        /// song of one note, a second long.
        /// </summary>
        [Test]
        public void TestRendersMus()
        {
            byte[] score =
            {
                0x90, 60 | 0x80, 127, 70, // play note 60, with a volume (full) after it; last event of the group: wait 70 ticks (half a second)
                0x80, 60, 70, // release it, then wait 70 ticks
                0x60, // end of the score
            };

            byte[] header = { (byte)'M', (byte)'U', (byte)'S', 0x1A, (byte)score.Length, 0, 16, 0, 1, 0, 0, 0, 0, 0, 0, 0 };
            byte[] wav = DoomMusic.Render(header.Concat(score).ToArray());

            // About a second of 16-bit stereo at 44.1 kHz, plus the notes dying away.
            Assert.That(wav.Length, Is.GreaterThan(44100 * 4 / 2));
            Assert.That(wav.Skip(44).Any(b => b != 0), "silent");
        }

        [TestCase("D_E1M1")]
        [TestCase("D_E1M2")]
        [TestCase("D_INTRO")]
        public void TestRendersSong(string lump)
        {
            string? wadPath = Environment.GetEnvironmentVariable("DOOSU_TEST_WAD");

            if (string.IsNullOrEmpty(wadPath) || !File.Exists(wadPath))
                Assert.Ignore("Set DOOSU_TEST_WAD to an IWAD to run this test.");

            using var wad = new Wad(wadPath!);

            if (wad.GetLumpNumber(lump) == -1)
                Assert.Ignore($"{lump} is not in this WAD.");

            var stopwatch = Stopwatch.StartNew();
            byte[] wav = DoomMusic.Render(wad.ReadLump(lump));
            stopwatch.Stop();

            double seconds = (wav.Length - 44) / (44100.0 * 4);
            TestContext.Out.WriteLine($"TIMING {lump}: {seconds:0.0} s of music in {stopwatch.Elapsed.TotalSeconds:0.00} s");

            Assert.That(wav.AsSpan(0, 4).SequenceEqual("RIFF"u8), Is.True);
            Assert.That(seconds, Is.GreaterThan(5).And.LessThan(15 * 60), "A whole song, ended, not cut off by the limit.");

            // Not silence.
            int loud = 0;

            for (int i = 44; i + 1 < wav.Length; i += 2)
            {
                if (Math.Abs((short)(wav[i] | wav[i + 1] << 8)) > 1000)
                    loud++;
            }

            Assert.That(loud, Is.GreaterThan(1000));
        }
    }
}
