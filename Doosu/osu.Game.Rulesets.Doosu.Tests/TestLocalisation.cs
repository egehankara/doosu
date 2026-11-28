// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Framework.Extensions;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Localisation;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestLocalisation
    {
        [TestCase("tr")]
        [TestCase("tr-TR")]
        public void TestTurkishForTurkish(string culture) =>
            Assert.That(DoosuStrings.Translate("GotIt", culture), Is.EqualTo("Anladım"));

        [TestCase("en")]
        [TestCase("de")]
        [TestCase("ja")]
        [TestCase("pt-BR")]
        [TestCase("")]
        [TestCase(null)]
        public void TestEnglishForEveryOtherLanguage(string? culture) =>
            Assert.That(DoosuStrings.Translate("GotIt", culture), Is.EqualTo("Got it"));

        [Test]
        public void TestEveryTextHasTwoLanguages()
        {
            foreach (string key in DoosuStrings.Keys)
            {
                string english = DoosuStrings.Translate(key, "en", "x", "y", "z");
                string turkish = DoosuStrings.Translate(key, "tr", "x", "y", "z");

                Assert.That(english, Is.Not.Empty, key);
                Assert.That(turkish, Is.Not.EqualTo(english), $"{key} is not translated");
            }
        }

        [Test]
        public void TestArgumentsAreFilledIn()
        {
            Assert.That(DoosuStrings.Translate("Weapon", "tr", 3), Is.EqualTo("Silah 3"));
            Assert.That(DoosuStrings.Translate("NotePlayingWith", "en", "doom2.wad"), Is.EqualTo("Playing with doom2.wad."));
        }

        [Test]
        public void TestEnumsUseTheTexts()
        {
            Assert.That(DoosuAction.Fire.GetLocalisableDescription().ToString(), Is.EqualTo("Fire"));
            Assert.That(DoosuAction.Weapon5.GetLocalisableDescription().ToString(), Is.EqualTo("Weapon 5"));
            Assert.That(DoosuMusic.DoomMusic.GetLocalisableDescription().ToString(), Is.EqualTo("Doom's music"));

            Assert.That(DoosuAction.Use.GetLocalisableDescription(), Is.EqualTo(DoosuStrings.Use));
            Assert.That(DoosuAction.StrafeLeft.GetLocalisableDescription(), Is.EqualTo(DoosuStrings.StrafeLeft));
        }
    }
}
