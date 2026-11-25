// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Threading;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.Configuration
{
    /// <summary>The "doosu!" section under Settings > Ruleset.</summary>
    public partial class DoosuSettingsSubsection : RulesetSettingsSubsection
    {
        private readonly Bindable<SettingsNote.Data?> gameDataNote = new Bindable<SettingsNote.Data?>();

        private SettingsButtonV2 downloadButton = null!;

        [Resolved]
        private Storage storage { get; set; } = null!;

        private CancellationTokenSource? downloading;

        public DoosuSettingsSubsection(DoosuRuleset ruleset)
            : base(ruleset)
        {
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            var config = (DoosuRulesetConfigManager)Config;

            Children = new Drawable[]
            {
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Padding = SettingsPanel.CONTENT_PADDING,
                    Child = new SettingsNote
                    {
                        RelativeSizeAxes = Axes.X,
                        Current = { BindTarget = gameDataNote },
                    },
                },
                downloadButton = new SettingsButtonV2
                {
                    Text = $"Download Freedoom (free Doom game data, {FreedoomDownloader.VERSION})",
                    Action = download,
                },
                new SettingsButtonV2
                {
                    Text = "Open the doosu folder (put your own doom.wad or doom2.wad here)",
                    Action = () => storage.GetStorageForDirectory(WadLocator.FOLDER_NAME).PresentExternally(),
                },
                new SettingsItemV2(new FormEnumDropdown<DoosuMusic>
                {
                    Caption = "Music",
                    HintText = "The beatmap's song, or Doom's own music with the song silent (the map still lasts as long as the song).",
                    Current = config.GetBindable<DoosuMusic>(DoosuRulesetSetting.Music),
                }),
                new SettingsItemV2(new FormSliderBar<double>
                {
                    Caption = "Mouse sensitivity",
                    HintText = "How fast the mouse turns in Doom. 1 is Doom's own speed.",
                    Current = config.GetBindable<double>(DoosuRulesetSetting.MouseSensitivity),
                    KeyboardStep = 0.05f,
                }),
            };

            showGameData();
        }

        private void showGameData()
        {
            string? wad = WadLocator.Find(storage);

            if (wad == null)
            {
                gameDataNote.Value = new SettingsNote.Data("doosu needs Doom game data to play. Download Freedoom below, or put your own IWAD in the doosu folder.",
                    SettingsNote.Type.Warning);
                downloadButton.Show();
            }
            else
            {
                gameDataNote.Value = new SettingsNote.Data($"Playing with {Path.GetFileName(wad)}.", SettingsNote.Type.Informational);
                downloadButton.Hide();
            }
        }

        private void download()
        {
            if (downloading != null)
                return;

            downloading = new CancellationTokenSource();
            downloadButton.Enabled.Value = false;

            var progress = new Progress<double>(p => Schedule(() =>
                gameDataNote.Value = new SettingsNote.Data($"Downloading Freedoom... {p:0%}", SettingsNote.Type.Informational)));

            FreedoomDownloader.InstallAsync(WadLocator.GetFolder(storage), progress, downloading.Token).ContinueWith(task => Schedule(() =>
            {
                downloading = null;
                downloadButton.Enabled.Value = true;

                if (task.Exception != null)
                {
                    Logger.Error(task.Exception.GetBaseException(), "doosu could not download Freedoom");
                    gameDataNote.Value = new SettingsNote.Data($"Freedoom could not be downloaded: {task.Exception.GetBaseException().Message}",
                        SettingsNote.Type.Critical);
                    return;
                }

                showGameData();
            }));
        }

        protected override void Dispose(bool isDisposing)
        {
            base.Dispose(isDisposing);
            downloading?.Cancel();
        }
    }
}
