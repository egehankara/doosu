<p align="center">
  <img src="docs/logo/doosu.svg" alt="doosu! logo: a white pixel skull with red eyes inside a white circle" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>Doom, played to your beatmaps.</b><br>
  A ruleset for <a href="https://github.com/ppy/osu">osu!lazer</a>: every map is a Doom level, and the song plays while you fight to its exit.
</p>

<p align="center">
  <b>English</b> · <a href="docs/readme/README.tr.md">Türkçe</a> · <a href="docs/readme/README.ru.md">Русский</a> · <a href="docs/readme/README.pl.md">Polski</a> · <a href="docs/readme/README.de.md">Deutsch</a> · <a href="docs/readme/README.fr.md">Français</a> · <a href="docs/readme/README.es.md">Español</a> · <a href="docs/readme/README.pt-br.md">Português (Brasil)</a> · <a href="docs/readme/README.ja.md">日本語</a> · <a href="docs/readme/README.ko.md">한국어</a> · <a href="docs/readme/README.zh.md">简体中文</a>
</p>

<p align="center">
  <a href="https://github.com/egehankara/doosu/releases/latest"><img src="https://img.shields.io/github/v/release/egehankara/doosu?label=download&color=c8102e" alt="Download the latest release"></a>
  <a href="LICENCE"><img src="https://img.shields.io/badge/licence-GPL--2.0-555" alt="Licence: GPL 2.0 or later"></a>
  <img src="https://img.shields.io/badge/osu!lazer-2026.1026%2B-ff66aa" alt="For osu!lazer 2026.1026 and later">
</p>

<p align="center">
  <img src="docs/gameplay.jpg" alt="doosu! in osu!lazer: a Doom level, with osu!'s score and accuracy over it">
</p>

## Install

1. Download **`osu.Game.Rulesets.Doosu.dll`** from the [latest release](https://github.com/egehankara/doosu/releases/latest).
2. In osu!, go to **Settings > General** and click **Open osu! folder**.
3. Open the **`rulesets`** folder there (make it if it is missing) and put the `.dll` in it.
4. Restart osu!. doosu! appears in the ruleset list at the top, with the skull icon.
5. Pick doosu! and any beatmap. The first time, it downloads [Freedoom](https://freedoom.github.io) (about 24 MB) by itself.

To update, replace the `.dll`; to remove doosu!, delete it. Your saved games are kept. Made and tested on Linux.

## How it plays

- 🗺️ **One map, one level.** The song loops until you reach the exit.
- 💾 **Your game carries on** from map to map: weapons, ammo, health and armour, in six save slots.
- ❤️ **Doom's health is your health.** Die and you fail the map.
- ⭐ **Star rating sets the skill,** from *I'm Too Young to Die* (Easy) to *Nightmare!* (6.5★ and up).
- 🎵 **The song's hitsounds play** over Doom's sound effects, or switch to Doom's own music.
- 📖 **Episode endings tell their story** before the results.

## Score

<img src="docs/results.jpg" alt="osu!'s results screen with a doosu! score: kills, items and secrets, and the level's tally" width="100%">

Kills, items and secrets replace osu!'s hit results. Their average is your accuracy, so **SS means 100% of all three**. The results show the level, skill, your time against par, and your personal bests for that level and skill.

## Mods

**Harder:** Fast Monsters (×1.12), Respawn (×1.06), Pistol Start (every level starts with only the pistol), Sudden Death (the first damage fails). Double Time and Nightcore (Doom runs as fast as the song, ×1.12 at 1.5×). Perfect (reaching the exit without every kill, item and secret fails). **Conversion:** Difficulty Adjust (choose the Doom skill yourself; each skill below the map's own is ×0.8 score). **Easier:** No Fail (dying restarts the level), No Monsters (×0.1). **Cheats:** God Mode, Infinite Ammo, All Weapons. **Fun:** Mirror (left and right swapped), Moonwalk (forward and backward swapped), Drunk (the view sways), Turbo (run twice as fast), Unload. Turbo, Drunk and Unload have settings: running speed, sway strength and speed, ammo per shot. Scores with No Fail, No Monsters, cheats or fun mods do not count for personal bests. Nightmare! already has Fast Monsters and Respawn.

## Settings

Under **Settings > doosu!**:

- **Game:** the game data, and six save slots to pick, name or delete
- **Sound:** the beatmap's song or Doom's music, and hitsounds (only with the song: with Doom's music they are off)
- **Controls and display:** mouse speed, view size, brightness and aspect ratio
- **Support:** report a bug or share an idea

**Own Doom?** Put `doom.wad` or `doom2.wad` from your Steam or GOG copy in the `doosu` folder (the settings have a button that opens it) and choose it under Game data.

doosu! speaks every language osu! does.

doosu! tells you when a new version is out; you can turn that off under **Settings > doosu!**.

<p align="center"><img src="docs/settings.jpg" alt="The doosu! settings in osu!: the game data and six save slots, beside the Sound, Controls and display, and Support groups" width="700"></p>

## Controls

| | |
| --- | --- |
| Move | W / S or ↑ / ↓ |
| Strafe | A / D |
| Turn | Mouse or ← / → |
| Fire | Left mouse button or Ctrl |
| Use / open | E or Space |
| Walk | Hold Shift |
| Strafe with the mouse | Hold Alt |
| Weapons | 1 to 7 or the mouse wheel |
| Automap | Tab |

All keys can be changed under osu!'s key bindings.

## Feedback

Found a bug or have an idea? Use the buttons in the settings' **Support** group, or [open an issue](https://github.com/egehankara/doosu/issues/new/choose). If you enjoy doosu!, a ⭐ helps.

<details>
<summary><b>Build from source</b></summary>

<br>

Requires the .NET 10 SDK. `install.sh` builds the ruleset and copies it into `~/.local/share/osu/rulesets` (Linux).

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## Credits

- Doom engine: [ManagedDoom](https://github.com/sinshu/managed-doom), compiled into the ruleset
- Music: [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) with the TimGM6mb sound font (GPL 2), see [licenses](licenses)
- Game data and screenshots: [Freedoom](https://freedoom.github.io) ([BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc))

Licensed under the [GNU GPL, version 2 or later](LICENCE), as ManagedDoom is.

<sub>Doom is a trademark of id Software. doosu! is not affiliated with id Software or with osu!.</sub>
