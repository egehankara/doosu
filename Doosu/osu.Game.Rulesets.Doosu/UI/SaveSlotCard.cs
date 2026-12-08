// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Text.Json;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Extensions.Color4Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Graphics.Containers;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osu.Game.Overlays;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Localisation;
using osuTK;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>
    /// One save slot in doosu!'s settings: its number, name or level, when it was saved and how long it has been played.
    /// Clicking it makes it the slot maps play in; a filled slot can be named (the pen beside its name) and deleted.
    /// </summary>
    public partial class SaveSlotCard : OsuClickableContainer
    {
        public const float HEIGHT = 54;

        private const float corner_radius = 6;

        public readonly int Slot;

        /// <summary>Whether this is the slot maps play in.</summary>
        public readonly BindableBool Chosen = new BindableBool();

        /// <summary>Whether the slot holds a game (it can then be deleted).</summary>
        public bool Filled { get; private set; }

        /// <summary>The slot's title as shown: its name, or its level.</summary>
        public string Title { get; private set; } = string.Empty;

        public Action<SaveSlotCard>? DeleteRequested;

        /// <summary>The name typed on the card, once typing is done (Enter, or clicking elsewhere).</summary>
        public Action<SaveSlotCard, string>? Renamed;

        /// <summary>Whether the name is being typed.</summary>
        public bool Renaming => nameBox.Alpha > 0;

        private OsuTextBox nameBox = null!;
        private FillFlowContainer titleRow = null!;
        private IconButton renameButton = null!;

        private Container card = null!;
        private Box background = null!;
        private Box chosenBar = null!;
        private OsuSpriteText number = null!;
        private OsuSpriteText title = null!;
        private OsuSpriteText detail = null!;
        private FillFlowContainer playTime = null!;
        private OsuSpriteText playTimeText = null!;
        private IconButton deleteButton = null!;

        [Resolved]
        private OverlayColourProvider colourProvider { get; set; } = null!;

        [Resolved]
        private OsuColour colours { get; set; } = null!;

        public SaveSlotCard(int slot)
        {
            Slot = slot;

            RelativeSizeAxes = Axes.X;
            Height = HEIGHT;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            Child = card = new Container
            {
                RelativeSizeAxes = Axes.Both,
                Masking = true,
                CornerRadius = corner_radius,
                BorderThickness = 2,
                Children = new Drawable[]
                {
                    background = new Box
                    {
                        RelativeSizeAxes = Axes.Both,
                        Colour = colourProvider.Background4,
                    },
                    chosenBar = new Box
                    {
                        RelativeSizeAxes = Axes.Y,
                        Width = 5,
                        Colour = colourProvider.Highlight1,
                        Alpha = 0,
                    },
                    number = new OsuSpriteText
                    {
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.Centre,
                        X = 30,
                        Text = Slot.ToString(),
                        Font = OsuFont.Torus.With(size: 26, weight: FontWeight.Bold),
                    },
                    new FillFlowContainer
                    {
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        RelativeSizeAxes = Axes.X,
                        AutoSizeAxes = Axes.Y,
                        Padding = new MarginPadding { Left = 58, Right = 150 },
                        Direction = FillDirection.Vertical,
                        Spacing = new Vector2(0, 2),
                        Children = new Drawable[]
                        {
                            new Container
                            {
                                RelativeSizeAxes = Axes.X,
                                Height = 21,
                                Children = new Drawable[]
                                {
                                    titleRow = new FillFlowContainer
                                    {
                                        AutoSizeAxes = Axes.Both,
                                        Direction = FillDirection.Horizontal,
                                        Spacing = new Vector2(4, 0),
                                        Children = new Drawable[]
                                        {
                                            title = new OsuSpriteText
                                            {
                                                Anchor = Anchor.CentreLeft,
                                                Origin = Anchor.CentreLeft,
                                                Font = OsuFont.Torus.With(size: 17, weight: FontWeight.SemiBold),
                                            },
                                            renameButton = new IconButton
                                            {
                                                Anchor = Anchor.CentreLeft,
                                                Origin = Anchor.CentreLeft,
                                                Size = new Vector2(22),
                                                Icon = FontAwesome.Solid.Pen,
                                                IconScale = new Vector2(0.6f),
                                                IconColour = colourProvider.Content2,
                                                IconHoverColour = colourProvider.Highlight1,
                                                TooltipText = DoosuStrings.Rename,
                                                Action = BeginRename,
                                            },
                                        },
                                    },
                                    nameBox = new OsuTextBox
                                    {
                                        Anchor = Anchor.CentreLeft,
                                        Origin = Anchor.CentreLeft,
                                        RelativeSizeAxes = Axes.X,
                                        Width = 0.8f,
                                        Height = 26,
                                        X = -6,
                                        FontSize = 17,
                                        LengthLimit = DoomSave.MAX_NAME_LENGTH,
                                        CommitOnFocusLost = true,
                                        Alpha = 0,
                                    },
                                },
                            },
                            detail = new TruncatingSpriteText
                            {
                                RelativeSizeAxes = Axes.X,
                                Font = OsuFont.Torus.With(size: 13),
                                Colour = colourProvider.Content2,
                            },
                        },
                    },
                    new FillFlowContainer
                    {
                        Anchor = Anchor.CentreRight,
                        Origin = Anchor.CentreRight,
                        AutoSizeAxes = Axes.Both,
                        Direction = FillDirection.Horizontal,
                        Spacing = new Vector2(6, 0),
                        Padding = new MarginPadding { Right = 8 },
                        Children = new Drawable[]
                        {
                            playTime = new FillFlowContainer
                            {
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                AutoSizeAxes = Axes.Both,
                                Direction = FillDirection.Horizontal,
                                Spacing = new Vector2(5, 0),
                                Children = new Drawable[]
                                {
                                    new SpriteIcon
                                    {
                                        Anchor = Anchor.CentreLeft,
                                        Origin = Anchor.CentreLeft,
                                        Size = new Vector2(12),
                                        Icon = FontAwesome.Regular.Clock,
                                        Colour = colourProvider.Content2,
                                    },
                                    playTimeText = new OsuSpriteText
                                    {
                                        Anchor = Anchor.CentreLeft,
                                        Origin = Anchor.CentreLeft,
                                        Font = OsuFont.Torus.With(size: 14, weight: FontWeight.SemiBold),
                                        Colour = colourProvider.Content1,
                                    },
                                },
                            },
                            deleteButton = new IconButton
                            {
                                Anchor = Anchor.CentreLeft,
                                Origin = Anchor.CentreLeft,
                                Icon = FontAwesome.Solid.Trash,
                                IconScale = new Vector2(0.85f),
                                IconHoverColour = colours.Red1,
                                TooltipText = DoosuStrings.DeleteSave,
                                Action = () => DeleteRequested?.Invoke(this),
                            },
                        },
                    },
                },
            };
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            Chosen.BindValueChanged(_ => updateState());
            nameBox.OnCommit += (_, _) => endRename();
            showSave();
            FinishTransforms(true);
        }

        private DoomSave? save;
        private bool isDoom2;
        private string? shownSave;

        /// <summary>Shows what the slot holds: a save, or nothing (an empty slot, which starts a new game).</summary>
        public void ShowSave(DoomSave? save, bool isDoom2)
        {
            // The settings show the slots again every second: only a change is drawn again.
            string shown = (isDoom2 ? "2:" : "1:") + (save == null ? string.Empty : JsonSerializer.Serialize(save));

            if (shown == shownSave)
                return;

            shownSave = shown;
            this.save = save;
            this.isDoom2 = isDoom2;
            Filled = save != null;
            Title = save == null ? string.Empty : string.IsNullOrWhiteSpace(save.Name) ? save.LevelName(isDoom2) : save.Name!;

            if (IsLoaded)
                showSave();
        }

        private void showSave()
        {

            string level = (save ?? new DoomSave()).LevelName(isDoom2);

            if (save == null)
            {
                title.Text = DoosuStrings.EmptySlot;
                detail.Text = DoosuStrings.EmptySlotDetail(level);
            }
            else
            {
                bool named = !string.IsNullOrWhiteSpace(save.Name);

                title.Text = named ? save.Name! : level;

                if (save.SavedAt is DateTimeOffset date)
                {
                    detail.Text = named
                        ? LocalisableString.Interpolate($"{level}  ·  {DoosuStrings.Date(date)}")
                        : DoosuStrings.Date(date);
                }
                else
                    detail.Text = named ? level : string.Empty;

                playTimeText.Text = DoosuStrings.PlayTime(save.PlayTimeSeconds);
            }

            // An old save, from before the time played was kept, shows none.
            playTime.Alpha = Filled && save!.PlayTimeSeconds > 0 ? 1 : 0;
            deleteButton.Alpha = Filled ? 1 : 0;
            renameButton.Alpha = Filled ? 1 : 0;
            updateState();
        }

        /// <summary>Lets the slot's name be typed straight on the card.</summary>
        public void BeginRename()
        {
            if (!Filled || Renaming)
                return;

            nameBox.Text = save?.Name ?? string.Empty;
            nameBox.PlaceholderText = (save ?? new DoomSave()).LevelName(isDoom2);
            nameBox.Alpha = 1;
            titleRow.Alpha = 0;

            Schedule(() => GetContainingFocusManager()?.ChangeFocus(nameBox));
        }

        private void endRename()
        {
            if (!Renaming)
                return;

            nameBox.Alpha = 0;
            titleRow.Alpha = 1;
            updateState();
            Renamed?.Invoke(this, nameBox.Text);
        }

        protected override bool OnHover(HoverEvent e)
        {
            updateState();
            return base.OnHover(e);
        }

        protected override void OnHoverLost(HoverLostEvent e)
        {
            updateState();
            base.OnHoverLost(e);
        }

        private void updateState()
        {
            bool chosen = Chosen.Value;

            background.FadeColour(IsHovered ? colourProvider.Background3 : chosen ? colourProvider.Background3.Darken(0.1f) : colourProvider.Background4, 200, Easing.OutQuint);
            card.BorderColour = chosen ? colourProvider.Highlight1 : colourProvider.Background3;
            chosenBar.FadeTo(chosen ? 1 : 0, 200, Easing.OutQuint);
            number.FadeColour(chosen ? colourProvider.Highlight1 : colourProvider.Content2, 200, Easing.OutQuint);

            // An empty slot is dimmed, as there is nothing in it yet.
            title.FadeColour(Filled ? colourProvider.Content1 : colourProvider.Foreground1, 200, Easing.OutQuint);
            detail.Alpha = Filled || chosen || IsHovered ? 1 : 0.6f;
            title.Alpha = detail.Alpha;

            TooltipText = chosen ? DoosuStrings.ChosenSlot : DoosuStrings.ChooseSlot;
        }

    }
}
