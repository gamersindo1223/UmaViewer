using System;
using System.Collections.Generic;
using UnityEngine;

namespace AnimateToUnity
{
    /// <summary>Bounded label graph evaluated from an external clock. No Update or Time.timeScale.</summary>
    public sealed class AnMotionClock
    {
        sealed class Segment
        {
            public int LabelIndex;
            public AnLabelParameter Label;
            public double Start, Duration;
        }
        readonly List<Segment> segments = new List<Segment>();
        readonly AnMotionParameter motion;
        readonly float frameRate;
        readonly AnMotionClock previous;
        readonly double switchedAt;
        readonly bool resetChildren;
        readonly int commandDepth;
        readonly float frameDuration;
        readonly int cycleIndex;
        readonly double cycleStart, cycleDuration, initialOffset;

        public AnMotionClock(AnMotionParameter motion, float frameRate, string startLabel = null, float timeOffset = 0)
        {
            if (motion == null) throw new ArgumentNullException(nameof(motion));
            if (!(frameRate > 0) || float.IsInfinity(frameRate)) throw new ArgumentOutOfRangeException(nameof(frameRate));
            if (motion._labelParamList == null || motion._labelParamList.Length == 0)
                throw new InvalidOperationException("Motion has no authored labels: " + motion._id);
            if (timeOffset < 0 || float.IsNaN(timeOffset) || float.IsInfinity(timeOffset))
                throw new ArgumentOutOfRangeException(nameof(timeOffset));
            this.motion = motion;
            this.frameRate = frameRate;
            frameDuration = 1f / frameRate;
            initialOffset = timeOffset;
            var labels = motion._labelParamList;
            var indices = new Dictionary<string, int>(StringComparer.Ordinal);
            for (int i = 0; i < labels.Length; i++)
            {
                var label = labels[i];
                if (label == null || string.IsNullOrEmpty(label._name) || indices.ContainsKey(label._name)
                    || float.IsNaN(label._timeRange.x) || float.IsInfinity(label._timeRange.x)
                    || float.IsNaN(label._timeRange.y) || float.IsInfinity(label._timeRange.y)
                    || label._timeRange.x > label._timeRange.y)
                    throw new InvalidOperationException("Invalid/duplicate authored label in " + motion._id);
                indices.Add(label._name, i);
            }
            int current = 0;
            if (startLabel != null && !indices.TryGetValue(startLabel, out current))
                throw new InvalidOperationException("Missing authored label " + startLabel + " in " + motion._id);
            var visited = new Dictionary<int, int>();
            double start = 0;
            cycleIndex = -1;
            while (true)
            {
                if (visited.TryGetValue(current, out int previous))
                {
                    cycleIndex = previous; cycleStart = segments[previous].Start; cycleDuration = start - cycleStart;
                    if (cycleDuration <= 0) throw new InvalidOperationException("Zero-duration label cycle in " + motion._id);
                    break;
                }
                visited.Add(current, segments.Count);
                var label = labels[current];
                int next = -1;
                if (!string.IsNullOrEmpty(label._nextLabel) && !indices.TryGetValue(label._nextLabel, out next))
                    throw new InvalidOperationException("Missing next label " + label._nextLabel + " in " + motion._id);
                double duration = label._timeRange.y - label._timeRange.x;
                // _UpdateMotionTime 0x1EC7B90: backward/self edges omit the final frame.
                if (next >= 0 && next <= current) duration = Math.Max(0, duration - frameDuration);
                segments.Add(new Segment { Label = label, LabelIndex = current, Start = start, Duration = duration });
                start += duration;
                if (next < 0) break;
                current = next;
            }
        }

        AnMotionClock(AnMotionClock previous, string label, double elapsedSeconds)
            : this(previous.motion, previous.frameRate, label)
        {
            commandDepth = previous.commandDepth + 1;
            if (commandDepth > 256) throw new InvalidOperationException("Too many explicit Flash label commands; reset the presentation clock.");
            this.previous = previous;
            switchedAt = elapsedSeconds;
            // SetMotionPlay / _SetMotionPlayBase 0x1FAF4D0/0x1FB1170 only forces a
            // recursive reset when jumping to the first authored label. _ResetTime
            // 0x1FB0E10 otherwise preserves a child whose visibility spans the jump.
            resetChildren = label == motion._labelParamList[0]._name;
        }

