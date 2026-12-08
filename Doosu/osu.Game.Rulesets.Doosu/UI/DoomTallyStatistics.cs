// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Localisation;
using osu.Game.Screens.Ranking.Statistics;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>The second page of the results: Doom's tally screen, as a table.</summary>
    public static class DoomTallyStatistics
    {
        public static Drawable Create(DoomTally tally) => new SimpleStatisticTable(3, new SimpleStatisticItem[]
        {
            item(DoosuStrings.Level, tally.LevelName),
            item(DoosuStrings.Time, time(tally.Seconds) + (tally.UnderPar ? "  ✓" : string.Empty)),
            item(DoosuStrings.Par, tally.ParSeconds is int par ? time(par) : "-"),
            item(DoosuStrings.Kills, part(tally.Kills, tally.TotalKills)),
            item(DoosuStrings.Items, part(tally.Items, tally.TotalItems)),
            item(DoosuStrings.Secrets, part(tally.Secrets, tally.TotalSecrets)),
        })
        {
            RelativeSizeAxes = Axes.X,
        };

        private static SimpleStatisticItem item(LocalisableString name, string value) => new SimpleStatisticItem<string>(name) { Value = value };

        /// <summary>As Doom's tally screen shows it: 110% for more kills than the level counted (monsters that appeared later).</summary>
        private static string part(int count, int total) => $"{count} / {total}  ({(total <= 0 ? 100 : count * 100 / total)}%)";

        /// <summary>As Doom shows it: minutes and seconds.</summary>
        private static string time(double seconds)
        {
            var span = TimeSpan.FromSeconds(Math.Floor(seconds));
            return span.TotalHours >= 1 ? span.ToString(@"h\:mm\:ss") : span.ToString(@"m\:ss");
        }
    }
}
