// Copyright (c) 2026 Egehan Kara. Licensed under the GNU General Public License, version 2 or later.
// See the LICENCE file in the repository root for full licence text.

using System;
using System.Collections.Generic;
using System.Linq;
using osu.Framework.Audio.Sample;
using osu.Game.Audio;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.Legacy;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Legacy;
using osu.Game.Rulesets.Objects.Types;

namespace osu.Game.Rulesets.Doosu.Engine
{
    /// <summary>
    /// A beatmap's hitsounds in time order, played as the song reaches them, the way they sound when the map is played
    /// perfectly: each circle, each slider's start, repeats and end, each spinner's end.
    /// </summary>
    public class HitsoundSchedule
    {
        /// <summary>A hitsound further behind than this is skipped rather than played late (after a stall or a seek).</summary>
        private const double max_lateness = 200;

        private readonly List<(double Time, IList<HitSampleInfo> Samples)> events = new List<(double, IList<HitSampleInfo>)>();

        private int next;

        private double lastTime = double.MinValue;

        public HitsoundSchedule(IBeatmap beatmap)
        {
            foreach (var hitObject in beatmap.HitObjects)
            {
                if (hitObject is IHasRepeats repeats && hitObject is IHasDuration duration)
                {
                    int spans = repeats.SpanCount();
                    double spanDuration = duration.Duration / spans;

                    for (int node = 0; node <= spans; node++)
                        events.Add((hitObject.StartTime + node * spanDuration, node < repeats.NodeSamples.Count ? repeats.NodeSamples[node] : hitObject.Samples));
                }
                else if (hitObject is IHasLegacyHitObjectType legacy && legacy.LegacyType.HasFlag(LegacyHitObjectType.Spinner))
                    events.Add((hitObject.GetEndTime(), hitObject.Samples));
                else
                    events.Add((hitObject.StartTime, hitObject.Samples));
            }

            events.Sort((a, b) => a.Time.CompareTo(b.Time));
        }

        public int Count => events.Count;

        /// <summary>How many hitsounds the song has reached in time (and so played, if the skin has them).</summary>
        public int Reached { get; private set; }

        /// <summary>
        /// Plays every hitsound up to <paramref name="time"/> not played yet. <paramref name="lookup"/> finds the sound for
        /// a sample (in the beatmap's skin or the player's).
        /// </summary>
        public void PlayUpTo(double time, Func<ISampleInfo, ISample?> lookup)
        {
            // Gone back: the song started again (it loops on doosu!'s own track). The end of the song, which the last
            // update before it went back may not have reached, is played first; then the start, from as far back as a late
            // hitsound may be (the first update after going back can come a few milliseconds in, past a hitsound at 0).
            if (time < lastTime)
            {
                while (next < events.Count && events[next].Time <= lastTime + max_lateness)
                    playEvent(events[next++].Samples, lookup);

                next = events.FindIndex(e => e.Time >= time - max_lateness) is int i && i >= 0 ? i : events.Count;
            }

            lastTime = time;

            while (next < events.Count && events[next].Time <= time)
            {
                var (eventTime, samples) = events[next++];

                if (time - eventTime > max_lateness)
                    continue;

                playEvent(samples, lookup);
            }
        }

        private void playEvent(IList<HitSampleInfo> samples, Func<ISampleInfo, ISample?> lookup)
        {
            Reached++;

            foreach (var info in samples)
                play(info, lookup);
        }

        private static void play(HitSampleInfo info, Func<ISampleInfo, ISample?> lookup)
        {
            var sample = lookup(info);

            if (sample == null)
                return;

            var channel = sample.GetChannel();
            channel.Volume.Value = Math.Clamp(info.Volume, 0, 100) / 100.0;
            channel.Play();
        }
    }
}
