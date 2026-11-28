// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Objects;
using osu.Game.Tests.Visual;
using osuTK.Input;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>A song with a long intro: osu! offers no skip to its first note, as Doom plays from the start.</summary>
    public partial class TestSceneNoSkip : PlayerTestScene
    {
        protected override Ruleset CreatePlayerRuleset() => new DoosuRuleset();

        protected override IBeatmap CreateBeatmap(RulesetInfo ruleset) => new Beatmap
        {
            BeatmapInfo = { Ruleset = ruleset },
            HitObjects = { new HitObject { StartTime = 30000 } },
        };

        [Test]
        public void TestSpaceDoesNotSkip()
        {
            AddUntilStep("song playing", () => Player.GameplayClockContainer.CurrentTime > 500);
            AddStep("press Space", () => InputManager.Key(Key.Space));
            AddWaitStep("wait", 5);
            AddAssert("not skipped to the first note", () => Player.GameplayClockContainer.CurrentTime, () => Is.LessThan(10000));
        }
    }
}
