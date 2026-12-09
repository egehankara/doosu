// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using osu.Framework.Input;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.Doosu.Objects;
using osu.Game.Rulesets.Doosu.Objects.Drawables;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Objects.Drawables;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Doosu.UI
{
    public partial class DrawableDoosuRuleset : DrawableRuleset<DoomRun>
    {
        public DrawableDoosuRuleset(DoosuRuleset ruleset, IBeatmap beatmap, IReadOnlyList<Mod>? mods = null)
            : base(ruleset, beatmap, mods)
        {
        }

        protected override Playfield CreatePlayfield() => new DoosuPlayfield(DoosuModOptions.From(Mods));

        protected override PassThroughInputManager CreateInputManager() => new DoosuInputManager(Ruleset.RulesetInfo);

        public override DrawableHitObject<DoomRun> CreateDrawableRepresentation(DoomRun h) => new DrawableDoomRun(h);
    }
}
