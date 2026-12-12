<p align="center">
  <img src="../logo/doosu.svg" alt="doosu! 로고: 흰 원 안에 있는 빨간 눈의 흰색 픽셀 해골" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>비트맵 음악에 맞춰 즐기는 Doom.</b><br>
  <a href="https://github.com/ppy/osu">osu!lazer</a>용 룰셋: 모든 맵이 Doom의 레벨이 되고, 출구까지 싸워 나가는 동안 노래가 흐릅니다.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <a href="README.pt-br.md">Português (Brasil)</a> · <a href="README.ja.md">日本語</a> · <b>한국어</b> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../gameplay.jpg" alt="osu!lazer의 doosu!: Doom 레벨 위에 osu!의 점수와 정확도가 표시된 모습">
</p>

## 설치

1. [최신 릴리스](https://github.com/egehankara/doosu/releases/latest)에서 **`osu.Game.Rulesets.Doosu.dll`** 을 다운로드합니다.
2. osu!에서 **설정 > 일반** 으로 가서 **osu! 폴더 열기** 를 누릅니다.
3. 그 안의 **`rulesets`** 폴더를 열고 (없으면 만들고) `.dll` 을 넣습니다.
4. osu!를 다시 시작합니다. 위쪽 룰셋 목록에 해골 아이콘으로 doosu!가 나타납니다.
5. doosu!와 아무 비트맵이나 고릅니다. 처음에는 [Freedoom](https://freedoom.github.io)(약 24 MB)을 알아서 다운로드합니다.

업데이트하려면 `.dll` 을 바꾸고, 삭제하려면 지우면 됩니다. 저장된 게임은 유지됩니다. Linux에서 만들고 테스트했습니다.

## 플레이 방법

- 🗺️ **맵 하나가 레벨 하나.** 출구에 도착할 때까지 노래가 반복됩니다.
- 💾 **게임은 맵에서 맵으로 이어집니다:** 무기, 탄약, 체력, 아머를 6개의 저장 슬롯에 보관합니다.
- ❤️ **Doom의 체력이 곧 당신의 체력.** 죽으면 맵을 실패합니다.
- ⭐ **별 개수가 난이도를 정합니다:** *I'm Too Young to Die*(Easy)부터 *Nightmare!*(6.5★ 이상)까지.
- 🎵 **노래의 히트사운드가** Doom의 효과음 위로 재생됩니다. Doom 자체 음악으로 바꿀 수도 있습니다.
- 📖 **에피소드 엔딩은 이야기를 들려줍니다,** 결과 화면 전에.

## 점수

<img src="../results.jpg" alt="doosu! 점수가 표시된 osu! 결과 화면: 처치, 아이템, 비밀, 레벨 집계" width="100%">

처치, 아이템, 비밀이 osu!의 판정을 대신합니다. 이 셋의 평균이 정확도이므로, **SS는 셋 모두 100%라는 뜻**입니다. 결과 화면에는 레벨, 난이도, 파 타임과 비교한 시간, 그리고 그 레벨과 난이도의 개인 최고 기록이 표시됩니다.

## 모드

**어렵게:** Fast Monsters (×1.12), Respawn (×1.06), Pistol Start (모든 레벨을 권총만 들고 시작), Sudden Death (첫 피해에 실패). Double Time과 Nightcore (Doom도 노래와 같은 속도로 진행, 1.5×에서 ×1.12). Perfect (처치, 아이템, 비밀을 모두 채우지 않고 출구에 도착하면 실패). **변환:** Difficulty Adjust (Doom 난이도를 직접 선택, 맵 본래 난이도보다 한 단계 낮을 때마다 점수 ×0.8). **쉽게:** No Fail (죽으면 레벨 재시작), No Monsters (×0.1). **치트:** God Mode, Infinite Ammo, All Weapons. **재미:** Mirror (좌우 반전), Moonwalk (앞뒤 반전), Drunk (시야가 흔들림), Turbo (두 배 빠르게 달리기), Unload. Turbo, Drunk, Unload에는 설정이 있습니다: 달리기 속도, 흔들림 세기와 속도, 발당 탄약. No Fail, No Monsters, 치트 또는 재미 모드 점수는 개인 최고 기록에 포함되지 않습니다. Nightmare!에는 Fast Monsters와 Respawn이 이미 포함되어 있습니다.

## 설정

**설정 > doosu!** 에서:

- **게임:** 게임 데이터, 그리고 고르고 이름 짓고 지울 수 있는 6개의 저장 슬롯
- **소리:** 비트맵의 노래 또는 Doom의 음악, 그리고 히트사운드 (노래일 때만, Doom의 음악에서는 꺼짐)
- **조작과 화면:** 마우스 속도, 시야 크기, 밝기, 화면 비율
- **지원:** 버그 신고 또는 아이디어 공유

**Doom이 있나요?** Steam이나 GOG 버전의 `doom.wad` 또는 `doom2.wad` 를 `doosu` 폴더에 넣고 (설정에 폴더를 여는 버튼이 있습니다) 게임 데이터에서 고르세요.

doosu!는 osu!가 지원하는 모든 언어를 지원합니다.

새 버전이 나오면 doosu!가 알려 줍니다. **설정 > doosu!** 에서 끌 수 있습니다.

<p align="center"><img src="../settings.jpg" alt="osu!의 doosu! 설정: 게임 데이터와 6개의 저장 슬롯, 옆에 소리, 조작과 화면, 지원 그룹" width="700"></p>

## 조작

| | |
| --- | --- |
| 이동 | W / S 또는 ↑ / ↓ |
| 옆걸음 | A / D |
| 회전 | 마우스 또는 ← / → |
| 사격 | 마우스 왼쪽 버튼 또는 Ctrl |
| 사용 / 열기 | E 또는 Space |
| 걷기 | Shift 누르고 있기 |
| 마우스로 옆걸음 | Alt 누르고 있기 |
| 무기 | 1~7 또는 마우스 휠 |
| 자동 지도 | Tab |

모든 키는 osu!의 키 설정에서 바꿀 수 있습니다.

## 피드백

버그를 찾았거나 아이디어가 있나요? 설정의 **지원** 그룹 버튼을 쓰거나 [issue를 열어 주세요](https://github.com/egehankara/doosu/issues/new/choose). doosu!가 마음에 든다면 ⭐ 하나가 큰 힘이 됩니다.

<details>
<summary><b>소스에서 빌드하기</b></summary>

<br>

.NET 10 SDK가 필요합니다. `install.sh` 가 룰셋을 빌드해서 `~/.local/share/osu/rulesets` 에 복사합니다 (Linux).

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## 크레딧

- Doom 엔진: [ManagedDoom](https://github.com/sinshu/managed-doom), 룰셋 안에 컴파일됨
- 음악: [MeltySynth](https://github.com/sinshu/meltysynth) (MIT)와 TimGM6mb 사운드폰트 (GPL 2), [licenses](../../licenses) 참조
- 게임 데이터와 스크린샷: [Freedoom](https://freedoom.github.io) ([BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc))

ManagedDoom과 같이 [GNU GPL 버전 2 이상](../../LICENCE)으로 배포됩니다.

<sub>Doom은 id Software의 상표입니다. doosu!는 id Software 및 osu!와 관련이 없습니다.</sub>
