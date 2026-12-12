// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Linq;
using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Doosu.Localisation
{
    /// <summary>
    /// Every piece of text doosu! itself shows, in every language osu! offers (Localisation/Translations, one JSON file per
    /// language, English the one the others fall back on); it changes as soon as osu!'s language does. (Doom's own texts, such as its
    /// messages and menus, come from the game data and stay as they are.)
    /// </summary>
    public static class DoosuStrings
    {
        // Key bindings
        public static LocalisableString MoveForward => get(nameof(MoveForward));
        public static LocalisableString MoveBackward => get(nameof(MoveBackward));
        public static LocalisableString StrafeLeft => get(nameof(StrafeLeft));
        public static LocalisableString StrafeRight => get(nameof(StrafeRight));
        public static LocalisableString TurnLeft => get(nameof(TurnLeft));
        public static LocalisableString TurnRight => get(nameof(TurnRight));
        public static LocalisableString Fire => get(nameof(Fire));
        public static LocalisableString Use => get(nameof(Use));
        public static LocalisableString Walk => get(nameof(Walk));
        public static LocalisableString Strafe => get(nameof(Strafe));
        public static LocalisableString Weapon1 => weapon(1);
        public static LocalisableString Weapon2 => weapon(2);
        public static LocalisableString Weapon3 => weapon(3);
        public static LocalisableString Weapon4 => weapon(4);
        public static LocalisableString Weapon5 => weapon(5);
        public static LocalisableString Weapon6 => weapon(6);
        public static LocalisableString Weapon7 => weapon(7);
        public static LocalisableString Automap => get(nameof(Automap));
        public static LocalisableString NextWeapon => get(nameof(NextWeapon));
        public static LocalisableString PreviousWeapon => get(nameof(PreviousWeapon));

        // Mods
        public static LocalisableString ModFastMonsters => get(nameof(ModFastMonsters));
        public static LocalisableString ModRespawn => get(nameof(ModRespawn));
        public static LocalisableString ModPistolStart => get(nameof(ModPistolStart));
        public static LocalisableString ModSuddenDeath => get(nameof(ModSuddenDeath));
        public static LocalisableString ModPerfect => get(nameof(ModPerfect));
        public static LocalisableString ModDifficultyAdjust => get(nameof(ModDifficultyAdjust));
        public static LocalisableString SkillSetting => get(nameof(SkillSetting));
        public static LocalisableString RunningSpeed => get(nameof(RunningSpeed));
        public static LocalisableString SwayStrength => get(nameof(SwayStrength));
        public static LocalisableString SwaySpeed => get(nameof(SwaySpeed));
        public static LocalisableString AmmoPerShot => get(nameof(AmmoPerShot));
        public static LocalisableString ModNoFail => get(nameof(ModNoFail));
        public static LocalisableString ModNoMonsters => get(nameof(ModNoMonsters));
        public static LocalisableString ModMirror => get(nameof(ModMirror));
        public static LocalisableString ModMoonwalk => get(nameof(ModMoonwalk));
        public static LocalisableString ModDrunk => get(nameof(ModDrunk));
        public static LocalisableString ModGodMode => get(nameof(ModGodMode));
        public static LocalisableString ModInfiniteAmmo => get(nameof(ModInfiniteAmmo));
        public static LocalisableString ModAllWeapons => get(nameof(ModAllWeapons));
        public static LocalisableString ModTurbo => get(nameof(ModTurbo));
        public static LocalisableString ModUnload => get(nameof(ModUnload));

        // Settings
        public static LocalisableString Music => get(nameof(Music));
        public static LocalisableString MusicHint => get(nameof(MusicHint));
        public static LocalisableString MusicBeatmapSong => get(nameof(MusicBeatmapSong));
        public static LocalisableString MusicDoom => get(nameof(MusicDoom));
        public static LocalisableString MouseSensitivity => get(nameof(MouseSensitivity));
        public static LocalisableString MouseSensitivityHint => get(nameof(MouseSensitivityHint));
        public static LocalisableString ViewSize => get(nameof(ViewSize));
        public static LocalisableString ViewSizeHint => get(nameof(ViewSizeHint));
        public static LocalisableString Brightness => get(nameof(Brightness));
        public static LocalisableString AspectRatio => get(nameof(AspectRatio));
        public static LocalisableString AspectRatioHint => get(nameof(AspectRatioHint));
        public static LocalisableString AspectFill => get(nameof(AspectFill));
        public static LocalisableString AspectClassic => get(nameof(AspectClassic));
        public static LocalisableString AspectSquarePixels => get(nameof(AspectSquarePixels));
        public static LocalisableString AspectWide => get(nameof(AspectWide));
        public static LocalisableString BrightnessHint => get(nameof(BrightnessHint));
        public static LocalisableString DownloadFreedoom => get(nameof(DownloadFreedoom));
        public static LocalisableString DownloadFreedoomTooltip(string version) => get(nameof(DownloadFreedoomTooltip), version);
        public static LocalisableString OpenFolderTooltip => get(nameof(OpenFolderTooltip));
        public static LocalisableString NoteDownloading => get(nameof(NoteDownloading));
        public static LocalisableString NoteNoGameData => get(nameof(NoteNoGameData));
        public static LocalisableString Hitsounds => get(nameof(Hitsounds));
        public static LocalisableString HitsoundsHint => get(nameof(HitsoundsHint));
        public static LocalisableString SavedGames(string wad) => get(nameof(SavedGames), wad);
        public static LocalisableString SavedGamesHint => get(nameof(SavedGamesHint));
        public static LocalisableString EmptySlot => get(nameof(EmptySlot));
        public static LocalisableString EmptySlotDetail(string level) => get(nameof(EmptySlotDetail), level);
        public static LocalisableString ChooseSlot => get(nameof(ChooseSlot));
        public static LocalisableString ChosenSlot => get(nameof(ChosenSlot));
        public static LocalisableString PlayTime(double seconds) => new LocalisableString(new DoosuPlayTime(seconds));
        public static LocalisableString Date(DateTimeOffset date) => new LocalisableString(new DoosuDate(date));
        public static LocalisableString Rename => get(nameof(Rename));
        public static LocalisableString GameData => get(nameof(GameData));
        public static LocalisableString GameDataHint => get(nameof(GameDataHint));
        public static LocalisableString NoteOnlyOneGameData(string wad) => get(nameof(NoteOnlyOneGameData), wad);
        public static LocalisableString NoteCannotRead(string error) => get(nameof(NoteCannotRead), error);
        public static LocalisableString DeleteSave => get(nameof(DeleteSave));
        public static LocalisableString DeleteSaveHeader => get(nameof(DeleteSaveHeader));
        public static LocalisableString DeleteSaveBody(int slot, string title, string wad) => get(nameof(DeleteSaveBody), slot, title, wad);

        // Results
        public static LocalisableString Kills => get(nameof(Kills));
        public static LocalisableString Items => get(nameof(Items));
        public static LocalisableString Secrets => get(nameof(Secrets));
        public static LocalisableString LevelTally => get(nameof(LevelTally));
        public static LocalisableString Level => get(nameof(Level));
        public static LocalisableString Time => get(nameof(Time));
        public static LocalisableString Par => get(nameof(Par));
        public static LocalisableString DoomSkill => get(nameof(DoomSkill));
        public static LocalisableString DoomSkillDescription => get(nameof(DoomSkillDescription));
        public static LocalisableString NextLevelDescription => get(nameof(NextLevelDescription));
        public static LocalisableString StoryContinue => get(nameof(StoryContinue));
        public static LocalisableString ReportBug => get(nameof(ReportBug));
        public static LocalisableString ReportBugTooltip => get(nameof(ReportBugTooltip));
        public static LocalisableString GiveFeedback => get(nameof(GiveFeedback));
        public static LocalisableString GiveFeedbackTooltip => get(nameof(GiveFeedbackTooltip));
        public static LocalisableString StarNote => get(nameof(StarNote));
        public static LocalisableString OpenGitHub => get(nameof(OpenGitHub));
        public static LocalisableString SectionGame => get(nameof(SectionGame));
        public static LocalisableString SectionSound => get(nameof(SectionSound));
        public static LocalisableString SectionControls => get(nameof(SectionControls));
        public static LocalisableString SectionSupport => get(nameof(SectionSupport));
        public static LocalisableString CheckForUpdates => get(nameof(CheckForUpdates));
        public static LocalisableString CheckForUpdatesHint => get(nameof(CheckForUpdatesHint));
        public static LocalisableString BestAccuracy => get(nameof(BestAccuracy));
        public static LocalisableString BestTime => get(nameof(BestTime));
        public static LocalisableString FirstFinish => get(nameof(FirstFinish));
        public static LocalisableString NewBest => get(nameof(NewBest));
        public static LocalisableString Was => get(nameof(Was));

        // The dialog when doosu! is picked without game data
        public static LocalisableString DialogHeader => get(nameof(DialogHeader));
        public static LocalisableString DialogBody => get(nameof(DialogBody));
        public static LocalisableString GotIt => get(nameof(GotIt));
        public static LocalisableString LearnMore => get(nameof(LearnMore));
        public static LocalisableString OpenFolder => get(nameof(OpenFolder));

        // Notifications
        public static LocalisableString Downloading => get(nameof(Downloading));
        public static LocalisableString DownloadDone => get(nameof(DownloadDone));
        public static LocalisableString DownloadFailed(string error) => get(nameof(DownloadFailed), error);
        public static LocalisableString NewVersion(string version) => get(nameof(NewVersion), version);

        // On the playfield
        public static LocalisableString NoGameData(string folder) => get(nameof(NoGameData), folder);
        public static LocalisableString StillDownloading => get(nameof(StillDownloading));
        public static LocalisableString DoomCouldNotStart(string error) => get(nameof(DoomCouldNotStart), error);
        public static LocalisableString DoomStopped(string error) => get(nameof(DoomStopped), error);

        /// <summary>English, then Turkish. {0} is filled in with the argument, where there is one.</summary>
        /// <summary>English, which every other language falls back on (for a text it does not have).</summary>
        public const string ENGLISH = "en";

        /// <summary>Each language's texts (Localisation/Translations/&lt;language&gt;.json), by osu!'s language code, read once.</summary>
        private static readonly Lazy<Dictionary<string, Dictionary<string, string>>> languages = new Lazy<Dictionary<string, Dictionary<string, string>>>(loadLanguages);

        private const string resource_prefix = "osu.Game.Rulesets.Doosu.Localisation.Translations.";

        private static Dictionary<string, Dictionary<string, string>> loadLanguages()
        {
            var assembly = typeof(DoosuStrings).Assembly;
            var all = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

            foreach (string name in assembly.GetManifestResourceNames().Where(n => n.StartsWith(resource_prefix, StringComparison.Ordinal) && n.EndsWith(".json", StringComparison.Ordinal)))
            {
                using var stream = assembly.GetManifestResourceStream(name)!;
                string language = name[resource_prefix.Length..^".json".Length];
                all[language] = JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? new Dictionary<string, string>();
            }

            return all;
        }

        /// <summary>Every text's key, for tests.</summary>
        public static IEnumerable<string> Keys => languages.Value[ENGLISH].Keys;

        /// <summary>The languages doosu! has texts in, by osu!'s language code (such as "de", "pt-br", "zh-hant").</summary>
        public static IEnumerable<string> Languages => languages.Value.Keys;

        /// <summary>
        /// The language file for a culture name such as "pt-BR" or "de-DE": the culture itself if there is one, otherwise
        /// its language ("de"), otherwise English.
        /// </summary>
        public static string LanguageFor(string? culture)
        {
            if (string.IsNullOrEmpty(culture))
                return ENGLISH;

            var all = languages.Value;
            string name = culture.ToLowerInvariant();

            // Other names .NET may give the same languages osu! offers.
            name = name switch
            {
                "zh-tw" or "zh-hk" or "zh-mo" => "zh-hant",
                "zh-cn" or "zh-sg" or "zh-hans" => "zh",
                "nb" or "nb-no" or "nn" or "nn-no" => "no",
                _ => name,
            };

            if (all.ContainsKey(name))
                return name;

            int dash = name.IndexOf('-');
            string baseName = dash < 0 ? name : name[..dash];

            if (all.ContainsKey(baseName))
                return baseName;

            // Such as "hr" for "hr-hr", the only file of that language.
            return all.Keys.FirstOrDefault(k => k.StartsWith(baseName + "-", StringComparison.Ordinal)) ?? ENGLISH;
        }

        /// <summary>How dates are written in osu!'s language (month names included), or invariantly if .NET does not know it.</summary>
        public static CultureInfo DateCulture(string? culture)
        {
            if (string.IsNullOrEmpty(culture))
                return CultureInfo.InvariantCulture;

            try
            {
                return CultureInfo.GetCultureInfo(culture);
            }
            catch (CultureNotFoundException)
            {
                return CultureInfo.InvariantCulture;
            }
        }

        /// <summary>The text for <paramref name="key"/> in osu!'s language (<paramref name="culture"/>), or in English if it has none.</summary>
        public static string Translate(string key, string? culture, params object[] args)
        {
            var all = languages.Value;

            if (!all[LanguageFor(culture)].TryGetValue(key, out string? format))
                format = all[ENGLISH][key];

            return args.Length == 0 ? format : string.Format(CultureInfo.InvariantCulture, format, args);
        }

        private static LocalisableString weapon(int number) => get("Weapon", number);

        private static LocalisableString get(string key, params object[] args) => new LocalisableString(new DoosuLocalisedString(key, args));
    }

    /// <summary>How long a slot has been played, such as "1h 12m" ("1 sa 12 dk").</summary>
    public class DoosuPlayTime : ILocalisableStringData
    {
        public double Seconds { get; }

        public DoosuPlayTime(double seconds)
        {
            Seconds = seconds;
        }

        public static string Format(double seconds, string? culture)
        {
            int minutes = (int)(Math.Max(0, seconds) / 60);

            if (minutes == 0)
                return DoosuStrings.Translate("UnderAMinute", culture);

            return minutes < 60
                ? DoosuStrings.Translate("Minutes", culture, minutes)
                : DoosuStrings.Translate("Hours", culture, minutes / 60, minutes % 60);
        }

        public string GetLocalised(LocalisationParameters parameters) => Format(Seconds, parameters.Store?.EffectiveCulture.Name);

        public bool Equals(ILocalisableStringData? other) => other is DoosuPlayTime t && (int)(t.Seconds / 60) == (int)(Seconds / 60);

        public override string ToString() => Format(Seconds, null);
    }

    /// <summary>When a slot was saved, in local time, such as "26 Nov 2026, 14:02" ("26 Kas 2026, 14:02").</summary>
    public class DoosuDate : ILocalisableStringData
    {
        public DateTimeOffset Date { get; }

        public DoosuDate(DateTimeOffset date)
        {
            Date = date;
        }

        public static string Format(DateTimeOffset date, string? culture) =>
            date.ToLocalTime().ToString("d MMM yyyy, HH:mm", DoosuStrings.DateCulture(culture));

        public string GetLocalised(LocalisationParameters parameters) => Format(Date, parameters.Store?.EffectiveCulture.Name);

        public bool Equals(ILocalisableStringData? other) => other is DoosuDate d && d.Date == Date;

        public override string ToString() => Format(Date, null);
    }

    /// <summary>A doosu! text that osu!framework looks up again whenever osu!'s language changes.</summary>
    public class DoosuLocalisedString : ILocalisableStringData
    {
        public string Key { get; }

        public IReadOnlyList<object> Args { get; }

        public DoosuLocalisedString(string key, params object[] args)
        {
            Key = key;
            Args = args;
        }

        public string GetLocalised(LocalisationParameters parameters)
            => DoosuStrings.Translate(Key, parameters.Store?.EffectiveCulture.Name, Args.ToArray());

        public bool Equals(ILocalisableStringData? other) =>
            other is DoosuLocalisedString s && s.Key == Key && s.Args.SequenceEqual(Args);

        public override string ToString() => DoosuStrings.Translate(Key, null, Args.ToArray());
    }
}
