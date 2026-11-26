// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using osu.Framework.Localisation;

namespace osu.Game.Rulesets.Doosu.Localisation
{
    /// <summary>
    /// Every piece of text doosu! itself shows, in English and Turkish. With osu!'s language set to Turkish it is Turkish,
    /// with any other language English; it changes as soon as osu!'s language does. (Doom's own texts, such as its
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

        // Settings
        public static LocalisableString Music => get(nameof(Music));
        public static LocalisableString MusicHint => get(nameof(MusicHint));
        public static LocalisableString MusicBeatmapSong => get(nameof(MusicBeatmapSong));
        public static LocalisableString MusicDoom => get(nameof(MusicDoom));
        public static LocalisableString MouseSensitivity => get(nameof(MouseSensitivity));
        public static LocalisableString MouseSensitivityHint => get(nameof(MouseSensitivityHint));
        public static LocalisableString DownloadFreedoom => get(nameof(DownloadFreedoom));
        public static LocalisableString DownloadFreedoomTooltip(string version) => get(nameof(DownloadFreedoomTooltip), version);
        public static LocalisableString OpenFolderTooltip => get(nameof(OpenFolderTooltip));
        public static LocalisableString NoteDownloading => get(nameof(NoteDownloading));
        public static LocalisableString NoteNoGameData => get(nameof(NoteNoGameData));
        public static LocalisableString NotePlayingWith(string wad) => get(nameof(NotePlayingWith), wad);
        public static LocalisableString Hitsounds => get(nameof(Hitsounds));
        public static LocalisableString HitsoundsHint => get(nameof(HitsoundsHint));
        public static LocalisableString SaveAt(string level, string wad) => get(nameof(SaveAt), level, wad);
        public static LocalisableString NoSave(string level, string wad) => get(nameof(NoSave), level, wad);
        public static LocalisableString DeleteSave => get(nameof(DeleteSave));
        public static LocalisableString DeleteSaveHeader => get(nameof(DeleteSaveHeader));
        public static LocalisableString DeleteSaveBody(string wad) => get(nameof(DeleteSaveBody), wad);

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

        // On the playfield
        public static LocalisableString NoGameData(string folder) => get(nameof(NoGameData), folder);
        public static LocalisableString StillDownloading => get(nameof(StillDownloading));
        public static LocalisableString DoomCouldNotStart(string error) => get(nameof(DoomCouldNotStart), error);
        public static LocalisableString DoomStopped(string error) => get(nameof(DoomStopped), error);

