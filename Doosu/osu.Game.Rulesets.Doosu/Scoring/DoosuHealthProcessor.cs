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

        /// <summary>Sudden Death: the first damage taken fails the map.</summary>
        public bool FailOnDamage { get; set; }

        private int? lastDoomHealth;

        public void SetFromDoom(int doomHealth)
        {
            if (HasFailed)
                return;

            Health.Value = Math.Clamp(doomHealth / full_health, 0, 1);

            bool damaged = lastDoomHealth is int last && doomHealth < last;
            lastDoomHealth = doomHealth;

            // With No Fail, osu! does not fail the map, and Doom starts the level again.
            if (doomHealth <= 0 || (FailOnDamage && damaged))
                TriggerFailure();
        }

        /// <summary>Perfect: the level was finished without everything in it.</summary>
        public void Fail()
        {
            if (!HasFailed)
                TriggerFailure();
        }

        /// <summary>The level starts again (No Fail, after dying): health from now on is not damage.</summary>
        public void LevelRestarted() => lastDoomHealth = null;

        protected override double GetHealthIncreaseFor(JudgementResult result) => 0;

        protected override bool CheckDefaultFailCondition(JudgementResult result) => false;
    }
}
