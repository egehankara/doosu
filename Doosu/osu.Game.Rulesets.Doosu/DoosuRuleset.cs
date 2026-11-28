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
using osu.Game.Rulesets.Doosu.Scoring;
using osu.Game.Rulesets.Doosu.UI;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Doosu
{
    public class DoosuRuleset : Ruleset
    {
        public const string SHORT_NAME = "doosu";

        /// <summary>Where "Learn more" leads.</summary>
        public const string PROJECT_URL = "https://github.com/egehankara/doosu";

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

        public override IEnumerable<Mod> GetModsFor(ModType type) => Array.Empty<Mod>();

        public override IEnumerable<HitResult> GetValidHitResults() => new[] { HitResult.Great };

        // Only gameplay has key bindings: doosu! has no editor, and osu! would list the gameplay ones under Editor too.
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
        };

        public override IRulesetConfigManager CreateConfig(SettingsStore? settings) => new DoosuRulesetConfigManager(settings, RulesetInfo);

        public override RulesetSettingsSubsection CreateSettings() => new DoosuSettingsSubsection(this);

        public override Drawable CreateIcon() => new DoosuIcon();

        // Leave this line intact. It will bake the correct version into the ruleset on each build/release.
        public override string RulesetAPIVersionSupported => CURRENT_RULESET_API_VERSION;
    }
}
