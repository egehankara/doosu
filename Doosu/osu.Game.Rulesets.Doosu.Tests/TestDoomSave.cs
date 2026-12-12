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
    public class TestDoomSave
    {
        private string folder = string.Empty;
        private Storage storage = null!;
        private string iwad = string.Empty;

        [SetUp]
        public void SetUp()
        {
            folder = Path.Combine(Path.GetTempPath(), "doosu-save-test-" + Guid.NewGuid());
            storage = new NativeStorage(folder);
            iwad = Path.Combine(WadLocator.GetFolder(storage), "freedoom1.wad");
        }

        [TearDown]
        public void TearDown() => Directory.Delete(folder, true);

        [Test]
        public void TestSlotsAreSeparate()
        {
            new DoomSave { Name = "first", Episode = 1, Map = 3 }.Write(storage, iwad, 1);
            new DoomSave { Episode = 2, Map = 5, PlayTimeSeconds = 90 }.Write(storage, iwad, 6);

            Assert.That(DoomSave.Load(storage, iwad, 1)!.Name, Is.EqualTo("first"));
            Assert.That(DoomSave.Load(storage, iwad, 1)!.LevelName(false), Is.EqualTo("E1M3"));
            Assert.That(DoomSave.Load(storage, iwad, 6)!.LevelName(false), Is.EqualTo("E2M5"));
            Assert.That(DoomSave.Load(storage, iwad, 6)!.PlayTimeSeconds, Is.EqualTo(90));

            for (int slot = 2; slot <= 5; slot++)
                Assert.That(DoomSave.Load(storage, iwad, slot), Is.Null, $"slot {slot}");
        }

        [Test]
        public void TestEachIwadHasItsOwnSlots()
        {
            string doom2 = Path.Combine(WadLocator.GetFolder(storage), "doom2.wad");

            new DoomSave { Map = 7 }.Write(storage, doom2, 1);

            Assert.That(DoomSave.Load(storage, iwad, 1), Is.Null);
            Assert.That(DoomSave.Load(storage, doom2, 1)!.LevelName(true), Is.EqualTo("MAP07"));
        }

        [Test]
        public void TestDeletingEmptiesTheSlot()
        {
            new DoomSave { Map = 4 }.Write(storage, iwad, 2);

            DoomSave.Delete(storage, iwad, 2);

            Assert.That(DoomSave.Load(storage, iwad, 2), Is.Null);
        }

        [Test]
        public void TestOldMidLevelSavesStartTheirLevel()
        {
            string folder = Path.Combine(WadLocator.GetFolder(storage), "saves", "freedoom1");
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, "slot2.json"), "{ \"Episode\": 1, \"Map\": 4, \"MidLevel\": true }");
            File.WriteAllText(Path.Combine(folder, "slot2.dsg"), "doom's saved game");

            Assert.That(DoomSave.Load(storage, iwad, 2)!.LevelName(false), Is.EqualTo("E1M4"));
            Assert.That(File.Exists(Path.Combine(folder, "slot2.dsg")), Is.False);
        }

        [Test]
        public void TestTheOldSingleSaveBecomesTheFirstSlot()
        {
            string saves = Path.Combine(WadLocator.GetFolder(storage), "saves");
            Directory.CreateDirectory(saves);
            File.WriteAllText(Path.Combine(saves, "freedoom1.json"), "{ \"Episode\": 1, \"Map\": 2, \"Inventory\": { \"Health\": 57 } }");

            var save = DoomSave.Load(storage, iwad, 1);

            Assert.That(save!.LevelName(false), Is.EqualTo("E1M2"));
            Assert.That(save.Inventory!.Health, Is.EqualTo(57));
            Assert.That(File.Exists(Path.Combine(saves, "freedoom1.json")), Is.False);
        }

        [Test]
        public void TestUnreadableSaveIsKeptAside()
        {
            new DoomSave { Episode = 1, Map = 3 }.Write(storage, iwad, 1);
            string path = Directory.GetFiles(WadLocator.GetFolder(storage), "slot1.json", SearchOption.AllDirectories).Single();
            File.WriteAllText(path, "{ not json");

            Assert.That(DoomSave.Load(storage, iwad, 1), Is.Null);
            Assert.That(File.ReadAllText(path + ".bad"), Is.EqualTo("{ not json"));
            Assert.That(File.Exists(path), Is.False);
        }

        [TestCase(0)]
        [TestCase(7)]
        public void TestOnlySixSlots(int slot) =>
            Assert.Throws<ArgumentOutOfRangeException>(() => DoomSave.Load(storage, iwad, slot));
    }
}
