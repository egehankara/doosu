// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Text;
using osu.Framework.Logging;
using osu.Framework.Platform;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Opens a folder or a web page in front of osu!.
    /// <para>
    /// osu!framework opens them with xdg-open on Linux, which on Wayland gives the new window no activation token, so
    /// desktops such as GNOME open it behind osu!. SDL (which runs osu!'s window) can ask Wayland for a token and pass it
    /// on, so on Linux this goes through SDL, on osu!'s window thread as SDL needs. Elsewhere, or if that fails, it falls
    /// back to osu!framework's own way.
    /// </para>
    /// </summary>
    public static class ExternalOpener
    {
        public static void OpenFolder(GameHost host, Storage folder)
        {
            if (!OperatingSystem.IsLinux())
            {
                folder.PresentExternally();
                return;
            }

            string uri = new Uri(folder.GetFullPath(string.Empty)).AbsoluteUri;
            openWithSdl(host, uri, () => folder.PresentExternally());
        }

        public static void OpenUrl(GameHost host, string url)
        {
            if (!OperatingSystem.IsLinux())
            {
                host.OpenUrlExternally(url);
                return;
            }

            openWithSdl(host, url, () => host.OpenUrlExternally(url));
        }

        private static void openWithSdl(GameHost host, string uri, Action fallback)
        {
            if (host.InputThread == null)
            {
                fallback();
                return;
            }

            host.InputThread.Scheduler.Add(() =>
            {
                bool opened;

                try
                {
                    opened = openUrl(uri);
                }
                catch (Exception e)
                {
                    Logger.Error(e, $"doosu could not open {uri} through SDL");
                    opened = false;
                }

                if (!opened)
                    fallback();
            });
        }

        private static unsafe bool openUrl(string uri)
        {
            byte[] utf8 = Encoding.UTF8.GetBytes(uri + "\0");

            fixed (byte* pointer = utf8)
                return SDL.SDL3.SDL_OpenURL(pointer);
        }
    }
}
