// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Globalization;
using osu.Framework.Graphics;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Localisation;
using osu.Game.Screens.Ranking.Statistics;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>The second page of the results: Doom's tally screen, as a table.</summary>
    public static partial class DoomTallyStatistics
    {
        public static Drawable Create(DoomTally tally)
        {
            var items = new List<SimpleStatisticItem>
            {
                item(DoosuStrings.Level, tally.LevelName),
                item(DoosuStrings.DoomSkill, DoomSkill.Name(tally.Skill)),
                item(DoosuStrings.Time, time(tally.Seconds) + (tally.UnderPar ? "  ✓" : string.Empty)),
                item(DoosuStrings.Par, tally.ParSeconds is int par ? time(par) : "-"),
                item(DoosuStrings.Kills, part(tally.Kills, tally.TotalKills)),
                item(DoosuStrings.Items, part(tally.Items, tally.TotalItems)),
                item(DoosuStrings.Secrets, part(tally.Secrets, tally.TotalSecrets)),
            };

            // The level just finished: how it stands against the level's personal bests.
            if (DoomBests.Latest is DoomBestsResult bests && bests.Tally == tally)
            {
                items.Add(item(DoosuStrings.BestAccuracy, best(bests.Previous == null, bests.NewBestAccuracy,
                    percent(Math.Max(tally.Accuracy, bests.Previous?.Accuracy ?? 0)), bests.Previous == null ? null : percent(bests.Previous.Accuracy))));
                items.Add(item(DoosuStrings.BestTime, best(bests.Previous == null, bests.NewBestTime,
                    time(Math.Min(tally.Seconds, bests.Previous?.Seconds ?? double.MaxValue)), bests.Previous == null ? null : time(bests.Previous.Seconds))));
            }

            return new SimpleStatisticTable(3, items.ToArray())
            {
                RelativeSizeAxes = Axes.X,
            };
        }

        private static SimpleStatisticItem item(LocalisableString name, string value) => item(name, (LocalisableString)value);

        private static SimpleStatisticItem item(LocalisableString name, LocalisableString value) => new LocalisedItem(name) { Value = value };

        /// <summary>The best, with "First finish" or "New best! (was …)" when this run set it.</summary>
        private static LocalisableString best(bool first, bool isNew, string value, string? previous)
        {
            if (first)
                return LocalisableString.Interpolate($"{value}  ({DoosuStrings.FirstFinish})");

            return isNew
                ? LocalisableString.Interpolate($"{value}  ★ {DoosuStrings.NewBest} ({DoosuStrings.Was} {previous})")
                : value;
        }

        private static string percent(double accuracy) => accuracy.ToString("0.00%", CultureInfo.InvariantCulture);

        private partial class LocalisedItem : SimpleStatisticItem<LocalisableString>
        {
            public LocalisedItem(LocalisableString name)
                : base(name)
            {
            }

            protected override LocalisableString DisplayValue(LocalisableString value) => value;
        }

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
