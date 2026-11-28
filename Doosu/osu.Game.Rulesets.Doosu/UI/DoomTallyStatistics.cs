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
            item(DoosuStrings.Kills, part(tally.Kills, tally.TotalKills, tally.KillsPart)),
            item(DoosuStrings.Items, part(tally.Items, tally.TotalItems, tally.ItemsPart)),
            item(DoosuStrings.Secrets, part(tally.Secrets, tally.TotalSecrets, tally.SecretsPart)),
        })
        {
            RelativeSizeAxes = Axes.X,
        };

        private static SimpleStatisticItem item(LocalisableString name, string value) => new SimpleStatisticItem<string>(name) { Value = value };

        private static string part(int count, int total, double part) => $"{count} / {total}  ({part:0%})";

        /// <summary>As Doom shows it: minutes and seconds.</summary>
        private static string time(double seconds)
        {
            var span = TimeSpan.FromSeconds(Math.Floor(seconds));
            return span.TotalHours >= 1 ? span.ToString(@"h\:mm\:ss") : span.ToString(@"m\:ss");
        }
    }
}
