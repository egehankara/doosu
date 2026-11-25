// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Game.Graphics.UserInterfaceV2;
using osu.Game.Overlays.Settings;

namespace osu.Game.Rulesets.Doosu.Configuration
{
    /// <summary>The "doosu!" section under Settings > Ruleset.</summary>
    public partial class DoosuSettingsSubsection : RulesetSettingsSubsection
    {
        public DoosuSettingsSubsection(DoosuRuleset ruleset)
            : base(ruleset)
        {
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            var config = (DoosuRulesetConfigManager)Config;

            Children = new Drawable[]
            {
                new SettingsItemV2(new FormEnumDropdown<DoosuMusic>
                {
                    Caption = "Music",
                    HintText = "The beatmap's song, or Doom's own music with the song silent (the map still lasts as long as the song).",
                    Current = config.GetBindable<DoosuMusic>(DoosuRulesetSetting.Music),
                }),
                new SettingsItemV2(new FormSliderBar<double>
                {
                    Caption = "Mouse sensitivity",
                    HintText = "How fast the mouse turns in Doom. 1 is Doom's own speed.",
                    Current = config.GetBindable<double>(DoosuRulesetSetting.MouseSensitivity),
                    KeyboardStep = 0.05f,
                }),
            };
        }
    }
}
