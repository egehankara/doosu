// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestUpdateCheck
    {
        [TestCase("v1.3.0", "1.2.0", true)]
        [TestCase("v1.2.0", "1.2.0", false)]
        [TestCase("v1.10.0", "1.9.0", true)]
        [TestCase("v2.0.0", "1.9.9", true)]
        [TestCase("v1.1.0", "1.2.0", false)]
        [TestCase("v1.2.1", "1.2.0", true)]
        [TestCase("garbage", "1.2.0", false)]
        [TestCase("v1.3", "1.2.0", false)]
        [TestCase("v1.3.0-beta", "1.2.0", false)]
        [TestCase("", "1.2.0", false)]
        public void TestIsNewer(string tag, string installed, bool newer) =>
            Assert.That(UpdateCheck.IsNewer(tag, installed), Is.EqualTo(newer));

        [Test]
        public void TestTheInstalledVersionHasThreeParts() =>
            Assert.That(DoosuRuleset.VERSION, Does.Match(@"^\d+\.\d+\.\d+$"));

        [Test]
        public void TestReadingGitHubsAnswer()
        {
            const string json = @"{""url"":""https://api.github.com/repos/egehankara/doosu/releases/1"",
                ""html_url"":""https://github.com/egehankara/doosu/releases/tag/v1.3.0"",""tag_name"":""v1.3.0"",
                ""name"":""doosu! 1.3.0"",""assets"":[]}";

            Assert.That(UpdateCheck.Read(json), Is.EqualTo(("v1.3.0", "https://github.com/egehankara/doosu/releases/tag/v1.3.0")));
        }

        [TestCase("https://evil.example/doosu")]
        [TestCase("https://github.com/egehankara/doosu-fake/releases/tag/v1.3.0")]
        [TestCase("http://github.com/egehankara/doosu/releases/tag/v1.3.0")]
        public void TestAnotherPageIsReplacedByTheReleasesPage(string url) =>
            Assert.That(UpdateCheck.Read($@"{{""tag_name"":""v1.3.0"",""html_url"":""{url}""}}")?.Url, Is.EqualTo(UpdateCheck.RELEASES_URL));

        [TestCase(@"{""message"":""Not Found"",""documentation_url"":""https://docs.github.com""}")]
        [TestCase("")]
        [TestCase(null)]
        public void TestNoReleaseIsNothing(string? json) =>
            Assert.That(UpdateCheck.Read(json), Is.Null);
    }
}