        /// <summary>Immutable explicit label command on the same external clock; past samples remain seekable.</summary>
        public AnMotionClock WithLabel(string label, double elapsedSeconds)
        {
            CheckTime(elapsedSeconds);
            if (string.IsNullOrEmpty(label)) throw new ArgumentException("An explicit authored label is required.", nameof(label));
            // A command after a rewind replaces the abandoned future, rather than replaying it later.
            var before = this;
            while (before.previous != null && elapsedSeconds <= before.switchedAt) before = before.previous;
            return new AnMotionClock(before, label, elapsedSeconds);
        }

        public AnMotionSample Sample(double elapsedSeconds)
        {
            CheckTime(elapsedSeconds);
            if (previous == null) return SampleLocal(elapsedSeconds);
            if (elapsedSeconds < switchedAt) return previous.Sample(elapsedSeconds);
            var sample = SampleLocal(elapsedSeconds - switchedAt);
            return new AnMotionSample(sample.Label, sample.LabelIndex, sample.Time, sample.ObjectTime, sample.KeyTime,
                sample.LabelStartElapsed + switchedAt, sample.Held);
        }

        AnMotionSample SampleLocal(double elapsedSeconds)
        {
            double time = elapsedSeconds + initialOffset, cycleOffset = 0;
            if (cycleIndex >= 0 && time >= cycleStart)
            {
                cycleOffset = Math.Floor((time - cycleStart) / cycleDuration) * cycleDuration;
                time -= cycleOffset;
            }
            int index = segments.Count - 1;
            for (int i = 0; i < segments.Count; i++)
                if (time < segments[i].Start + segments[i].Duration) { index = i; break; }
            var segment = segments[index];
            var range = segment.Label._timeRange;
            float absolute = (float)Math.Min(range.y, range.x + Math.Max(0, time - segment.Start));
            bool held = cycleIndex < 0 && index == segments.Count - 1 && time >= segment.Start + segment.Duration;
            // AnMotion._UpdateTime 0x1FB2630: separate times for visibility and scalar keys.
            float objectTime = Mathf.Clamp(absolute, range.x + AnTimeline.ObjectTimeEpsilon,
                Math.Max(range.x + AnTimeline.ObjectTimeEpsilon, range.y - AnTimeline.ObjectTimeEpsilon));
            bool forward = index + 1 < segments.Count && segments[index + 1].LabelIndex > segment.LabelIndex;
            float keyEnd = forward && range.y - range.x >= frameDuration + AnTimeline.ObjectTimeEpsilon
                ? range.y - AnTimeline.ObjectTimeEpsilon : Math.Max(range.x, range.y - frameDuration);
            float keyTime = Mathf.Clamp(absolute, range.x, keyEnd);
            return new AnMotionSample(segment.Label, segment.LabelIndex, absolute, objectTime, keyTime,
                segment.Start + (index >= cycleIndex && cycleIndex >= 0 ? cycleOffset : 0) - initialOffset, held);
        }

        public bool TryFirstLabelTime(string label, out double elapsed)
        {
            if (previous != null && previous.TryFirstLabelTime(label, out elapsed) && elapsed < switchedAt) return true;
            foreach (var segment in segments)
                if (segment.Label._name == label)
                { elapsed = switchedAt + Math.Max(0, segment.Start - initialOffset); return true; }
            elapsed = 0; return false;
        }

        /// <summary>First authored visibility edge, including a terminal held label. No frame constants.</summary>
        public bool TryFirstVisibleTime(Vector2 range, out double elapsed)
        {
            if (previous != null && previous.TryFirstVisibleTime(range, out elapsed) && elapsed < switchedAt) return true;
            foreach (var segment in segments)
            {
                float start = Math.Max(range.x, segment.Label._timeRange.x);
                if (start >= range.y || start >= segment.Label._timeRange.y) continue;
                double local = Math.Max(0, segment.Start + start - segment.Label._timeRange.x - initialOffset);
                if (AnTimeline.Visible(range, SampleLocal(local).ObjectTime))
                { elapsed = switchedAt + local; return true; }
            }
            elapsed = 0; return false;
        }

        bool LastOccurrence(int segmentIndex, double within, double elapsed, out double when)
        {
            var segment = segments[segmentIndex];
            when = segment.Start + within - initialOffset;
            if (cycleIndex >= 0 && segmentIndex >= cycleIndex && elapsed >= when)
                when += Math.Floor((elapsed - when) / cycleDuration) * cycleDuration;
            return when >= 0 && when <= elapsed;
        }

