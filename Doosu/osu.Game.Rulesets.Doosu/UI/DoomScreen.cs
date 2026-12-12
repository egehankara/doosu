// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using ManagedDoom;
using Sprite = osu.Framework.Graphics.Sprites.Sprite;
using Texture = osu.Framework.Graphics.Textures.Texture;
using OsuPlayer = osu.Game.Screens.Play.Player;
using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Audio.Track;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.Timing;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.Textures;
using osu.Framework.Input;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Input.Handlers.Mouse;
using osu.Framework.Input.StateChanges;
using osu.Framework.Localisation;
using osu.Framework.Logging;
using osu.Framework.Platform;
using osu.Framework.Screens;
using osu.Framework.Testing;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Rulesets.Doosu.Configuration;
using osu.Game.Rulesets.Doosu.Engine;
using osu.Game.Rulesets.Doosu.Localisation;
using osu.Game.Rulesets.Doosu.Mods;
using osu.Game.Rulesets.Doosu.Scoring;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Scoring;
using osu.Game.Screens.Play;
using osu.Game.Screens.Play.HUD;
using osuTK;
using SixLabors.ImageSharp.PixelFormats;

namespace osu.Game.Rulesets.Doosu.UI
{
    /// <summary>
    /// Runs Doom and shows its picture. A map is one Doom level, played from its start as the chosen save slot
    /// (<see cref="DoomSave"/>) has it: reaching its exit saves the next level and what the player carries, and completes
    /// the map. Dying or leaving the map saves nothing, so trying again starts the level again. Doom runs in real time while osu! is not paused, so
    /// it goes on after the beatmap's song ends (see <see cref="SongPlayer"/>).
    /// </summary>
    public partial class DoomScreen : CompositeDrawable, IKeyBindingHandler<DoosuAction>
    {
        /// <summary>Doom's game logic always runs at 35 tics a second.</summary>
        private const double tic_length = 1000.0 / 35;

        /// <summary>After a long stall (loading, a lag spike), skip ahead rather than run many tics at once.</summary>
        private const int max_tics_per_frame = 5;

        private readonly DoomInput input = new DoomInput();

        /// <summary>What the map's mods change in Doom.</summary>
        public readonly DoosuModOptions Mods;

        public DoomScreen(DoosuModOptions mods = default)
        {
            Mods = mods;
            input.Mirror = mods.Mirror;
            input.Moonwalk = mods.Moonwalk;
            input.Drunk = mods.Drunk;
            input.Turbo = mods.Turbo;
            input.TurboSpeed = mods.TurboSpeed;
            input.DrunkStrength = mods.DrunkStrength;
            input.DrunkSpeed = mods.DrunkSpeed;
        }

        /// <summary>What the player carried into the level, given again when it starts over (No Fail, after dying).</summary>
        private DoomInventory? startInventory;

        /// <summary>The level as Doom has it loaded: a new one means the level started over.</summary>
        private World? loadedWorld;

        private ManagedDoom.Doom? doom;
        private GameContent? content;
        private DoomVideo? video;
        private DoomSound? sound;
        private DoomMusic? music;

        /// <summary>Silences the beatmap's song while Doom's music plays.</summary>
        private readonly BindableDouble songMuted = new BindableDouble(0);

        /// <summary>The song <see cref="songMuted"/> silences, which the beatmap may no longer have when the map is left.</summary>
        private Track? mutedSong;

        [Resolved]
        private IBindable<WorkingBeatmap> beatmap { get; set; } = null!;

        private readonly IBindable<bool> paused = new Bindable<bool>();

        private Texture? texture;

        private double untilNextTic;

        /// <summary>Whether Doom's picture has been drawn at all (it is not drawn again while Doom stands still).</summary>
        private bool drawnOnce;

        private bool stoppedForFail;

        /// <summary>Real time, which unlike the gameplay clock goes on after the beatmap's song ends.</summary>
        private readonly Stopwatch realTime = Stopwatch.StartNew();

        private double lastRealTime;

        /// <summary>The IWAD being played, whose save this map starts from and writes.</summary>
        private string? iwadPath;

        /// <summary>The Doom skill (1 to 5) this map plays on.</summary>
        private int skill = DoomSkill.DEFAULT;

        private bool skillShown;

        /// <summary>Whether Doom is showing the story text that follows the level just finished (an episode's end).</summary>
        public bool StoryShowing { get; private set; }

