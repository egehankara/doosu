// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using ManagedDoom;
using osu.Game.Rulesets.Scoring;
using osu.Game.Scoring;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// What Doom counts at the end of a level, on its tally screen: kills, items and secrets out of the level's total, and
    /// the time it took, against the level's par time. doosu! shows it as osu!'s score instead.
    /// </summary>
    public readonly record struct DoomTally(int Episode, int Map, bool IsDoom2, int Kills, int TotalKills, int Items, int TotalItems, int Secrets, int TotalSecrets, int Tics, int Skill = 0)
    {
        /// <summary>The level, such as "E1M2" or "MAP02".</summary>
        public string LevelName => IsDoom2 ? $"MAP{Map:00}" : $"E{Episode}M{Map}";

        /// <summary>Where the level's personal bests are kept: each skill has its own.</summary>
        public string BestsKey => $"{LevelName} skill {Skill}";

        public double KillsPart => part(Kills, TotalKills);

        public double ItemsPart => part(Items, TotalItems);

        public double SecretsPart => part(Secrets, TotalSecrets);

        /// <summary>The three parts' average: 100% kills, items and secrets is 1 (SS).</summary>
        public double Accuracy => (KillsPart + ItemsPart + SecretsPart) / 3;

        /// <summary>Up to a million, as osu!'s scores go. The time does not count, as on Doom's tally screen.</summary>
        public long TotalScore => (long)Math.Round(Accuracy * ScoreProcessor.MAX_SCORE);

        /// <summary>The total score with the mods' score multiplier.</summary>
        public long TotalScoreWith(double modMultiplier) => (long)Math.Round(TotalScore * modMultiplier);

        public double Seconds => Tics / 35.0;

        /// <summary>The level's par time in seconds, or null for a level that has none (beyond the original games' levels).</summary>
        public int? ParSeconds
        {
            get
            {
                if (IsDoom2)
                    return Map >= 1 && Map <= DoomInfo.ParTimes.Doom2.Count ? DoomInfo.ParTimes.Doom2[Map - 1] : null;

                return Episode >= 1 && Episode <= DoomInfo.ParTimes.Doom1.Count && Map >= 1 && Map <= DoomInfo.ParTimes.Doom1[Episode - 1].Count
                    ? DoomInfo.ParTimes.Doom1[Episode - 1][Map - 1]
                    : null;
            }
        }

        public bool UnderPar => ParSeconds is int par && Seconds <= par;

        /// <summary>Doom shows 100% for a level with none of something (no secrets, say). More kills than the total (monsters that appeared later) still make 100%.</summary>
        private static double part(int count, int total) => total <= 0 ? 1 : Math.Clamp((double)count / total, 0, 1);

        /// <summary>The tally of the level being played so far.</summary>
        public static DoomTally From(ManagedDoom.Doom doom, bool isDoom2)
        {
            var world = doom.Game.World;
            var player = world.ConsolePlayer;

            return new DoomTally(doom.Options.Episode, doom.Options.Map, isDoom2,
                player.KillCount, world.TotalKills, player.ItemCount, world.TotalItems, player.SecretCount, world.TotalSecrets, world.LevelTime, (int)doom.Options.Skill + 1);
        }

        // osu! keeps a score's numbers as counts of hit results: kills, items and secrets are counted as Great, Ok and Meh
        // (named so by the ruleset), and the level and time go in two results that are never shown or scored.
        private const HitResult kills_result = HitResult.Great;
        private const HitResult items_result = HitResult.Ok;
        private const HitResult secrets_result = HitResult.Meh;
        private const HitResult tics_result = HitResult.IgnoreHit;
        private const HitResult level_result = HitResult.IgnoreMiss;

        // The level result holds the skill too: 30102 is E1M2 on skill 3 (0 for scores from before skills).
        private const int level_skill_factor = 10000;

        /// <summary>The hit results kills, items and secrets are counted as.</summary>
        public static readonly HitResult[] SHOWN_RESULTS = { kills_result, items_result, secrets_result };

        public static HitResult KillsResult => kills_result;

        public static HitResult ItemsResult => items_result;

        public static HitResult SecretsResult => secrets_result;

        /// <summary>Puts the tally in a score, for the results screen and the leaderboard.</summary>
        /// <param name="skillMultiplier">Difficulty Adjust's cost (<see cref="DoomSkill.ScoreMultiplier"/>).</param>
        public void WriteTo(ScoreInfo score, double skillMultiplier = 1)
        {
            score.Statistics = new Dictionary<HitResult, int>
            {
                [kills_result] = Kills,
                [items_result] = Items,
                [secrets_result] = Secrets,
                [tics_result] = Tics,
                [level_result] = Skill * level_skill_factor + (IsDoom2 ? Map : Episode * 100 + Map),
            };
            score.MaximumStatistics = new Dictionary<HitResult, int>
            {
                [kills_result] = TotalKills,
                [items_result] = TotalItems,
                [secrets_result] = TotalSecrets,
            };
            score.Accuracy = Accuracy;
            score.TotalScoreWithoutMods = TotalScore;
            score.TotalScore = TotalScoreWith(score.Mods.Aggregate(skillMultiplier, (m, mod) => m * mod.ScoreMultiplier));
            score.MaxCombo = 0;

            if (score.Rank != ScoreRank.F)
                score.Rank = RankFor(Accuracy);
        }

        /// <summary>The tally kept in a score, or null for a score without one.</summary>
        public static DoomTally? ReadFrom(ScoreInfo score)
        {
            if (!score.Statistics.TryGetValue(level_result, out int level) || level <= 0)
                return null;

            int get(Dictionary<HitResult, int> d, HitResult r) => d.TryGetValue(r, out int v) ? v : 0;

            int skill = level / level_skill_factor;
            level %= level_skill_factor;
            bool isDoom2 = level < 100;

            return new DoomTally(isDoom2 ? 1 : level / 100, isDoom2 ? level : level % 100, isDoom2,
                get(score.Statistics, kills_result), get(score.MaximumStatistics, kills_result),
                get(score.Statistics, items_result), get(score.MaximumStatistics, items_result),
                get(score.Statistics, secrets_result), get(score.MaximumStatistics, secrets_result),
                get(score.Statistics, tics_result), skill);
        }

        /// <summary>osu!'s ranks, from the accuracy: SS for everything, S from 95%, A from 90%, B from 80%, C from 70%.</summary>
        public static ScoreRank RankFor(double accuracy) => accuracy switch
        {
            >= 1 => ScoreRank.X,
            >= 0.95 => ScoreRank.S,
            >= 0.9 => ScoreRank.A,
            >= 0.8 => ScoreRank.B,
            >= 0.7 => ScoreRank.C,
            _ => ScoreRank.D,
        };

        public static double AccuracyFor(ScoreRank rank) => rank switch
        {
            ScoreRank.X or ScoreRank.XH => 1,
            ScoreRank.S or ScoreRank.SH => 0.95,
            ScoreRank.A => 0.9,
            ScoreRank.B => 0.8,
            ScoreRank.C => 0.7,
            _ => 0,
        };
    }
}
