// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Platform;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestDoomBests
    {
        private string folder = string.Empty;
        private Storage storage = null!;
        private string iwad = string.Empty;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "doosu-bests-test-" + Guid.NewGuid());
            storage = new NativeStorage(folder);
            iwad = Path.Combine(WadLocator.GetFolder(storage), "freedoom1.wad");
        }

        [TearDown]
        public void TearDown() => Directory.Delete(folder, true);

        private static DoomTally tally(int kills, int tics, int map = 1, int skill = 3) => new DoomTally(1, map, false, kills, 10, 0, 0, 0, 0, tics, skill);

        [Test]
        public void TestFirstFinishIsNoNewBest()
        {
            var result = DoomBests.Record(storage, iwad, tally(5, 3500));
            Assert.That(result.Previous, Is.Null);
            Assert.That(result.NewBestAccuracy || result.NewBestTime, Is.False);
            Assert.That(DoomBests.Load(storage, iwad, "E1M1 skill 3")!.Tics, Is.EqualTo(3500));
        }

        [Test]
        public void TestAccuracyAndTimeAreKeptApart()
        {
            DoomBests.Record(storage, iwad, tally(5, 3500));

            // More kills but slower: a new best accuracy, the time stays.
            var result = DoomBests.Record(storage, iwad, tally(8, 7000));
            Assert.That(result.NewBestAccuracy, Is.True);
            Assert.That(result.NewBestTime, Is.False);

            var best = DoomBests.Load(storage, iwad, "E1M1 skill 3")!;
            Assert.That(best.Tics, Is.EqualTo(3500));
            Assert.That(best.Accuracy, Is.EqualTo(tally(8, 0).Accuracy).Within(1e-9));

            // Faster but fewer kills: a new best time only.
            result = DoomBests.Record(storage, iwad, tally(1, 1000));
            Assert.That(result.NewBestAccuracy, Is.False);
            Assert.That(result.NewBestTime, Is.True);
            Assert.That(DoomBests.Latest, Is.EqualTo(result));
        }

        [Test]
        public void TestBestsFromBeforeSkillsAreHurtMePlenty()
        {
            string bests = Path.Combine(WadLocator.GetFolder(storage), "bests");
            Directory.CreateDirectory(bests);
            File.WriteAllText(Path.Combine(bests, "freedoom1.json"), "{\"E1M1\": {\"Accuracy\": 0.5, \"Tics\": 510, \"Seconds\": 14.5}}");

            Assert.That(DoomBests.Load(storage, iwad, "E1M1 skill 3")!.Tics, Is.EqualTo(510));
            Assert.That(DoomBests.Record(storage, iwad, tally(10, 600)).NewBestAccuracy, Is.True);
        }

        [Test]
        public void TestSkillsAreSeparate()
        {
            DoomBests.Record(storage, iwad, tally(10, 1000, skill: 1));
            var result = DoomBests.Record(storage, iwad, tally(5, 3500, skill: 4));
            Assert.That(result.Previous, Is.Null);
            Assert.That(DoomBests.Load(storage, iwad, "E1M1 skill 4")!.Tics, Is.EqualTo(3500));
        }

        [Test]
        public void TestUnreadableBestsAreKeptAside()
        {
            DoomBests.Record(storage, iwad, tally(5, 3500));
            string path = Directory.GetFiles(Path.Combine(WadLocator.GetFolder(storage), "bests"), "*.json").Single();
            File.WriteAllText(path, "{ not json");

            DoomBests.Record(storage, iwad, tally(8, 7000, map: 2));

            Assert.That(File.ReadAllText(path + ".bad"), Is.EqualTo("{ not json"));
            Assert.That(DoomBests.Load(storage, iwad, "E1M2 skill 3"), Is.Not.Null);
        }

        [Test]
        public void TestLevelsAndGameDataAreSeparate()
        {
            DoomBests.Record(storage, iwad, tally(5, 3500));
            Assert.That(DoomBests.Load(storage, iwad, "E1M2 skill 3"), Is.Null);
            Assert.That(DoomBests.Load(storage, Path.Combine(WadLocator.GetFolder(storage), "doom.wad"), "E1M1 skill 3"), Is.Null);
        }
    }
}
