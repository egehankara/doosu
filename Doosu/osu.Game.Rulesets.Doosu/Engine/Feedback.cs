// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.IO;
using System.Runtime.InteropServices;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>Links to the project's GitHub issues, with the issue forms in .github/ISSUE_TEMPLATE.</summary>
    public static class Feedback
    {
        public const string BUG_TEMPLATE = "bug_report.yml";

        public const string FEEDBACK_TEMPLATE = "feedback.yml";

        /// <summary>A new issue from one of the forms, its "environment" field filled in (GitHub fills a form's fields by their ids).</summary>
        public static string NewIssueUrl(string template, string environment) =>
            $"{DoosuRuleset.PROJECT_URL}/issues/new?template={template}&environment={Uri.EscapeDataString(environment)}";

        /// <summary>The versions and the game data, as a bug report needs them.</summary>
        public static string Environment(string? osuVersion, string? iwadPath) =>
            $"doosu!: {typeof(Feedback).Assembly.GetName().Version}\n"
            + $"osu!: {osuVersion ?? "?"}\n"
            + $"OS: {RuntimeInformation.OSDescription}\n"
            + $"Game data: {(iwadPath == null ? "none" : Path.GetFileName(iwadPath))}";
    }
}