        private Drawable? storyHint;

        private bool isDoom2;

        /// <summary>What the player carries into the level, given once the level has loaded.</summary>
        private DoomInventory? inventoryToGive;

        /// <summary>The save slot this map plays in (1 to 6), and what is in it.</summary>
        private int slot = 1;

        private DoomSave slotSave = new DoomSave();

        /// <summary>The slot's play time before this map, and how long Doom has run since.</summary>
        private double playTimeBefore;

        private double playedMilliseconds;

        /// <summary>osu!'s player around this map, and the screen stack it is in, to know when the map is over.</summary>
        private OsuPlayer? osuPlayer;

        private ScreenStack? screenStack;

        /// <summary>Whether the level's exit has been reached (and the save written). Doom then waits on its tally screen.</summary>
        public bool LevelFinished { get; private set; }

        /// <summary>The level this map plays, such as "E1M2", once Doom has started.</summary>
        public string? LevelName { get; private set; }

        /// <summary>The running Doom, for tests.</summary>
        internal ManagedDoom.Doom? Engine => doom;

        /// <summary>Doom's music, if it is the one playing, for tests.</summary>
        internal DoomMusic? Music => music;

        /// <summary>doosu!'s settings as this map has them, for tests.</summary>
        internal DoosuRulesetConfigManager? Config => config;

        [Resolved]
        private Storage storage { get; set; } = null!;

        [Resolved]
        private HealthProcessor? healthProcessor { get; set; }

        [Resolved]
        private ScoreProcessor? scoreProcessor { get; set; }

        [Resolved]
        private IGameplayClock? gameplayClock { get; set; }

        [Resolved]
        private GameplayState? gameplayState { get; set; }

        [Resolved]
        private GameHost host { get; set; } = null!;

        // osu! makes it available under its own type, not as IRulesetConfigManager.
        [Resolved]
        private DoosuRulesetConfigManager? config { get; set; }

        private readonly BindableDouble mouseSensitivity = new BindableDouble(1);

        private readonly BindableInt viewSize = new BindableInt(7);

        private readonly BindableInt brightness = new BindableInt(2);

        private readonly Bindable<DoosuAspectRatio> aspectRatio = new Bindable<DoosuAspectRatio>();

        /// <summary>Doom's picture on screen.</summary>
        private Sprite? picture;

        /// <summary>The input manager at the top of the game, which holds the real mouse position.</summary>
        private UserInputManager? userInputManager;

        /// <summary>osu!'s mouse input, whose "High precision mouse" setting decides how mouse look can work.</summary>
        private MouseHandler? mouseHandler;

        /// <summary>Whether "High precision mouse" was off and doosu switched it on for playing.</summary>
        private bool switchedOnRelativeMode;

        /// <summary>Where the mouse was last frame while playing, or null when not playing.</summary>
        private Vector2? lastMousePosition;

