// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using System.Runtime.InteropServices;
using ManagedDoom;
using Sprite = osu.Framework.Graphics.Sprites.Sprite;
using Texture = osu.Framework.Graphics.Textures.Texture;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Game.Beatmaps;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Input.Handlers.Mouse;
using osu.Framework.Input.StateChanges;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Scoring;
using osu.Game.Rulesets.Scoring;
using osu.Game.Screens.Play;
using osuTK;
using SixLabors.ImageSharp.PixelFormats;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>
    /// Runs Doom on the gameplay clock (so pausing osu! pauses Doom) and shows its picture.
    /// </summary>
    public partial class DoomScreen : CompositeDrawable, IKeyBindingHandler<DoosuAction>
    {
        /// <summary>Doom's game logic always runs at 35 tics a second.</summary>
        private const double tic_length = 1000.0 / 35;

        /// <summary>After a long stall (loading, a lag spike), skip ahead rather than run many tics at once.</summary>
        private const int max_tics_per_frame = 5;

        private readonly DoomInput input = new DoomInput();

        private ManagedDoom.Doom? doom;
        private GameContent? content;
        private DoomVideo? video;
        private DoomSound? sound;
        private DoomMusic? music;

        /// <summary>Silences the beatmap's song while Doom's music plays.</summary>
        private readonly BindableDouble songMuted = new BindableDouble(0);

        [Resolved]
        private IBindable<WorkingBeatmap> beatmap { get; set; } = null!;

        private readonly IBindable<bool> paused = new Bindable<bool>();

        private Texture? texture;

        private double untilNextTic;

        [Resolved]
        private HealthProcessor? healthProcessor { get; set; }

        [Resolved]
        private IGameplayClock? gameplayClock { get; set; }

        [Resolved]
        private GameHost host { get; set; } = null!;

        // osu! makes it available under its own type, not as IRulesetConfigManager.
        [Resolved]
        private DoosuRulesetConfigManager? config { get; set; }

        private readonly BindableDouble mouseSensitivity = new BindableDouble(1);

        /// <summary>The input manager at the top of the game, which holds the real mouse position.</summary>
        private UserInputManager? userInputManager;

        /// <summary>osu!'s mouse input, whose "High precision mouse" setting decides how mouse look can work.</summary>
        private MouseHandler? mouseHandler;

        /// <summary>Whether "High precision mouse" was off and doosu switched it on for playing.</summary>
        private bool switchedOnRelativeMode;

        /// <summary>Where the mouse was last frame while playing, or null when not playing.</summary>
        private Vector2? lastMousePosition;

        [BackgroundDependencyLoader]
        private void load(IRenderer renderer, Storage storage, AudioManager audio)
        {
            string? wad = WadLocator.Find(storage);

            if (wad == null)
            {
                showMessage(FreedoomInstall.IsDownloading
                    ? "Freedoom is downloading (see the notifications).\nPlay again once it is done."
                    : $"No Doom game data found.\nDownload Freedoom under Settings > doosu!,\nor put the doom.wad or doom2.wad of your own Doom (Steam, GOG) in\n{WadLocator.GetFolder(storage)}");
                return;
            }

            try
            {
                // Straight into the first level on "Hurt me plenty", the default skill.
                var args = new CommandLineArgs(new[] { "-iwad", wad, "-warp", "1", "1", "-skill", "3" });
                var doomConfig = new Config();

                content = new GameContent(args);
                video = new DoomVideo(doomConfig, content);
                sound = new DoomSound(content, audio);

                if (config?.Get<DoosuMusic>(DoosuRulesetSetting.Music) == DoosuMusic.DoomMusic)
                {
                    music = new DoomMusic(content, audio);
                    beatmap.Value.Track.AddAdjustment(AdjustableProperty.Volume, songMuted);
                }

                // Without Doom's music (null), the music is the beatmap's song.
                doom = new ManagedDoom.Doom(args, doomConfig, content, video, sound, music, input);
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not start Doom");
                showMessage($"Doom could not start:\n{e.Message}");
                doom = null;
                return;
            }

            texture = renderer.CreateTexture(video.Width, video.Height, true, TextureFilteringMode.Nearest);

            InternalChild = new Sprite
            {
                RelativeSizeAxes = Axes.Both,
                Texture = texture,
            };
        }

        private void showMessage(string text) => InternalChild = new OsuSpriteText
        {
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
            Text = text,
            Font = OsuFont.Default.With(size: 24),
        };

        protected override void LoadComplete()
        {
            base.LoadComplete();

            userInputManager = this.FindClosestParent<UserInputManager>();
            mouseHandler = host.AvailableInputHandlers.OfType<MouseHandler>().FirstOrDefault();

            // Doom only moves on while the song plays, so its sounds stop with it.
            if (gameplayClock != null)
            {
                paused.BindTo(gameplayClock.IsPaused);
                paused.BindValueChanged(p =>
                {
                    if (p.NewValue)
                        sound?.StopAll();
                });
            }

            config?.BindWith(DoosuRulesetSetting.MouseSensitivity, mouseSensitivity);
            mouseSensitivity.BindValueChanged(s => input.Sensitivity = s.NewValue, true);
        }

        protected override void Update()
        {
            base.Update();

            if (doom == null || video == null || texture == null)
                return;

            updateMouse();
            music?.Update(gameplayClock?.IsPaused.Value == true);

            // Paused, or rewound (in a replay): Doom cannot go back, so it only waits.
            double elapsed = Clock.ElapsedFrameTime;

            if (elapsed > 0)
                untilNextTic += elapsed;

            try
            {
                int tics = 0;

                while (untilNextTic >= tic_length)
                {
                    untilNextTic -= tic_length;

                    if (++tics > max_tics_per_frame)
                    {
                        untilNextTic %= tic_length;
                        break;
                    }

                    doom.Update();
                }

                reportHealth();

                // Draw between the last two tics, so movement stays smooth at any frame rate.
                video.Render(doom, Fixed.FromDouble(Math.Clamp(untilNextTic / tic_length, 0, 1)));
            }
            catch (Exception e)
            {
                Logger.Error(e, "Doom stopped");
                showMessage($"Doom stopped:\n{e.Message}");
                doom = null;
                return;
            }

            upload();
        }

        /// <summary>
        /// Mouse look: turns by how far the mouse moved since the last frame.
        /// <para>
        /// osu! keeps its cursor inside the window, so at an edge the mouse would stop turning. To prevent that, while
        /// playing osu!'s "High precision mouse" (relative mode) is switched on, which makes the cursor position osu!'s own,
        /// and the cursor is put back at the centre of the screen every frame. (Without relative mode the position comes
        /// from the system, which cannot be moved on Wayland.) The player's own setting is restored when paused or done.
        /// </para>
        /// When paused (or in another window) the mouse is left alone, so the pause menu can be used.
        /// </summary>
        private void updateMouse()
        {
            bool playing = userInputManager != null
                           && gameplayClock?.IsPaused.Value == false
                           && host.Window?.IsActive.Value != false;

            if (!playing)
            {
                lastMousePosition = null;
                restoreRelativeMode();
                return;
            }

            if (mouseHandler != null && !mouseHandler.UseRelativeMode.Value)
            {
                mouseHandler.UseRelativeMode.Value = true;
                switchedOnRelativeMode = true;
            }

            var position = userInputManager!.CurrentState.Mouse.Position;

            // The first frame: nothing to compare with yet.
            // In relative mode osu! multiplies movement by its own cursor sensitivity: take that back out, so only the doosu
            // setting decides how fast Doom turns.
            if (lastMousePosition != null)
                input.AddMouseMovement((position.X - lastMousePosition.Value.X) / (float)Math.Max(0.1, mouseHandler?.Sensitivity.Value ?? 1));

            lastMousePosition = position;

            var centre = userInputManager.ScreenSpaceDrawQuad.Centre;

            if (position != centre)
            {
                new MousePositionAbsoluteInput { Position = centre }.Apply(userInputManager.CurrentState, userInputManager);
                lastMousePosition = centre;
            }
        }

        /// <summary>Gives the player's "High precision mouse" setting back, if doosu switched it on.</summary>
        private void restoreRelativeMode()
        {
            if (!switchedOnRelativeMode || mouseHandler == null)
                return;

            mouseHandler.UseRelativeMode.Value = false;
            switchedOnRelativeMode = false;
        }

        private void reportHealth()
        {
            if (doom!.State != DoomState.Game || doom.Game.State != GameState.Level)
                return;

            (healthProcessor as DoosuHealthProcessor)?.SetFromDoom(doom.Game.World.ConsolePlayer.Health);
        }

        /// <summary>Doom draws column after column; textures go row after row.</summary>
        private void upload()
        {
            int width = video!.Width;
            int height = video.Height;

            var source = MemoryMarshal.Cast<byte, Rgba32>(video.Pixels.AsSpan());
            var upload = new ArrayPoolTextureUpload(width, height);
            var destination = upload.RawData;

            for (int x = 0; x < width; x++)
            {
                var column = source.Slice(x * height, height);

                for (int y = 0; y < height; y++)
                    destination[y * width + x] = column[y];
            }

            texture!.SetData(upload);
        }

        public bool OnPressed(KeyBindingPressEvent<DoosuAction> e)
        {
            if (e.Action == DoosuAction.Automap)
            {
                // Doom opens and closes its map on the key event itself, not from the held keys.
                doom?.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.Tab));
                return true;
            }

            input.Press(e.Action);
            return true;
        }

        public void OnReleased(KeyBindingReleaseEvent<DoosuAction> e)
        {
            if (e.Action == DoosuAction.Automap)
            {
                doom?.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.Tab));
                return;
            }

            input.Release(e.Action);
        }

        protected override void Dispose(bool isDisposing)
        {
            base.Dispose(isDisposing);

            restoreRelativeMode();
            sound?.Dispose();

            if (music != null)
            {
                music.Dispose();
                beatmap.Value.Track.RemoveAdjustment(AdjustableProperty.Volume, songMuted);
            }

            texture?.Dispose();
            content?.Dispose();
        }
    }
}
