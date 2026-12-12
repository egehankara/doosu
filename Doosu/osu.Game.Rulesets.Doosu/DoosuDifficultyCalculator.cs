// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Difficulty.Preprocessing;
using osu.Game.Rulesets.Difficulty.Skills;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.Mods;

namespace osu.Game.Rulesets.Doosu
{
    /// <summary>
    /// A map's star rating is the Doom skill it plays on (1 to 5, see <see cref="DoomSkill"/>), picked by the beatmap's own
    /// star rating: song select shows, sorts and filters by it.
    /// </summary>
    public class DoosuDifficultyCalculator : DifficultyCalculator
    {
        private readonly IWorkingBeatmap workingBeatmap;

        public DoosuDifficultyCalculator(IRulesetInfo ruleset, IWorkingBeatmap beatmap)
            : base(ruleset, beatmap)
        {
            workingBeatmap = beatmap;
        }

        protected override DifficultyAttributes CreateDifficultyAttributes(IBeatmap beatmap, Mod[] mods, Skill[] skills) =>
            new DifficultyAttributes(mods, DoosuModOptions.From(mods).Skill ?? DoomSkill.ForStars(workingBeatmap.BeatmapInfo.StarRating)) { MaxCombo = beatmap.HitObjects.Count };

        protected override IEnumerable<DifficultyHitObject> CreateDifficultyHitObjects(IBeatmap beatmap, Mod[] mods) =>
            Enumerable.Empty<DifficultyHitObject>();

        protected override Skill[] CreateSkills(IBeatmap beatmap, Mod[] mods) => Array.Empty<Skill>();
    }
}
