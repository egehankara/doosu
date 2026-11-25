// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using ManagedDoom;
using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestDoomInput
    {
        [Test]
        public void TestMouseTurnsRightAndLeft()
        {
            var input = new DoomInput();
            var cmd = new TicCmd();

            input.AddMouseMovement(10);
            input.BuildTicCmd(cmd);
            Assert.That(cmd.AngleTurn, Is.EqualTo(-320), "Moving right turns right (negative angle), 32 units a pixel.");

            input.AddMouseMovement(-10);
            input.BuildTicCmd(cmd);
            Assert.That(cmd.AngleTurn, Is.EqualTo(320));

            input.BuildTicCmd(cmd);
            Assert.That(cmd.AngleTurn, Is.EqualTo(0), "Movement is used up once turned.");
        }

        [Test]
        public void TestSensitivityScalesTurning()
        {
            var input = new DoomInput { Sensitivity = 0.5 };
            var cmd = new TicCmd();

            input.AddMouseMovement(10);
            input.BuildTicCmd(cmd);

            Assert.That(cmd.AngleTurn, Is.EqualTo(-160));
        }

        [Test]
        public void TestSlowMovementIsNotLost()
        {
            var input = new DoomInput();
            var cmd = new TicCmd();

            // A quarter pixel is under one turning step; four of them make one pixel.
            int total = 0;

            for (int i = 0; i < 4; i++)
            {
                input.AddMouseMovement(0.25f);
                input.BuildTicCmd(cmd);
                total += cmd.AngleTurn;
            }

            Assert.That(total, Is.EqualTo(-32));
        }

        [Test]
        public void TestMouseStrafesWhileStrafeHeld()
        {
            var input = new DoomInput();
            var cmd = new TicCmd();

            input.Press(DoosuAction.Strafe);
            input.AddMouseMovement(2);
            input.BuildTicCmd(cmd);

            Assert.That(cmd.AngleTurn, Is.EqualTo(0));
            Assert.That(cmd.SideMove, Is.EqualTo(16));
        }

        [Test]
        public void TestHugeFlickDoesNotOverflow()
        {
            var input = new DoomInput();
            var cmd = new TicCmd();

            input.AddMouseMovement(100000);
            input.BuildTicCmd(cmd);

            Assert.That(cmd.AngleTurn, Is.EqualTo(short.MinValue));
        }
    }
}
