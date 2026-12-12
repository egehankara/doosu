// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Doom's five skills, 1 to 5 as Doom's -skill numbers them. The beatmap's star rating picks one, along osu!'s own
    /// difficulty names: Easy, Normal and Hard are the first three, Insane and Expert are Ultra-Violence, and only Expert+
    /// is Nightmare. In doosu! a map's star rating is its skill.
    /// </summary>
    public static class DoomSkill
    {
        public const int MIN = 1;

        public const int MAX = 5;

        /// <summary>For a beatmap without a star rating yet (being imported): Doom's default, Hurt Me Plenty.</summary>
        public const int DEFAULT = 3;

        /// <summary>The skill for a beatmap's star rating (in its own ruleset).</summary>
        public static int ForStars(double stars) => stars switch
        {
            < 0 or double.NaN => DEFAULT,
            < 2 => 1,
            < 2.7 => 2,
            < 4 => 3,
            < 6.5 => 4,
            _ => 5,
        };

        /// <summary>
        /// Difficulty Adjust's cost: each skill below the map's own (<paramref name="naturalSkill"/>) is ×0.8 score, the
        /// same or above ×1. A tally without a skill (below <see cref="MIN"/>) is ×1.
        /// </summary>
        public static double ScoreMultiplier(int skill, int naturalSkill) => skill < MIN ? 1 : Math.Pow(0.8, Math.Max(0, naturalSkill - skill));

        /// <summary>The skill's name as Doom's menu has it, kept in English everywhere.</summary>
        public static string Name(int skill) => skill switch
        {
            1 => "I'm Too Young to Die",
            2 => "Hey, Not Too Rough",
            3 => "Hurt Me Plenty",
            4 => "Ultra-Violence",
            5 => "Nightmare!",
            _ => "-",
        };
    }
}
