// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Game.Beatmaps;
using osu.Game.Configuration;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Beatmaps;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Localisation;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.Doosu.Scoring;
using osu.Game.Rulesets.Doosu.Skinning;
using osu.Game.Rulesets.Doosu.UI;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.UI;
using osu.Game.Scoring;
using osu.Game.Skinning;
using osu.Game.Screens.Ranking.Statistics;
using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Doosu
{
    public class DoosuRuleset : Ruleset
    {
        public const string SHORT_NAME = "doosu";

        /// <summary>Where "Learn more" leads.</summary>
        public const string PROJECT_URL = "https://github.com/egehankara/doosu";

        /// <summary>doosu!'s version, such as "1.2.0" (the csproj's Version).</summary>
        public static readonly string VERSION = typeof(DoosuRuleset).Assembly.GetName().Version!.ToString(3);

        public override string Description => "doosu!";

        // osu! stores settings, key bindings and scores under this name: never change it.
        public override string ShortName => SHORT_NAME;

        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod>? mods = null) =>
            new DrawableDoosuRuleset(this, beatmap, mods);

        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) => new DoosuBeatmapConverter(beatmap, this);

        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) =>
            new DoosuDifficultyCalculator(RulesetInfo, beatmap);

        // Health is the Doom player's health, not something judgements change.
        public override HealthProcessor CreateHealthProcessor(double drainStartTime) => new DoosuHealthProcessor();

        public override IEnumerable<Mod> GetModsFor(ModType type) => type switch
        {
            ModType.DifficultyIncrease => DoosuMods.DIFFICULTY_INCREASE,
            ModType.DifficultyReduction => DoosuMods.DIFFICULTY_REDUCTION,
            ModType.Conversion => DoosuMods.CONVERSION,
            ModType.Fun => DoosuMods.FUN,
            _ => Array.Empty<Mod>(),
        };

        public override ScoreProcessor CreateScoreProcessor() => new DoosuScoreProcessor(this);

        // Kills, items and secrets: Doom's tally, which takes the place of osu!'s hit results (see DoomTally).
        public override IEnumerable<HitResult> GetValidHitResults() => DoomTally.SHOWN_RESULTS;

        public override LocalisableString GetDisplayNameForHitResult(HitResult result)
        {
            if (result == DoomTally.KillsResult)
                return DoosuStrings.Kills;

            if (result == DoomTally.ItemsResult)
                return DoosuStrings.Items;

            if (result == DoomTally.SecretsResult)
                return DoosuStrings.Secrets;

            return base.GetDisplayNameForHitResult(result);
        }

        // In song select's beatmap details: the Doom skill the map plays on (its star rating is the skill's number). osu! shows
        // the value as a number and bar only, so the skill's name is the label (short, as the details are narrow: what it is
        // shows on hover).
        public override IEnumerable<RulesetBeatmapAttribute> GetBeatmapAttributesForDisplay(IBeatmapInfo beatmapInfo, IReadOnlyCollection<Mod> mods)
        {
            int skill = DoosuModOptions.From(mods).Skill ?? DoomSkill.ForStars(beatmapInfo.StarRating);

            yield return new RulesetBeatmapAttribute(DoomSkill.Name(skill), "DS", skill, skill, DoomSkill.MAX)
            {
                Description = DoosuStrings.DoomSkillDescription,
            };

            // The level the chosen save slot plays next: the same for every map, as a map plays the slot's next level.
            if (DoosuGameState.NextLevel() is string level)
            {
                bool isDoom2 = level.StartsWith("MAP", StringComparison.Ordinal);
                int map = int.Parse(isDoom2 ? level[3..] : level[(level.IndexOf('M') + 1)..]);

                yield return new RulesetBeatmapAttribute(level, "LV", map, map, isDoom2 ? 32 : 9)
                {
                    Description = DoosuStrings.NextLevelDescription,
                };
            }
        }

        public override StatisticItem[] CreateStatisticsForScore(ScoreInfo score, IBeatmap playableBeatmap) =>
            DoomTally.ReadFrom(score) is DoomTally tally
                ? new[] { new StatisticItem(DoosuStrings.LevelTally, () => DoomTallyStatistics.Create(tally)) }
                : Array.Empty<StatisticItem>();

        // Only gameplay has key bindings: doosu! has no editor, and osu! would list the gameplay ones under Editor too.
        public override ISkin CreateSkinTransformer(ISkin skin, IBeatmap beatmap) => new DoosuSkinTransformer(skin);

        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => variant == 0 ? gameplay_bindings : Array.Empty<KeyBinding>();

        private static readonly KeyBinding[] gameplay_bindings =
        {
            new KeyBinding(InputKey.W, DoosuAction.Forward),
            new KeyBinding(InputKey.Up, DoosuAction.Forward),
            new KeyBinding(InputKey.S, DoosuAction.Backward),
            new KeyBinding(InputKey.Down, DoosuAction.Backward),
            new KeyBinding(InputKey.A, DoosuAction.StrafeLeft),
            new KeyBinding(InputKey.D, DoosuAction.StrafeRight),
            new KeyBinding(InputKey.Left, DoosuAction.TurnLeft),
            new KeyBinding(InputKey.Right, DoosuAction.TurnRight),
            new KeyBinding(InputKey.Control, DoosuAction.Fire),
            new KeyBinding(InputKey.MouseLeft, DoosuAction.Fire),
            new KeyBinding(InputKey.E, DoosuAction.Use),
            new KeyBinding(InputKey.Space, DoosuAction.Use),
            new KeyBinding(InputKey.Shift, DoosuAction.Walk),
            new KeyBinding(InputKey.Alt, DoosuAction.Strafe),
            new KeyBinding(InputKey.Number1, DoosuAction.Weapon1),
            new KeyBinding(InputKey.Number2, DoosuAction.Weapon2),
            new KeyBinding(InputKey.Number3, DoosuAction.Weapon3),
            new KeyBinding(InputKey.Number4, DoosuAction.Weapon4),
            new KeyBinding(InputKey.Number5, DoosuAction.Weapon5),
            new KeyBinding(InputKey.Number6, DoosuAction.Weapon6),
            new KeyBinding(InputKey.Number7, DoosuAction.Weapon7),
            new KeyBinding(InputKey.Tab, DoosuAction.Automap),
            new KeyBinding(InputKey.MouseWheelDown, DoosuAction.NextWeapon),
            new KeyBinding(InputKey.MouseWheelUp, DoosuAction.PreviousWeapon),
        };

        public override IRulesetConfigManager CreateConfig(SettingsStore? settings) => new DoosuRulesetConfigManager(settings, RulesetInfo);

        public override RulesetSettingsSubsection CreateSettings() => new DoosuSettingsSubsection(this);

        public override Drawable CreateIcon() => new DoosuIcon();

        // Leave this line intact. It will bake the correct version into the ruleset on each build/release.
        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;
    }
}
