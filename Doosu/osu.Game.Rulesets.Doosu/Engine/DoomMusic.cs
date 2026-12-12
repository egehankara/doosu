// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using ManagedDoom;
using ManagedDoom.Audio;
using MeltySynth;
using osu.Framework.Audio;
using osu.Framework.Audio.Track;
using osu.Game.Rulesets.Mods;
using osu.Framework.IO.Stores;
using osu.Framework.Logging;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Plays Doom's music through osu!'s music volume. Each song is synthesised once, in the background, into a WAV that
    /// osu! plays as a looping track: osu!'s tracks need to know their length, so they cannot play an endless stream.
    /// <para>
    /// A whole song takes a few seconds to synthesise, so its beginning is played as soon as it is ready, and the whole
    /// song takes over from the same point once done. The last few songs are kept, so a replayed level starts at once.
    /// </para>
    /// </summary>
    public sealed class DoomMusic : IMusic, IDisposable
    {
        private const int sample_rate = 44100;

        /// <summary>Songs end with notes dying away: keep this much after the last event.</summary>
        private const double tail_seconds = 1.5;

        /// <summary>No Doom song is near this long; it stops a broken one from filling memory.</summary>
        private const double max_seconds = 15 * 60;

        /// <summary>How much of a song is played while the rest is synthesised.</summary>
        private const double beginning_seconds = 20;

        /// <summary>Songs kept after playing (about 20 MB each), so replaying a level does not synthesise its music again.</summary>
        private const int cached_songs = 4;

        private static readonly LinkedList<(string Key, byte[] Wav)> cache = new LinkedList<(string, byte[])>();

        private static readonly Lazy<SoundFont> sound_font = new Lazy<SoundFont>(() =>
        {
            using var stream = typeof(DoomMusic).Assembly.GetManifestResourceStream("osu.Game.Rulesets.Doosu.Resources.TimGM6mb.sf2")
                               ?? throw new InvalidOperationException("The sound font is missing from the ruleset.");
            return new SoundFont(stream);
        }, LazyThreadSafetyMode.ExecutionAndPublication);

        private readonly Wad wad;

        private readonly SongStore songs = new SongStore();
        private readonly ITrackStore trackStore;

        private Bgm current = Bgm.NONE;
        private CancellationTokenSource? rendering;

        /// <summary>
        /// A song (or the beginning of one) ready to be started on the update thread, and which request it answers: a song
        /// synthesised for an older request (Doom has moved on to another) is dropped. Both only change under the lock.
        /// </summary>
        private RenderedSong? ready;

        private int request;

        private readonly object readyLock = new object();

        /// <summary>Hands a song to the update thread, unless Doom has asked for another since.</summary>
        private void publish(int forRequest, RenderedSong song)
        {
            lock (readyLock)
            {
                if (forRequest == request)
                    ready = song;
            }
        }

        /// <summary>Forgets any song waiting to start, and any still being synthesised; returns the new request.</summary>
        private int newRequest()
        {
            lock (readyLock)
            {
                ready = null;
                return ++request;
            }
        }

        private Track? track;

        /// <summary>Whether <see cref="track"/> is only a song's beginning.</summary>
        private bool playingBeginning;

        private bool paused;

        /// <summary>osu!'s mods that change the song's speed, applied to every song.</summary>
        public IReadOnlyList<IApplicableToTrack> TrackMods { get; init; } = Array.Empty<IApplicableToTrack>();

        public DoomMusic(GameContent content, AudioManager audio)
        {
            wad = content.Wad;
            trackStore = audio.GetTrackStore(songs, audio.TrackMixer);
        }

        public void StartMusic(Bgm bgm, bool loop)
        {
            if (bgm == current)
                return;

            current = bgm;
            rendering?.Cancel();
            int thisRequest = newRequest();

            string lump = "D_" + DoomInfo.BgmNames[(int)bgm].ToString().ToUpperInvariant();

            if (wad.GetLumpNumber(lump) == -1)
            {
                stopTrack();
                return;
            }

            byte[] data = wad.ReadLump(lump);

            // By content, so the same name in another WAD is another song.
            string key = Convert.ToHexString(SHA1.HashData(data));
            byte[]? cached = fromCache(key);

            if (cached != null)
            {
                publish(thisRequest, new RenderedSong(lump, cached, loop, false));
                return;
            }

            var cancellation = rendering = new CancellationTokenSource();

            Task.Run(() =>
            {
                try
                {
                    byte[] wav = Render(data, cancellation.Token, beginning =>
                    {
                        publish(thisRequest, new RenderedSong(lump + "-start", beginning, false, true));
                    });

                    if (cancellation.IsCancellationRequested)
                        return;

                    toCache(key, wav);
                    publish(thisRequest, new RenderedSong(lump, wav, loop, false));
                }
                catch (OperationCanceledException)
                {
                }
                catch (Exception e)
                {
                    Logger.Error(e, $"doosu could not play {lump}");
                }
            }, cancellation.Token);
        }

        /// <summary>Called every frame on the update thread: starts songs as they are ready, and pauses with osu!.</summary>
        public void Update(bool gameplayPaused)
        {
            if (silenced)
                return;

            RenderedSong? song;

            // Taken and cleared at once: the whole song, finished on its worker in between, cannot be lost.
            lock (readyLock)
            {
                song = ready;
                ready = null;
            }

            if (song != null)
                play(song);

            if (gameplayPaused == paused)
                return;

            paused = gameplayPaused;

            if (paused)
                track?.Stop();
            else
                track?.Start();
        }

        /// <summary>
        /// Stops the music for good, when the map is over (osu! has gone on to the results, or left the map). From then on
        /// osu! hides the map and stops updating it, so music left playing would go on with nothing to stop it.
        /// </summary>
        public void Silence()
        {
            silenced = true;
            rendering?.Cancel();
            newRequest();
            stopTrack();
        }

        private bool silenced;

        /// <summary>Whether a song, or its beginning, is playing.</summary>
        public bool IsPlaying => track?.IsRunning == true;

        /// <summary>Whether the whole song (not only its beginning) is the one playing.</summary>
        public bool IsPlayingWholeSong => IsPlaying && !playingBeginning;

        /// <summary>Where in the song playback is, in milliseconds.</summary>
        public double CurrentTime => track?.CurrentTime ?? 0;

        /// <summary>The song playing, for tests.</summary>
        internal Track? Track => track;

        private void play(RenderedSong song)
        {
            // The whole song continues from where its beginning got to (the two are the same up to there).
            double continueFrom = playingBeginning && track != null ? track.CurrentTime : 0;

            stopTrack();

            songs.Set(song.Name, song.Wav);
            track = trackStore.Get(song.Name);
            songs.Clear();

            track.Looping = song.Loop;

            foreach (var mod in TrackMods)
                mod.ApplyToTrack(track);
            playingBeginning = song.IsBeginning;

            if (continueFrom > 0)
                track.Seek(continueFrom);

            if (!paused)
                track.Start();
        }

        private void stopTrack()
        {
            track?.Stop();
            track?.Dispose();
            track = null;
            playingBeginning = false;
        }

        private static byte[]? fromCache(string key)
        {
            lock (cache)
            {
                for (var node = cache.First; node != null; node = node.Next)
                {
                    if (node.Value.Key != key)
                        continue;

                    cache.Remove(node);
                    cache.AddFirst(node);
                    return node.Value.Wav;
                }
            }

            return null;
        }

        private static void toCache(string key, byte[] wav)
        {
            lock (cache)
            {
                cache.AddFirst((key, wav));

                while (cache.Count > cached_songs)
                    cache.RemoveLast();
            }
        }

        /// <summary>
        /// Synthesises one pass of a MUS or MIDI song into a 16-bit stereo WAV. If given, <paramref name="onBeginning"/>
        /// gets the song's first seconds as a WAV of their own as soon as they are done (only for songs longer than that).
        /// </summary>
        public static byte[] Render(byte[] data, CancellationToken cancellation = default, Action<byte[]>? onBeginning = null)
        {
            // MUS songs move on at 140 ticks a second: the synthesizer works in blocks of one tick, as in ManagedDoom (the
            // MUS decoder counts on it). MIDI songs work with any block size.
            var settings = new SynthesizerSettings(sample_rate) { BlockSize = MusDecoder.BlockLength };
            var synthesizer = new Synthesizer(sound_font.Value, settings);
            IDecoder decoder = startsWith(data, MusDecoder.MusHeader) ? new MusDecoder(data, false)
                : startsWith(data, MidiDecoder.MidiHeader) ? new MidiDecoder(data, false)
                : throw new InvalidDataException("Not a MUS or MIDI song.");

            const int block = 4096;
            var left = new float[block];
            var right = new float[block];

            using var pcm = new MemoryStream();
            using var writer = new BinaryWriter(pcm);

            int maxBlocks = (int)(max_seconds * sample_rate / block);
            int tailBlocks = (int)(tail_seconds * sample_rate / block);
            int beginningBlocks = (int)(beginning_seconds * sample_rate / block);

            for (int b = 0; b < maxBlocks; b++)
            {
                cancellation.ThrowIfCancellationRequested();

                decoder.RenderWaveform(synthesizer, left, right);

                for (int t = 0; t < block; t++)
                {
                    writer.Write(toShort(left[t]));
                    writer.Write(toShort(right[t]));
                }

                if (decoder.Ended && --tailBlocks < 0)
                    break;

                if (b + 1 == beginningBlocks && onBeginning != null && !decoder.Ended)
                {
                    writer.Flush();
                    onBeginning(toWav(pcm.GetBuffer().AsSpan(0, (int)pcm.Length)));
                }
            }

            writer.Flush();
            return toWav(pcm.GetBuffer().AsSpan(0, (int)pcm.Length));
        }

        private static short toShort(float sample) => (short)Math.Clamp((int)(32768 * sample), short.MinValue, short.MaxValue);

        private static bool startsWith(byte[] data, byte[] header) => data.AsSpan().StartsWith(header);

        private static byte[] toWav(ReadOnlySpan<byte> pcm)
        {
            using var stream = new MemoryStream(44 + pcm.Length);
            using var writer = new BinaryWriter(stream);

            writer.Write("RIFF"u8);
            writer.Write(36 + pcm.Length);
            writer.Write("WAVE"u8);
            writer.Write("fmt "u8);
            writer.Write(16);
            writer.Write((short)1); // PCM
            writer.Write((short)2); // stereo
            writer.Write(sample_rate);
            writer.Write(sample_rate * 4); // bytes per second
            writer.Write((short)4); // bytes per frame
            writer.Write((short)16); // bits per sample
            writer.Write("data"u8);
            writer.Write(pcm.Length);
            writer.Write(pcm);
            writer.Flush();

            return stream.ToArray();
        }

        public int MaxVolume => 15;

        // Loudness is osu!'s music volume; Doom's own setting is not used.
        public int Volume { get; set; } = 15;

        public void Dispose()
        {
            rendering?.Cancel();
            stopTrack();
            trackStore.Dispose();
        }

        private record RenderedSong(string Name, byte[] Wav, bool Loop, bool IsBeginning);

        /// <summary>Hands a WAV to osu!'s track store by name.</summary>
        private class SongStore : IResourceStore<byte[]>
        {
            private readonly Dictionary<string, byte[]> songs = new Dictionary<string, byte[]>();

            public void Set(string name, byte[] wav)
            {
                lock (songs)
                    songs[name] = wav;
            }

            public void Clear()
            {
                lock (songs)
                    songs.Clear();
            }

            // osu! asks for names it does not have and expects null back.
            public byte[] Get(string name)
            {
                lock (songs)
                    return songs.GetValueOrDefault(name)!;
            }

            public Task<byte[]> GetAsync(string name, CancellationToken cancellationToken = default) => Task.FromResult(Get(name));

            public Stream GetStream(string name) => Get(name) is byte[] data ? new MemoryStream(data, false) : null!;

            public IEnumerable<string> GetAvailableResources()
            {
                lock (songs)
                    return songs.Keys;
            }

            public void Dispose()
            {
            }
        }
    }
}