        /// <summary>Child clocks keep running when their parent is held; only visibility/control transitions reset them.</summary>
        public bool TryChildTime(AnObjectParameter child, double elapsed, out double childElapsed,
            out AnObjectControlInfoParameter control)
        {
            CheckTime(elapsed);
            if (child == null) throw new ArgumentNullException(nameof(child));
            if (previous == null) return TryLocalChildTime(child, elapsed, out childElapsed, out control, out _);
            if (elapsed < switchedAt) return previous.TryChildTime(child, elapsed, out childElapsed, out control);
            double local = elapsed - switchedAt;
            if (!TryLocalChildTime(child, local, out childElapsed, out control, out double origin)) return false;
            float jumpTime = SampleLocal(0).Time;
            if (!resetChildren && origin == 0 && control == null
                && jumpTime > child._timeRange.x + AnTimeline.ObjectTimeEpsilon
                && jumpTime < child._timeRange.y - AnTimeline.ObjectTimeEpsilon
                && previous.TryChildTime(child, switchedAt, out double priorElapsed, out var priorControl))
            {
                control = priorControl;
                childElapsed = control?._targetIsStop == true ? 0 : priorElapsed + local;
            }
            return true;
        }

        bool TryLocalChildTime(AnObjectParameter child, double elapsed, out double childElapsed,
            out AnObjectControlInfoParameter control, out double origin)
        {
            var now = SampleLocal(elapsed);
            childElapsed = 0; control = null; origin = 0;
            if (!AnTimeline.Visible(child._timeRange, now.ObjectTime)) return false;
            double activation = 0;
            for (int i = 0; i < segments.Count; i++)
            {
                var segment = segments[i]; var range = segment.Label._timeRange;
                bool atStart = AnTimeline.Visible(child._timeRange, range.x + AnTimeline.ObjectTimeEpsilon);
                bool atPrevious = i > 0 && AnTimeline.Visible(child._timeRange,
                    segments[i - 1].Label._timeRange.y - AnTimeline.ObjectTimeEpsilon);
                if (atStart && !atPrevious && LastOccurrence(i, 0, elapsed, out double entered))
                {
                    bool loopingEntry = cycleIndex == i && entered > segment.Start - initialOffset;
                    bool previousCycleVisible = AnTimeline.Visible(child._timeRange,
                        segments[segments.Count - 1].Label._timeRange.y - AnTimeline.ObjectTimeEpsilon);
                    if (!loopingEntry || !previousCycleVisible) activation = Math.Max(activation, entered);
                }
                if (!atStart && child._timeRange.x >= range.x && child._timeRange.x < range.x + segment.Duration
                    && LastOccurrence(i, child._timeRange.x - range.x, elapsed, out double started))
                    activation = Math.Max(activation, started);
                if (cycleIndex == i && atStart && !AnTimeline.Visible(child._timeRange,
                    segments[segments.Count - 1].Label._timeRange.y - AnTimeline.ObjectTimeEpsilon)
                    && LastOccurrence(i, 0, elapsed, out double cycleEntry))
                    activation = Math.Max(activation, cycleEntry);
            }
            origin = activation;
            // _CreateAllObjectControlInfoList 0x1EC5C00 and _UpdateObjectControlInfoList 0x1FB2130.
            for (int i = 0; i < segments.Count; i++)
            {
                var segment = segments[i];
                foreach (var command in segment.Label._objectControlInfoParamList ?? Array.Empty<AnObjectControlInfoParameter>())
                {
                    if (command == null || command._targetName != child._objectName) continue;
                    double within = Math.Max(0, command._startTime - segment.Label._timeRange.x);
                    if (within >= segment.Duration && segment.Duration > 0) continue;
                    if (LastOccurrence(i, within, elapsed, out double when) && when >= origin)
                    { origin = when; control = command; }
                }
            }
            childElapsed = control?._targetIsStop == true ? 0 : Math.Max(0, elapsed - origin);
            return true;
        }

        static void CheckTime(double time)
        {
            if (double.IsNaN(time) || double.IsInfinity(time) || time < 0) throw new ArgumentOutOfRangeException(nameof(time));
        }
    }
}
