// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Platform;
using osu.Framework.Testing;
using osu.Game.Overlays;
using osu.Game.Overlays.Dialog;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.UI;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>
    /// Picking doosu! without game data downloads Freedoom and says so. The download is a stand-in here: it finishes when
    /// the test says, by writing an empty freedoom1.wad.
    /// </summary>
    public partial class TestSceneFreedoomDialog : OsuTestScene
    {
        private readonly Bindable<RulesetInfo> pickedRuleset = new Bindable<RulesetInfo>(new RulesetInfo("osu", "osu!", string.Empty, 0));

        private DialogOverlay dialogs = null!;

        private readonly RulesetInfo doosu = new DoosuRuleset().RulesetInfo;
        private readonly RulesetInfo osu = new RulesetInfo("osu", "osu!", string.Empty, 0);

        [Resolved]
        private Storage storage { get; set; } = null!;

        private int downloads;
        private TaskCompletionSource? download;
        private string folder = null!;

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
        {
            var dependencies = new DependencyContainer(base.CreateChildDependencies(parent));
            dependencies.CacheAs<IBindable<RulesetInfo>>(pickedRuleset);
            dependencies.CacheAs<IDialogOverlay>(dialogs = new DialogOverlay());
            return dependencies;
        }

        [SetUpSteps]
        public void SetUpSteps()
        {
            AddStep("stand in for the download", () =>
            {
                downloads = 0;
                folder = WadLocator.GetFolder(storage);
                File.Delete(Path.Combine(folder, FreedoomDownloader.WAD_NAME));

                FreedoomInstall.Downloader = (destination, _, _) =>
                {
                    downloads++;
                    download = new TaskCompletionSource();
                    return download.Task.ContinueWith(_ => File.WriteAllBytes(Path.Combine(destination, FreedoomDownloader.WAD_NAME), Array.Empty<byte>()));
                };
            });
        }

        [TearDown]
        public void TearDown() => FreedoomInstall.Downloader = FreedoomDownloader.InstallAsync;

        [Test]
        public void TestDownloadsWhenPickedWithoutGameData()
        {
            AddStep("show icon", () =>
            {
                pickedRuleset.Value = osu;
                Child = new Container
                {
                    RelativeSizeAxes = Axes.Both,
                    Children = new Drawable[] { new DoosuIcon(), dialogs },
                };
            });

            AddAssert("nothing with osu! picked", () => dialogs.CurrentDialog == null && downloads == 0);

            AddStep("pick doosu!", () => pickedRuleset.Value = doosu);
            AddUntilStep("dialog says Freedoom is coming", () => dialogs.CurrentDialog is FreedoomDialog);
            AddAssert("download started", () => downloads, () => Is.EqualTo(1));
            AddAssert("downloading", () => FreedoomInstall.IsDownloading);

            AddStep("press got it", () => clickButton("Got it"));
            AddUntilStep("dialog gone", () => dialogs.CurrentDialog, () => Is.Null);

            AddStep("another icon appears", () => ((Container)Child).Add(new DoosuIcon()));
            AddStep("pick osu!, then doosu! again", pickAgain);
            AddWaitStep("wait", 5);
            AddAssert("no second download or dialog while downloading", () => downloads == 1 && dialogs.CurrentDialog == null);

            AddStep("download finishes", () => download!.SetResult());
            AddUntilStep("done", () => !FreedoomInstall.IsDownloading);

            AddStep("pick osu!, then doosu! again", pickAgain);
            AddWaitStep("wait", 5);
            AddAssert("nothing more with game data there", () => downloads == 1 && dialogs.CurrentDialog == null);

            AddStep("delete the WAD", () => File.Delete(Path.Combine(folder, FreedoomDownloader.WAD_NAME)));
            AddStep("pick osu!, then doosu! again", pickAgain);
            AddUntilStep("dialog again", () => dialogs.CurrentDialog is FreedoomDialog);
            AddAssert("downloaded again", () => downloads, () => Is.EqualTo(2));

            AddStep("finish and clean up", () =>
            {
                clickButton("Got it");
                download!.SetResult();
            });
            AddUntilStep("done", () => !FreedoomInstall.IsDownloading);
            AddStep("delete the WAD", () => File.Delete(Path.Combine(folder, FreedoomDownloader.WAD_NAME)));
        }

        private void pickAgain()
        {
            pickedRuleset.Value = osu;
            pickedRuleset.Value = doosu;
        }

        private void clickButton(string text) =>
            dialogs.CurrentDialog!.ChildrenOfType<PopupDialogButton>().Single(b => b.Text.ToString() == text).TriggerClick();
    }
}
