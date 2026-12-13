<p align="center">
  <img src="../logo/doosu.svg" alt="doosu! logosu: beyaz bir çemberin içinde kırmızı gözlü, beyaz piksel bir kurukafa" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>Beatmap'lerinin müziğiyle Doom.</b><br>
  <a href="https://github.com/ppy/osu">osu!lazer</a> için bir kural seti: her map bir Doom bölümü, sen çıkışa doğru savaşırken şarkı çalıyor.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <b>Türkçe</b> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../gameplay.webp" alt="osu!lazer'da doosu!: bir Doom bölümü, üstünde osu!'nun skoru ve isabet oranı">
  <br><sub>Mods used: Unload, Infinite Ammo, All Weapons</sub>
</p>

## Kurulum

1. [Son sürümden](https://github.com/egehankara/doosu/releases/latest) **`osu.Game.Rulesets.Doosu.dll`** dosyasını indir.
2. osu!'da **Ayarlar > Genel** bölümüne gir ve **osu! klasörünü aç** butonuna tıkla.
3. Oradaki **`rulesets`** klasörünü aç (yoksa bu isimle oluştur) ve `.dll` dosyasını içine koy.
4. osu!'yu yeniden başlat. doosu! üstteki kural seti listesinde kurukafa ikonuyla görünür.
5. doosu!'yu ve herhangi bir beatmap'i seç. İlk seferde [Freedoom](https://freedoom.github.io)'u (yaklaşık 24 MB) kendisi indirir.

Güncellemek için `.dll` dosyasını yenisiyle değiştir; kaldırmak için sil. Kayıtlı oyunların silinmez. Linux'ta yapıldı ve test edildi.

## Nasıl oynanır

- 🗺️ **Bir map, bir bölüm.** Sen çıkışa varana kadar şarkı başa sarıp çalar.
- 💾 **Oyunun map'ten map'e devam eder:** silahlar, cephane, can ve zırh, altı kayıt slotunda.
- ❤️ **Doom'daki canın, senin canın.** Ölürsen map'i kaybedersin.
- ⭐ **Yıldız sayısı zorluğu belirler:** *I'm Too Young to Die* (Easy) ile *Nightmare!* (6.5★ ve üstü) arasında.
- 🎵 **Şarkının hitsound'ları** Doom'un ses efektlerinin üstünde çalar; istersen Doom'un kendi müziğine geçebilirsin.
- 📖 **Bölüm sonları hikâyesini anlatır,** sonuç ekranından önce.

## Skor

<img src="../results.jpg" alt="osu!'nun sonuç ekranında bir doosu! skoru: öldürmeler, eşyalar, gizli bölgeler ve bölümün sonucu" width="100%">

Öldürmeler, eşyalar ve gizli bölgeler osu!'nun vuruş sonuçlarının yerini alır. Üçünün ortalaması isabet oranındır, yani **SS, üçünde de %100 demek**. Sonuç ekranı bölümü, zorluğu, süreni par süresiyle birlikte ve o bölüm ile zorluktaki kişisel rekorlarını gösterir.

## Modlar

<img src="../mods.jpg" alt="doosu! Modlar" width="100%">

## Ayarlar

**Ayarlar > doosu!** altında:

- **Oyun:** oyun verisi ve seçilip adlandırılabilen ya da silinebilen altı kayıt slotu
- **Ses:** beatmap'in şarkısı ya da Doom'un müziği, ve hitsound'lar (yalnızca şarkıyla: Doom'un müziğinde kapalıdır)
- **Kontrol ve görünüm:** fare hızı, görüş alanı boyutu, parlaklık ve en-boy oranı
- **Destek:** hata bildir ya da fikrini paylaş

**Doom'un var mı?** Steam ya da GOG kopyandaki `doom.wad` veya `doom2.wad` dosyasını `doosu` klasörüne koy (ayarlarda bu klasörü açan bir buton var) ve Oyun verisi'nden seç.

doosu!, osu!'nun konuştuğu her dili konuşur.

doosu! yeni bir sürüm çıktığında haber verir; bunu **Ayarlar > doosu!** altından kapatabilirsin.

<p align="center"><img src="../settings.jpg" alt="osu!'da doosu! ayarları: oyun verisi ve altı kayıt slotu, yanında Ses, Kontrol ve görünüm ve Destek grupları" width="700"></p>

## Kontroller

| | |
| --- | --- |
| Hareket | W / S veya ↑ / ↓ |
| Yana kayma | A / D |
| Dönme | Fare veya ← / → |
| Ateş | Sol fare tuşu veya Ctrl |
| Kullan / aç | E veya Boşluk |
| Yürüme | Shift'e basılı tut |
| Fareyle yana kayma | Alt'a basılı tut |
| Silahlar | 1 ile 7 arası veya fare tekerleği |
| Otomatik harita | Tab |

Tüm tuşlar osu!'nun tuş atamalarından değiştirilebilir.

## Geri bildirim

Bir hata mı buldun ya da bir fikrin mi var? Ayarlardaki **Destek** grubunun butonlarını kullan ya da [bir issue aç](https://github.com/egehankara/doosu/issues/new/choose). doosu!'yu beğendiysen bir ⭐ çok yardımcı olur.

<details>
<summary><b>Kaynaktan derleme</b></summary>

<br>

.NET 10 SDK gerekir. `install.sh` kural setini derler ve `~/.local/share/osu/rulesets` klasörüne kopyalar (Linux).

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## Teşekkürler

- Doom motoru: [ManagedDoom](https://github.com/sinshu/managed-doom), kural setinin içine derlenmiş
- Müzik: [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) ve TimGM6mb ses fontu (GPL 2), bkz. [licenses](../../licenses)
- Oyun verisi ve ekran görüntüleri: [Freedoom](https://freedoom.github.io) ([BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc))

ManagedDoom gibi [GNU GPL sürüm 2 veya sonrası](../../LICENCE) ile lisanslanmıştır.

<sub>Doom, id Software'in ticari markasıdır. doosu!'nun id Software ya da osu! ile bir bağlantısı yoktur.</sub>
