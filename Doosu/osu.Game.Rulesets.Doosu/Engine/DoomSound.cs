// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ManagedDoom;
using ManagedDoom.Audio;
using osu.Framework.Audio;
using osu.Framework.Audio.Sample;
using osu.Framework.IO.Stores;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// Plays Doom's sound effects through osu!'s effect volume. The same rules as ManagedDoom's own sound: eight channels
    /// shared by priority, quieter with distance, panned to the side the sound comes from.
    /// </summary>
    public sealed class DoomSound : ISound, IDisposable
    {
        private const int channel_count = 8;

        private static readonly float fast_decay = (float)Math.Pow(0.5, 1.0 / (35 / 5));
        private static readonly float slow_decay = (float)Math.Pow(0.5, 1.0 / 35);

        private const float clip_dist = 1200;
        private const float close_dist = 160;
        private const float attenuator = clip_dist - close_dist;

        private readonly ISampleStore store;

        private readonly Sample?[] samples;
        private readonly float[] amplitudes;

        private readonly DoomRandom random = new DoomRandom();

        private readonly SampleChannel?[] channels = new SampleChannel?[channel_count];
        private readonly ChannelInfo[] infos = new ChannelInfo[channel_count];

        private SampleChannel? uiChannel;
        private Sfx uiReserved = Sfx.NONE;

        private Mobj? listener;

        public DoomSound(GameContent content, AudioManager audio)
        {
            int count = DoomInfo.SfxNames.Length;

            var wavs = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
            var names = new string?[count];
            amplitudes = new float[count];

            for (int i = 0; i < count; i++)
            {
                string name = "DS" + DoomInfo.SfxNames[i].ToString().ToUpperInvariant();

                if (content.Wad.GetLumpNumber(name) == -1)
                    continue;

                var pcm = readSamples(content.Wad, name, out int sampleRate);

                if (pcm.Length == 0)
                    continue;

                wavs[name] = toWav(pcm, sampleRate);
                amplitudes[i] = getAmplitude(pcm, sampleRate);
                names[i] = name;
            }

            store = audio.GetSampleStore(new WavStore(wavs), audio.SampleMixer);
            samples = new Sample?[count];

            for (int i = 0; i < count; i++)
            {
                if (names[i] == null)
                    continue;

                var sample = store.Get(names[i]!);

                if (sample == null)
                    continue;

                // The same sound can be on every channel at once.
                sample.PlaybackConcurrency.Value = channel_count + 1;
                samples[i] = sample;
            }

            for (int i = 0; i < channel_count; i++)
                infos[i] = new ChannelInfo();
        }

        /// <summary>The 8-bit unsigned mono samples of a Doom sound lump (format 3), without DMX padding.</summary>
        private static byte[] readSamples(Wad wad, string name, out int sampleRate)
        {
            byte[] data = wad.ReadLump(name);
            sampleRate = 0;

            if (data.Length < 8)
                return Array.Empty<byte>();

            sampleRate = BitConverter.ToUInt16(data, 2);
            int sampleCount = Math.Min(BitConverter.ToInt32(data, 4), data.Length - 8);
            int offset = 8;

            // https://doomwiki.org/wiki/Sound: 16 copies of the first and last sample pad most sounds.
            if (containsDmxPadding(data, sampleCount))
            {
                offset += 16;
                sampleCount -= 32;
            }

            return sampleCount > 0 ? data.AsSpan(offset, sampleCount).ToArray() : Array.Empty<byte>();
        }

        private static bool containsDmxPadding(byte[] data, int sampleCount)
        {
            if (sampleCount < 32)
                return false;

            for (int i = 1; i < 16; i++)
            {
                if (data[8 + i] != data[8]) return false;
                if (data[8 + sampleCount - i - 1] != data[8 + sampleCount - 1]) return false;
            }

            return true;
        }

        private static float getAmplitude(byte[] pcm, int sampleRate)
        {
            int max = 0;
            int count = Math.Min(sampleRate / 5, pcm.Length);

            for (int t = 0; t < count; t++)
                max = Math.Max(max, Math.Abs(pcm[t] - 128));

            return max / 128f;
        }

        private static byte[] toWav(byte[] pcm, int sampleRate)
        {
            using var stream = new MemoryStream(44 + pcm.Length);
            using var writer = new BinaryWriter(stream);

            writer.Write("RIFF"u8);
            writer.Write(36 + pcm.Length);
            writer.Write("WAVE"u8);
            writer.Write("fmt "u8);
            writer.Write(16);
            writer.Write((short)1); // PCM
            writer.Write((short)1); // mono
            writer.Write(sampleRate);
            writer.Write(sampleRate); // bytes per second
            writer.Write((short)1); // bytes per frame
            writer.Write((short)8); // bits per sample
            writer.Write("data"u8);
            writer.Write(pcm.Length);
            writer.Write(pcm);
            writer.Flush();

            return stream.ToArray();
        }

        public void SetListener(Mobj listener) => this.listener = listener;

        public void Update()
        {
            for (int i = 0; i < channel_count; i++)
            {
                var info = infos[i];
                var channel = channels[i];

                if (info.Playing != Sfx.NONE)
                {
                    if (channel?.Playing == true)
                    {
                        info.Priority *= info.Type == SfxType.Diffuse ? slow_decay : fast_decay;
                        setParams(channel, info);
                    }
                    else
                    {
                        info.Playing = Sfx.NONE;

                        if (info.Reserved == Sfx.NONE)
                            info.Source = null;
                    }
                }

                if (info.Reserved != Sfx.NONE)
                {
                    channel?.Stop();

                    channel = channels[i] = samples[(int)info.Reserved]!.GetChannel();
                    setParams(channel, info);
                    channel.Frequency.Value = getPitch(info.Type, info.Reserved);
                    channel.Play();
                    StartedCount++;

                    info.Playing = info.Reserved;
                    info.Reserved = Sfx.NONE;
                }
            }

            if (uiReserved != Sfx.NONE)
            {
                uiChannel?.Stop();
                uiChannel = samples[(int)uiReserved]!.GetChannel();
                uiChannel.Play();
                StartedCount++;
                uiReserved = Sfx.NONE;
            }
        }

        public void StartSound(Sfx sfx)
        {
            if (samples[(int)sfx] != null)
                uiReserved = sfx;
        }

        public void StartSound(Mobj mobj, Sfx sfx, SfxType type) => StartSound(mobj, sfx, type, 100);

        public void StartSound(Mobj mobj, Sfx sfx, SfxType type, int volume)
        {
            if (samples[(int)sfx] == null || listener == null)
                return;

            float x = (mobj.X - listener.X).ToFloat();
            float y = (mobj.Y - listener.Y).ToFloat();
            float dist = MathF.Sqrt(x * x + y * y);

            float priority = type == SfxType.Diffuse
                ? volume
                : amplitudes[(int)sfx] * getDistanceDecay(dist) * volume;

            // The same thing making another sound of the same kind replaces its last one.
            foreach (var info in infos)
            {
                if (info.Source == mobj && info.Type == type)
                {
                    info.Reserve(sfx, priority, mobj, type, volume);
                    return;
                }
            }

            foreach (var info in infos)
            {
                if (info.Reserved == Sfx.NONE && info.Playing == Sfx.NONE)
                {
                    info.Reserve(sfx, priority, mobj, type, volume);
                    return;
                }
            }

            // All channels busy: take the quietest one, if this sound is not quieter still.
            ChannelInfo? weakest = null;

            foreach (var info in infos)
            {
                if (weakest == null || info.Priority < weakest.Priority)
                    weakest = info;
            }

            if (weakest != null && priority >= weakest.Priority)
                weakest.Reserve(sfx, priority, mobj, type, volume);
        }

        public void StopSound(Mobj mobj)
        {
            foreach (var info in infos)
            {
                if (info.Source != mobj)
                    continue;

                info.LastX = mobj.X;
                info.LastY = mobj.Y;
                info.Source = null;
                info.Volume /= 5;
            }
        }

        public void Reset()
        {
            random.Clear();
            StopAll();
            listener = null;
        }

        // Doom pauses on its own menu, which doosu never opens. osu!'s pause stops everything with StopAll.
        public void Pause() => StopAll();

        public void Resume()
        {
        }

        /// <summary>Silences every channel, as when osu! is paused.</summary>
        public void StopAll()
        {
            for (int i = 0; i < channel_count; i++)
            {
                channels[i]?.Stop();
                channels[i] = null;
                infos[i].Clear();
            }

            uiChannel?.Stop();
            uiChannel = null;
            uiReserved = Sfx.NONE;
        }

        private void setParams(SampleChannel channel, ChannelInfo info)
        {
            float volume = 0.01f * info.Volume;
            float balance = 0;

            if (info.Type != SfxType.Diffuse && listener != null)
            {
                var sourceX = info.Source?.X ?? info.LastX;
                var sourceY = info.Source?.Y ?? info.LastY;

                float x = (sourceX - listener.X).ToFloat();
                float y = (sourceY - listener.Y).ToFloat();

                if (Math.Abs(x) >= 16 || Math.Abs(y) >= 16)
                {
                    float angle = MathF.Atan2(y, x) - (float)listener.Angle.ToRadian();
                    balance = -MathF.Sin(angle);
                    volume *= getDistanceDecay(MathF.Sqrt(x * x + y * y));
                }
            }

            channel.Volume.Value = volume;
            channel.Balance.Value = balance;
        }

        private static float getDistanceDecay(float dist) =>
            dist < close_dist ? 1 : Math.Max((clip_dist - dist) / attenuator, 0);

        /// <summary>Doom's slight random pitch change, which keeps repeated sounds from being tiring.</summary>
        private float getPitch(SfxType type, Sfx sfx)
        {
            if (sfx == Sfx.ITEMUP || sfx == Sfx.TINK || sfx == Sfx.RADIO)
                return 1;

            float range = type == SfxType.Voice ? 0.075f : 0.025f;
            return 1 + range * (random.Next() - 128) / 128;
        }

        /// <summary>How many of Doom's sound effects were found and loaded.</summary>
        public int LoadedCount => samples.Count(s => s != null);

        /// <summary>How many sounds have been started in all.</summary>
        public int StartedCount { get; private set; }

        /// <summary>How many channels are playing something.</summary>
        public int PlayingCount => channels.Count(c => c?.Playing == true);

        public int MaxVolume => 15;

        // Loudness is osu!'s effect volume; Doom's own volume setting is not used.
        public int Volume { get; set; } = 15;

        public void Dispose()
        {
            StopAll();
            store.Dispose();
        }

        private class ChannelInfo
        {
            public Sfx Reserved;
            public Sfx Playing;
            public float Priority;
            public Mobj? Source;
            public SfxType Type;
            public int Volume;
            public Fixed LastX;
            public Fixed LastY;

            public void Reserve(Sfx sfx, float priority, Mobj source, SfxType type, int volume)
            {
                Reserved = sfx;
                Priority = priority;
                Source = source;
                Type = type;
                Volume = volume;
            }

            public void Clear()
            {
                Reserved = Sfx.NONE;
                Playing = Sfx.NONE;
                Priority = 0;
                Source = null;
                Type = 0;
                Volume = 0;
                LastX = Fixed.Zero;
                LastY = Fixed.Zero;
            }
        }

        /// <summary>Serves the converted WAVs to osu!'s sample store, by lump name with or without ".wav".</summary>
        private class WavStore : IResourceStore<byte[]>
        {
            private readonly Dictionary<string, byte[]> wavs;

            public WavStore(Dictionary<string, byte[]> wavs)
            {
                this.wavs = wavs;
            }

            // osu! asks for names it does not have and expects null back.
            public byte[] Get(string name) => wavs.GetValueOrDefault(Path.GetFileNameWithoutExtension(name))!;

            public Task<byte[]> GetAsync(string name, CancellationToken cancellationToken = default) => Task.FromResult(Get(name));

            public Stream? GetStream(string name) => Get(name) is byte[] data ? new MemoryStream(data, false) : null;

            public IEnumerable<string> GetAvailableResources() => wavs.Keys;

            public void Dispose()
            {
            }
        }
    }
}
