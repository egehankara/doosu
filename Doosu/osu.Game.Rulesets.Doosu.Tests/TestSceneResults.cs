// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Screens;
using osu.Framework.Testing;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Scoring;
using osu.Game.Screens.Ranking;
using osu.Game.Screens.Ranking.Statistics;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>osu!'s results screen with a doosu! score: Doom's tally in place of hit results.</summary>
    public partial class TestSceneResults : ScreenTestScene
    {
        [Test]
        public void TestTally()
        {
            ResultsScreen screen = null!;

            AddStep("show results", () =>
            {
                var tally = new DoomTally(1, 3, false, 34, 40, 21, 30, 2, 3, 35 * 145);
                var score = new ScoreInfo
                {
                    Ruleset = new DoosuRuleset().RulesetInfo,
                    BeatmapInfo = new BeatmapInfo(),
                    User = new Online.API.Requests.Responses.APIUser { Username = "doomguy" },
                    Date = DateTimeOffset.Now,
                };
                tally.WriteTo(score);
                LoadScreen(screen = new SoloResultsScreen(score));
            });
            AddUntilStep("shown", () => screen.IsCurrentScreen() && screen.ChildrenOfType<ScorePanel>().Any());
            AddStep("open the statistics", () => screen.ChildrenOfType<ScorePanel>().First().TriggerClick());
            AddUntilStep("the level tally", () => screen.ChildrenOfType<SimpleStatisticTable>().Any());
        }
    }
}
