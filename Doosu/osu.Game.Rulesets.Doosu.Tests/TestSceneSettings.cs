// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Platform;
using osu.Framework.Testing;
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
            AddAssert("warning shown", () => this.ChildrenOfType<SettingsNote>().First().Current.Value?.Type, () => Is.EqualTo(SettingsNote.Type.Warning));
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

            AddStep("slot 3 deleted elsewhere", () => DoomSave.Delete(storage, wadPath, 3));
            AddUntilStep("slot 3 empty", () => !cards[2].Filled);

            AddStep("no WAD again", () =>
            {
                DoomSave.DeleteAll(storage, wadPath);
                File.Delete(wadPath);
                config.SetValue(DoosuRulesetSetting.SaveSlot, 1);
            });
        }

        private DoosuRulesetConfigManager config => (DoosuRulesetConfigManager)configs.GetConfigFor(new DoosuRuleset())!;

        private SaveSlotCard[] cards => this.ChildrenOfType<SaveSlotCard>().OrderBy(c => c.Slot).ToArray();
    }
}