        [BackgroundDependencyLoader]
        private void load(IRenderer renderer, AudioManager audio)
        {
            try
            {
                iwadPath = WadLocator.Find(storage, config?.Get<string>(DoosuRulesetSetting.GameData));
            }
            catch (Exception e)
            {
                // The doosu folder cannot be read (a file in its place, no permission).
                Logger.Error(e, "doosu could not look for game data");
                showMessage(DoosuStrings.DoomCouldNotStart(e.Message));
                return;
            }

            if (iwadPath == null)
            {
                showMessage(FreedoomInstall.IsDownloading
                    ? DoosuStrings.StillDownloading
                    : DoosuStrings.NoGameData(WadLocator.GetFolder(storage)));
                return;
            }

            try
            {
                // The level the chosen slot is in, or a new game's first, on the skill the beatmap's star rating picks.
                slot = Math.Clamp(config?.Get<int>(DoosuRulesetSetting.SaveSlot) ?? 1, 1, DoomSave.SLOT_COUNT);
                var save = DoomSave.Load(storage, iwadPath, slot);

                using (var probe = new Wad(iwadPath))
                {
                    isDoom2 = probe.GameMode == GameMode.Commercial;

                    // A level this IWAD does not have (a save from another version of it): start a new game, keeping the name.
                    if (save != null && probe.GetLumpNumber(save.LevelName(isDoom2)) == -1)
                        save = new DoomSave { Name = save.Name, PlayTimeSeconds = save.PlayTimeSeconds };
                }

                save ??= new DoomSave();
                Logger.Log($"doosu plays in save slot {slot} ({save.LevelName(isDoom2)})");
                slotSave = save;
                playTimeBefore = save.PlayTimeSeconds;
                // Pistol Start: every level with only the pistol, though the save still carries on what the player has.
                startInventory = inventoryToGive = Mods.PistolStart ? null : save.Inventory;
                LevelName = save.LevelName(isDoom2);
                skill = Mods.Skill ?? DoomSkill.ForStars(beatmap.Value.BeatmapInfo.StarRating);
                Logger.Log($"doosu plays on skill {skill} ({DoomSkill.Name(skill)})");

                var args = new CommandLineArgs(new[] { "-iwad", iwadPath, "-skill", skill.ToString() }.Concat(save.WarpArguments(isDoom2)).Concat(Mods.Arguments).ToArray());
                Logger.Log($"doosu plays with Doom options: {string.Join(' ', Mods.Arguments)}");
                var doomConfig = new Config();

                content = new GameContent(args);
                video = new DoomVideo(doomConfig, content);
                sound = new DoomSound(content, audio);

                if (config?.Get<DoosuMusic>(DoosuRulesetSetting.Music) == DoosuMusic.DoomMusic)
                {
                    // Double Time and Nightcore: Doom's music keeps their speed and pitch, as the song would.
                    music = new DoomMusic(content, audio) { TrackMods = gameplayState?.Mods.OfType<IApplicableToTrack>().ToArray() ?? Array.Empty<IApplicableToTrack>() };
                    mutedSong = beatmap.Value.Track;
                    mutedSong.AddAdjustment(AdjustableProperty.Volume, songMuted);
                }

                // Without Doom's music (null), the music is the beatmap's song.
                doom = new ManagedDoom.Doom(args, doomConfig, content, video, sound, music, input);
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not start Doom");
                showMessage(DoosuStrings.DoomCouldNotStart(e.Message));
                doom = null;
                return;
            }

            texture = renderer.CreateTexture(video.Width, video.Height, true, TextureFilteringMode.Nearest);

            InternalChild = picture = new Sprite
            {
                Anchor = Anchor.Centre,
                Origin = Anchor.Centre,
                RelativeSizeAxes = Axes.Both,
                Texture = texture,
            };
        }

        private void showMessage(LocalisableString text) => InternalChild = new OsuSpriteText
        {
            Anchor = Anchor.Centre,
            Origin = Anchor.Centre,
            Text = text,
            Font = OsuFont.Default.With(size: 24),
        };

        protected override void LoadComplete()
        {
            base.LoadComplete();

            if (healthProcessor is DoosuHealthProcessor doosuHealth)
                doosuHealth.FailOnDamage = Mods.SuddenDeath;

            userInputManager = this.FindClosestParent<UserInputManager>();
            mouseHandler = host.AvailableInputHandlers.OfType<MouseHandler>().FirstOrDefault();

            // Doom only moves on while the song plays, so its sounds stop with it.
            if (gameplayClock != null)
            {
                paused.BindTo(gameplayClock.IsPaused);
                paused.BindValueChanged(p =>
                {
                    if (p.NewValue)
                        sound?.StopAll();
                });
            }

            config?.BindWith(DoosuRulesetSetting.MouseSensitivity, mouseSensitivity);
            mouseSensitivity.BindValueChanged(s => input.Sensitivity = s.NewValue, true);

            // Changed in the settings while playing (paused), they show at once.
            config?.BindWith(DoosuRulesetSetting.ViewSize, viewSize);
            config?.BindWith(DoosuRulesetSetting.Brightness, brightness);
            config?.BindWith(DoosuRulesetSetting.AspectRatio, aspectRatio);
            aspectRatio.BindValueChanged(a =>
            {
                if (picture == null)
                    return;

                picture.FillMode = a.NewValue == DoosuAspectRatio.Fill ? FillMode.Stretch : FillMode.Fit;
                picture.FillAspectRatio = a.NewValue switch
                {
                    DoosuAspectRatio.Classic => 4f / 3,
                    DoosuAspectRatio.Wide => 16f / 9,
                    _ => 16f / 10,
                };
            }, true);
            viewSize.BindValueChanged(v =>
            {
                if (video != null)
                    video.WindowSize = Math.Clamp(v.NewValue, 0, video.MaxWindowSize);
                redrawWhilePaused();
            }, true);
            brightness.BindValueChanged(b =>
            {
                if (video != null)
                    video.GammaCorrectionLevel = Math.Clamp(b.NewValue, 0, video.MaxGammaCorrectionLevel);
                redrawWhilePaused();
            }, true);

            osuPlayer = this.FindClosestParent<OsuPlayer>();
            screenStack = osuPlayer?.FindClosestParent<ScreenStack>();

            // Doom's status bar shows its health: osu!'s health bar (which follows it) is hidden. So is the song's progress,
            // which says nothing here: the song plays again on doosu!'s own track, and the map ends at the level's exit.
            // Skins can bring their HUD back (the skin editor, changing skin), so they are hidden again now and then.
            hideHud();
            Scheduler.AddDelayed(hideHud, 250, true);

            // Doom never stops for the song's breaks. osu! takes them from the beatmap as it was (not as doosu! converted
            // it, without breaks), so its break overlay would count down over Doom: it is given none.
            if (osuPlayer?.BreakOverlay.BreakTracker is BreakTracker breakTracker)
                breakTracker.Breaks = Array.Empty<BreakPeriod>();

            if (screenStack != null)
            {
                screenStack.ScreenExited += onScreenExited;
                screenStack.ScreenPushed += onScreenPushed;
            }
        }

