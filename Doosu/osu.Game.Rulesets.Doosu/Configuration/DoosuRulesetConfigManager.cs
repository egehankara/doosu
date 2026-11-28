// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;
using osu.Game.Configuration;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Doosu.Localisation;

namespace osu.Game.Rulesets.Doosu.Configuration
{
    public enum DoosuRulesetSetting
    {
        MouseSensitivity,
        Music,
        Hitsounds,

        /// <summary>The save slot (1 to 6) maps start from and save to.</summary>
        SaveSlot,

        /// <summary>The file name of the IWAD to play (such as "doom2.wad"), or empty for the first in order of preference.</summary>
        GameData,
    }

    public enum DoosuMusic
    {
        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.MusicBeatmapSong))]
        BeatmapSong,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.MusicDoom))]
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
            SetDefault(DoosuRulesetSetting.Hitsounds, true);
            SetDefault(DoosuRulesetSetting.SaveSlot, 1, 1, Engine.DoomSave.SLOT_COUNT);
            SetDefault(DoosuRulesetSetting.GameData, string.Empty);
        }
    }
}
