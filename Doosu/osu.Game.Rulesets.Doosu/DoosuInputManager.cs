// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.ComponentModel;
using osu.Framework.Input.Bindings;
using osu.Game.Rulesets.UI;

namespace osu.Game.Rulesets.Doosu
{
    public partial class DoosuInputManager : RulesetInputManager<DoosuAction>
    {
        public DoosuInputManager(RulesetInfo ruleset)
            : base(ruleset, 0, SimultaneousBindingMode.Unique)
        {
        }
    }

    public enum DoosuAction
    {
        // osu! stores key bindings by these numbers. Never renumber existing members: add new ones at the end.

        [Description("Move forward")]
        Forward = 0,

        [Description("Move backward")]
        Backward = 1,

        [Description("Strafe left")]
        StrafeLeft = 2,

        [Description("Strafe right")]
        StrafeRight = 3,

        [Description("Turn left")]
        TurnLeft = 4,

        [Description("Turn right")]
        TurnRight = 5,

        [Description("Fire")]
        Fire = 6,

        [Description("Use / open")]
        Use = 7,

        // Doosu always runs, as most players set Doom up, so the held key walks instead.
        [Description("Walk (hold)")]
        Walk = 8,

        [Description("Strafe (hold, turns strafe)")]
        Strafe = 9,

        [Description("Weapon 1")]
        Weapon1 = 10,

        [Description("Weapon 2")]
        Weapon2 = 11,

        [Description("Weapon 3")]
        Weapon3 = 12,

        [Description("Weapon 4")]
        Weapon4 = 13,

        [Description("Weapon 5")]
        Weapon5 = 14,

        [Description("Weapon 6")]
        Weapon6 = 15,

        [Description("Weapon 7")]
        Weapon7 = 16,

        [Description("Automap")]
        Automap = 17,
    }
}
