// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Rulesets.Doosu.Localisation;
using osu.Game.Rulesets.Judgements;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scoring;

namespace osu.Game.Rulesets.Doosu.Mods
{
    /// <summary>
    /// Doom's own game options as osu! mods. The Doom screen reads them (<see cref="DoosuModOptions"/>) as the level starts.
    /// </summary>
    public static class DoosuMods
    {
        public static readonly Mod[] DIFFICULTY_INCREASE =
        {
            new DoosuModFastMonsters(),
            new DoosuModRespawn(),
            new DoosuModPistolStart(),
            new DoosuModSuddenDeath(),
        };

        public static readonly Mod[] DIFFICULTY_REDUCTION =
        {
            new DoosuModNoFail(),
            new DoosuModNoMonsters(),
            new DoosuModGodMode(),
            new DoosuModInfiniteAmmo(),
            new DoosuModAllWeapons(),
        };

        public static readonly Mod[] FUN =
        {
            new DoosuModMirror(),
            new DoosuModMoonwalk(),
            new DoosuModDrunk(),
            new DoosuModTurbo(),
            new DoosuModUnload(),
        };
    }

    /// <summary>What the mods of a map change in Doom.</summary>
    public readonly record struct DoosuModOptions(bool FastMonsters, bool Respawn, bool NoMonsters, bool PistolStart, bool SuddenDeath, bool NoFail, bool Mirror = false, bool Moonwalk = false, bool Drunk = false, bool GodMode = false, bool InfiniteAmmo = false, bool AllWeapons = false, bool Turbo = false, bool Unload = false)
    {
        /// <summary>Easier and fun mods: a level finished with them does not count towards personal bests.</summary>
        public bool CountsForBests => !NoFail && !NoMonsters && !Mirror && !Moonwalk && !Drunk && !Cheats && !Turbo && !Unload;

        /// <summary>Doom's cheats: what the player has with them is not saved for the next level.</summary>
        public bool Cheats => GodMode || InfiniteAmmo || AllWeapons;

        /// <summary>Doom's command line options for these mods.</summary>
        public IEnumerable<string> Arguments
        {
            get
            {
                if (FastMonsters) yield return "-fast";
                if (Respawn) yield return "-respawn";
                if (NoMonsters) yield return "-nomonsters";
            }
        }

        public static DoosuModOptions From(IEnumerable<Mod>? mods)
        {
            var list = mods?.ToArray() ?? Array.Empty<Mod>();

            return new DoosuModOptions(
                list.OfType<DoosuModFastMonsters>().Any(),
                list.OfType<DoosuModRespawn>().Any(),
                list.OfType<DoosuModNoMonsters>().Any(),
                list.OfType<DoosuModPistolStart>().Any(),
                list.OfType<DoosuModSuddenDeath>().Any(),
                list.OfType<DoosuModNoFail>().Any(),
                list.OfType<DoosuModMirror>().Any(),
                list.OfType<DoosuModMoonwalk>().Any(),
                list.OfType<DoosuModDrunk>().Any(),
                list.OfType<DoosuModGodMode>().Any(),
                list.OfType<DoosuModInfiniteAmmo>().Any(),
                list.OfType<DoosuModAllWeapons>().Any(),
                list.OfType<DoosuModTurbo>().Any(),
                list.OfType<DoosuModUnload>().Any());
        }
    }

    public class DoosuModFastMonsters : Mod, IApplicableMod
    {
        public override string Name => "Fast Monsters";
        public override string Acronym => "FM";
        public override IconUsage? Icon => FontAwesome.Solid.Running;
        public override ModType Type => ModType.DifficultyIncrease;
        public override LocalisableString Description => DoosuStrings.ModFastMonsters;
        public override double ScoreMultiplier => 1.12;
        public override bool Ranked => true;
        public override Type[] IncompatibleMods => new[] { typeof(DoosuModNoMonsters) };
    }

    public class DoosuModRespawn : Mod, IApplicableMod
    {
        public override string Name => "Respawn";
        public override string Acronym => "RS";
        public override IconUsage? Icon => FontAwesome.Solid.Redo;
        public override ModType Type => ModType.DifficultyIncrease;
        public override LocalisableString Description => DoosuStrings.ModRespawn;
        public override double ScoreMultiplier => 1.06;
        public override bool Ranked => true;
        public override Type[] IncompatibleMods => new[] { typeof(DoosuModNoMonsters) };
    }

    public class DoosuModPistolStart : Mod, IApplicableMod
    {
        public override string Name => "Pistol Start";
        public override string Acronym => "PS";
        public override IconUsage? Icon => FontAwesome.Solid.Crosshairs;
        public override ModType Type => ModType.DifficultyIncrease;
        public override LocalisableString Description => DoosuStrings.ModPistolStart;
        public override double ScoreMultiplier => 1;
        public override bool Ranked => true;
    }