        private void hideHud()
        {
            if (osuPlayer == null)
                return;

            foreach (var healthBar in osuPlayer.ChildrenOfType<HealthDisplay>())
            {
                healthBar.AlwaysPresent = false;
                healthBar.Alpha = 0;
            }

            // It fades itself in and out with osu!'s HUD: see-through, it stays hidden whatever it does.
            foreach (var progress in osuPlayer.ChildrenOfType<SongProgress>())
                progress.Colour = Colour4.Transparent;
        }

        /// <summary>Called when the map is over for good: osu! went on to the results, or left the map.</summary>
        public event Action? MapLeft;

        /// <summary>
        /// When osu! goes on to the results screen, it hides the map and stops updating it: the music is stopped now,
        /// or it would go on playing.
        /// </summary>
        private void onScreenPushed(IScreen lastScreen, IScreen newScreen)
        {
            if (ReferenceEquals(lastScreen, osuPlayer))
                leaveMap();
        }

        private void leaveMap()
        {
            lastMousePosition = null;
            restoreRelativeMode();
            music?.Silence();
            sound?.StopAll();
            MapLeft?.Invoke();
        }

        protected override void Update()
        {
            base.Update();

            if (doom == null || video == null || texture == null)
                return;

            // The level is over: Doom's tally screen is not shown (osu!'s results take its place), so Doom stops on the
            // level's last picture.
            if (LevelFinished)
                return;

            if (!StoryShowing)
                updateMouse();

            // After failing, Doom's music stops as osu!'s own song does, and so do its sounds.
            music?.Update(gameplayClock?.IsPaused.Value == true || failed);

            if (failed && !stoppedForFail)
            {
                stoppedForFail = true;
                sound?.StopAll();
            }

            double elapsed = elapsedWhilePlaying();
            // Rate mods (Double Time, Nightcore) speed Doom up with the song; play time stays real time.
            untilNextTic += elapsed * (gameplayClock?.GetTrueGameplayRate() ?? 1);
            playedMilliseconds += elapsed;

            // Paused or failed: Doom stands still, and so does its picture, which is not drawn again.
            if (elapsed <= 0 && drawnOnce)
                return;

            try
            {
                int tics = 0;

                while (untilNextTic >= tic_length)
                {
                    untilNextTic -= tic_length;

                    if (++tics > max_tics_per_frame)
                    {
                        untilNextTic %= tic_length;
                        break;
                    }

                    doom.Update();
                    // Every tic: Unload's quicker firing and ammo, and health damage, are per tic.
                    giveInventory();
                    applyCheats();
                    reportHealth();
                    checkLevelFinished();

                    if (LevelFinished)
                        return;
                }

                if (StoryShowing)
                    updateStoryHint();

                reportTally();

                // Draw between the last two tics, so movement stays smooth at any frame rate.
                video.Render(doom, Fixed.FromDouble(Math.Clamp(untilNextTic / tic_length, 0, 1)));
                drawnOnce = true;
            }
            catch (Exception e)
            {
                Logger.Error(e, "Doom stopped");
                showMessage(DoosuStrings.DoomStopped(e.Message));
                doom = null;
                music?.Silence();
                sound?.StopAll();
                return;
            }

            upload();
        }

