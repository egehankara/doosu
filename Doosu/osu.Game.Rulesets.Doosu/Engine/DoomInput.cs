// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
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

        /// <summary>
        /// Mouse speed: 1 is Doom's default, 32 angle units (about 0.18 degrees) of turning per pixel.
        /// </summary>
        public double Sensitivity { get; set; } = 1;

        /// <summary>Mirror mod: left and right swap.</summary>
        public bool Mirror { get; set; }

        /// <summary>Moonwalk mod: forward and backward swap.</summary>
        public bool Moonwalk { get; set; }

        /// <summary>Drunk mod: the view sways on its own.</summary>
        public bool Drunk { get; set; }

        /// <summary>Turbo mod: the player runs twice as fast.</summary>
        public bool Turbo { get; set; }

        /// <summary>Turbo's running speed, 2 (twice as fast) unless the mod's setting says otherwise.</summary>
        public double TurboSpeed { get; set; } = 2;

        /// <summary>Drunk's sway: how far and how fast, 1 as it always was.</summary>
        public double DrunkStrength { get; set; } = 1;

        public double DrunkSpeed { get; set; } = 1;

        private int drunkTic;

        /// <summary>Horizontal mouse movement in pixels not yet turned into a tic command.</summary>
        private float mouseX;

        public void Press(DoosuAction action) => held.Add(action);

        /// <summary>Adds horizontal mouse movement, in screen pixels (positive is right).</summary>
        public void AddMouseMovement(float x) => mouseX += x;

        public void Release(DoosuAction action) => held.Remove(action);

        /// <summary>Lets go of every key and the mouse, as if the player let go of everything.</summary>
        public void ReleaseAll()
        {
            held.Clear();
            mouseX = 0;
        }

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

            // As ManagedDoom does it: turn with the mouse, or strafe while Strafe is held. Whatever is under one
            // step is kept for the next tic, so slow movements are not lost.
            float stepsPerPixel = 4 * (float)Sensitivity;
            int mx = (int)(stepsPerPixel * mouseX);
            mouseX -= mx / stepsPerPixel;

            if (held.Contains(DoosuAction.Strafe))
                side += mx * 2;
            else
                cmd.AngleTurn = (short)Math.Clamp(cmd.AngleTurn - mx * 0x8, short.MinValue, short.MaxValue);

            if (Mirror)
            {
                side = -side;
                cmd.AngleTurn = (short)Math.Clamp(-cmd.AngleTurn, short.MinValue, short.MaxValue);
            }

            if (Moonwalk)
                forward = -forward;

            // About one sway every four seconds (Doom runs at 35 tics a second).
            if (Drunk)
                cmd.AngleTurn = (short)Math.Clamp(cmd.AngleTurn + Math.Sin(++drunkTic * 2 * Math.PI * DrunkSpeed / 140) * 160 * DrunkStrength, short.MinValue, short.MaxValue);

            int maxMove = PlayerBehavior.MaxMove;

            if (Turbo)
            {
                forward = (int)(forward * TurboSpeed);
                side = (int)(side * TurboSpeed);
                maxMove = (int)(maxMove * TurboSpeed);
            }

            forward = Math.Clamp(forward, -maxMove, maxMove);
            side = Math.Clamp(side, -maxMove, maxMove);

            cmd.ForwardMove += (sbyte)forward;
            cmd.SideMove += (sbyte)side;
        }

        // Doom calls this at the start of every level. Keys still held stay held: osu! tells when they are let go.
        public void Reset()
        {
            turnHeld = 0;
            mouseX = 0;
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
