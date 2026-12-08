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
            [nameof(ViewSize)] = ("View size", "Görüş alanı boyutu"),
            [nameof(ViewSizeHint)] = ("As Doom's - and + keys: up to 7 a smaller view with a border, 8 the whole screen with the status bar, 9 the whole screen without it.",
                "Doom'daki - ve + tuşları gibi: 7'ye kadar kenarlıklı daha küçük bir görüntü, 8 durum çubuğuyla tam ekran, 9 durum çubuğu olmadan tam ekran."),
            [nameof(Brightness)] = ("Brightness", "Parlaklık"),
            [nameof(AspectRatio)] = ("Aspect ratio", "Ekran oranı"),
            [nameof(AspectRatioHint)] = ("The shape of Doom's picture. On a screen of another shape, the rest is left black.",
                "Doom görüntüsünün şekli. Ekranın şekli farklıysa kalan kısım siyah kalır."),
            [nameof(AspectFill)] = ("Fill the screen", "Ekranı doldur"),
            [nameof(AspectClassic)] = ("Classic (4:3)", "Klasik (4:3)"),
            [nameof(AspectSquarePixels)] = ("Square pixels (16:10)", "Kare pikseller (16:10)"),
            [nameof(AspectWide)] = ("Wide (16:9)", "Geniş (16:9)"),
            [nameof(BrightnessHint)] = ("Doom's gamma correction, as its F11 key: 0 is the original picture, 10 the brightest.",
                "Doom'un gama düzeltmesi, F11 tuşu gibi: 0 orijinal görüntü, 10 en parlak."),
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
            [nameof(Hitsounds)] = ("Hitsounds", "Hitsound'lar"),
            [nameof(HitsoundsHint)] = ("Plays the song's hitsounds, as if the map were played perfectly, whatever you do in Doom. Only with the beatmap's song as the music.",
                "Doom'da ne yaparsan yap, şarkının hitsound'larını map kusursuz oynanıyormuş gibi çalar. Sadece müzik beatmap'in şarkısıyken."),
            [nameof(SavedGames)] = ("Saved games ({0})", "Kayıtlı oyunlar ({0})"),
            [nameof(SavedGamesHint)] = ("Click a slot to play in it, the pen to name it. Maps start its level from the start; finishing the level saves the next one, dying or leaving the map does not.",
                "Oynamak için bir slota, ad vermek için kaleme tıkla. Map'ler slotun bölümünü baştan başlatır; bölümü bitirince sıradaki bölüm kaydedilir, ölünce ya da map'ten çıkınca kaydedilmez."),
            [nameof(EmptySlot)] = ("Empty slot", "Boş slot"),
            [nameof(EmptySlotDetail)] = ("A new game at {0}", "{0} bölümünden yeni oyun"),
            [nameof(ChooseSlot)] = ("Play in this slot", "Bu slotta oyna"),
            [nameof(ChosenSlot)] = ("Maps play in this slot", "Map'ler bu slotta oynanıyor"),
            ["Hours"] = ("{0}h {1}m", "{0} sa {1} dk"),
            ["Minutes"] = ("{0}m", "{0} dk"),
            ["UnderAMinute"] = ("under 1m", "1 dk'dan az"),
            [nameof(Rename)] = ("Rename", "Yeniden adlandır"),
            [nameof(GameData)] = ("Game data", "Oyun dosyası"),
            [nameof(GameDataHint)] = ("Which Doom game data (.wad) in the doosu folder to play. Each has its own saved games.",
                "doosu klasöründeki hangi Doom oyun dosyasıyla (.wad) oynanacağı. Her birinin kendi kayıtlı oyunları var."),
            [nameof(NoteOnlyOneGameData)] = ("{0} is the only game data in the doosu folder. Put another one there (such as the doom2.wad of your own Doom) to choose between them.",
                "doosu klasöründe tek oyun dosyası var: {0}. Başka birini de oraya koyarsan (ör. sahip olduğun Doom'un doom2.wad dosyası) aralarından seçebilirsin."),
            [nameof(NoteCannotRead)] = ("doosu! cannot read its folder or game data: {0}", "doosu! klasörünü ya da oyun dosyasını okuyamıyor: {0}"),
            [nameof(DeleteSave)] = ("Delete this saved game", "Bu kaydı sil"),
            [nameof(DeleteSaveHeader)] = ("Delete the saved game?", "Kayıt silinsin mi?"),
            [nameof(DeleteSaveBody)] = ("Slot {0} ({1}) of {2} will be deleted, and it will start a new game. This cannot be undone.",
                "{2} için {0}. slot ({1}) silinecek ve yeni bir oyunla başlayacak. Bu işlem geri alınamaz."),

            [nameof(Kills)] = ("Kills", "Öldürülen"),
            [nameof(Items)] = ("Items", "Eşya"),
            [nameof(Secrets)] = ("Secrets", "Gizli bölge"),
            [nameof(LevelTally)] = ("Level tally", "Bölüm sonucu"),
            [nameof(Level)] = ("Level", "Bölüm"),
            [nameof(Time)] = ("Time", "Süre"),
            [nameof(Par)] = ("Par", "Par süresi"),
            [nameof(DoomSkill)] = ("Doom skill", "Doom zorluğu"),
            [nameof(DoomSkillDescription)] = ("Doom skill: the map's star rating picks the skill Doom plays on.", "Doom zorluğu: haritanın yıldızı Doom'un hangi zorlukta oynanacağını belirler."),
            [nameof(NextLevelDescription)] = ("Level: the one the chosen save slot plays next, on any map.", "Bölüm: seçili kayıt slotunun sıradaki bölümü; hangi haritayı seçersen seç bu bölüm oynanır."),
            [nameof(ReportBug)] = ("Report a bug", "Hata bildir"),
            [nameof(ReportBugTooltip)] = ("Opens a new issue on GitHub, with your osu! and doosu! versions already filled in.",
                "GitHub'da yeni bir hata kaydı açar; osu! ve doosu! sürümlerin hazır yazılı gelir."),
            [nameof(GiveFeedback)] = ("Give feedback or an idea", "Geri bildirim ya da öneri gönder"),
            [nameof(GiveFeedbackTooltip)] = ("Opens a new issue on GitHub for what you think of doosu! or what it could have.",
                "doosu! hakkında düşündüklerin ya da eklenebilecekler için GitHub'da yeni bir kayıt açar."),
            [nameof(StarNote)] = ("Enjoying doosu!? Would you leave it a star on GitHub? ⭐ I'd really love to hear what you think, too: every comment means a lot to me.",
                "doosu!'yu beğendiysen GitHub'da bir yıldız bırakır mısın? ⭐ Ne düşündüğünü de çok merak ediyorum, yorumların benim için çok değerli."),
            [nameof(OpenGitHub)] = ("doosu! on GitHub →", "GitHub'da doosu! →"),
            [nameof(SectionGame)] = ("Game", "Oyun"),
            [nameof(SectionSound)] = ("Sound", "Ses"),
            [nameof(SectionControls)] = ("Controls and display", "Kontrol ve görüntü"),
            [nameof(SectionSupport)] = ("Support", "Destek"),
            [nameof(StoryContinue)] = ("Fire or use to go on", "Devam etmek için ateş et ya da kullan"),
            [nameof(BestAccuracy)] = ("Best accuracy", "En iyi doğruluk"),
            [nameof(BestTime)] = ("Best time", "En iyi süre"),
            [nameof(FirstFinish)] = ("First finish", "İlk bitiriş"),
            [nameof(NewBest)] = ("New best!", "Yeni rekor!"),
            [nameof(Was)] = ("was", "önceki"),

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
            date.ToLocalTime().ToString("d MMM yyyy, HH:mm", DoosuStrings.IsTurkish(culture) ? new CultureInfo("tr-TR") : CultureInfo.InvariantCulture);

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
