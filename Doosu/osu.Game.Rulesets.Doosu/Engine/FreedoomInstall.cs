// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Threading;
using System.Threading.Tasks;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Overlays;
using osu.Game.Overlays.Notifications;
using osu.Game.Rulesets.Doosu.Localisation;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Downloads Freedoom once at a time, wherever it is asked for (the popup or the settings), showing its progress
    /// as an osu! notification.
    /// </summary>
    public static class FreedoomInstall
    {
        private static readonly object lock_object = new object();

        private static Task? running;

        /// <summary>What does the downloading: <see cref="FreedoomDownloader.InstallAsync"/>, or a stand-in in tests.</summary>
        public static Func<string, IProgress<double>?, CancellationToken, Task> Downloader { get; set; } = FreedoomDownloader.InstallAsync;

        public static bool IsDownloading
        {
            get
            {
                lock (lock_object)
                    return running?.IsCompleted == false;
            }
        }

        public static void Start(Storage storage, INotificationOverlay? notifications)
        {
            lock (lock_object)
            {
                if (running?.IsCompleted == false)
                    return;

                var notification = new ProgressNotification
                {
                    Text = DoosuStrings.Downloading,
                    CompletionText = DoosuStrings.DownloadDone,
                    State = ProgressNotificationState.Active,
                };

                notifications?.Post(notification);

                var progress = new Progress<double>(p => notification.Progress = (float)p);

                running = Downloader(WadLocator.GetFolder(storage), progress, notification.CancellationToken)
                                            .ContinueWith(task =>
                                            {
                                                if (task.IsCompletedSuccessfully)
                                                {
                                                    notification.State = ProgressNotificationState.Completed;
                                                    return;
                                                }

                                                notification.State = ProgressNotificationState.Cancelled;

                                                // Cancelled from the notification: nothing went wrong.
                                                if (task.IsCanceled || notification.CancellationToken.IsCancellationRequested)
                                                    return;

                                                var error = task.Exception!.GetBaseException();
                                                Logger.Error(error, "doosu could not download Freedoom");
                                                notifications?.Post(new SimpleErrorNotification
                                                {
                                                    Text = DoosuStrings.DownloadFailed(error.Message),
                                                });
                                            });
            }
        }
    }
}
