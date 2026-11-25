// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Collections.Generic;
using ManagedDoom;
using ManagedDoom.UserInput;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Turns the osu! actions being held into Doom's per-tic commands, the way ManagedDoom's own keyboard input does.
    /// </summary>
    public class DoomInput : IUserInput
    {
        private readonly HashSet<DoosuAction> held = new HashSet<DoosuAction>();

        private int turnHeld;

        public void Press(DoosuAction action) => held.Add(action);

        public void Release(DoosuAction action) => held.Remove(action);

        public void BuildTicCmd(TicCmd cmd)
        {
            cmd.Clear();

            bool turnLeft = held.Contains(DoosuAction.TurnLeft);
            bool turnRight = held.Contains(DoosuAction.TurnRight);

            // Always run; holding Walk slows down.
            int speed = held.Contains(DoosuAction.Walk) ? 0 : 1;
            int forward = 0;
            int side = 0;

            turnHeld = turnLeft || turnRight ? turnHeld + 1 : 0;
            int turnSpeed = turnHeld < PlayerBehavior.SlowTurnTics ? 2 : speed;

            if (held.Contains(DoosuAction.Strafe))
            {
                if (turnRight) side += PlayerBehavior.SideMove[speed];
                if (turnLeft) side -= PlayerBehavior.SideMove[speed];
            }
            else
            {
                if (turnRight) cmd.AngleTurn -= (short)PlayerBehavior.AngleTurn[turnSpeed];
                if (turnLeft) cmd.AngleTurn += (short)PlayerBehavior.AngleTurn[turnSpeed];
            }

            if (held.Contains(DoosuAction.Forward)) forward += PlayerBehavior.ForwardMove[speed];
            if (held.Contains(DoosuAction.Backward)) forward -= PlayerBehavior.ForwardMove[speed];
            if (held.Contains(DoosuAction.StrafeLeft)) side -= PlayerBehavior.SideMove[speed];
            if (held.Contains(DoosuAction.StrafeRight)) side += PlayerBehavior.SideMove[speed];

            if (held.Contains(DoosuAction.Fire)) cmd.Buttons |= TicCmdButtons.Attack;
            if (held.Contains(DoosuAction.Use)) cmd.Buttons |= TicCmdButtons.Use;

            for (int i = 0; i < 7; i++)
            {
                if (!held.Contains(DoosuAction.Weapon1 + i))
                    continue;

                cmd.Buttons |= TicCmdButtons.Change;
                cmd.Buttons |= (byte)(i << TicCmdButtons.WeaponShift);
                break;
            }

            cmd.ForwardMove += (sbyte)forward;
            cmd.SideMove += (sbyte)side;
        }

        public void Reset()
        {
            held.Clear();
            turnHeld = 0;
        }

        // The mouse is osu!'s: Doom never grabs it.
        public void GrabMouse()
        {
        }

        public void ReleaseMouse()
        {
        }

        public int MaxMouseSensitivity => 15;

        public int MouseSensitivity { get; set; } = 3;
    }
}
