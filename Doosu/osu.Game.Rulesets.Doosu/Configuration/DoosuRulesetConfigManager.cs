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

        /// <summary>Doom's screen size (its - and + keys): 0 to 7 a smaller view with a border, 8 the whole screen with the status bar, 9 without it.</summary>
        ViewSize,

        /// <summary>Doom's gamma correction (its F11 key): 0 (none) to 10 (brightest).</summary>
        Brightness,

        /// <summary>The shape Doom's picture is shown in.</summary>
        AspectRatio,

        /// <summary>Whether to ask GitHub, once per run of osu!, if a newer doosu! is out.</summary>
        CheckForUpdates,
    }

    public enum DoosuAspectRatio
    {
        /// <summary>Stretched over the whole screen.</summary>
        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.AspectFill))]
        Fill,

        /// <summary>4:3, as Doom looked on the monitors of its time (its pixels were taller than wide).</summary>
        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.AspectClassic))]
        Classic,

        /// <summary>16:10, Doom's 320×200 with square pixels.</summary>
        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.AspectSquarePixels))]
        SquarePixels,

        /// <summary>16:9, as most wide screens are: Doom's picture a little wider than drawn.</summary>
        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.AspectWide))]
        Wide,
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

            // Doom's own defaults (managed-doom's): a slightly smaller view, and its second gamma level.
            SetDefault(DoosuRulesetSetting.ViewSize, 7, 0, 9);
            SetDefault(DoosuRulesetSetting.Brightness, 2, 0, 10);
            SetDefault(DoosuRulesetSetting.AspectRatio, DoosuAspectRatio.Fill);
            SetDefault(DoosuRulesetSetting.CheckForUpdates, true);
        }

        /// <summary>
        /// Whether the song's hitsounds play: only with the song as the music. The Hitsounds setting keeps the player's
        /// choice either way, for when the song is the music again.
        /// </summary>
        public bool HitsoundsPlay => Get<bool>(DoosuRulesetSetting.Hitsounds) && Get<DoosuMusic>(DoosuRulesetSetting.Music) == DoosuMusic.BeatmapSong;
    }
}