        /// <summary>
        /// Mouse look: turns by how far the mouse moved since the last frame.
        /// <para>
        /// osu! keeps its cursor inside the window, so at an edge the mouse would stop turning. To prevent that, while
        /// playing osu!'s "High precision mouse" (relative mode) is switched on, which makes the cursor position osu!'s own,
        /// and the cursor is put back at the centre of the screen every frame. (Without relative mode the position comes
        /// from the system, which cannot be moved on Wayland.) The player's own setting is restored when paused or done.
        /// </para>
        /// When paused (or in another window) the mouse is left alone, so the pause menu can be used.
        /// </summary>
        private void updateMouse()
        {
            bool playing = userInputManager != null
                           && gameplayClock?.IsPaused.Value == false
                           && !failed
                           && host.Window?.IsActive.Value != false;

            if (!playing)
            {
                lastMousePosition = null;
                restoreRelativeMode();
                return;
            }

            if (mouseHandler != null && !mouseHandler.UseRelativeMode.Value)
            {
                mouseHandler.UseRelativeMode.Value = true;
                switchedOnRelativeMode = true;
                RelativeModeGuard.SwitchedOn(storage);
            }

            var position = userInputManager!.CurrentState.Mouse.Position;

            // The first frame: nothing to compare with yet.
            // In relative mode osu! multiplies movement by its own cursor sensitivity: take that back out, so only the doosu
            // setting decides how fast Doom turns.
            if (lastMousePosition != null)
                input.AddMouseMovement((position.X - lastMousePosition.Value.X) / (float)Math.Max(0.1, mouseHandler?.Sensitivity.Value ?? 1));

            lastMousePosition = position;

            var centre = userInputManager.ScreenSpaceDrawQuad.Centre;

            if (position != centre)
            {
                new MousePositionAbsoluteInput { Position = centre }.Apply(userInputManager.CurrentState, userInputManager);
                lastMousePosition = centre;
            }
        }

        /// <summary>Gives the player's "High precision mouse" setting back, if doosu switched it on.</summary>
        private void restoreRelativeMode()
        {
            if (!switchedOnRelativeMode || mouseHandler == null)
                return;

            mouseHandler.UseRelativeMode.Value = false;
            switchedOnRelativeMode = false;
            RelativeModeGuard.SwitchedBack(storage);
        }

        /// <summary>
        /// Time to run Doom for this frame: real time while osu! is playing (not paused, failed or before the start). Without
        /// osu!'s player (in tests), the drawable's own clock.
        /// </summary>
        private double elapsedWhilePlaying()
        {
            double now = realTime.Elapsed.TotalMilliseconds;
            double elapsed = now - lastRealTime;
            lastRealTime = now;

            if (gameplayClock == null)
                return Math.Max(0, Clock.ElapsedFrameTime);

            return gameplayClock.IsPaused.Value || failed ? 0 : elapsed;
        }

        /// <summary>
        /// Whether osu! has failed the map (Doom's health ran out). osu! plays its fail animation with the clock still
        /// running, then stops it: Doom stops at once.
        /// </summary>
        private bool failed => osuPlayer?.GameplayState?.HasFailed == true;

        private double playTimeSeconds => playTimeBefore + playedMilliseconds / 1000;

        private void writeSlot()
        {
            // The slot may have been named in the settings meanwhile (while paused): its name is kept.
            if (DoomSave.Load(storage, iwadPath!, slot) is DoomSave onDisk)
                slotSave.Name = onDisk.Name;

            slotSave.SavedAt = DateTimeOffset.Now;
            slotSave.PlayTimeSeconds = playTimeSeconds;
            slotSave.Write(storage, iwadPath!, slot);
        }

        /// <summary>
        /// When the map is left (quit, or tried again), the level is not saved: the next map starts it again from its start.
        /// Only the time played is kept, in a slot that holds a game.
        /// </summary>
        private void onScreenExited(IScreen lastScreen, IScreen newScreen)
        {
            if (!ReferenceEquals(lastScreen, osuPlayer))
                return;

            screenStack!.ScreenExited -= onScreenExited;
            screenStack.ScreenPushed -= onScreenPushed;
            leaveMap();

            if (LevelFinished || iwadPath == null)
                return;

            try
            {
                // A new game that never finished a level stays an empty slot.
                var save = DoomSave.Load(storage, iwadPath, slot);

                if (save != null && save.Episode == slotSave.Episode && save.Map == slotSave.Map)
                {
                    slotSave = save;
                    writeSlot();
                }
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not save the time played");
            }
        }

