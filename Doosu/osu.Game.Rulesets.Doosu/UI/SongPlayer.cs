// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Logging;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Screens.Play;
using osu.Game.Skinning;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>
    /// The beatmap's song while Doom is played: plays its hitsounds (if switched on), and when it ends, starts it again
    /// from the beginning, until the level is over.
    /// </summary>
    public partial class SongPlayer : Component
    {
        [Resolved]
        private IBindable<WorkingBeatmap> beatmap { get; set; } = null!;

        [Resolved]
        private IGameplayClock? gameplayClock { get; set; }

        /// <summary>osu!'s gameplay clock, which follows the song: seeking it back starts the song again.</summary>
        [Resolved]
        private GameplayClockContainer? clockContainer { get; set; }

        /// <summary>The player's skin and the beatmap's, as osu! sets them up for gameplay (following its settings).</summary>
        [Resolved]
        private ISkinSource? skin { get; set; }

        [Resolved]
        private DoosuRulesetConfigManager? config { get; set; }

        /// <summary>Whether the level is over: the song is not started again.</summary>
        public bool Stopped { get; set; }

        /// <summary>How many times the song has started again, for tests.</summary>
        internal int Restarts { get; private set; }

        /// <summary>The hitsounds reached so far, for tests.</summary>
        internal int HitsoundsReached => hitsounds?.Reached ?? 0;

        private HitsoundSchedule? hitsounds;

        protected override void LoadComplete()
        {
            base.LoadComplete();

            // With Doom's music the song is silent, and so are its hitsounds.
            bool songAudible = config?.Get<DoosuMusic>(DoosuRulesetSetting.Music) != DoosuMusic.DoomMusic;

            if (songAudible && (config?.Get<bool>(DoosuRulesetSetting.Hitsounds) ?? true))
                hitsounds = new HitsoundSchedule(beatmap.Value.Beatmap);
        }

        protected override void Update()
        {
            base.Update();

            // The gameplay clock follows the song (going back with it when it starts again).
            hitsounds?.PlayUpTo(Clock.CurrentTime, info => skin?.GetSample(info));

            if (Stopped || clockContainer == null || gameplayClock?.IsPaused.Value == true || !beatmap.Value.Track.HasCompleted)
                return;

            Logger.Log("doosu: the song ended, starting it again");
            Restarts++;
            clockContainer.Seek(0);
        }
    }
}
