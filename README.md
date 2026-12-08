<p align="center"><img src="docs/logo/doosu.svg" alt="doosu! logo: a white pixel skull with red eyes inside a white circle" width="160"></p>

# doosu!

A ruleset for [osu!lazer](https://github.com/ppy/osu) that runs Doom.

Pick any beatmap, switch to doosu! and play: the map is a Doom level, and the song plays while you fight your way to its exit.

![doosu! in osu!lazer: Doom's first level, with osu!'s score and accuracy over it](docs/gameplay.png)

## How it plays

- **A map is one Doom level.** The song plays, starting again whenever it ends, until you reach the level's exit. Doom never stops for the song's breaks, and there is no skipping to the first note.
- **The game goes on from map to map.** When you finish a level, the game is saved: the next map goes on from the next level, with the weapons, ammo, health and armour you had, as Doom carries them over.
- **Your health is Doom's,** shown on its status bar (osu!'s own health bar is hidden). Die and you fail the map; trying again starts the level over as you entered it. Leaving a map halfway saves nothing either: the level starts again next time.
- **The song's hitsounds play** as if the map were played perfectly, whatever you do in Doom (this can be switched off).
- **The star rating is Doom's skill.** The beatmap's own star rating picks it, along osu!'s difficulty names: Easy is *I'm Too Young to Die*, Normal *Hey, Not Too Rough*, Hard *Hurt Me Plenty*, Insane and Expert *Ultra-Violence*, and Expert+ (6.5 stars and up) *Nightmare!*. In doosu!, a map's star rating shows the skill's number (1 to 5), and song select's details show its name and the level your save slot plays next.
- **An episode's end tells its story** before the results, as Doom does: fire or use writes the text out, and once more goes on.
- **You hear Doom's sound effects** (at osu!'s effect volume) over the beatmap's song, which takes the place of Doom's music. If you would rather hear Doom's own music, pick it under Settings > Gameplay > doosu! > Music: the song is then silent, and the map still lasts until you reach the level's exit.

## The score is Doom's tally

![osu!'s results screen with a doosu! score: kills, items and secrets, and the level's tally](docs/results.png)

Kills, items and secrets take the place of osu!'s hit results, live while you play. Their average is your accuracy and your rank: SS for 100% of all three, as Doom players chase. The results' statistics show the level, the skill, your time and its par time.

**Personal bests** are kept for each game data file, level and skill: your best accuracy and your fastest time, each on its own. The statistics show them, and mark a new best. Doom's own tally screen is left out: osu!'s results take its place.

## Saved games

<img src="docs/settings.png" alt="The doosu! settings in osu!: the game data, six save slots, then the Sound, Controls and display, and Support groups" width="330" align="right">

There are six save slots, as in Doom's own Save menu, each a game of its own. Under Settings > Gameplay > doosu! you can:

- choose the slot maps play in (click it),
- see each slot's level, when it was saved and how long it has been played,
- name a slot (the pen beside its name),
- delete a slot (the bin).

An empty slot starts a new game at the first level. Each game data file has its own six slots.

The same page, in groups (Game, Sound, Controls and display, Support), holds the game data, the music, the hitsounds, the mouse speed, Doom's view size and brightness, and the aspect ratio (fill the screen, 4:3 as Doom looked in its day, 16:10 square pixels, or 16:9).

<br clear="right">

## Game data

To be played, Doom needs a game data file (a .wad) with its levels, monsters and sounds. doosu! uses [Freedoom](https://freedoom.github.io): free, open-source game data made by the Doom community. The first time you pick doosu!, it downloads Freedoom (about 24 MB, from its official release, checked against its published checksum) and tells you so. The download shows in osu!'s notifications. If you delete it, it is downloaded again the next time, or from Settings > Gameplay > doosu!.

If you own Doom (on Steam or GOG, for example), put the `doom.wad` or `doom2.wad` from its game folder in the `doosu` folder inside osu!'s data folder (`~/.local/share/osu/doosu` on Linux; the settings have a button that opens it). Then choose it under Settings > Gameplay > doosu! > Game data. With more than one there, the first of `doom2.wad`, `plutonia.wad`, `tnt.wad`, `doom.wad`, `doom1.wad`, `freedoom2.wad`, `freedoom1.wad` is played unless you choose another.

## Controls

| Action | Keys |
| --- | --- |
| Move | W / S or Up / Down |
| Strafe | A / D |
| Turn | Mouse or Left / Right |
| Fire | Ctrl or left mouse button |
| Use / open | E or Space |
| Walk (you always run) | Shift |
| Strafe with the mouse or Left / Right | Hold Alt |
| Weapons | 1 to 7 |
| Automap | Tab |

They can all be changed in osu!'s settings, under the doosu! key bindings. Mouse speed is set under Settings > Gameplay > doosu!. While playing, osu!'s High precision mouse is switched on (and back off afterwards if it was off), so turning never stops at the edge of the window. Should osu! close mid-map, the setting is put back the next time it starts.

## Languages

doosu! speaks every language osu! offers, following osu!'s own language setting. Doom's own messages and menus come from the game data and are in English. Spotted a translation that reads wrong? [Open an issue](https://github.com/egehankara/doosu/issues/new/choose) and it will be fixed.

## Install

1. Download **`osu.Game.Rulesets.Doosu.dll`** from the [latest release](https://github.com/egehankara/doosu/releases/latest).
2. Open osu!'s folder: in osu!, go to **Settings > General** and click **Open osu! folder**. (Or open it yourself: `~/.local/share/osu` on Linux, `%AppData%\osu` on Windows, `~/Library/Application Support/osu` on macOS.)
3. Open the **`rulesets`** folder in it. If there is none, make one with that name.
4. Put the downloaded `.dll` file in `rulesets`.
5. Close osu! and start it again. doosu! is now in the ruleset list at the top, with the skull icon.
6. Pick doosu!, then any beatmap, and play. The first time, doosu! downloads Freedoom (about 24 MB) by itself; wait for its notification to say it is ready.

To update, put the new `.dll` in place of the old one. To remove doosu!, delete the `.dll`; your saved games stay in the `doosu` folder.

doosu! is made and tested on Linux.

To build it yourself instead:

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

Then restart osu!lazer. Requires the .NET 10 SDK; `install.sh` is for Linux (it copies the built ruleset into `~/.local/share/osu/rulesets`).

## Feedback

Found a bug, or have an idea? The settings' Support group has buttons that open a GitHub issue with your versions already filled in, or [open one here](https://github.com/egehankara/doosu/issues/new/choose). If you like doosu!, a star helps.

## Not there yet

- Picking the level to play

## Licence

GNU General Public License, version 2 or later (see [LICENCE](LICENCE)), the same as ManagedDoom.

- The Doom engine is [ManagedDoom](https://github.com/sinshu/managed-doom), a C# port of the original, compiled into the ruleset.
- Doom's music is played with [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) and the TimGM6mb sound font (GPL 2). Their licences are in [licenses](licenses).
- The screenshots show Freedoom's graphics ([BSD licence](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc)).

Doom is a trademark of id Software. doosu! is not affiliated with id Software or with osu!.
