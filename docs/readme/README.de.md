<p align="center">
  <img src="../logo/doosu.svg" alt="doosu!-Logo: ein weißer Pixel-Totenkopf mit roten Augen in einem weißen Kreis" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>Doom im Takt deiner Beatmaps.</b><br>
  Ein Ruleset für <a href="https://github.com/ppy/osu">osu!lazer</a>: Jede Map ist ein Doom-Level, und der Song läuft, während du dich zum Ausgang kämpfst.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <b>Deutsch</b> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../gameplay.jpg" alt="doosu! in osu!lazer: ein Doom-Level, darüber osu!s Punktzahl und Genauigkeit">
</p>

## Installation

1. Lade **`osu.Game.Rulesets.Doosu.dll`** aus dem [neuesten Release](https://github.com/egehankara/doosu/releases/latest) herunter.
2. Geh in osu! zu **Einstellungen > Allgemein** und klicke auf **osu!-Ordner öffnen**.
3. Öffne dort den Ordner **`rulesets`** (leg ihn an, falls er fehlt) und lege die `.dll` hinein.
4. Starte osu! neu. doosu! erscheint oben in der Ruleset-Liste, mit dem Totenkopf-Symbol.
5. Wähle doosu! und eine beliebige Beatmap. Beim ersten Mal lädt es [Freedoom](https://freedoom.github.io) (etwa 24 MB) von selbst herunter.

Zum Aktualisieren ersetzt du die `.dll`, zum Entfernen löschst du sie. Deine Spielstände bleiben erhalten. Entwickelt und getestet unter Linux.

## So spielt es sich

- 🗺️ **Eine Map, ein Level.** Der Song läuft in Schleife, bis du den Ausgang erreichst.
- 💾 **Dein Spiel geht weiter** von Map zu Map: Waffen, Munition, Gesundheit und Rüstung, in sechs Speicherplätzen.
- ❤️ **Dooms Gesundheit ist deine Gesundheit.** Stirbst du, ist die Map verloren.
- ⭐ **Die Sternbewertung bestimmt den Schwierigkeitsgrad,** von *I'm Too Young to Die* (Easy) bis *Nightmare!* (ab 6.5★).
- 🎵 **Die Hitsounds des Songs spielen** über Dooms Soundeffekten, oder wechsle zu Dooms eigener Musik.
- 📖 **Episodenenden erzählen ihre Geschichte** vor den Ergebnissen.

## Punktzahl

<img src="../results.jpg" alt="osu!s Ergebnisbildschirm mit einer doosu!-Punktzahl: Kills, Items, Geheimnisse und die Level-Auswertung" width="100%">

Kills, Items und Geheimnisse ersetzen osu!s Trefferergebnisse. Ihr Durchschnitt ist deine Genauigkeit, also **bedeutet SS 100 % bei allen dreien**. Die Ergebnisse zeigen Level, Schwierigkeitsgrad, deine Zeit gegen die Par-Zeit und deine Bestleistungen für dieses Level und diesen Schwierigkeitsgrad.

## Mods

**Schwerer:** Fast Monsters (×1,12), Respawn (×1,06), Pistol Start (jedes Level beginnt nur mit der Pistole), Sudden Death (der erste Schaden lässt scheitern). Double Time und Nightcore (Doom läuft so schnell wie der Song, ×1,12 bei 1,5×). Perfect (den Ausgang ohne alle Kills, Items und Geheimnisse zu erreichen lässt scheitern). **Umwandlung:** Difficulty Adjust (den Doom-Schwierigkeitsgrad selbst wählen; jede Stufe unter dem Schwierigkeitsgrad der Map gibt ×0,8 Punkte). **Leichter:** No Fail (Sterben startet das Level neu), No Monsters (×0,1). **Cheats:** God Mode, Infinite Ammo, All Weapons. **Spaß:** Mirror (links und rechts vertauscht), Moonwalk (vor und zurück vertauscht), Drunk (die Sicht schwankt), Turbo (doppelt so schnell rennen), Unload. Turbo, Drunk und Unload haben Einstellungen: Laufgeschwindigkeit, Schwankstärke und -tempo, Munition pro Schuss. Mit No Fail, No Monsters, Cheats oder Spaß-Mods zählen Scores nicht für persönliche Bestwerte. Nightmare! hat Fast Monsters und Respawn schon.

## Einstellungen

Unter **Einstellungen > doosu!**:

- **Spiel:** die Spieldaten und sechs Speicherplätze zum Auswählen, Benennen oder Löschen
- **Ton:** der Song der Beatmap oder Dooms Musik, und Hitsounds (nur mit dem Song: mit Dooms Musik sind sie aus)
- **Steuerung und Anzeige:** Mausgeschwindigkeit, Sichtgröße, Helligkeit und Seitenverhältnis
- **Support:** einen Fehler melden oder eine Idee teilen

**Du hast Doom?** Lege `doom.wad` oder `doom2.wad` aus deiner Steam- oder GOG-Version in den Ordner `doosu` (die Einstellungen haben einen Knopf, der ihn öffnet) und wähle sie unter Spieldaten.

doosu! spricht jede Sprache, die osu! spricht.

doosu! sagt dir Bescheid, wenn eine neue Version erscheint; das lässt sich unter **Einstellungen > doosu!** abschalten.

<p align="center"><img src="../settings.jpg" alt="Die doosu!-Einstellungen in osu!: Spieldaten und sechs Speicherplätze, daneben die Gruppen Ton, Steuerung und Anzeige sowie Support" width="700"></p>

## Steuerung

| | |
| --- | --- |
| Bewegen | W / S oder ↑ / ↓ |
| Seitwärts | A / D |
| Drehen | Maus oder ← / → |
| Feuern | Linke Maustaste oder Strg |
| Benutzen / öffnen | E oder Leertaste |
| Gehen | Umschalt halten |
| Seitwärts mit der Maus | Alt halten |
| Waffen | 1 bis 7 oder Mausrad |
| Automap | Tab |

Alle Tasten lassen sich in osu!s Tastenbelegung ändern.

## Feedback

Einen Fehler gefunden oder eine Idee? Nutze die Knöpfe in der Gruppe **Support** in den Einstellungen oder [eröffne ein Issue](https://github.com/egehankara/doosu/issues/new/choose). Wenn dir doosu! gefällt, hilft ein ⭐.

<details>
<summary><b>Aus dem Quellcode bauen</b></summary>

<br>

Benötigt das .NET 10 SDK. `install.sh` baut das Ruleset und kopiert es nach `~/.local/share/osu/rulesets` (Linux).

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## Danksagungen

- Doom-Engine: [ManagedDoom](https://github.com/sinshu/managed-doom), direkt ins Ruleset kompiliert
- Musik: [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) mit dem Soundfont TimGM6mb (GPL 2), siehe [licenses](../../licenses)
- Spieldaten und Screenshots: [Freedoom](https://freedoom.github.io) ([BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc))

Lizenziert unter der [GNU GPL, Version 2 oder neuer](../../LICENCE), wie ManagedDoom.

<sub>Doom ist eine Marke von id Software. doosu! steht in keiner Verbindung zu id Software oder osu!.</sub>
