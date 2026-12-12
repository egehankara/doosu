<p align="center">
  <img src="../logo/doosu.svg" alt="doosu! 标志：白色圆环中一个红眼睛的白色像素骷髅" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>跟着你的谱面音乐玩 Doom。</b><br>
  一个 <a href="https://github.com/ppy/osu">osu!lazer</a> 的游戏模式：每张图都是一关 Doom，你一路杀向出口时，歌曲一直在播放。
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <b>简体中文</b>
</p>

<p align="center">
  <img src="../gameplay.jpg" alt="osu!lazer 中的 doosu!：Doom 的一个关卡，上面叠着 osu! 的分数和准确率">
</p>

## 安装

1. 从[最新版本](https://github.com/egehankara/doosu/releases/latest)下载 **`osu.Game.Rulesets.Doosu.dll`**。
2. 在 osu! 中打开 **设置 > 常规**，点击 **打开 osu! 文件夹**。
3. 打开其中的 **`rulesets`** 文件夹（没有的话就新建一个），把 `.dll` 放进去。
4. 重启 osu!。doosu! 会以骷髅图标出现在顶部的游戏模式列表中。
5. 选择 doosu! 和任意谱面。第一次运行时，它会自动下载 [Freedoom](https://freedoom.github.io)（约 24 MB）。

更新时替换 `.dll`；要卸载 doosu!，删除它即可。你的存档会保留。在 Linux 上开发和测试。

## 玩法

- 🗺️ **一张图，一关。** 歌曲循环播放，直到你到达出口。
- 💾 **游戏在图与图之间延续：** 武器、弹药、生命值和护甲，保存在六个存档位中。
- ❤️ **Doom 的生命值就是你的生命值。** 死亡即该图失败。
- ⭐ **星数决定难度，** 从 *I'm Too Young to Die*（Easy）到 *Nightmare!*（6.5★ 及以上）。
- 🎵 **歌曲的打击音效** 叠加在 Doom 的音效之上播放，也可以切换为 Doom 自己的音乐。
- 📖 **章节结尾会讲述它的故事，** 在结算之前。

## 分数

<img src="../results.jpg" alt="osu! 结算界面中的 doosu! 分数：击杀、物品、秘密和关卡统计" width="100%">

击杀、物品和秘密取代了 osu! 的打击判定。三者的平均值就是你的准确率，所以 **SS 意味着三项都是 100%**。结算会显示关卡、难度、你的用时与标准时间（par）的对比，以及你在该关卡和难度下的个人最佳。

## 模组

**更难：** Fast Monsters（×1.12）、Respawn（×1.06）、Pistol Start（每关只带手枪开始）、Sudden Death（第一次受伤即失败）。Double Time 和 Nightcore（Doom 与歌曲同速运行，1.5× 时 ×1.12）。Perfect（未拿到全部击杀、物品和秘密就到达出口即失败）。**转换：** Difficulty Adjust（自己选择 Doom 难度；每比谱面本身的难度低一级，分数 ×0.8）。**更易：** No Fail（死亡后重开关卡）、No Monsters（×0.1）。**作弊：** God Mode、Infinite Ammo、All Weapons。**娱乐：** Mirror（左右互换）、Moonwalk（前后互换）、Drunk（视角摇晃）、Turbo（奔跑速度翻倍）、Unload。Turbo、Drunk 和 Unload 可以调整：奔跑速度、摇晃强度和速度、每发弹药。使用 No Fail、No Monsters、作弊或娱乐模组的成绩不计入个人最佳。Nightmare! 已包含 Fast Monsters 和 Respawn。

## 设置

在 **设置 > doosu!** 中：

- **游戏：** 游戏数据，以及六个可选择、命名或删除的存档位
- **声音：** 谱面的歌曲或 Doom 的音乐，以及打击音效（仅限歌曲：使用 Doom 的音乐时关闭）
- **操作与显示：** 鼠标速度、视野大小、亮度和画面比例
- **支持：** 报告错误或分享想法

**有 Doom 吗？** 把你在 Steam 或 GOG 上的 `doom.wad` 或 `doom2.wad` 放进 `doosu` 文件夹（设置里有打开它的按钮），然后在游戏数据中选择它。

doosu! 支持 osu! 的所有语言。

doosu! 会在新版本发布时提醒你；可以在 **设置 > doosu!** 中关闭。

<p align="center"><img src="../settings.jpg" alt="osu! 中的 doosu! 设置：游戏数据和六个存档位，旁边是声音、操作与显示、支持三组" width="700"></p>

## 操作

| | |
| --- | --- |
| 移动 | W / S 或 ↑ / ↓ |
| 平移 | A / D |
| 转向 | 鼠标 或 ← / → |
| 开火 | 鼠标左键 或 Ctrl |
| 使用 / 打开 | E 或 空格 |
| 慢走 | 按住 Shift |
| 用鼠标平移 | 按住 Alt |
| 武器 | 1 到 7 或鼠标滚轮 |
| 自动地图 | Tab |

所有按键都可以在 osu! 的按键绑定中修改。

## 反馈

发现了错误或有想法？使用设置中 **支持** 组里的按钮，或者[提交 issue](https://github.com/egehankara/doosu/issues/new/choose)。如果你喜欢 doosu!，一个 ⭐ 会很有帮助。

<details>
<summary><b>从源码构建</b></summary>

<br>

需要 .NET 10 SDK。`install.sh` 会构建游戏模式并复制到 `~/.local/share/osu/rulesets`（Linux）。

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## 致谢

- Doom 引擎：[ManagedDoom](https://github.com/sinshu/managed-doom)，直接编译进游戏模式
- 音乐：[MeltySynth](https://github.com/sinshu/meltysynth)（MIT）与 TimGM6mb 音色库（GPL 2），见 [licenses](../../licenses)
- 游戏数据与截图：[Freedoom](https://freedoom.github.io)（[BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc)）

与 ManagedDoom 一样，采用 [GNU GPL 第 2 版或更高版本](../../LICENCE)授权。

<sub>Doom 是 id Software 的商标。doosu! 与 id Software 和 osu! 均无关联。</sub>
