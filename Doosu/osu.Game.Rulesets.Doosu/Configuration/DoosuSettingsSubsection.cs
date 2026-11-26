// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.IO;
using ManagedDoom;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Platform;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Localisation;
using osu.Game.Rulesets.Doosu.UI;

namespace osu.Game.Rulesets.Doosu.Configuration
{
    /// <summary>The "doosu!" section under Settings > Ruleset.</summary>
    public partial class DoosuSettingsSubsection : RulesetSettingsSubsection
    {
        private readonly Bindable<SettingsNote.Data?> gameDataNote = new Bindable<SettingsNote.Data?>();
        private readonly Bindable<SettingsNote.Data?> saveNote = new Bindable<SettingsNote.Data?>();

        private SettingsButtonV2 downloadButton = null!;
        private SettingsButtonV2 deleteSaveButton = null!;

        [Resolved]
        private Storage storage { get; set; } = null!;

        [Resolved]
        private INotificationOverlay? notifications { get; set; }

        [Resolved]
        private IDialogOverlay? dialogs { get; set; }

        [Resolved]
        private GameHost host { get; set; } = null!;

        /// <summary>The IWAD last looked at, and whether it is Doom II (its levels are named MAPxx rather than ExMy).</summary>
        private (string Path, bool IsDoom2)? iwad;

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
                note(gameDataNote),
                downloadButton = new SettingsButtonV2
                {
                    Text = DoosuStrings.DownloadFreedoom,
                    TooltipText = DoosuStrings.DownloadFreedoomTooltip(FreedoomDownloader.VERSION),
                    Action = () => FreedoomInstall.Start(storage, notifications),
                },
                new SettingsButtonV2
                {
                    Text = DoosuStrings.OpenFolder,
                    TooltipText = DoosuStrings.OpenFolderTooltip,
                    Action = () => ExternalOpener.OpenFolder(host, storage.GetStorageForDirectory(WadLocator.FOLDER_NAME)),
                },
                note(saveNote),
                deleteSaveButton = new DangerousSettingsButtonV2
                {
                    Text = DoosuStrings.DeleteSave,
                    Action = confirmDeleteSave,
                },
                new SettingsItemV2(new FormEnumDropdown<DoosuMusic>
                {
                    Caption = DoosuStrings.Music,
                    HintText = DoosuStrings.MusicHint,
                    Current = config.GetBindable<DoosuMusic>(DoosuRulesetSetting.Music),
                }),
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = DoosuStrings.Hitsounds,
                    HintText = DoosuStrings.HitsoundsHint,
                    Current = config.GetBindable<bool>(DoosuRulesetSetting.Hitsounds),
                }),
                new SettingsItemV2(new FormSliderBar<double>
                {
                    Caption = DoosuStrings.MouseSensitivity,
                    HintText = DoosuStrings.MouseSensitivityHint,
                    Current = config.GetBindable<double>(DoosuRulesetSetting.MouseSensitivity),
                    KeyboardStep = 0.05f,
                }),
            };

            // Keeps up with WADs and saves added or deleted while osu! runs (so a deleted WAD can be downloaded again).
            Scheduler.AddDelayed(showState, 1000, true);
            showState();
        }

        private static Drawable note(Bindable<SettingsNote.Data?> data) => new Container
        {
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            Padding = SettingsPanel.CONTENT_PADDING,
            Child = new SettingsNote
            {
                RelativeSizeAxes = Axes.X,
                Current = { BindTarget = data },
            },
        };

        private void showState()
        {
            string? wad = WadLocator.Find(storage);

            set(gameDataNote, FreedoomInstall.IsDownloading
                ? new SettingsNote.Data(DoosuStrings.NoteDownloading, SettingsNote.Type.Informational)
                : wad == null
                    ? new SettingsNote.Data(DoosuStrings.NoteNoGameData, SettingsNote.Type.Warning)
                    : new SettingsNote.Data(DoosuStrings.NotePlayingWith(Path.GetFileName(wad)), SettingsNote.Type.Informational));

            downloadButton.Alpha = wad == null ? 1 : 0;
            downloadButton.Enabled.Value = !FreedoomInstall.IsDownloading;

            if (wad == null)
            {
                set(saveNote, null);
                deleteSaveButton.Alpha = 0;
                return;
            }

            if (iwad?.Path != wad)
            {
                using (var probe = new Wad(wad))
                    iwad = (wad, probe.GameMode == GameMode.Commercial);
            }

            var save = DoomSave.Load(storage, wad);
            string wadName = Path.GetFileName(wad);

            set(saveNote, save == null
                ? new SettingsNote.Data(DoosuStrings.NoSave(new DoomSave().LevelName(iwad.Value.IsDoom2), wadName), SettingsNote.Type.Informational)
                : new SettingsNote.Data(DoosuStrings.SaveAt(save.LevelName(iwad.Value.IsDoom2), wadName), SettingsNote.Type.Informational));

            deleteSaveButton.Alpha = save == null ? 0 : 1;
        }

        private static void set(Bindable<SettingsNote.Data?> note, SettingsNote.Data? value)
        {
            if (note.Value != value)
                note.Value = value;
        }

        private void confirmDeleteSave()
        {
            string? wad = WadLocator.Find(storage);

            if (wad == null)
                return;

            dialogs?.Push(new DeleteSaveDialog(Path.GetFileName(wad), () =>
            {
                DoomSave.Delete(storage, wad);
                showState();
            }));
        }

    }
}
