// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using System.Linq;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Scoring;
using osu.Game.Scoring;

namespace osu.Game.Rulesets.Doosu.Scoring
{
    /// <summary>
    /// The score is Doom's tally (<see cref="DoomTally"/>): kills, items and secrets, live while playing and kept in the
    /// score when the level is finished. The one judgement of the map (reaching the exit) does not count.
    /// </summary>
    public partial class DoosuScoreProcessor : ScoreProcessor
    {
        public DoomTally? Tally { get; private set; }

        /// <summary>The skill the map's star rating picks, against which Difficulty Adjust's skill costs score.</summary>
        private int? naturalSkill;

        public DoosuScoreProcessor(Ruleset ruleset)
            : base(ruleset)
        {
            // osu! works the accuracy out again from the judgements after each one (reaching the exit): the tally's is put back.
            NewJudgement += _ => show();
            JudgementReverted += _ => show();
        }

        public override void ApplyBeatmap(IBeatmap beatmap)
        {
            base.ApplyBeatmap(beatmap);
            naturalSkill = DoomSkill.ForStars(beatmap.BeatmapInfo.StarRating);
        }

        /// <summary>Called by the Doom screen as the level goes on.</summary>
        public void SetTally(DoomTally tally)
        {
            if (Tally == tally)
                return;

            Tally = tally;
            show();
        }

        private void show()
        {
            if (Tally is not DoomTally tally)
                return;

            Accuracy.Value = tally.Accuracy;
            TotalScoreWithoutMods.Value = tally.TotalScore;
            TotalScore.Value = tally.TotalScoreWith(modMultiplier);
        }

        protected override double ComputeTotalScore(double comboProgress, double accuracyProgress, double bonusPortion) => Tally?.TotalScoreWith(modMultiplier) ?? 0;

        private double modMultiplier => Mods.Value.Aggregate(skillMultiplier, (m, mod) => m * mod.ScoreMultiplier);

        private double skillMultiplier => Tally is DoomTally tally && naturalSkill is int natural ? DoomSkill.ScoreMultiplier(tally.Skill, natural) : 1;

        public override ScoreRank RankFromScore(double accuracy, IReadOnlyDictionary<HitResult, int> results) => DoomTally.RankFor(Tally?.Accuracy ?? accuracy);

        public override double AccuracyCutoffFromRank(ScoreRank rank) => DoomTally.AccuracyFor(rank);

        public override void PopulateScore(ScoreInfo score)
        {
            base.PopulateScore(score);
            Tally?.WriteTo(score, skillMultiplier);
        }
    }
}