        /// <summary>Gives the player what the save says they carry, once the level has loaded and they are in it.</summary>
        private void giveInventory()
        {
            // As the level starts, Doom's message line says the skill it is played on.
            if (!skillShown && doom!.State == DoomState.Game && doom.Game.State == GameState.Level)
            {
                skillShown = true;
                doom.Game.World.ConsolePlayer.SendMessage(DoomSkill.Name(skill).ToUpperInvariant());
            }

            if (doom!.State != DoomState.Game || doom.Game.State != GameState.Level)
                return;

            // Doom loaded the level again after the player died (No Fail): they get back what they carried into it.
            if (!ReferenceEquals(loadedWorld, doom.Game.World))
            {
                if (loadedWorld != null)
                {
                    inventoryToGive = startInventory;
                    (healthProcessor as DoosuHealthProcessor)?.LevelRestarted();
                }

                loadedWorld = doom.Game.World;
                unloadAmmo = null;
            }

            if (inventoryToGive == null)
                return;

            inventoryToGive.ApplyTo(doom.Game.World.ConsolePlayer);
            inventoryToGive = null;
        }

        /// <summary>Ammo at the last tic, to see what Unload's shots used.</summary>
        private int[]? unloadAmmo;

        /// <summary>
        /// Unload: while firing, the weapon goes on to its next frame every tic, and every shot uses three times the ammo.
        /// </summary>
        private void unload(ManagedDoom.Player player)
        {
            if (player.AttackDown)
            {
                var weapon = player.PlayerSprites[(int)PlayerSprite.Weapon];
                if (weapon.State != null && weapon.Tics > 1)
                    weapon.Tics = 1;
            }

            if (unloadAmmo != null && !Mods.InfiniteAmmo)
            {
                for (int i = 0; i < unloadAmmo.Length; i++)
                {
                    int used = unloadAmmo[i] - player.Ammo[i];
                    if (used > 0)
                        player.Ammo[i] = Math.Max(0, player.Ammo[i] - (Mods.UnloadAmmo - 1) * used);
                }
            }

            unloadAmmo = (int[])player.Ammo.Clone();
        }

        /// <summary>The cheat mods, kept up every tic while the level is played.</summary>
        private void applyCheats()
        {
            if (!(Mods.Cheats || Mods.Unload) || doom!.State != DoomState.Game || doom.Game.State != GameState.Level)
                return;

            var player = doom.Game.World.ConsolePlayer;

            if (Mods.GodMode)
                player.Cheats |= CheatFlags.GodMode;

            if (Mods.AllWeapons)
            {
                var mode = doom.Options.GameMode;

                for (int i = 0; i < (int)WeaponType.Count; i++)
                {
                    var weapon = (WeaponType)i;

                    // As Doom's own weapons cheat: no plasma gun or BFG in the shareware game, no super shotgun outside Doom II.
                    if (mode == GameMode.Shareware && (weapon == WeaponType.Plasma || weapon == WeaponType.Bfg))
                        continue;
                    if (mode != GameMode.Commercial && weapon == WeaponType.SuperShotgun)
                        continue;

                    player.WeaponOwned[i] = true;
                }
            }

            if (Mods.Unload)
                unload(player);

            if (Mods.InfiniteAmmo)
            {
                for (int i = 0; i < (int)AmmoType.Count; i++)
                    player.Ammo[i] = player.MaxAmmo[i];
            }
        }

