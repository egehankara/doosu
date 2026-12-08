# doosu!

A ruleset for [osu!lazer](https://github.com/ppy/osu) that runs Doom.

Pick any beatmap, switch to doosu! and play: the map is a Doom level, and the song plays while you fight your way to its exit.

![doosu! in osu!lazer: Doom's first level, with osu!'s score and accuracy over it](docs/gameplay.png)

## How it plays

- **A map is one Doom level.** The song plays, starting again whenever it ends, until you reach the level's exit. Doom never stops for the song's breaks, and there is no skipping to the first note.
- **The game goes on from map to map.** When you finish a level, the game is saved: the next map goes on from the next level, with the weapons, ammo, health and armour you had, as Doom carries them over.
- **Your health is Doom's,** shown on its status bar (osu!'s own health bar is hidden). Die and you fail the map; trying again starts the level over as you entered it. Leaving a map halfway saves nothing either: the level starts again next time.
- **The song's hitsounds play** as if the map were played perfectly, whatever you do in Doom (this can be switched off).
- **You hear Doom's sound effects** (at osu!'s effect volume) over the beatmap's song, which takes the place of Doom's music. If you would rather hear Doom's own music, pick it under Settings > Gameplay > doosu! > Music: the song is then silent, and the map still lasts until you reach the level's exit.

## The score is Doom's tally

![osu!'s results screen with a doosu! score: kills, items and secrets, and the level's tally](docs/results.png)

Kills, items and secrets take the place of osu!'s hit results, live while you play. Their average is your accuracy and your rank: SS for 100% of all three, as Doom players chase. The results' statistics show the level, your time and its par time. Doom's own tally screen is left out: osu!'s results take its place.

## Saved games

<img src="docs/saved-games.png" alt="The doosu! settings: the game data, and six save slots with their names, levels, dates and time played" width="400" align="right">

There are six save slots, as in Doom's own Save menu, each a game of its own. Under Settings > Gameplay > doosu! you can:

- choose the slot maps play in (click it),
- see each slot's level, when it was saved and how long it has been played,
- name a slot (the pen beside its name),
- delete a slot (the bin).

An empty slot starts a new game at the first level. Each game data file has its own six slots.

The same page holds the game data, the music, the hitsounds and the mouse speed.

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

They can all be changed in osu!'s settings, under the doosu! key bindings. Mouse speed is set under Settings > Gameplay > doosu!. While playing, osu!'s High precision mouse is switched on (and back off afterwards if it was off), so turning never stops at the edge of the window.

## Languages

doosu! is in Turkish when osu! is set to Turkish, and in English otherwise. Doom's own messages and menus come from the game data and are in English.

## Install

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

Then restart osu!lazer. Requires the .NET 10 SDK.

## Not there yet

- Picking the level and skill

## Licence

GNU General Public License, version 2 or later (see [LICENCE](LICENCE)), the same as ManagedDoom.

- The Doom engine is [ManagedDoom](https://github.com/sinshu/managed-doom), a C# port of the original, compiled into the ruleset.
- Doom's music is played with [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) and the TimGM6mb sound font (GPL 2). Their licences are in [licenses](licenses).
- The screenshots show Freedoom's graphics ([BSD licence](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc)).

Doom is a trademark of id Software. doosu! is not affiliated with id Software or with osu!.
