// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Linq;
using ManagedDoom;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Localisation;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Localisation;
using osu.Game.Rulesets.Doosu.UI;
using osuTK;

namespace osu.Game.Rulesets.Doosu.Configuration
{
    /// <summary>The "doosu!" section under Settings > Ruleset.</summary>
    public partial class DoosuSettingsSubsection : RulesetSettingsSubsection
    {
        private readonly Bindable<SettingsNote.Data?> gameDataNote = new Bindable<SettingsNote.Data?>();

        private SettingsButtonV2 downloadButton = null!;

        private SettingsItemV2 gameDataItem = null!;
        private FormDropdown<string> gameDataDropdown = null!;

        /// <summary>The IWAD shown as chosen (a file name), apart from the setting, which may name one that is not there.</summary>
        private readonly Bindable<string> shownGameData = new Bindable<string>(string.Empty);

        /// <summary>The game data setting: the IWAD chosen, or empty for the first in order of preference.</summary>
        private readonly Bindable<string> chosenGameData = new Bindable<string>(string.Empty);

        /// <summary>Whether the dropdown is being filled in from the folder, rather than by the player.</summary>
        private bool showingGameData;

        private Container savedGames = null!;
        private OsuSpriteText savedGamesHeader = null!;
        private SaveSlotCard[] cards = null!;

        /// <summary>The Hitsounds setting and the music, kept here: the config holds only weak references to them.</summary>
        private Bindable<bool> hitsounds = null!;

        private Bindable<DoosuMusic> music = null!;

        /// <summary>The Hitsounds checkbox: the setting, or off and locked with Doom's music (the setting itself is kept).</summary>
        private readonly BindableBool shownHitsounds = new BindableBool(true);

        /// <summary>Whether the checkbox is being set from the setting and the music, rather than by the player.</summary>
        private bool showingHitsounds;

        /// <summary>The slot maps play in.</summary>
        private readonly Bindable<int> chosenSlot = new Bindable<int>(1);

        [Resolved]
        private Storage storage { get; set; } = null!;

        [Resolved]
        private INotificationOverlay? notifications { get; set; }

        [Resolved]
        private IDialogOverlay? dialogs { get; set; }

        [Resolved]
        private GameHost host { get; set; } = null!;

        [Resolved]
        private OsuGameBase? game { get; set; }

        /// <summary>The title of a group of settings.</summary>
        private static Drawable header(LocalisableString text) => new Container
        {
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            Padding = SettingsPanel.CONTENT_PADDING,
            Child = new OsuSpriteText
            {
                Text = text,
                Font = OsuFont.Torus.With(size: 18, weight: FontWeight.Bold),
                Margin = new MarginPadding { Left = 2, Top = 12, Bottom = 2 },
            },
        };

        /// <summary>What a bug report needs to know about this game, filled in for the player.</summary>
        private string environment() => Feedback.Environment(game?.Version, iwad?.Path);

        /// <summary>The IWAD last looked at, and whether it is Doom II (its levels are named MAPxx rather than ExMy).</summary>
        private (string Path, bool IsDoom2)? iwad;

        public DoosuSettingsSubsection(DoosuRuleset ruleset)
            : base(ruleset)
        {
        }

