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
    public class TestWadLocator
    {
        private string folder = string.Empty;
        private Storage storage = null!;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "doosu-wad-test-" + Guid.NewGuid());
            storage = new NativeStorage(folder);
        }

        [TearDown]
        public void TearDown() => Directory.Delete(folder, true);

        private void put(params string[] names)
        {
            foreach (string name in names)
                File.WriteAllText(Path.Combine(WadLocator.GetFolder(storage), name), string.Empty);
        }

        [Test]
        public void TestNone()
        {
            Assert.That(WadLocator.Find(storage), Is.Null);
            Assert.That(WadLocator.FindAll(storage), Is.Empty);
        }

        [Test]
        public void TestEveryIwadInOrderOfPreference()
        {
            put("freedoom1.wad", "sunlust.wad", "doom.wad", "doom2.wad");

            Assert.That(WadLocator.FindAll(storage).Select(Path.GetFileName), Is.EqualTo(new[] { "doom2.wad", "doom.wad", "freedoom1.wad" }));
            Assert.That(Path.GetFileName(WadLocator.Find(storage)), Is.EqualTo("doom2.wad"));
        }

        [Test]
        public void TestTheChosenOneIsPlayed()
        {
            put("freedoom1.wad", "doom2.wad");

            Assert.That(Path.GetFileName(WadLocator.Find(storage, "freedoom1.wad")), Is.EqualTo("freedoom1.wad"));
            Assert.That(Path.GetFileName(WadLocator.Find(storage, "FREEDOOM1.WAD")), Is.EqualTo("freedoom1.wad"));
        }

        [Test]
        public void TestAChosenOneThatIsGoneFallsBack()
        {
            put("freedoom1.wad");

            Assert.That(Path.GetFileName(WadLocator.Find(storage, "doom2.wad")), Is.EqualTo("freedoom1.wad"));
            Assert.That(Path.GetFileName(WadLocator.Find(storage, string.Empty)), Is.EqualTo("freedoom1.wad"));
        }
    }
}
