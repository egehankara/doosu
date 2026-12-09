// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Input.Bindings;
using osu.Framework.Localisation;
using osu.Game.Rulesets.Doosu.Localisation;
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

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.MoveForward))]
        Forward = 0,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.MoveBackward))]
        Backward = 1,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.StrafeLeft))]
        StrafeLeft = 2,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.StrafeRight))]
        StrafeRight = 3,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.TurnLeft))]
        TurnLeft = 4,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.TurnRight))]
        TurnRight = 5,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Fire))]
        Fire = 6,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Use))]
        Use = 7,

        // Doosu always runs, as most players set Doom up, so the held key walks instead.
        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Walk))]
        Walk = 8,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Strafe))]
        Strafe = 9,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Weapon1))]
        Weapon1 = 10,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Weapon2))]
        Weapon2 = 11,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Weapon3))]
        Weapon3 = 12,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Weapon4))]
        Weapon4 = 13,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Weapon5))]
        Weapon5 = 14,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Weapon6))]
        Weapon6 = 15,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Weapon7))]
        Weapon7 = 16,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.Automap))]
        Automap = 17,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.NextWeapon))]
        NextWeapon = 20,

        [LocalisableDescription(typeof(DoosuStrings), nameof(DoosuStrings.PreviousWeapon))]
        PreviousWeapon = 21,

        // 18 and 19 were quick save and quick load, which are gone: never use them again, as players may still have
        // bindings stored for them.
    }
}
