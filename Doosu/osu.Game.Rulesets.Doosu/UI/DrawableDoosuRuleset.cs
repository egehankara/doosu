// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Allocation;
using osu.Framework.Audio.Track;
using osu.Framework.Input;
using osu.Framework.Timing;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.ControlPoints;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.Doosu.Objects;
using osu.Game.Rulesets.Doosu.Objects.Drawables;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Doosu.UI
{
    public partial class DrawableDoosuRuleset : DrawableRuleset<DoomRun>
    {
        public DrawableDoosuRuleset(DoosuRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod>? mods = null)
            : base(ruleset, beatmap, mods)
        {
        }

        protected override Playfield CreatePlayfield() => new DoosuPlayfield(DoosuModOptions.From(Mods));

        protected override PassThroughInputManager CreateInputManager() => new DoosuInputManager(Ruleset.RulesetInfo);

        public override DrawableHitObject<DoomRun> CreateDrawableRepresentation(DoomRun h) => new DrawableDoomRun(h);

        protected override IReadOnlyDependencyContainer CreateChildDependencies(IReadOnlyDependencyContainer parent)
        {
            var dependencies = new DependencyContainer(base.CreateChildDependencies(parent));

            if (parent.Get<IBeatSyncProvider>() is IBeatSyncProvider beatSync)
                dependencies.CacheAs<IBeatSyncProvider>(new SongBeatSync(beatSync, () => (Playfield as DoosuPlayfield)?.Songs.RepeatTrack));

            return dependencies;
        }

        /// <summary>
        /// Nightcore's beat follows osu!'s track, which stops when the song ends: from then on it follows the song played
        /// again (see <see cref="SongPlayer"/>).
        /// </summary>
        private class SongBeatSync : IBeatSyncProvider
        {
            private readonly IBeatSyncProvider osuTrack;
            private readonly Func<Track?> repeat;

            public SongBeatSync(IBeatSyncProvider osuTrack, Func<Track?> repeat)
            {
                this.osuTrack = osuTrack;
                this.repeat = repeat;
            }

            public ControlPointInfo? ControlPoints => osuTrack.ControlPoints;

            public IClock Clock => repeat() ?? osuTrack.Clock;

            public ChannelAmplitudes CurrentAmplitudes => osuTrack.CurrentAmplitudes;
        }
    }
}