    /// <summary>Fails the map at the first damage taken (see <see cref="Scoring.DoosuHealthProcessor"/>).</summary>
    public class DoosuModSuddenDeath : ModSuddenDeath
    {
        public override LocalisableString Description => DoosuStrings.ModSuddenDeath;
        public override Type[] IncompatibleMods => base.IncompatibleMods.Append(typeof(DoosuModGodMode)).ToArray();
        public override double ScoreMultiplier => 1;

        // The map's one judgement (reaching the exit) never fails it: Doom's health does.
        protected override bool FailCondition(HealthProcessor healthProcessor, JudgementResult result) => false;
    }

    /// <summary>Dying does not fail the map: Doom starts the level again, with what the player carried into it.</summary>
    public class DoosuModNoFail : ModNoFail
    {
        public override LocalisableString Description => DoosuStrings.ModNoFail;
        public override Type[] IncompatibleMods => base.IncompatibleMods.Append(typeof(DoosuModGodMode)).ToArray();
        public override double ScoreMultiplier => 0.5;
    }

    public class DoosuModNoMonsters : Mod, IApplicableMod
    {
        public override string Name => "No Monsters";
        public override string Acronym => "NM";
        public override IconUsage? Icon => OsuIcon.ModRelax;
        public override ModType Type => ModType.DifficultyReduction;
        public override LocalisableString Description => DoosuStrings.ModNoMonsters;
        public override double ScoreMultiplier => 0.1;
        public override bool Ranked => true;
        public override Type[] IncompatibleMods => new[] { typeof(DoosuModFastMonsters), typeof(DoosuModRespawn) };
    }

    public class DoosuModMirror : Mod, IApplicableMod
    {
        public override string Name => "Mirror";
        public override string Acronym => "MR";
        public override IconUsage? Icon => FontAwesome.Solid.ExchangeAlt;
        public override ModType Type => ModType.Fun;
        public override LocalisableString Description => DoosuStrings.ModMirror;
        public override double ScoreMultiplier => 1;
    }

    public class DoosuModMoonwalk : Mod, IApplicableMod
    {
        public override string Name => "Moonwalk";
        public override string Acronym => "MW";
        public override IconUsage? Icon => FontAwesome.Solid.Walking;
        public override ModType Type => ModType.Fun;
        public override LocalisableString Description => DoosuStrings.ModMoonwalk;
        public override double ScoreMultiplier => 1;
    }

    public class DoosuModDrunk : Mod, IApplicableMod
    {
        public override string Name => "Drunk";
        public override string Acronym => "DR";
        public override IconUsage? Icon => FontAwesome.Solid.GlassMartiniAlt;
        public override ModType Type => ModType.Fun;
        public override LocalisableString Description => DoosuStrings.ModDrunk;
        public override double ScoreMultiplier => 1;
    }

    public class DoosuModGodMode : Mod, IApplicableMod
    {
        public override string Name => "God Mode";
        public override string Acronym => "GM";
        public override IconUsage? Icon => FontAwesome.Solid.ShieldAlt;
        public override ModType Type => ModType.DifficultyReduction;
        public override LocalisableString Description => DoosuStrings.ModGodMode;
        public override double ScoreMultiplier => 0.5;
        public override Type[] IncompatibleMods => new[] { typeof(DoosuModSuddenDeath), typeof(DoosuModNoFail) };
    }

    public class DoosuModInfiniteAmmo : Mod, IApplicableMod
    {
        public override string Name => "Infinite Ammo";
        public override string Acronym => "IA";
        public override IconUsage? Icon => FontAwesome.Solid.Infinity;
        public override ModType Type => ModType.DifficultyReduction;
        public override LocalisableString Description => DoosuStrings.ModInfiniteAmmo;
        public override double ScoreMultiplier => 0.5;
    }

    public class DoosuModAllWeapons : Mod, IApplicableMod
    {
        public override string Name => "All Weapons";
        public override string Acronym => "AW";
        public override IconUsage? Icon => FontAwesome.Solid.Toolbox;
        public override ModType Type => ModType.DifficultyReduction;
        public override LocalisableString Description => DoosuStrings.ModAllWeapons;
        public override double ScoreMultiplier => 0.5;
    }

    public class DoosuModTurbo : Mod, IApplicableMod
    {
        public override string Name => "Turbo";
        public override string Acronym => "TB";
        public override IconUsage? Icon => FontAwesome.Solid.Bolt;
        public override ModType Type => ModType.Fun;
        public override LocalisableString Description => DoosuStrings.ModTurbo;
        public override double ScoreMultiplier => 1;
    }

    public class DoosuModUnload : Mod, IApplicableMod
    {
        public override string Name => "Unload";
        public override string Acronym => "UL";
        public override IconUsage? Icon => FontAwesome.Solid.Fire;
        public override ModType Type => ModType.Fun;
        public override LocalisableString Description => DoosuStrings.ModUnload;
        public override double ScoreMultiplier => 1;
    }
}
