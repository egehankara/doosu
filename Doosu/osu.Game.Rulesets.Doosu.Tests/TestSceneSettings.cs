// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Platform;
using osu.Framework.Testing;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.UI;
using osu.Game.Tests.Visual;
using osuTK.Input;

namespace osu.Game.Rulesets.Doosu.Tests
{
    public partial class TestSceneSettings : OsuManualInputManagerTestScene
    {
        [Resolved]
        private Storage storage { get; set; } = null!;

        [Resolved]
        private IRulesetConfigCache configs { get; set; } = null!;

        [Cached]
        private OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Purple);

        [Test]
        public void TestWithoutGameData()
        {
            AddStep("no WAD", () =>
            {
                foreach (string wad in Directory.GetFiles(WadLocator.GetFolder(storage), "*.wad"))
                    File.Delete(wad);
            });
            AddStep("show settings", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new DoosuSettingsSubsection(new DoosuRuleset()),
            });

            // The test storage is empty, so there is no WAD.
            AddUntilStep("download button shown", () => this.ChildrenOfType<SettingsButtonV2>().First().IsPresent);
            AddAssert("warning shown", () => gameDataNote.Current.Value?.Type, () => Is.EqualTo(SettingsNote.Type.Warning));
        }
    
        /// <summary>Needs DOOSU_TEST_WAD set to freedoom1.wad.</summary>
        [Test]
        public void TestSaveSlots()
        {
            string? wad = Environment.GetEnvironmentVariable("DOOSU_TEST_WAD");

            if (string.IsNullOrEmpty(wad) || !File.Exists(wad))
                Assert.Ignore("Set DOOSU_TEST_WAD to freedoom1.wad to run this test.");

            string wadPath = string.Empty;

            AddStep("freedoom1.wad, slot 1 named, slot 3 at E2M4, slot 1 chosen", () =>
            {
                wadPath = Path.Combine(WadLocator.GetFolder(storage), "freedoom1.wad");
                File.Copy(wad!, wadPath, true);
                DoomSave.DeleteAll(storage, wadPath);
                new DoomSave { Name = "Mavi kapı önü", Episode = 1, Map = 2, SavedAt = DateTimeOffset.Now, PlayTimeSeconds = 4320 }.Write(storage, wadPath, 1);
                new DoomSave { Episode = 2, Map = 4, SavedAt = DateTimeOffset.Now.AddDays(-2), PlayTimeSeconds = 30 }.Write(storage, wadPath, 3);
                config.SetValue(DoosuRulesetSetting.SaveSlot, 1);
            });
            AddStep("show settings", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new DoosuSettingsSubsection(new DoosuRuleset()),
            });

            AddUntilStep("six slots", () => cards.Length, () => Is.EqualTo(DoomSave.SLOT_COUNT));
            AddAssert("slots 1 and 3 filled", () => cards.Where(c => c.Filled).Select(c => c.Slot), () => Is.EqualTo(new[] { 1, 3 }));
            AddAssert("slot 1 shows its name, slot 3 its level", () => cards[0].Title == "Mavi kapı önü" && cards[2].Title == "E2M4");
            AddAssert("slot 1 chosen", () => cards.Single(c => c.Chosen.Value).Slot, () => Is.EqualTo(1));

            AddStep("click slot 3", () =>
            {
                InputManager.MoveMouseTo(cards[2]);
                InputManager.Click(MouseButton.Left);
            });
            // (The settings' config is the one of the test's game, which is not always the test scene's own.)
            AddUntilStep("slot 3 chosen", () => cards.Single(c => c.Chosen.Value).Slot, () => Is.EqualTo(3));

            AddStep("click slot 1 (named)", () =>
            {
                InputManager.MoveMouseTo(cards[0]);
                InputManager.Click(MouseButton.Left);
            });
            AddUntilStep("slot 1 chosen, not renamed", () => cards.Single(c => c.Chosen.Value).Slot == 1 && !cards[0].Renaming);
            AddStep("click the pen beside its name", () =>
            {
                InputManager.MoveMouseTo(cards[0].ChildrenOfType<IconButton>().Single(b => b.Icon.Equals(FontAwesome.Solid.Pen)));
                InputManager.Click(MouseButton.Left);
            });
            AddUntilStep("its name can be typed", () => cards[0].Renaming && nameBox(cards[0]).HasFocus);
            AddAssert("with its name in it", () => nameBox(cards[0]).Text, () => Is.EqualTo("Mavi kapı önü"));
            AddStep("type a new name and press Enter", () =>
            {
                nameBox(cards[0]).Text = "Kırmızı anahtar";
                InputManager.Key(Key.Enter);
            });
            AddUntilStep("slot 1 renamed", () => DoomSave.Load(storage, wadPath, 1)!.Name, () => Is.EqualTo("Kırmızı anahtar"));
            AddUntilStep("card shows it", () => !cards[0].Renaming && cards[0].Title == "Kırmızı anahtar");

            AddStep("click slot 2 (empty)", () =>
            {
                InputManager.MoveMouseTo(cards[1]);
                InputManager.Click(MouseButton.Left);
            });
            AddUntilStep("slot 2 chosen", () => cards.Single(c => c.Chosen.Value).Slot, () => Is.EqualTo(2));
            AddAssert("no pen: nothing to name", () => !cards[1].ChildrenOfType<IconButton>().Single(b => b.Icon.Equals(FontAwesome.Solid.Pen)).IsPresent);

            AddStep("slot 3 deleted elsewhere", () => DoomSave.Delete(storage, wadPath, 3));
            AddUntilStep("slot 3 empty", () => !cards[2].Filled);

            AddStep("no WAD again", () =>
            {
                DoomSave.DeleteAll(storage, wadPath);
                File.Delete(wadPath);
                config.SetValue(DoosuRulesetSetting.SaveSlot, 1);
            });
        }

        /// <summary>(The settings' own config is read through their controls: it is not always the test scene's.)</summary>
        [TestCase(true)]
        [TestCase(false)]
        public void TestHitsoundsLockedOffWithDoomMusic(bool chosen)
        {
            AddStep("show settings", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new DoosuSettingsSubsection(new DoosuRuleset()),
            });
            AddUntilStep("loaded", () => this.ChildrenOfType<FormCheckBox>().Any());
            AddStep($"the song as the music, hitsounds {(chosen ? "on" : "off")}", () =>
            {
                musicDropdown.Current.Value = DoosuMusic.BeatmapSong;
                hitsoundsBox.Current.Value = chosen;
            });
            AddAssert("unlocked", () => hitsoundsBox.Current.Disabled, () => Is.False);

            AddStep("Doom's music", () => musicDropdown.Current.Value = DoosuMusic.DoomMusic);
            AddUntilStep("checkbox off and locked", () => !hitsoundsBox.Current.Value && hitsoundsBox.Current.Disabled);

            AddStep("settings opened again", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new DoosuSettingsSubsection(new DoosuRuleset()),
            });
            AddUntilStep("still off and locked", () => this.ChildrenOfType<FormCheckBox>().Any() && !hitsoundsBox.Current.Value && hitsoundsBox.Current.Disabled);

            AddStep("the song again", () => musicDropdown.Current.Value = DoosuMusic.BeatmapSong);
            AddUntilStep("the choice is back, unlocked", () => hitsoundsBox.Current.Value == chosen && !hitsoundsBox.Current.Disabled);
            AddStep("back to the default", () => hitsoundsBox.Current.Value = true);
        }

        private FormCheckBox hitsoundsBox => this.ChildrenOfType<FormCheckBox>().Single(c => c.Caption.ToString() == "Hitsounds");

        private FormEnumDropdown<DoosuMusic> musicDropdown => this.ChildrenOfType<FormEnumDropdown<DoosuMusic>>().Single();

        private DoosuRulesetConfigManager config => (DoosuRulesetConfigManager)configs.GetConfigFor(new DoosuRuleset())!;

        [Test]
        public void TestBrokenGameData()
        {
            string path = string.Empty;

            AddStep("a broken doom2.wad", () =>
            {
                path = Path.Combine(WadLocator.GetFolder(storage), "doom2.wad");
                File.WriteAllText(path, "not a wad");
            });
            AddStep("show settings", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new DoosuSettingsSubsection(new DoosuRuleset()),
            });
            AddUntilStep("a warning, no crash", () => gameDataNote.Current.Value?.Type, () => Is.EqualTo(SettingsNote.Type.Warning));
            AddAssert("says it cannot be read", () => gameDataNote.Current.Value?.Text.ToString(), () => Does.Contain("cannot read"));
            AddStep("remove it", () => File.Delete(path));
        }

        private static OsuTextBox nameBox(SaveSlotCard card) => card.ChildrenOfType<OsuTextBox>().Single();

        /// <summary>Needs DOOSU_TEST_WAD set to freedoom1.wad.</summary>
        [Test]
        public void TestChoosingGameData()
        {
            string? wad = Environment.GetEnvironmentVariable("DOOSU_TEST_WAD");

            if (string.IsNullOrEmpty(wad) || !File.Exists(wad))
                Assert.Ignore("Set DOOSU_TEST_WAD to freedoom1.wad to run this test.");

            string folder = string.Empty;

            AddStep("only freedoom1.wad", () =>
            {
                folder = WadLocator.GetFolder(storage);
                File.Copy(wad!, Path.Combine(folder, "freedoom1.wad"), true);
                config.SetValue(DoosuRulesetSetting.GameData, string.Empty);
            });
            AddStep("show settings", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new DoosuSettingsSubsection(new DoosuRuleset()),
            });

            AddUntilStep("game data shown, even only one", () => dropdown.IsPresent && dropdown.Items.SequenceEqual(new[] { "freedoom1.wad" }));
            AddAssert("at its default: no reset button", () => dropdown.IsDefault);
            AddAssert("says it is the only one", () => gameDataNote.Current.Value?.Text.ToString(), () => Does.Contain("only game data"));

            AddStep("a second one, as doom.wad", () => File.Copy(wad!, Path.Combine(folder, "doom.wad"), true));
            AddUntilStep("both listed, doom.wad played", () => dropdown.Items.SequenceEqual(new[] { "doom.wad", "freedoom1.wad" }) && dropdown.Current.Value == "doom.wad");
            AddUntilStep("no note", () => gameDataNote.Current.Value, () => Is.Null);

            AddStep("choose freedoom1.wad", () => dropdown.Current.Value = "freedoom1.wad");
            AddUntilStep("its saved games shown", () => this.ChildrenOfType<OsuSpriteText>().Any(t => t.Text.ToString() == "Saved games (freedoom1.wad)"));
            AddAssert("not the default", () => !dropdown.IsDefault);

            AddStep("reset to default", () => dropdown.SetDefault());
            AddUntilStep("doom.wad again", () => this.ChildrenOfType<OsuSpriteText>().Any(t => t.Text.ToString() == "Saved games (doom.wad)"));
            AddAssert("at its default", () => dropdown.IsDefault);
            AddStep("choose freedoom1.wad again", () => dropdown.Current.Value = "freedoom1.wad");

            AddStep("freedoom1.wad deleted", () => File.Delete(Path.Combine(folder, "freedoom1.wad")));
            AddUntilStep("doom.wad played again", () => dropdown.Current.Value, () => Is.EqualTo("doom.wad"));

            AddStep("no WAD again", () =>
            {
                File.Delete(Path.Combine(folder, "doom.wad"));
                config.SetValue(DoosuRulesetSetting.GameData, string.Empty);
            });
        }

        /// <summary>doosu!'s own note about the game data (each settings item has a note of its own too).</summary>
        private SettingsNote gameDataNote => this.ChildrenOfType<SettingsNote>().Single(n => n.FindClosestParent<SettingsItemV2>() == null);

        private FormDropdown<string> dropdown => this.ChildrenOfType<FormDropdown<string>>().Single();

        private SaveSlotCard[] cards => this.ChildrenOfType<SaveSlotCard>().OrderBy(c => c.Slot).ToArray();
    }
}
