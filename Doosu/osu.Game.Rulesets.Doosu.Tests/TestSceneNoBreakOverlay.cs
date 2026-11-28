// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Reflection;
using System.Linq;
using NUnit.Framework;
using osu.Framework.Testing;
using osu.Game.Screens.Play.HUD;
using osu.Framework.Bindables;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Objects;
using osu.Game.Screens.Play;
using osu.Game.Tests.Visual;
using osu.Game.Utils;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>
    /// A beatmap with breaks: osu!'s break overlay (arrows, countdown, progress) never shows over Doom. osu! takes the breaks
    /// from the beatmap as it was, not as converted.
    /// </summary>
    public partial class TestSceneNoBreakOverlay : PlayerTestScene
    {
        protected override Ruleset CreatePlayerRuleset() => new DoosuRuleset();

        protected override IBeatmap CreateBeatmap(RulesetInfo ruleset)
        {
            var beatmap = new Beatmap
            {
                BeatmapInfo = { Ruleset = new RulesetInfo { OnlineID = 0 } },
                HitObjects =
                {
                    new HitObject { StartTime = 745 },
                    new HitObject { StartTime = 11000 },
                    new HitObject { StartTime = 15000 },
                    new HitObject { StartTime = 40000 },
                },
            };
            beatmap.Breaks.Add(new osu.Game.Beatmaps.Timing.BreakPeriod(12021, 14134));
            return beatmap;
        }

        [Test]
        public void TestNoBreak()
        {
            AddUntilStep("song playing", () => Player.GameplayClockContainer.CurrentTime > 500);
            AddStep("seek into the break", () => Player.GameplayClockContainer.Seek(12500));
            AddWaitStep("wait", 5);
            AddAssert("no break shown", () => currentBreak, () => Is.Null);
        }

        [Test]
        public void TestNoHealthBar()
        {
            AddUntilStep("song playing", () => Player.GameplayClockContainer.CurrentTime > 500);
            AddUntilStep("osu!'s health bar exists", () => Player.ChildrenOfType<HealthDisplay>().Any());
            AddUntilStep("but is hidden", () => Player.ChildrenOfType<HealthDisplay>().All(h => !h.IsPresent));
        }

        [Test]
        public void TestNoSongProgress()
        {
            AddUntilStep("song playing", () => Player.GameplayClockContainer.CurrentTime > 500);
            AddUntilStep("osu!'s song progress exists", () => Player.ChildrenOfType<SongProgress>().Any());
            AddUntilStep("but cannot be seen", () => Player.ChildrenOfType<SongProgress>().All(p => !p.IsPresent || p.DrawColourInfo.Colour.MaxAlpha == 0));
        }

        /// <summary>The break osu!'s break overlay is showing, if any.</summary>
        private Period? currentBreak
        {
            get
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                object tracker = typeof(Player).GetField("breakTracker", flags)!.GetValue(Player)!;
                return ((Bindable<Period?>)tracker.GetType().GetField("CurrentPeriod", flags)!.GetValue(tracker)!).Value;
            }
        }
    }
}