        /// <summary>
        /// When Doom leaves the level (for its tally screen, or an episode's ending), saves where the game goes next and
        /// what the player carries there, as Doom itself would carry it on.
        /// </summary>
        private void checkLevelFinished()
        {
            // A fail (Perfect's, or health that ran out) ends the map: no later tic of this frame saves an exit.
            if (LevelFinished || StoryShowing || healthProcessor?.HasFailed == true || doom!.State != DoomState.Game || doom.Game.State == GameState.Level)
                return;

            // Nothing more reaches Doom, so its tally screen is never pressed past into the next level. The mouse is the
            // player's again for osu!'s results (once they show, the map is no longer updated to give it back).
            input.ReleaseAll();
            lastMousePosition = null;
            restoreRelativeMode();

            // Perfect: an exit without everything is a fail, and the slot stays at this level.
            if (Mods.Perfect && DoomTally.From(doom, isDoom2).Accuracy < 1)
            {
                (healthProcessor as DoosuHealthProcessor)?.Fail();
                return;
            }

            // The level's tally, for osu!'s results; Doom's own tally screen is left out.
            reportTally();
            recordBests();

            try
            {
                // The whole game done: the slot starts a new game, keeping its name and time played.
                var next = nextSave() ?? new DoomSave();

                next.Name = slotSave.Name;
                slotSave = next;
                writeSlot();
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not save the game");
            }

            // An episode's end (or one of Doom II's breaks in the story): Doom tells the story before the results.
            if (startStory())
            {
                StoryShowing = true;
                Logger.Log("doosu shows the story text");
                return;
            }

            finishLevel();
        }

        /// <summary>The map is over: osu!'s results come next, and Doom stops on its last picture.</summary>
        private void finishLevel()
        {
            LevelFinished = true;
            StoryShowing = false;
            storyHint?.FadeOut(200);
            music?.Silence();
            sound?.StopAll();
            picture?.FadeColour(osuTK.Graphics.Color4.Gray, 1000, Easing.OutQuint);
        }

