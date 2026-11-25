// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using ManagedDoom;
using ManagedDoom.Video;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Draws Doom into a plain pixel buffer for <see cref="UI.DoomScreen"/> to upload, instead of into a window of its own.
    /// </summary>
    public class DoomVideo : IVideo
    {
        private readonly Renderer renderer;

        /// <summary>
        /// The last frame, as RGBA bytes, one screen column after another (column-major), as Doom draws.
        /// </summary>
        public readonly byte[] Pixels;

        public DoomVideo(Config config, GameContent content)
        {
            renderer = new Renderer(config, content);
            Pixels = new byte[4 * renderer.Width * renderer.Height];
        }

        public int Width => renderer.Width;

        public int Height => renderer.Height;

        public void Render(ManagedDoom.Doom doom, Fixed frameFrac) => renderer.Render(doom, Pixels, frameFrac);

        public void InitializeWipe() => renderer.InitializeWipe();

        public bool HasFocus() => true;

        public int MaxWindowSize => renderer.MaxWindowSize;

        public int WindowSize
        {
            get => renderer.WindowSize;
            set => renderer.WindowSize = value;
        }

        public bool DisplayMessage
        {
            get => renderer.DisplayMessage;
            set => renderer.DisplayMessage = value;
        }

        public int MaxGammaCorrectionLevel => renderer.MaxGammaCorrectionLevel;

        public int GammaCorrectionLevel
        {
            get => renderer.GammaCorrectionLevel;
            set => renderer.GammaCorrectionLevel = value;
        }

        public int WipeBandCount => renderer.WipeBandCount;

        public int WipeHeight => renderer.WipeHeight;
    }
}
