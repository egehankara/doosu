// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Framework.Allocation;
using osu.Framework.Configuration;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Doosu.Localisation;
using osu.Game.Tests.Visual;

namespace osu.Game.Rulesets.Doosu.Tests
{
    /// <summary>Switches osu!'s own language setting and checks a doosu! text follows it.</summary>
    public partial class TestSceneLanguage : OsuTestScene
    {
        [Resolved]
        private FrameworkConfigManager frameworkConfig { get; set; } = null!;

        private OsuSpriteText text = null!;
        private string originalLocale = string.Empty;

        [Test]
        public void TestFollowsOsuLanguage()
        {
            AddStep("show a text in English", () =>
            {
                originalLocale = frameworkConfig.Get<string>(FrameworkSetting.Locale);
                frameworkConfig.SetValue(FrameworkSetting.Locale, "en");
                Child = text = new OsuSpriteText { Text = DoosuStrings.GotIt };
            });
            AddUntilStep("English", () => text.Current.Value, () => Is.EqualTo("Got it"));

            AddStep("switch osu! to Turkish", () => frameworkConfig.SetValue(FrameworkSetting.Locale, "tr"));
            AddUntilStep("Turkish", () => text.Current.Value, () => Is.EqualTo("Anladım"));

            AddStep("switch osu! to German", () => frameworkConfig.SetValue(FrameworkSetting.Locale, "de"));
            AddUntilStep("German", () => text.Current.Value, () => Is.EqualTo("Verstanden"));

            AddStep("switch osu! to Japanese", () => frameworkConfig.SetValue(FrameworkSetting.Locale, "ja"));
            AddUntilStep("Japanese", () => text.Current.Value, () => Is.EqualTo("OK"));

            AddStep("switch osu! to English", () => frameworkConfig.SetValue(FrameworkSetting.Locale, "en"));
            AddUntilStep("English again", () => text.Current.Value, () => Is.EqualTo("Got it"));

            AddStep("put the language back", () => frameworkConfig.SetValue(FrameworkSetting.Locale, originalLocale));
        }
    }
}
