// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Audio.Track;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.IO.Stores;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Mods;
using osu.Game.Screens.Play;
using osu.Game.Skinning;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>
    /// The beatmap's song while Doom is played: plays its hitsounds (if switched on), and when it ends, plays it again from
    /// the beginning, over and over, until the level is over.
    /// <para>
    /// osu!'s own track and gameplay clock are left alone once the song has ended (seeking them back makes osu! think the
    /// audio is broken): the song plays again on a looping track of doosu!'s own.
    /// </para>
    /// </summary>
    public partial class SongPlayer : Component
    {
        [Resolved]
        private IBindable<WorkingBeatmap> beatmap { get; set; } = null!;

        [Resolved]
        private IGameplayClock? gameplayClock { get; set; }

        /// <summary>The player's skin and the beatmap's, as osu! sets them up for gameplay (following its settings).</summary>
        [Resolved]
        private ISkinSource? skin { get; set; }

        [Resolved]
        private DoosuRulesetConfigManager? config { get; set; }

        [Resolved]
        private AudioManager audio { get; set; } = null!;

        [Resolved]
        private GameplayState? gameplayState { get; set; }

        [Resolved]
        private Storage storage { get; set; } = null!;

        /// <summary>Whether the level is over: the song is not played again.</summary>
        public bool Stopped { get; set; }

        /// <summary>Stops the song for good, when the map is over (see <see cref="DoomMusic.Silence"/>).</summary>
        public void Silence()
        {
            Stopped = true;
            repeat?.Stop();
        }

        /// <summary>Whether the song is playing again on doosu!'s own track, for tests.</summary>
        internal bool Repeating => repeat != null;

        /// <summary>The song playing again once it has ended, if it is: Nightcore's beat follows it (see <see cref="DrawableDoosuRuleset"/>).</summary>
        public Track? RepeatTrack => repeat;

        /// <summary>The hitsounds reached so far, for tests.</summary>
        internal int HitsoundsReached => hitsounds?.Reached ?? 0;

        private bool songAudible;
        private HitsoundSchedule? hitsounds;

        private ITrackStore? trackStore;
        private Track? repeat;
        private bool paused;

        protected override void LoadComplete()
        {
            base.LoadComplete();

            // With Doom's music the song is silent: neither its hitsounds nor playing it again.
            songAudible = config?.Get<DoosuMusic>(DoosuRulesetSetting.Music) != DoosuMusic.DoomMusic;

            if (songAudible && (config?.Get<bool>(DoosuRulesetSetting.Hitsounds) ?? true))
                hitsounds = new HitsoundSchedule(beatmap.Value.Beatmap);
        }

        protected override void Update()
        {
            base.Update();

            if (!songAudible)
                return;

            // After failing, osu! fades its own track out: the song played again stops too.
            bool gameplayPaused = gameplayClock?.IsPaused.Value == true || gameplayState?.HasFailed == true;

            if (repeat == null)
            {
                // The first time through, the gameplay clock follows osu!'s track.
                hitsounds?.PlayUpTo(Clock.CurrentTime, info => skin?.GetSample(info));

                if (!Stopped && !gameplayPaused && beatmap.Value.Track.HasCompleted)
                    startRepeating();

                return;
            }

            if (Stopped)
            {
                repeat.Stop();
                return;
            }

            if (gameplayPaused != paused)
            {
                paused = gameplayPaused;

                if (paused)
                    repeat.Stop();
                else
                    repeat.Start();
            }

            // A looping track goes back to the start by itself; the hitsounds follow it there.
            if (!paused)
                hitsounds?.PlayUpTo(repeat.CurrentTime, info => skin?.GetSample(info));
        }

        private void startRepeating()
        {
            var info = beatmap.Value.BeatmapInfo;
            string? path = info.BeatmapSet?.GetPathForFile(info.Metadata.AudioFile);

            // No song file (osu!'s silent stand-in, or a beatmap not from the library): nothing to play again.
            if (path == null)
            {
                songAudible = false;
                return;
            }

            try
            {
                trackStore = audio.GetTrackStore(new StorageBackedResourceStore(storage.GetStorageForDirectory("files")), audio.TrackMixer);
                repeat = trackStore.Get(path);
                repeat.Looping = true;

                // Double Time and Nightcore: the song played again keeps their speed and pitch.
                foreach (var mod in gameplayState?.Mods.OfType<IApplicableToTrack>() ?? Enumerable.Empty<IApplicableToTrack>())
                    mod.ApplyToTrack(repeat);

                repeat.Start();

                Logger.Log("doosu: the song ended, playing it again");
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not play the song again");
                songAudible = false;
            }
        }

        protected override void Dispose(bool isDisposing)
        {
            base.Dispose(isDisposing);

            repeat?.Stop();
            repeat?.Dispose();
            trackStore?.Dispose();
        }
    }
}
