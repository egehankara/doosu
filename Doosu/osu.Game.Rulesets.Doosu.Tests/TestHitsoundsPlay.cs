// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Configuration;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestHitsoundsPlay
    {
        [TestCase(true)]
        [TestCase(false)]
        public void TestNoHitsoundsWithDoomMusicAndTheChoiceIsKept(bool chosen)
        {
            var config = new DoosuRulesetConfigManager(null, new DoosuRuleset().RulesetInfo);
            config.SetValue(DoosuRulesetSetting.Hitsounds, chosen);
            Assert.That(config.HitsoundsPlay, Is.EqualTo(chosen));

            config.SetValue(DoosuRulesetSetting.Music, DoosuMusic.DoomMusic);
            Assert.That(config.HitsoundsPlay, Is.False);
            Assert.That(config.Get<bool>(DoosuRulesetSetting.Hitsounds), Is.EqualTo(chosen));

            config.SetValue(DoosuRulesetSetting.Music, DoosuMusic.BeatmapSong);
            Assert.That(config.HitsoundsPlay, Is.EqualTo(chosen));
        }
    }
}
