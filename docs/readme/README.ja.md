<p align="center">
  <img src="../logo/doosu.svg" alt="doosu! のロゴ：白い円の中にある、赤い目の白いドクロのドット絵" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>ビートマップの曲に合わせて遊ぶ Doom。</b><br>
  <a href="https://github.com/ppy/osu">osu!lazer</a> 用のルールセット：どのマップも Doom のステージになり、出口を目指して戦う間ずっと曲が流れます。
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <b>日本語</b> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../gameplay.jpg" alt="osu!lazer で動く doosu!：Doom のステージに osu! のスコアと精度が重なっている">
</p>

## インストール

1. [最新リリース](https://github.com/egehankara/doosu/releases/latest)から **`osu.Game.Rulesets.Doosu.dll`** をダウンロードします。
2. osu! で **設定 > 一般** を開き、**osu! フォルダを開く** をクリックします。
3. その中の **`rulesets`** フォルダを開き（なければ作成）、`.dll` を入れます。
4. osu! を再起動します。上部のルールセット一覧に、ドクロのアイコンで doosu! が表示されます。
5. doosu! と好きなビートマップを選びます。初回は [Freedoom](https://freedoom.github.io)（約 24 MB）を自動でダウンロードします。

更新するときは `.dll` を置き換え、削除するときは消すだけです。セーブデータは残ります。Linux で開発・テストしています。

## 遊び方

- 🗺️ **1 マップ = 1 ステージ。** 出口に着くまで曲がループします。
- 💾 **ゲームはマップをまたいで続きます：** 武器、弾薬、体力、アーマーを 6 つのセーブスロットに保存。
- ❤️ **Doom の体力があなたの体力。** 死ぬとマップ失敗です。
- ⭐ **★の数が難易度を決めます：** *I'm Too Young to Die*（Easy）から *Nightmare!*（6.5★ 以上）まで。
- 🎵 **曲のヒットサウンドが** Doom の効果音に重なって鳴ります。Doom 本来の音楽に切り替えることもできます。
- 📖 **エピソードの最後にはストーリーが** リザルトの前に表示されます。

## スコア

<img src="../results.jpg" alt="osu! のリザルト画面に表示された doosu! のスコア：キル、アイテム、シークレット、ステージの集計" width="100%">

キル、アイテム、シークレットが osu! のヒット判定の代わりになります。その平均が精度なので、**SS は 3 つすべて 100% という意味**です。リザルトにはステージ、難易度、パータイムと比べたタイム、そのステージと難易度での自己ベストが表示されます。

## Mod

**難しくする：** Fast Monsters（×1.12）、Respawn（×1.06）、Pistol Start（どのレベルもピストルだけで開始）、Sudden Death（最初のダメージで失敗）。Double Time と Nightcore（Doom も曲と同じ速さで動く、1.5×で×1.12）。Perfect（キル、アイテム、シークレットをすべて取らずに出口に着くと失敗）。**変換：** Difficulty Adjust（Doom の難易度を自分で選ぶ。譜面本来の難易度より 1 段低いごとにスコア ×0.8）。**易しくする：** No Fail（死ぬとレベルをやり直し）、No Monsters（×0.1）。**チート：** God Mode、Infinite Ammo、All Weapons。**お楽しみ：** Mirror（左右反転）、Moonwalk（前後反転）、Drunk（視点が揺れる）、Turbo（2倍の速さで走る）、Unload。Turbo、Drunk、Unload には設定があります：走る速さ、揺れの強さと速さ、1発ごとの弾数。No Fail、No Monsters、チート、お楽しみ Mod のスコアは自己ベストに記録されません。Nightmare! には Fast Monsters と Respawn が最初から含まれています。

## 設定

**設定 > doosu!** にあります：

- **ゲーム：** ゲームデータと、選択・名前変更・削除ができる 6 つのセーブスロット
- **サウンド：** ビートマップの曲か Doom の音楽、ヒットサウンド（曲のときだけ。Doom の音楽ではオフ）
- **操作と表示：** マウス速度、画面サイズ、明るさ、アスペクト比
- **サポート：** バグ報告やアイデアの共有

**Doom を持っていますか？** Steam や GOG 版の `doom.wad` か `doom2.wad` を `doosu` フォルダに入れ（設定にフォルダを開くボタンがあります）、ゲームデータで選んでください。

doosu! は osu! が対応するすべての言語で表示されます。

新しいバージョンが出ると doosu! がお知らせします。**設定 > doosu!** でオフにできます。

<p align="center"><img src="../settings.jpg" alt="osu! 内の doosu! の設定：ゲームデータと 6 つのセーブスロット、その横にサウンド、操作と表示、サポートのグループ" width="700"></p>

## 操作

| | |
| --- | --- |
| 移動 | W / S または ↑ / ↓ |
| 横移動 | A / D |
| 旋回 | マウス または ← / → |
| 射撃 | マウス左ボタン または Ctrl |
| 使う / 開ける | E または Space |
| 歩く | Shift を押し続ける |
| マウスで横移動 | Alt を押し続ける |
| 武器 | 1〜7 またはマウスホイール |
| オートマップ | Tab |

すべてのキーは osu! のキー設定で変更できます。

## フィードバック

バグを見つけた、またはアイデアがありますか？ 設定の **サポート** グループのボタンを使うか、[issue を作成](https://github.com/egehankara/doosu/issues/new/choose)してください。doosu! を気に入ったら ⭐ をもらえると助かります。

<details>
<summary><b>ソースからビルド</b></summary>

<br>

.NET 10 SDK が必要です。`install.sh` がルールセットをビルドし、`~/.local/share/osu/rulesets` にコピーします（Linux）。

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## クレジット

- Doom エンジン：[ManagedDoom](https://github.com/sinshu/managed-doom)（ルールセットに組み込み）
- 音楽：[MeltySynth](https://github.com/sinshu/meltysynth)（MIT）と TimGM6mb サウンドフォント（GPL 2）、[licenses](../../licenses) を参照
- ゲームデータとスクリーンショット：[Freedoom](https://freedoom.github.io)（[BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc)）

ManagedDoom と同じく [GNU GPL バージョン 2 以降](../../LICENCE)でライセンスされています。

<sub>Doom は id Software の商標です。doosu! は id Software および osu! とは関係ありません。</sub>