        [BackgroundDependencyLoader]
        private void load(OverlayColourProvider colours)
        {
            var config = (DoosuRulesetConfigManager)Config;

            LinkFlowContainer starNote;

            Children = new Drawable[]
            {
                header(DoosuStrings.SectionGame),
                gameDataItem = new SettingsItemV2(gameDataDropdown = new FormDropdown<string>
                {
                    Caption = DoosuStrings.GameData,
                    HintText = DoosuStrings.GameDataHint,
                    Current = shownGameData,
                }),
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
                savedGames = new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Padding = SettingsPanel.CONTENT_PADDING,
                    Child = new FillFlowContainer
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(0, 6),
                        Margin = new MarginPadding { Vertical = 6 },
                        Children = new Drawable[]
                        {
                            savedGamesHeader = new OsuSpriteText
                            {
                                Font = OsuFont.Torus.With(size: 16, weight: FontWeight.Bold),
                                Margin = new MarginPadding { Left = 2, Bottom = 2 },
                            },
                            new FillFlowContainer
                            {
                                RelativeSizeAxes = Axes.X,
                                AutoSizeAxes = Axes.Y,
                                Direction = FillDirection.Vertical,
                                Spacing = new Vector2(0, 5),
                                Children = cards = Enumerable.Range(1, DoomSave.SLOT_COUNT).Select(slot => new SaveSlotCard(slot)
                                {
                                    DeleteRequested = confirmDelete,
                                    Renamed = rename,
                                }).ToArray(),
                            },
                            new OsuTextFlowContainer(t => t.Font = OsuFont.Torus.With(size: 13))
                            {
                                RelativeSizeAxes = Axes.X,
                                AutoSizeAxes = Axes.Y,
                                Margin = new MarginPadding { Left = 2, Top = 2 },
                                Text = DoosuStrings.SavedGamesHint,
                            },
                        },
                    },
                },
                header(DoosuStrings.SectionSound),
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
                    Current = shownHitsounds,
                }),
                header(DoosuStrings.SectionControls),
                new SettingsItemV2(new FormSliderBar<double>
                {
                    Caption = DoosuStrings.MouseSensitivity,
                    HintText = DoosuStrings.MouseSensitivityHint,
                    Current = config.GetBindable<double>(DoosuRulesetSetting.MouseSensitivity),
                    KeyboardStep = 0.05f,
                }),
                new SettingsItemV2(new FormSliderBar<int>
                {
                    Caption = DoosuStrings.ViewSize,
                    HintText = DoosuStrings.ViewSizeHint,
                    Current = config.GetBindable<int>(DoosuRulesetSetting.ViewSize),
                    KeyboardStep = 1,
                }),
                new SettingsItemV2(new FormSliderBar<int>
                {
                    Caption = DoosuStrings.Brightness,
                    HintText = DoosuStrings.BrightnessHint,
                    Current = config.GetBindable<int>(DoosuRulesetSetting.Brightness),
                    KeyboardStep = 1,
                }),
                new SettingsItemV2(new FormEnumDropdown<DoosuAspectRatio>
                {
                    Caption = DoosuStrings.AspectRatio,
                    HintText = DoosuStrings.AspectRatioHint,
                    Current = config.GetBindable<DoosuAspectRatio>(DoosuRulesetSetting.AspectRatio),
                }),
                header(DoosuStrings.SectionSupport),
                new SettingsItemV2(new FormCheckBox
                {
                    Caption = DoosuStrings.CheckForUpdates,
                    HintText = DoosuStrings.CheckForUpdatesHint,
                    Current = config.GetBindable<bool>(DoosuRulesetSetting.CheckForUpdates),
                }),
                new SettingsButtonV2
                {
                    Text = DoosuStrings.ReportBug,
                    TooltipText = DoosuStrings.ReportBugTooltip,
                    Action = () => ExternalOpener.OpenUrl(host, Feedback.NewIssueUrl(Feedback.BUG_TEMPLATE, environment())),
                },
                new SettingsButtonV2
                {
                    Text = DoosuStrings.GiveFeedback,
                    TooltipText = DoosuStrings.GiveFeedbackTooltip,
                    Action = () => ExternalOpener.OpenUrl(host, Feedback.NewIssueUrl(Feedback.FEEDBACK_TEMPLATE, environment())),
                },
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Padding = SettingsPanel.CONTENT_PADDING,
                    Child = starNote = new LinkFlowContainer(t => t.Font = OsuFont.Torus.With(size: 14))
                    {
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Margin = new MarginPadding { Left = 2, Vertical = 4 },
                    },
                },
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Padding = SettingsPanel.CONTENT_PADDING,
                    Child = new OsuSpriteText
                    {
                        Text = $"doosu! v{DoosuRuleset.VERSION}",
                        Font = OsuFont.Torus.With(size: 12),
                        Colour = colours.Foreground1,
                        Margin = new MarginPadding { Left = 2, Bottom = 4 },
                    },
                },
            };

            // The ask for a star, with the way to give one: the project's page.
            starNote.AddText(DoosuStrings.StarNote);
            starNote.NewLine();
            starNote.AddLink(DoosuStrings.OpenGitHub, () => ExternalOpener.OpenUrl(host, DoosuRuleset.PROJECT_URL), DoosuRuleset.PROJECT_URL);

            foreach (var card in cards)
            {
                int slot = card.Slot;
                card.Action = () => chosenSlot.Value = slot;
            }

            hitsounds = config.GetBindable<bool>(DoosuRulesetSetting.Hitsounds);
            music = config.GetBindable<DoosuMusic>(DoosuRulesetSetting.Music);
            hitsounds.BindValueChanged(_ => showHitsounds());
            music.BindValueChanged(_ => showHitsounds(), true);
            shownHitsounds.BindValueChanged(h =>
            {
                if (!showingHitsounds)
                    hitsounds.Value = h.NewValue;
            });

            config.BindWith(DoosuRulesetSetting.SaveSlot, chosenSlot);
            chosenSlot.BindValueChanged(_ => showState());

            config.BindWith(DoosuRulesetSetting.GameData, chosenGameData);
            chosenGameData.BindValueChanged(_ => showState());
            shownGameData.BindValueChanged(g =>
            {
                if (showingGameData || string.IsNullOrEmpty(g.NewValue))
                    return;

                // The first in order of preference is the default: choosing it (or resetting to it) is choosing automatically.
                chosenGameData.Value = g.NewValue == shownGameData.Default ? string.Empty : g.NewValue;
            });

            // Keeps up with WADs and saves added or deleted while osu! runs (so a deleted WAD can be downloaded again).
            Scheduler.AddDelayed(showState, 1000, true);
            showState();
        }

        private void showHitsounds()
        {
            bool locked = music.Value == DoosuMusic.DoomMusic;

            // A disabled bindable cannot be set: unlocked first, then locked again.
            showingHitsounds = true;
            shownHitsounds.Disabled = false;
            shownHitsounds.Value = hitsounds.Value && !locked;
            shownHitsounds.Disabled = locked;
            showingHitsounds = false;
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

        /// <summary>The last error shown, so it is logged once rather than every second.</summary>
        private string? lastError;

        /// <summary>
        /// Shows the game data and the slots as they are now. Run every second: a folder or file that cannot be read (a
        /// half-downloaded or broken WAD, say) shows as a warning, and never stops osu!.
        /// </summary>
        private void showState()
        {
            try
            {
                showStateUnguarded();
                lastError = null;
            }
            catch (Exception e)
            {
                if (lastError != e.Message)
                    Logger.Error(e, "doosu could not read its folder");

                lastError = e.Message;
                set(gameDataNote, new SettingsNote.Data(DoosuStrings.NoteCannotRead(e.Message), SettingsNote.Type.Warning));
                savedGames.Alpha = 0;
            }
        }

        private void showStateUnguarded()
        {
            var all = WadLocator.FindAll(storage);
            string? wad = WadLocator.Find(storage, chosenGameData.Value);

            set(gameDataNote, FreedoomInstall.IsDownloading
                ? new SettingsNote.Data(DoosuStrings.NoteDownloading, SettingsNote.Type.Informational)
                : wad == null
                    ? new SettingsNote.Data(DoosuStrings.NoteNoGameData, SettingsNote.Type.Warning)
                    : all.Count == 1
                        ? new SettingsNote.Data(DoosuStrings.NoteOnlyOneGameData(Path.GetFileName(wad)), SettingsNote.Type.Informational)
                        : null);

            downloadButton.Alpha = wad == null ? 1 : 0;
            downloadButton.Enabled.Value = !FreedoomInstall.IsDownloading;

            // The game data to choose from, always shown while there is any, even only one.
            gameDataItem.Alpha = wad == null ? 0 : 1;
            showingGameData = true;

            string[] names = all.Select(f => Path.GetFileName(f)).ToArray();

            if (!gameDataDropdown.Items.SequenceEqual(names))
                gameDataDropdown.Items = names;

            shownGameData.Default = names.FirstOrDefault() ?? string.Empty;
            shownGameData.Value = wad == null ? string.Empty : Path.GetFileName(wad);
            showingGameData = false;

            savedGames.Alpha = wad == null ? 0 : 1;

            if (wad == null)
                return;

            if (iwad?.Path != wad)
            {
                using (var probe = new Wad(wad))
                    iwad = (wad, probe.GameMode == GameMode.Commercial);
            }

            savedGamesHeader.Text = DoosuStrings.SavedGames(Path.GetFileName(wad));

            foreach (var card in cards)
            {
                card.ShowSave(DoomSave.Load(storage, wad, card.Slot), iwad.Value.IsDoom2);
                card.Chosen.Value = card.Slot == chosenSlot.Value;
            }
        }

        /// <summary>Gives a slot the name typed on its card (cut to Doom's 24 characters); empty shows its level again.</summary>
        private void rename(SaveSlotCard card, string typed)
        {
            if (iwad == null)
                return;

            var save = DoomSave.Load(storage, iwad.Value.Path, card.Slot);

            if (save == null)
                return;

            string name = typed.Trim();

            if (name.Length > DoomSave.MAX_NAME_LENGTH)
                name = name[..DoomSave.MAX_NAME_LENGTH];

            save.Name = name.Length == 0 ? null : name;

            try
            {
                save.Write(storage, iwad.Value.Path, card.Slot);
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not rename a save slot");
            }

            showState();
        }

        private static void set(Bindable<SettingsNote.Data?> note, SettingsNote.Data? value)
        {
            if (note.Value != value)
                note.Value = value;
        }

        private void confirmDelete(SaveSlotCard card)
        {
            string? wad = iwad?.Path;

            if (wad == null || !card.Filled)
                return;

            dialogs?.Push(new DeleteSaveDialog(card.Slot, card.Title, Path.GetFileName(wad), () =>
            {
                DoomSave.Delete(storage, wad, card.Slot);
                showState();
            }));
        }
    }
}
