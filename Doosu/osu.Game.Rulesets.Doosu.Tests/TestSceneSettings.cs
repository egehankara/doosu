// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Testing;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    public partial class TestSceneSettings : OsuTestScene
    {
        [Cached]
        private OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Purple);

        [Test]
        public void TestWithoutGameData()
        {
            AddStep("show settings", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new DoosuSettingsSubsection(new DoosuRuleset()),
            });

            // The test storage is empty, so there is no WAD.
            AddUntilStep("download button shown", () => this.ChildrenOfType<SettingsButtonV2>().First().IsPresent);
            AddAssert("warning shown", () => this.ChildrenOfType<SettingsNote>().First().Current.Value?.Type, () => Is.EqualTo(SettingsNote.Type.Warning));
        }
    }
}
