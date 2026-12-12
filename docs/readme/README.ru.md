<p align="center">
  <img src="../logo/doosu.svg" alt="Логотип doosu!: белый пиксельный череп с красными глазами в белом круге" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>Doom под музыку твоих битмап.</b><br>
  Режим для <a href="https://github.com/ppy/osu">osu!lazer</a>: каждая карта — уровень Doom, и песня играет, пока ты пробиваешься к выходу.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <b>Русский</b> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../gameplay.jpg" alt="doosu! в osu!lazer: уровень Doom, поверх него счёт и точность osu!">
</p>

## Установка

1. Скачай **`osu.Game.Rulesets.Doosu.dll`** из [последнего релиза](https://github.com/egehankara/doosu/releases/latest).
2. В osu! открой **Настройки > Общие** и нажми **Открыть папку osu!**.
3. Открой там папку **`rulesets`** (если её нет, создай) и положи в неё `.dll`.
4. Перезапусти osu!. doosu! появится в списке режимов сверху, с иконкой черепа.
5. Выбери doosu! и любую битмапу. В первый раз он сам скачает [Freedoom](https://freedoom.github.io) (около 24 МБ).

Чтобы обновить, замени `.dll`; чтобы удалить doosu!, удали его. Сохранения останутся. Сделано и проверено на Linux.

## Как играть

- 🗺️ **Одна карта — один уровень.** Песня повторяется, пока ты не дойдёшь до выхода.
- 💾 **Игра продолжается** от карты к карте: оружие, патроны, здоровье и броня, в шести слотах сохранения.
- ❤️ **Здоровье в Doom — твоё здоровье.** Умрёшь — провалишь карту.
- ⭐ **Звёздность задаёт сложность:** от *I'm Too Young to Die* (Easy) до *Nightmare!* (6.5★ и выше).
- 🎵 **Хитсаунды песни звучат** поверх звуков Doom, или включи музыку самого Doom.
- 📖 **Концовки эпизодов рассказывают свою историю** перед результатами.

## Счёт

<img src="../results.jpg" alt="Экран результатов osu! со счётом doosu!: убийства, предметы, секреты и итог уровня" width="100%">

Убийства, предметы и секреты заменяют результаты попаданий osu!. Их среднее — твоя точность, так что **SS — это 100% по всем трём**. В результатах видны уровень, сложность, твоё время против пар-времени и личные рекорды на этом уровне и сложности.

## Моды

**Сложнее:** Fast Monsters (×1,12), Respawn (×1,06), Pistol Start (каждый уровень только с пистолетом), Sudden Death (первый урон — провал). Double Time и Nightcore (Doom идёт так же быстро, как песня, ×1,12 при 1,5×). Perfect (дойти до выхода без всех убийств, предметов и секретов — провал). **Преобразование:** Difficulty Adjust (сложность Doom выбираешь сам). **Легче:** No Fail (смерть перезапускает уровень), No Monsters (×0,1). **Читы:** God Mode, Infinite Ammo, All Weapons. **Для веселья:** Mirror (лево и право поменяны), Moonwalk (вперёд и назад поменяны), Drunk (взгляд качается), Turbo (бег вдвое быстрее), Unload. У Turbo, Drunk и Unload есть настройки: скорость бега, сила и скорость качания, патронов на выстрел. Счёт с No Fail, No Monsters, читами или модами для веселья не идёт в личные рекорды. В Nightmare! Fast Monsters и Respawn уже есть.

## Настройки

В **Настройки > Геймплей > doosu!**:

- **Игра:** игровые данные и шесть слотов сохранения, которые можно выбрать, переименовать или удалить
- **Звук:** песня битмапы или музыка Doom, и хитсаунды
- **Управление и экран:** скорость мыши, размер обзора, яркость и соотношение сторон
- **Поддержка:** сообщить об ошибке или поделиться идеей

**Есть свой Doom?** Положи `doom.wad` или `doom2.wad` из своей копии в Steam или GOG в папку `doosu` (в настройках есть кнопка, которая её открывает) и выбери его в «Игровых данных».

doosu! говорит на всех языках, что и osu!.

<p align="center"><img src="../settings.jpg" alt="Настройки doosu! в osu!: игровые данные и шесть слотов сохранения, рядом группы Звук, Управление и экран, Поддержка" width="700"></p>

## Управление

| | |
| --- | --- |
| Движение | W / S или ↑ / ↓ |
| Стрейф | A / D |
| Поворот | Мышь или ← / → |
| Огонь | Левая кнопка мыши или Ctrl |
| Использовать / открыть | E или Пробел |
| Шаг | Зажми Shift |
| Стрейф мышью | Зажми Alt |
| Оружие | 1–7 или колёсико мыши |
| Автокарта | Tab |

Все клавиши можно переназначить в настройках клавиш osu!.

## Обратная связь

Нашёл ошибку или есть идея? Используй кнопки в группе **Поддержка** в настройках или [открой issue](https://github.com/egehankara/doosu/issues/new/choose). Если doosu! тебе понравился, ⭐ очень поможет.

<details>
<summary><b>Сборка из исходников</b></summary>

<br>

Нужен .NET 10 SDK. `install.sh` собирает режим и копирует его в `~/.local/share/osu/rulesets` (Linux).

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## Благодарности

- Движок Doom: [ManagedDoom](https://github.com/sinshu/managed-doom), встроенный в режим
- Музыка: [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) и звуковой шрифт TimGM6mb (GPL 2), см. [licenses](../../licenses)
- Игровые данные и скриншоты: [Freedoom](https://freedoom.github.io) ([BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc))

Лицензия: [GNU GPL версии 2 или новее](../../LICENCE), как и у ManagedDoom.

<sub>Doom — товарный знак id Software. doosu! не связан ни с id Software, ни с osu!.</sub>
