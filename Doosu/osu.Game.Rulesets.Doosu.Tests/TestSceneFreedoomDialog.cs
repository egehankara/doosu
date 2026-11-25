// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Testing;
using osu.Game.Overlays;
using osu.Game.Overlays.Dialog;
using osu.Game.Rulesets.Doosu.UI;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>The test storage has no WAD, so picking doosu! should ask for Freedoom.</summary>
    public partial class TestSceneFreedoomDialog : OsuTestScene
    {
        private readonly Bindable<RulesetInfo> pickedRuleset = new Bindable<RulesetInfo>(new RulesetInfo("osu", "osu!", string.Empty, 0));

        private DialogOverlay dialogs = null!;

        private readonly RulesetInfo doosu = new DoosuRuleset().RulesetInfo;
        private readonly RulesetInfo osu = new RulesetInfo("osu", "osu!", string.Empty, 0);

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
        {
            var dependencies = new DependencyContainer(base.CreateChildDependencies(parent));
            dependencies.CacheAs<IBindable<RulesetInfo>>(pickedRuleset);
            dependencies.CacheAs<IDialogOverlay>(dialogs = new DialogOverlay());
            return dependencies;
        }

        [Test]
        public void TestAsksOnceEachTimeDoosuIsPicked()
        {
            AddStep("show icons", () =>
            {
                pickedRuleset.Value = osu;
                Child = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Children = new Drawable[] { new DoosuIcon(), dialogs },
                };
            });

            AddAssert("no dialog with osu! picked", () => dialogs.CurrentDialog, () => Is.Null);

            AddStep("pick doosu!", () => pickedRuleset.Value = doosu);
            AddUntilStep("dialog asks for Freedoom", () => dialogs.CurrentDialog is FreedoomDialog);

            AddStep("say not now", () => dialogs.CurrentDialog!.ChildrenOfType<PopupDialogButton>().Single(b => b.Text.ToString() == "Not now").TriggerClick());
            AddUntilStep("dialog gone", () => dialogs.CurrentDialog, () => Is.Null);

            AddStep("another icon appears", () => ((Container)Child).Add(new DoosuIcon()));
            AddWaitStep("wait", 5);
            AddAssert("not asked again", () => dialogs.CurrentDialog, () => Is.Null);

            AddStep("pick osu!, then doosu! again", () =>
            {
                pickedRuleset.Value = osu;
                pickedRuleset.Value = doosu;
            });
            AddUntilStep("asked again", () => dialogs.CurrentDialog is FreedoomDialog);
        }
    }
}
