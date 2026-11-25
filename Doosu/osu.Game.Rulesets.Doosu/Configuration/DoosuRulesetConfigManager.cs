// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.ComponentModel;
using osu.Game.Configuration;
using osu.Game.Rulesets.Configuration;

namespace osu.Game.Rulesets.Doosu.Configuration
{
    public enum DoosuRulesetSetting
    {
        MouseSensitivity,
        Music,
    }

    public enum DoosuMusic
    {
        [Description("The beatmap's song")]
        BeatmapSong,

        [Description("Doom's music")]
        DoomMusic,
    }

    public class DoosuRulesetConfigManager : RulesetConfigManager<DoosuRulesetSetting>
    {
        public DoosuRulesetConfigManager(SettingsStore? store, RulesetInfo ruleset, int? variant = null)
            : base(store!, ruleset, variant)
        {
        }

        protected override void InitialiseDefaults()
        {
            base.InitialiseDefaults();

            // 1 is Doom's own default, which is far too fast for an osu! player's mouse settings.
            SetDefault(DoosuRulesetSetting.MouseSensitivity, 0.3, 0.05, 2, 0.05);
            SetDefault(DoosuRulesetSetting.Music, DoosuMusic.BeatmapSong);
        }
    }
}