        /// <summary>
        /// Whether Doom goes on to a story text after the level just left. Doom goes there itself at an episode's end
        /// (straight from the level); Doom II's texts come after its tally screen, which doosu! skips, so it is started here.
        /// </summary>
        private bool startStory()
        {
            var game = doom!.Game;

            if (game.State == GameState.Finale)
                return true;

            if (game.State != GameState.Intermission || doom.Options.GameMode != GameMode.Commercial)
                return false;

            int map = doom.Options.Map;
            bool secretExit = game.World?.SecretExit == true;

            if (!(map is 6 or 11 or 20 or 30 || (map is 15 or 31 && secretExit)))
                return false;

            // As Doom II does when its tally screen is pressed past on these levels.
            var startFinale = typeof(DoomGame).GetMethod("DoFinale", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            if (startFinale == null)
                return false;

            startFinale.Invoke(game, null);
            return game.State == GameState.Finale;
        }

        /// <summary>Whether the story text is still being written out, letter by letter.</summary>
        private bool storyTyping
        {
            get
            {
                var finale = doom?.Game.Finale;
                return finale != null && finale.Stage == 0 && finale.Count < finale.Text.Length * Finale.TextSpeed;
            }
        }

        /// <summary>Fire or use while the story shows: the whole text at once, then (once it is all there) the results.</summary>
        private void pressDuringStory()
        {
            if (!storyTyping)
            {
                finishLevel();
                return;
            }

            // Doom on to where the text is written out (as fast as it can be, with no tic limit to wait for).
            for (int i = 0; i < 10000 && storyTyping && doom!.Game.State == GameState.Finale; i++)
                doom.Update();

            drawnOnce = false;
        }

        /// <summary>Once the text is all there: how to go on, under Doom's picture.</summary>
        private void updateStoryHint()
        {
            if (storyTyping || storyHint != null)
                return;

            AddInternal(storyHint = new OsuSpriteText
            {
                Anchor = Anchor.BottomCentre,
                Origin = Anchor.BottomCentre,
                Y = -20,
                Text = DoosuStrings.StoryContinue,
                Font = OsuFont.Default.With(size: 20),
                Alpha = 0,
            });
            storyHint.FadeIn(500).Then().FadeTo(0.5f, 800).Then().FadeIn(800).Loop();
        }

        /// <summary>Where the game goes after the level just finished, or null if the whole game is done (start again).</summary>
        private DoomSave? nextSave()
        {
            var options = doom!.Options;
            var player = doom.Game.World.ConsolePlayer;

            if (doom.Game.State == GameState.Intermission)
            {
                // Doom II ends after MAP30 (unless its secret exit is taken, which it has none of).
                if (isDoom2 && options.Map == 30)
                    return null;

                // Doom has worked out the next level (secret exits included), 0-based.
                return new DoomSave
                {
                    Episode = options.Episode,
                    Map = options.IntermissionInfo.NextLevel + 1,
                    // With cheats, the player carries on with what they brought into the level.
                    Inventory = Mods.Cheats ? slotSave.Inventory : DoomInventory.From(player),
                };
            }

            // An episode's ending: the next episode starts with the pistol, as choosing it in Doom's menu does.
            int nextEpisode = options.Episode + 1;

            if (isDoom2 || doom.Options.GameMode == GameMode.Commercial || content!.Wad.GetLumpNumber($"E{nextEpisode}M1") == -1)
                return null;

            return new DoomSave { Episode = nextEpisode, Map = 1 };
        }

        /// <summary>A paused Doom is not drawn again: draw it once more, for a setting that changes the picture.</summary>
        private void redrawWhilePaused() => drawnOnce = false;

        /// <summary>Counts the finished level towards its personal bests.</summary>
        private void recordBests()
        {
            if (doom?.State != DoomState.Game || doom.Game.World == null || iwadPath == null)
                return;

            // Easier mods (No Fail, No Monsters) do not count.
            if (!Mods.CountsForBests)
                return;

            try
            {
                DoomBests.Record(storage, iwadPath, DoomTally.From(doom, isDoom2));
            }
            catch (Exception e)
            {
                Logger.Error(e, "doosu could not save its bests");
            }
        }

        /// <summary>Doom's tally so far (kills, items, secrets, time) is the score osu! shows.</summary>
        private void reportTally()
        {
            if (doom?.State != DoomState.Game || doom.Game.World == null)
                return;

            (scoreProcessor as DoosuScoreProcessor)?.SetTally(DoomTally.From(doom, isDoom2));
        }

        private void reportHealth()
        {
            if (doom!.State != DoomState.Game || doom.Game.State != GameState.Level)
                return;

            (healthProcessor as DoosuHealthProcessor)?.SetFromDoom(doom.Game.World.ConsolePlayer.Health);
        }

        /// <summary>Doom draws column after column; textures go row after row.</summary>
        private void upload()
        {
            int width = video!.Width;
            int height = video.Height;

            var source = MemoryMarshal.Cast<byte, Rgba32>(video.Pixels.AsSpan());
            var upload = new ArrayPoolTextureUpload(width, height);
            var destination = upload.RawData;

            for (int x = 0; x < width; x++)
            {
                var column = source.Slice(x * height, height);

                for (int y = 0; y < height; y++)
                    destination[y * width + x] = column[y];
            }

            texture!.SetData(upload);
        }

        public bool OnPressed(KeyBindingPressEvent<DoosuAction> e)
        {
            if (e.Action == DoosuAction.Automap)
            {
                // Doom opens and closes its map on the key event itself, not from the held keys.
                doom?.PostEvent(new DoomEvent(EventType.KeyDown, DoomKey.Tab));
                return true;
            }

            if (e.Action is DoosuAction.NextWeapon or DoosuAction.PreviousWeapon)
            {
                if (!StoryShowing && !LevelFinished && doom?.Game.World?.ConsolePlayer is ManagedDoom.Player player && player.Health > 0
                    && WeaponWheel.Next(player, doom.Game.World.Options.GameMode, e.Action == DoosuAction.NextWeapon ? 1 : -1) is ManagedDoom.WeaponType weapon)
                    player.PendingWeapon = weapon;
                return true;
            }

            if (StoryShowing)
            {
                if (e.Action is DoosuAction.Fire or DoosuAction.Use && !e.Repeat)
                    pressDuringStory();
                return true;
            }

            if (!LevelFinished)
                input.Press(e.Action);
            return true;
        }

        public void OnReleased(KeyBindingReleaseEvent<DoosuAction> e)
        {
            if (e.Action == DoosuAction.Automap)
            {
                doom?.PostEvent(new DoomEvent(EventType.KeyUp, DoomKey.Tab));
                return;
            }

            input.Release(e.Action);
        }

        protected override void Dispose(bool isDisposing)
        {
            base.Dispose(isDisposing);

            if (screenStack != null)
            {
                screenStack.ScreenExited -= onScreenExited;
                screenStack.ScreenPushed -= onScreenPushed;
            }

            restoreRelativeMode();
            sound?.Dispose();

            music?.Dispose();
            mutedSong?.RemoveAdjustment(AdjustableProperty.Volume, songMuted);

            texture?.Dispose();
            content?.Dispose();
        }
    }
}