        /// <summary>English, then Turkish. {0} is filled in with the argument, where there is one.</summary>
        private static readonly Dictionary<string, (string English, string Turkish)> texts = new Dictionary<string, (string, string)>
        {
            [nameof(MoveForward)] = ("Move forward", "İleri git"),
            [nameof(MoveBackward)] = ("Move backward", "Geri git"),
            [nameof(StrafeLeft)] = ("Strafe left", "Sola kay"),
            [nameof(StrafeRight)] = ("Strafe right", "Sağa kay"),
            [nameof(TurnLeft)] = ("Turn left", "Sola dön"),
            [nameof(TurnRight)] = ("Turn right", "Sağa dön"),
            [nameof(Fire)] = ("Fire", "Ateş et"),
            [nameof(Use)] = ("Use / open", "Kullan / aç"),
            [nameof(Walk)] = ("Walk (hold)", "Yürü (basılı tut)"),
            [nameof(Strafe)] = ("Strafe (hold: turning strafes instead)", "Yana kayma (basılı tut: dönmek yerine yana kayar)"),
            ["Weapon"] = ("Weapon {0}", "Silah {0}"),
            [nameof(Automap)] = ("Automap", "Harita"),

            [nameof(Music)] = ("Music", "Müzik"),
            [nameof(MusicHint)] = ("The beatmap's song, starting again whenever it ends, or Doom's own music.",
                "Beatmap'in şarkısı (bitince baştan başlar) ya da Doom'un kendi müziği."),
            [nameof(MusicBeatmapSong)] = ("The beatmap's song", "Beatmap'in şarkısı"),
            [nameof(MusicDoom)] = ("Doom's music", "Doom'un müziği"),
            [nameof(MouseSensitivity)] = ("Mouse sensitivity", "Mouse hassasiyeti"),
            [nameof(MouseSensitivityHint)] = ("How fast the mouse turns in Doom. 1 is Doom's own speed.",
                "Mouse'un Doom'da ne kadar hızlı döndürdüğü. 1, Doom'un kendi hızı."),
            [nameof(DownloadFreedoom)] = ("Download Freedoom", "Freedoom'u indir"),
            [nameof(DownloadFreedoomTooltip)] = ("Free Doom game data, version {0}, about 24 MB.", "Ücretsiz Doom oyun dosyası, sürüm {0}, yaklaşık 24 MB."),
            [nameof(OpenFolderTooltip)] = ("You can put the doom.wad or doom2.wad of your own Doom (Steam, GOG) here.",
                "Sahip olduğun Doom'un (Steam, GOG) doom.wad veya doom2.wad dosyasını buraya koyabilirsin."),
            [nameof(NoteDownloading)] = ("Downloading Freedoom (see the notifications)...", "Freedoom indiriliyor (bildirimlere bak)..."),
            [nameof(NoteNoGameData)] = (
                "doosu! needs Doom game data to play. Download Freedoom below, or put the doom.wad or doom2.wad of your own Doom (Steam, GOG) in the doosu folder.",
                "doosu! oynamak için Doom oyun dosyası gerekiyor. Aşağıdan Freedoom'u indir ya da sahip olduğun Doom'un (Steam, GOG) doom.wad veya doom2.wad dosyasını doosu klasörüne koy."),
            [nameof(NotePlayingWith)] = ("Playing with {0}.", "Oyun dosyası: {0}"),
            [nameof(Hitsounds)] = ("Hitsounds", "Hitsound'lar"),
            [nameof(HitsoundsHint)] = ("Plays the song's hitsounds, as if the map were played perfectly, whatever you do in Doom. Only with the beatmap's song as the music.",
                "Doom'da ne yaparsan yap, şarkının hitsound'larını map kusursuz oynanıyormuş gibi çalar. Sadece müzik beatmap'in şarkısıyken."),
            [nameof(SaveAt)] = ("Saved game ({1}): next level {0}.", "Kayıtlı oyun ({1}): sıradaki bölüm {0}."),
            [nameof(NoSave)] = ("No saved game ({1}): the next map starts a new game at {0}.", "Kayıtlı oyun yok ({1}): bir sonraki map {0} bölümünden yeni oyunla başlar."),
            [nameof(DeleteSave)] = ("Delete saved game", "Kaydı sil"),
            [nameof(DeleteSaveHeader)] = ("Delete the saved game?", "Kayıt silinsin mi?"),
            [nameof(DeleteSaveBody)] = ("The saved game for {0} will be deleted, and the next map will start a new game. This cannot be undone.",
                "{0} için kayıtlı oyun silinecek ve bir sonraki map yeni bir oyunla başlayacak. Bu işlem geri alınamaz."),

            [nameof(DialogHeader)] = ("doosu! comes with Freedoom", "doosu! Freedoom ile gelir"),
            [nameof(DialogBody)] = (
                "To be played, Doom needs a game data file (a .wad) with its levels, monsters and sounds. "
                + "doosu! uses Freedoom by default: free, open-source game data made by the Doom community. "
                + "It is downloading now (about 24 MB, see the notifications), and you can play once it is done.\n\n"
                + "If you own Doom on Steam or GOG, you can put the doom.wad or doom2.wad from its game folder in the doosu folder instead, and doosu! will use it.",
                "Doom'un oynanabilmesi için bölümlerini, canavarlarını ve seslerini içeren bir oyun dosyası (.wad) gerekir. "
                + "doosu! varsayılan olarak Freedoom'u kullanır: Doom topluluğunun yaptığı ücretsiz ve açık kaynak bir oyun dosyası. "
                + "Şu an indiriliyor (yaklaşık 24 MB, bildirimlere bak), bitince oynayabilirsin.\n\n"
                + "Doom'a Steam ya da GOG'dan sahipsen, oyun klasöründeki doom.wad veya doom2.wad dosyasını doosu klasörüne koyabilirsin, doosu! onu kullanır."),
            [nameof(GotIt)] = ("Got it", "Anladım"),
            [nameof(LearnMore)] = ("Learn more", "Daha fazla bilgi"),
            [nameof(OpenFolder)] = ("Open the doosu folder", "doosu klasörünü aç"),

            [nameof(Downloading)] = ("Downloading Freedoom for doosu!...", "doosu! için Freedoom indiriliyor..."),
            [nameof(DownloadDone)] = ("Freedoom is ready. Pick a map and play doosu!", "Freedoom hazır. Bir map seç ve doosu! oyna!"),
            [nameof(DownloadFailed)] = ("Freedoom could not be downloaded: {0}", "Freedoom indirilemedi: {0}"),

            [nameof(NoGameData)] = (
                "No Doom game data found.\nDownload Freedoom under Settings > doosu!,\nor put the doom.wad or doom2.wad of your own Doom (Steam, GOG) in\n{0}",
                "Doom oyun dosyası bulunamadı.\nFreedoom'u Ayarlar > doosu! altından indir\nya da sahip olduğun Doom'un (Steam, GOG) doom.wad veya doom2.wad dosyasını şuraya koy:\n{0}"),
            [nameof(StillDownloading)] = ("Freedoom is downloading (see the notifications).\nPlay again once it is done.",
                "Freedoom indiriliyor (bildirimlere bak).\nBitince tekrar oyna."),
            [nameof(DoomCouldNotStart)] = ("Doom could not start:\n{0}", "Doom başlatılamadı:\n{0}"),
            [nameof(DoomStopped)] = ("Doom stopped:\n{0}", "Doom durdu:\n{0}"),
        };

        /// <summary>Every text's key, for tests.</summary>
        public static IEnumerable<string> Keys => texts.Keys;

        /// <summary>Whether a culture name (such as "tr" or "tr-TR") is Turkish.</summary>
        public static bool IsTurkish(string? culture) =>
            culture != null && (culture.Equals("tr", StringComparison.OrdinalIgnoreCase) || culture.StartsWith("tr-", StringComparison.OrdinalIgnoreCase));

        /// <summary>The text for <paramref name="key"/>: Turkish for a Turkish culture, otherwise English.</summary>
        public static string Translate(string key, string? culture, params object[] args)
        {
            var (english, turkish) = texts[key];
            string format = IsTurkish(culture) ? turkish : english;

            return args.Length == 0 ? format : string.Format(CultureInfo.InvariantCulture, format, args);
        }

        private static LocalisableString weapon(int number) => get("Weapon", number);

        private static LocalisableString get(string key, params object[] args) => new LocalisableString(new DoosuLocalisedString(key, args));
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
