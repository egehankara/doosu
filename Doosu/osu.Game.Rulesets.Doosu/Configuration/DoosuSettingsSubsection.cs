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
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Framework.Testing;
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

        private Container savedGames = null!;
        private OsuSpriteText savedGamesHeader = null!;
        private SaveSlotCard[] cards = null!;
        private SettingsItemV2 slotNameItem = null!;
        private FormTextBox slotName = null!;

        /// <summary>The slot maps play in.</summary>
        private readonly Bindable<int> chosenSlot = new Bindable<int>(1);

        /// <summary>Whether the name box is being filled in from the slot, rather than by the player.</summary>
        private bool showingName;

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
                                    Action = () => chosenSlot.Value = slot,
                                    DeleteRequested = confirmDelete,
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
                slotNameItem = new SettingsItemV2(slotName = new FormTextBox
                {
                    Caption = DoosuStrings.SlotName,
                    HintText = DoosuStrings.SlotNameHint,
                    LengthLimit = DoomSave.MAX_NAME_LENGTH,
                }),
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

            config.BindWith(DoosuRulesetSetting.SaveSlot, chosenSlot);
            chosenSlot.BindValueChanged(_ => showState());
            slotName.Current.BindValueChanged(_ => rename());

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

            savedGames.Alpha = wad == null ? 0 : 1;

            if (wad == null)
            {
                slotNameItem.Alpha = 0;
                return;
            }

            if (iwad?.Path != wad)
            {
                using (var probe = new Wad(wad))
                    iwad = (wad, probe.GameMode == GameMode.Commercial);
            }

            savedGamesHeader.Text = DoosuStrings.SavedGames(Path.GetFileName(wad));

            DoomSave? chosen = null;

            foreach (var card in cards)
            {
                var save = DoomSave.Load(storage, wad, card.Slot);

                card.ShowSave(save, iwad.Value.IsDoom2);
                card.Chosen.Value = card.Slot == chosenSlot.Value;

                if (card.Chosen.Value)
                    chosen = save;
            }

            // The chosen slot can be named once it holds a game.
            slotNameItem.Alpha = chosen == null ? 0 : 1;

            if (chosen != null && !slotName.Current.Disabled && !hasFocus(slotName))
            {
                showingName = true;
                slotName.Current.Value = chosen.Name ?? string.Empty;
                showingName = false;
            }
        }

        private static bool hasFocus(Drawable drawable) =>
            drawable is CompositeDrawable c && c.ChildrenOfType<Framework.Graphics.UserInterface.TextBox>().Any(t => t.HasFocus);

        /// <summary>Gives the chosen slot the name typed in (cut to Doom's 24 characters); empty shows its level again.</summary>
        private void rename()
        {
            if (showingName || iwad == null)
                return;

            var save = DoomSave.Load(storage, iwad.Value.Path, chosenSlot.Value);

            if (save == null)
                return;

            string name = slotName.Current.Value?.Trim() ?? string.Empty;

            if (name.Length > DoomSave.MAX_NAME_LENGTH)
                name = name[..DoomSave.MAX_NAME_LENGTH];

            save.Name = name.Length == 0 ? null : name;

            try
            {
                save.Write(storage, iwad.Value.Path, chosenSlot.Value);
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
            string? wad = WadLocator.Find(storage);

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
