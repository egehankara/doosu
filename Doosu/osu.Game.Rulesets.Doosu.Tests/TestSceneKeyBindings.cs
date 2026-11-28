// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Testing;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings.Sections.Input;
using osu.Game.Rulesets;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    public partial class TestSceneKeyBindings : OsuTestScene
    {
        [Cached]
        private OverlayColourProvider colourProvider = new OverlayColourProvider(OverlayColourScheme.Purple);

        [Test]
        public void TestNoEditorBindings()
        {
            AddStep("show doosu!'s editor bindings", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new RulesetEditorBindingsSubsection(new DoosuRuleset().RulesetInfo),
            });
            AddWaitStep("let it load", 5);
            AddAssert("no rows", () => this.ChildrenOfType<KeyBindingRow>().Count(), () => Is.Zero);
        }

        [Test]
        public void TestGameplayBindings()
        {
            AddStep("show doosu!'s gameplay bindings", () => Child = new BasicScrollContainer
            {
                RelativeSizeAxes = Axes.Both,
                Child = new VariantBindingsSubsection(new DoosuRuleset().RulesetInfo, 0),
            });
            AddUntilStep("rows for every action", () => this.ChildrenOfType<KeyBindingRow>().Count(), () => Is.EqualTo(18));
        }
    }
}
