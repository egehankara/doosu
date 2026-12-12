<p align="center">
  <img src="../logo/doosu.svg" alt="Logo de doosu!: una calavera blanca de píxeles con ojos rojos dentro de un círculo blanco" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>Doom al ritmo de tus beatmaps.</b><br>
  Un modo de juego para <a href="https://github.com/ppy/osu">osu!lazer</a>: cada mapa es un nivel de Doom, y la canción suena mientras te abres paso hasta la salida.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <b>Español</b> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../gameplay.jpg" alt="doosu! en osu!lazer: un nivel de Doom, con la puntuación y la precisión de osu! encima">
</p>

## Instalación

1. Descarga **`osu.Game.Rulesets.Doosu.dll`** de la [última versión](https://github.com/egehankara/doosu/releases/latest).
2. En osu!, ve a **Ajustes > General** y haz clic en **Abrir carpeta de osu!**.
3. Abre ahí la carpeta **`rulesets`** (créala si no existe) y pon el `.dll` dentro.
4. Reinicia osu!. doosu! aparece arriba en la lista de modos, con el icono de calavera.
5. Elige doosu! y cualquier beatmap. La primera vez, descarga [Freedoom](https://freedoom.github.io) (unos 24 MB) por sí solo.

Para actualizar, reemplaza el `.dll`; para quitar doosu!, bórralo. Tus partidas guardadas se conservan. Hecho y probado en Linux.

## Cómo se juega

- 🗺️ **Un mapa, un nivel.** La canción se repite hasta que llegas a la salida.
- 💾 **Tu partida continúa** de mapa en mapa: armas, munición, salud y armadura, en seis ranuras de guardado.
- ❤️ **La salud de Doom es tu salud.** Si mueres, fallas el mapa.
- ⭐ **Las estrellas fijan la dificultad,** de *I'm Too Young to Die* (Easy) a *Nightmare!* (6.5★ o más).
- 🎵 **Los hitsounds de la canción suenan** sobre los efectos de Doom, o cambia a la música del propio Doom.
- 📖 **Los finales de episodio cuentan su historia** antes de los resultados.

## Puntuación

<img src="../results.jpg" alt="La pantalla de resultados de osu! con una puntuación de doosu!: enemigos, objetos, secretos y el resumen del nivel" width="100%">

Los enemigos abatidos, los objetos y los secretos sustituyen los resultados de golpe de osu!. Su media es tu precisión, así que **SS significa 100 % en los tres**. Los resultados muestran el nivel, la dificultad, tu tiempo frente al tiempo par y tus récords en ese nivel y dificultad.

## Mods

**Más difíciles:** Fast Monsters (×1,12), Respawn (×1,06), Pistol Start (cada nivel empieza solo con la pistola), Sudden Death (el primer daño hace fallar). Double Time y Nightcore (Doom va tan rápido como la canción, ×1,12 a 1,5×). Perfect (llegar a la salida sin todas las bajas, objetos y secretos hace fallar). **Conversión:** Difficulty Adjust (eliges tú la dificultad de Doom; cada nivel por debajo de la dificultad del mapa da ×0,8 de puntuación). **Más fáciles:** No Fail (morir reinicia el nivel), No Monsters (×0,1). **Trucos:** God Mode, Infinite Ammo, All Weapons. **Diversión:** Mirror (izquierda y derecha invertidas), Moonwalk (adelante y atrás invertidos), Drunk (la vista se tambalea), Turbo (corres el doble de rápido), Unload. Turbo, Drunk y Unload tienen ajustes: velocidad de carrera, fuerza y velocidad del balanceo, munición por disparo. Con No Fail, No Monsters, trucos o mods de diversión la puntuación no cuenta para los récords personales. Nightmare! ya incluye Fast Monsters y Respawn.

## Ajustes

En **Ajustes > doosu!**:

- **Juego:** los datos del juego y seis ranuras de guardado para elegir, nombrar o borrar
- **Sonido:** la canción del beatmap o la música de Doom, y los hitsounds (solo con la canción: con la música de Doom están desactivados)
- **Controles y pantalla:** velocidad del ratón, tamaño de la vista, brillo y relación de aspecto
- **Soporte:** informar de un error o compartir una idea

**¿Tienes Doom?** Pon el `doom.wad` o `doom2.wad` de tu copia de Steam o GOG en la carpeta `doosu` (los ajustes tienen un botón que la abre) y elígelo en Datos del juego.

doosu! habla todos los idiomas de osu!.

doosu! te avisa cuando sale una versión nueva; puedes desactivarlo en **Ajustes > doosu!**.

<p align="center"><img src="../settings.jpg" alt="Los ajustes de doosu! en osu!: datos del juego y seis ranuras de guardado, junto a los grupos Sonido, Controles y pantalla, y Soporte" width="700"></p>

## Controles

| | |
| --- | --- |
| Moverse | W / S o ↑ / ↓ |
| Desplazamiento lateral | A / D |
| Girar | Ratón o ← / → |
| Disparar | Clic izquierdo o Ctrl |
| Usar / abrir | E o Espacio |
| Caminar | Mantén Shift |
| Desplazamiento lateral con el ratón | Mantén Alt |
| Armas | 1 a 7 o rueda del ratón |
| Automapa | Tab |

Todas las teclas se pueden cambiar en las asignaciones de teclas de osu!.

## Comentarios

¿Encontraste un error o tienes una idea? Usa los botones del grupo **Soporte** en los ajustes, o [abre un issue](https://github.com/egehankara/doosu/issues/new/choose). Si te gusta doosu!, una ⭐ ayuda.

<details>
<summary><b>Compilar desde el código</b></summary>

<br>

Requiere el SDK de .NET 10. `install.sh` compila el modo y lo copia en `~/.local/share/osu/rulesets` (Linux).

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## Créditos

- Motor de Doom: [ManagedDoom](https://github.com/sinshu/managed-doom), compilado dentro del modo
- Música: [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) con la fuente de sonido TimGM6mb (GPL 2), ver [licenses](../../licenses)
- Datos del juego y capturas: [Freedoom](https://freedoom.github.io) ([BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc))

Licenciado bajo la [GNU GPL, versión 2 o posterior](../../LICENCE), como ManagedDoom.

<sub>Doom es una marca de id Software. doosu! no está afiliado a id Software ni a osu!.</sub>
