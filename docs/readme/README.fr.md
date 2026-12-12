<p align="center">
  <img src="../logo/doosu.svg" alt="Logo de doosu! : un crâne blanc en pixels aux yeux rouges dans un cercle blanc" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>Doom, au rythme de tes beatmaps.</b><br>
  Un mode de jeu pour <a href="https://github.com/ppy/osu">osu!lazer</a> : chaque map est un niveau de Doom, et la chanson joue pendant que tu te fraies un chemin jusqu'à la sortie.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <b>Français</b> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../gameplay.jpg" alt="doosu! dans osu!lazer : un niveau de Doom, avec le score et la précision d'osu! par-dessus">
</p>

## Installation

1. Télécharge **`osu.Game.Rulesets.Doosu.dll`** depuis la [dernière version](https://github.com/egehankara/doosu/releases/latest).
2. Dans osu!, va dans **Paramètres > Général** et clique sur **Ouvrir le dossier d'osu!**.
3. Ouvre le dossier **`rulesets`** (crée-le s'il n'existe pas) et mets-y le `.dll`.
4. Redémarre osu!. doosu! apparaît dans la liste des modes en haut, avec l'icône de crâne.
5. Choisis doosu! et n'importe quelle beatmap. La première fois, il télécharge [Freedoom](https://freedoom.github.io) (environ 24 Mo) tout seul.

Pour mettre à jour, remplace le `.dll` ; pour retirer doosu!, supprime-le. Tes sauvegardes sont conservées. Conçu et testé sous Linux.

## Comment on joue

- 🗺️ **Une map, un niveau.** La chanson tourne en boucle jusqu'à ce que tu atteignes la sortie.
- 💾 **Ta partie continue** de map en map : armes, munitions, santé et armure, dans six emplacements de sauvegarde.
- ❤️ **La santé de Doom est ta santé.** Si tu meurs, tu échoues la map.
- ⭐ **Les étoiles fixent la difficulté,** de *I'm Too Young to Die* (Easy) à *Nightmare!* (6.5★ et plus).
- 🎵 **Les hitsounds de la chanson jouent** par-dessus les effets sonores de Doom, ou passe à la musique de Doom.
- 📖 **Les fins d'épisode racontent leur histoire** avant les résultats.

## Score

<img src="../results.jpg" alt="L'écran de résultats d'osu! avec un score doosu! : ennemis tués, objets, secrets et bilan du niveau" width="100%">

Les ennemis tués, les objets et les secrets remplacent les résultats de frappe d'osu!. Leur moyenne est ta précision, donc **SS veut dire 100 % pour les trois**. Les résultats affichent le niveau, la difficulté, ton temps face au temps par, et tes records pour ce niveau et cette difficulté.

## Mods

**Plus durs :** Fast Monsters (×1,12), Respawn (×1,06), Pistol Start (chaque niveau commence avec le pistolet seul), Sudden Death (le premier dégât fait échouer). Double Time et Nightcore (Doom tourne aussi vite que la chanson, ×1,12 à 1,5×). Perfect (atteindre la sortie sans tous les kills, objets et secrets fait échouer). **Conversion :** Difficulty Adjust (tu choisis la difficulté de Doom ; chaque niveau sous la difficulté de la map donne ×0,8 au score). **Plus faciles :** No Fail (mourir recommence le niveau), No Monsters (×0,1). **Triches :** God Mode, Infinite Ammo, All Weapons. **Fun :** Mirror (gauche et droite inversées), Moonwalk (avant et arrière inversés), Drunk (la vue tangue), Turbo (course deux fois plus rapide), Unload. Turbo, Drunk et Unload ont des réglages : vitesse de course, force et vitesse du tangage, munitions par tir. Avec No Fail, No Monsters, les triches ou les mods fun, le score ne compte pas pour les records personnels. Nightmare! inclut déjà Fast Monsters et Respawn.

## Paramètres

Dans **Paramètres > doosu!** :

- **Jeu :** les données de jeu, et six emplacements de sauvegarde à choisir, nommer ou supprimer
- **Son :** la chanson de la beatmap ou la musique de Doom, et les hitsounds (seulement avec la chanson : avec la musique de Doom, ils sont coupés)
- **Contrôles et affichage :** vitesse de la souris, taille de la vue, luminosité et format d'image
- **Assistance :** signaler un bug ou partager une idée

**Tu as Doom ?** Mets le `doom.wad` ou `doom2.wad` de ta copie Steam ou GOG dans le dossier `doosu` (les paramètres ont un bouton qui l'ouvre) et choisis-le dans Données de jeu.

doosu! parle toutes les langues d'osu!.

doosu! te prévient quand une nouvelle version sort ; tu peux le désactiver dans **Paramètres > doosu!**.

<p align="center"><img src="../settings.jpg" alt="Les paramètres de doosu! dans osu! : données de jeu et six emplacements de sauvegarde, à côté des groupes Son, Contrôles et affichage, et Assistance" width="700"></p>

## Contrôles

| | |
| --- | --- |
| Avancer / reculer | W / S ou ↑ / ↓ |
| Pas de côté | A / D |
| Tourner | Souris ou ← / → |
| Tirer | Clic gauche ou Ctrl |
| Utiliser / ouvrir | E ou Espace |
| Marcher | Maintenir Maj |
| Pas de côté à la souris | Maintenir Alt |
| Armes | 1 à 7 ou molette de la souris |
| Carte | Tab |

Toutes les touches se changent dans les raccourcis d'osu!.

## Retours

Un bug ou une idée ? Utilise les boutons du groupe **Assistance** dans les paramètres, ou [ouvre une issue](https://github.com/egehankara/doosu/issues/new/choose). Si doosu! te plaît, une ⭐ aide beaucoup.

<details>
<summary><b>Compiler depuis les sources</b></summary>

<br>

Nécessite le SDK .NET 10. `install.sh` compile le mode et le copie dans `~/.local/share/osu/rulesets` (Linux).

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## Crédits

- Moteur de Doom : [ManagedDoom](https://github.com/sinshu/managed-doom), compilé dans le mode
- Musique : [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) avec la banque de sons TimGM6mb (GPL 2), voir [licenses](../../licenses)
- Données de jeu et captures : [Freedoom](https://freedoom.github.io) ([BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc))

Sous licence [GNU GPL, version 2 ou ultérieure](../../LICENCE), comme ManagedDoom.

<sub>Doom est une marque d'id Software. doosu! n'est affilié ni à id Software ni à osu!.</sub>
