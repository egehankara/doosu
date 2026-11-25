// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>Downloads Freedoom for real (about 24 MB). Set DOOSU_TEST_DOWNLOAD=1 to run it.</summary>
    [TestFixture]
    public class TestFreedoomDownloader
    {
        [Test]
        public async Task TestDownloadsAndInstalls()
        {
            if (Environment.GetEnvironmentVariable("DOOSU_TEST_DOWNLOAD") != "1")
                Assert.Ignore("Set DOOSU_TEST_DOWNLOAD=1 to download Freedoom in this test.");

            string folder = Path.Combine(Path.GetTempPath(), "doosu-download-test-" + Guid.NewGuid());
            double lastProgress = 0;

            try
            {
                await FreedoomDownloader.InstallAsync(folder, new SyncProgress(p => lastProgress = p));

                string wad = Path.Combine(folder, FreedoomDownloader.WAD_NAME);

                Assert.That(File.Exists(wad), Is.True);
                Assert.That(new FileInfo(wad).Length, Is.GreaterThan(20_000_000));
                Assert.That(File.Exists(Path.Combine(folder, "freedoom-COPYING.txt")), Is.True);
                Assert.That(Directory.GetFiles(folder, "*.part"), Is.Empty);
                Assert.That(lastProgress, Is.EqualTo(1).Within(0.001));
            }
            finally
            {
                if (Directory.Exists(folder))
                    Directory.Delete(folder, true);
            }
        }

        private class SyncProgress : IProgress<double>
        {
            private readonly Action<double> report;

            public SyncProgress(Action<double> report) => this.report = report;

            public void Report(double value) => report(value);
        }
    }
}
