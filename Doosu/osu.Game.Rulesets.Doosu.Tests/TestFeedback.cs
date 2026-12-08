// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using NUnit.Framework;
using osu.Game.Rulesets.Doosu.Engine;

namespace osu.Game.Rulesets.Doosu.Tests
{
    [TestFixture]
    public class TestFeedback
    {
        [Test]
        public void TestTheIssueFormIsFilledIn()
        {
            string environment = Feedback.Environment("2026.1026.0", "/somewhere/doosu/freedoom1.wad");
            Assert.That(environment, Does.Contain("osu!: 2026.1026.0").And.Contain("Game data: freedoom1.wad"));

            var url = new Uri(Feedback.NewIssueUrl(Feedback.BUG_TEMPLATE, environment));
            Assert.That(url.GetLeftPart(UriPartial.Path), Is.EqualTo(DoosuRuleset.PROJECT_URL + "/issues/new"));
            Assert.That(url.Query, Does.StartWith("?template=bug_report.yml&environment="));
            Assert.That(Uri.UnescapeDataString(url.Query), Does.Contain("Game data: freedoom1.wad"));
        }
    }
}
