// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.IO;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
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

        [Resolved]
        private INotificationOverlay? notifications { get; set; }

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
                    Action = () => FreedoomInstall.Start(storage, notifications),
                },
                new SettingsButtonV2
                {
                    Text = "Open the doosu folder (for the doom.wad or doom2.wad of your own Doom, from Steam or GOG)",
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

            // Keeps up with WADs added or deleted while osu! runs (so a deleted one can be downloaded again).
            Scheduler.AddDelayed(showGameData, 1000, true);
            showGameData();
        }

        private void showGameData()
        {
            string? wad = WadLocator.Find(storage);

            SettingsNote.Data note;

            if (FreedoomInstall.IsDownloading)
                note = new SettingsNote.Data("Downloading Freedoom (see the notifications)...", SettingsNote.Type.Informational);
            else if (wad == null)
                note = new SettingsNote.Data("doosu! needs Doom game data to play. Download Freedoom below, or put the doom.wad or doom2.wad of your own Doom (Steam, GOG) in the doosu folder.",
                    SettingsNote.Type.Warning);
            else
                note = new SettingsNote.Data($"Playing with {Path.GetFileName(wad)}.", SettingsNote.Type.Informational);

            if (gameDataNote.Value != note)
                gameDataNote.Value = note;

            downloadButton.Alpha = wad == null ? 1 : 0;
            downloadButton.Enabled.Value = !FreedoomInstall.IsDownloading;
        }
    }
}
