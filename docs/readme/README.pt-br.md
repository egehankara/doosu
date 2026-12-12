<p align="center">
  <img src="../logo/doosu.svg" alt="Logo do doosu!: uma caveira branca de pixels com olhos vermelhos dentro de um círculo branco" width="140">
</p>

<h1 align="center">doosu!</h1>

<p align="center">
  <b>Doom no ritmo dos seus beatmaps.</b><br>
  Um modo de jogo para o <a href="https://github.com/ppy/osu">osu!lazer</a>: cada mapa é uma fase de Doom, e a música toca enquanto você abre caminho até a saída.
</p>

<p align="center">
  <a href="../../README.md">English</a> · <a href="README.tr.md">Türkçe</a> · <a href="README.ru.md">Русский</a> · <a href="README.pl.md">Polski</a> · <a href="README.de.md">Deutsch</a> · <a href="README.fr.md">Français</a> · <a href="README.es.md">Español</a> · <b>Português (Brasil)</b> · <a href="README.ja.md">日本語</a> · <a href="README.ko.md">한국어</a> · <a href="README.zh.md">简体中文</a>
</p>

<p align="center">
  <img src="../gameplay.jpg" alt="doosu! no osu!lazer: uma fase de Doom, com a pontuação e a precisão do osu! por cima">
</p>

## Instalação

1. Baixe **`osu.Game.Rulesets.Doosu.dll`** da [versão mais recente](https://github.com/egehankara/doosu/releases/latest).
2. No osu!, vá em **Configurações > Geral** e clique em **Abrir pasta do osu!**.
3. Abra ali a pasta **`rulesets`** (crie se não existir) e coloque o `.dll` dentro.
4. Reinicie o osu!. O doosu! aparece na lista de modos no topo, com o ícone de caveira.
5. Escolha o doosu! e qualquer beatmap. Na primeira vez, ele baixa o [Freedoom](https://freedoom.github.io) (cerca de 24 MB) sozinho.

Para atualizar, substitua o `.dll`; para remover o doosu!, apague-o. Seus jogos salvos são mantidos. Feito e testado no Linux.

## Como se joga

- 🗺️ **Um mapa, uma fase.** A música se repete até você chegar à saída.
- 💾 **Seu jogo continua** de mapa em mapa: armas, munição, vida e armadura, em seis espaços de salvamento.
- ❤️ **A vida no Doom é a sua vida.** Se morrer, você falha o mapa.
- ⭐ **As estrelas definem a dificuldade,** de *I'm Too Young to Die* (Easy) a *Nightmare!* (6.5★ ou mais).
- 🎵 **Os hitsounds da música tocam** sobre os efeitos sonoros do Doom, ou troque para a música do próprio Doom.
- 📖 **Os finais de episódio contam sua história** antes dos resultados.

## Pontuação

<img src="../results.jpg" alt="A tela de resultados do osu! com uma pontuação do doosu!: inimigos, itens, segredos e o resumo da fase" width="100%">

Inimigos, itens e segredos substituem os resultados de acerto do osu!. A média deles é a sua precisão, então **SS significa 100% nos três**. Os resultados mostram a fase, a dificuldade, seu tempo contra o tempo par e seus recordes naquela fase e dificuldade.

## Mods

**Mais difíceis:** Fast Monsters (×1,12), Respawn (×1,06), Pistol Start (cada fase começa só com a pistola), Sudden Death (o primeiro dano faz falhar). Double Time e Nightcore (o Doom roda tão rápido quanto a música, ×1,12 em 1,5×). Perfect (chegar à saída sem todos os abates, itens e segredos faz falhar). **Conversão:** Difficulty Adjust (você escolhe a dificuldade do Doom; cada nível abaixo da dificuldade do mapa dá ×0,8 de pontuação). **Mais fáceis:** No Fail (morrer reinicia a fase), No Monsters (×0,1). **Trapaças:** God Mode, Infinite Ammo, All Weapons. **Diversão:** Mirror (esquerda e direita trocadas), Moonwalk (frente e trás trocadas), Drunk (a visão balança), Turbo (corre duas vezes mais rápido), Unload. Turbo, Drunk e Unload têm ajustes: velocidade de corrida, força e velocidade do balanço, munição por tiro. Com No Fail, No Monsters, trapaças ou mods de diversão a pontuação não conta para recordes pessoais. Nightmare! já inclui Fast Monsters e Respawn.

## Configurações

Em **Configurações > doosu!**:

- **Jogo:** os dados do jogo e seis espaços de salvamento para escolher, nomear ou apagar
- **Som:** a música do beatmap ou a música do Doom, e os hitsounds (só com a música do beatmap: com a música do Doom ficam desligados)
- **Controles e exibição:** velocidade do mouse, tamanho da visão, brilho e proporção da tela
- **Suporte:** relatar um bug ou compartilhar uma ideia

**Tem o Doom?** Coloque o `doom.wad` ou `doom2.wad` da sua cópia da Steam ou GOG na pasta `doosu` (as configurações têm um botão que a abre) e escolha-o em Dados do jogo.

O doosu! fala todos os idiomas do osu!.

O doosu! avisa quando sai uma versão nova; dá para desligar isso em **Configurações > doosu!**.

<p align="center"><img src="../settings.jpg" alt="As configurações do doosu! no osu!: dados do jogo e seis espaços de salvamento, ao lado dos grupos Som, Controles e exibição, e Suporte" width="700"></p>

## Controles

| | |
| --- | --- |
| Mover | W / S ou ↑ / ↓ |
| Andar de lado | A / D |
| Virar | Mouse ou ← / → |
| Atirar | Botão esquerdo do mouse ou Ctrl |
| Usar / abrir | E ou Espaço |
| Andar devagar | Segure Shift |
| Andar de lado com o mouse | Segure Alt |
| Armas | 1 a 7 ou roda do mouse |
| Automapa | Tab |

Todas as teclas podem ser alteradas nas teclas de atalho do osu!.

## Feedback

Achou um bug ou tem uma ideia? Use os botões do grupo **Suporte** nas configurações, ou [abra uma issue](https://github.com/egehankara/doosu/issues/new/choose). Se você curtiu o doosu!, uma ⭐ ajuda.

<details>
<summary><b>Compilar a partir do código</b></summary>

<br>

Requer o SDK do .NET 10. O `install.sh` compila o modo e o copia para `~/.local/share/osu/rulesets` (Linux).

```sh
git clone --recursive https://github.com/egehankara/doosu.git
cd doosu
./install.sh
```

</details>

## Créditos

- Motor do Doom: [ManagedDoom](https://github.com/sinshu/managed-doom), compilado dentro do modo
- Música: [MeltySynth](https://github.com/sinshu/meltysynth) (MIT) com a soundfont TimGM6mb (GPL 2), veja [licenses](../../licenses)
- Dados do jogo e capturas de tela: [Freedoom](https://freedoom.github.io) ([BSD](https://github.com/freedoom/freedoom/blob/master/COPYING.adoc))

Licenciado sob a [GNU GPL, versão 2 ou posterior](../../LICENCE), como o ManagedDoom.

<sub>Doom é uma marca da id Software. O doosu! não é afiliado à id Software nem ao osu!.</sub>
