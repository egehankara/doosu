// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Runtime.InteropServices;
using ManagedDoom;
using Sprite = osu.Framework.Graphics.Sprites.Sprite;
using Texture = osu.Framework.Graphics.Textures.Texture;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Scoring;
using osu.Game.Rulesets.Scoring;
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

        private Texture? texture;

        private double untilNextTic;

        [Resolved]
        private HealthProcessor? healthProcessor { get; set; }

        [BackgroundDependencyLoader]
        private void load(IRenderer renderer, Storage storage)
        {
            string? wad = WadLocator.Find(storage);

            if (wad == null)
            {
                showMessage($"No Doom game data found.\nPut freedoom1.wad, doom1.wad or another IWAD in\n{WadLocator.GetFolder(storage)}");
                return;
            }

            try
            {
                // Straight into the first level on "Hurt me plenty", the default skill. No sound yet.
                var args = new CommandLineArgs(new[] { "-iwad", wad, "-warp", "1", "1", "-skill", "3", "-nosound" });
                var config = new Config();

                content = new GameContent(args);
                video = new DoomVideo(config, content);
                doom = new ManagedDoom.Doom(args, config, content, video, null, null, input);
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

        protected override void Update()
        {
            base.Update();

            if (doom == null || video == null || texture == null)
                return;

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

            texture?.Dispose();
            content?.Dispose();
        }
    }
}
