// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Doosu.Scoring
{
    /// <summary>
    /// The health bar shows the Doom player's health, and dying in Doom fails the map.
    /// </summary>
    public partial class DoosuHealthProcessor : HealthProcessor
    {
        /// <summary>Doom's starting (and normal maximum) health.</summary>
        private const double full_health = 100;

        public void SetFromDoom(int doomHealth)
        {
            if (HasFailed)
                return;

            Health.Value = Math.Clamp(doomHealth / full_health, 0, 1);

            if (doomHealth <= 0)
                TriggerFailure();
        }

        protected override double GetHealthIncreaseFor(JudgementResult result) => 0;

        protected override bool CheckDefaultFailCondition(JudgementResult result) => false;
    }
}
