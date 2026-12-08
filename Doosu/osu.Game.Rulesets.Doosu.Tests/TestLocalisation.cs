// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System.Linq;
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

        [TestCase("pt-BR", "pt-br")]
        [TestCase("de-DE", "de")]
        [TestCase("zh-TW", "zh-hant")]
        [TestCase("zh-Hant", "zh-hant")]
        [TestCase("zh-CN", "zh")]
        [TestCase("hr", "hr-hr")]
        [TestCase("nb-NO", "no")]
        [TestCase("es-419", "es-419")]
        [TestCase("xx-YY", "en")]
        [TestCase("", "en")]
        [TestCase(null, "en")]
        public void TestTheLanguageForACulture(string? culture, string language) =>
            Assert.That(DoosuStrings.LanguageFor(culture), Is.EqualTo(language));

        /// <summary>osu!'s languages (its Language enum, as culture codes): doosu! has every one.</summary>
        private static readonly string[] osu_languages =
        {
            "en", "be", "bg", "ca", "cs", "da", "de", "el", "es", "es-419", "fi", "fil", "fr", "hr-hr", "hu", "id", "it", "ja", "ko",
            "lt", "lv-lv", "ms-my", "nl", "no", "pl", "pt", "pt-br", "ro", "ru", "sk", "sl", "sr", "sv", "th", "tr", "uk", "vi", "zh",
            "zh-hant",
        };

        [Test]
        public void TestEveryOsuLanguageIsThere()
        {
            Assert.That(DoosuStrings.Languages, Is.EquivalentTo(osu_languages));

            foreach (var language in System.Enum.GetValues<osu.Game.Localisation.Language>())
                Assert.That(DoosuStrings.LanguageFor(language.ToString().Replace('_', '-')), Is.Not.EqualTo("en").Or.EqualTo(language.ToString()), language.ToString());
        }

        [Test]
        public void TestEveryLanguageHasEveryTextWithItsPlaceholders()
        {
            var placeholder = new System.Text.RegularExpressions.Regex(@"\{\d+\}");

            foreach (string language in osu_languages)
            {
                foreach (string key in DoosuStrings.Keys)
                {
                    string english = DoosuStrings.Translate(key, "en");
                    string text = DoosuStrings.Translate(key, language);

                    Assert.That(text, Is.Not.Empty, $"{language} {key}");
                    Assert.That(placeholder.Matches(text).Select(m => m.Value).OrderBy(v => v), Is.EqualTo(placeholder.Matches(english).Select(m => m.Value).OrderBy(v => v)), $"{language} {key}");
                }
            }
        }

        [Test]
        public void TestArgumentsAreFilledIn()
        {
            Assert.That(DoosuStrings.Translate("Weapon", "tr", 3), Is.EqualTo("Silah 3"));
            Assert.That(DoosuStrings.Translate("SavedGames", "en", "doom2.wad"), Is.EqualTo("Saved games (doom2.wad)"));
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
