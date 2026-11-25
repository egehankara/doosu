// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Downloads Freedoom (free Doom game data, BSD licence) from its official GitHub release, checks it against the
    /// release's published SHA-256 and puts freedoom1.wad (and its licence) in the doosu folder.
    /// </summary>
    public static class FreedoomDownloader
    {
        public const string VERSION = "0.13.0";

        private const string url = "https://github.com/freedoom/freedoom/releases/download/v" + VERSION + "/freedoom-" + VERSION + ".zip";

        /// <summary>From freedoom-0.13.0-CHECKSUM on the release page.</summary>
        private const string sha256 = "3f9b264f3e3ce503b4fb7f6bdcb1f419d93c7b546f4df3e874dd878db9688f59";

        public const string WAD_NAME = "freedoom1.wad";

        /// <summary>
        /// Downloads and installs Freedoom into <paramref name="folder"/>. <paramref name="progress"/> gets 0 to 1 as the
        /// download goes. Throws if the download fails or is not the file Freedoom published.
        /// </summary>
        public static async Task InstallAsync(string folder, IProgress<double>? progress = null, CancellationToken cancellation = default)
        {
            using var http = new HttpClient();
            http.DefaultRequestHeaders.UserAgent.ParseAdd("doosu");

            using var response = await http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellation).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            long? total = response.Content.Headers.ContentLength;

            using var zip = new MemoryStream();

            await using (var download = await response.Content.ReadAsStreamAsync(cancellation).ConfigureAwait(false))
            {
                byte[] buffer = new byte[81920];
                int read;

                while ((read = await download.ReadAsync(buffer, cancellation).ConfigureAwait(false)) > 0)
                {
                    zip.Write(buffer, 0, read);

                    if (total > 0)
                        progress?.Report((double)zip.Length / total.Value);
                }
            }

            string hash = Convert.ToHexString(SHA256.HashData(zip.GetBuffer().AsSpan(0, (int)zip.Length)));

            if (!hash.Equals(sha256, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The download is not the file Freedoom published (checksum mismatch).");

            zip.Position = 0;
            using var archive = new ZipArchive(zip, ZipArchiveMode.Read);

            Directory.CreateDirectory(folder);
            extract(archive, WAD_NAME, folder);
            extract(archive, "COPYING.txt", folder, "freedoom-COPYING.txt");
        }

        private static void extract(ZipArchive archive, string name, string folder, string? saveAs = null)
        {
            var entry = archive.GetEntry($"freedoom-{VERSION}/{name}")
                        ?? throw new InvalidDataException($"{name} is missing from the Freedoom download.");

            string destination = Path.Combine(folder, saveAs ?? name);
            string temporary = destination + ".part";

            // Written beside it, then renamed, so a half-written WAD is never picked up.
            entry.ExtractToFile(temporary, true);
            File.Move(temporary, destination, true);
        }
    }
}
