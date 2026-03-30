using System.Collections.Generic;
using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Global hearing stimulus system: raise sound events; listeners query by position/range/time.
    /// </summary>
    public static class StimulusSystem
    {
        private static readonly List<HearingStimulus> _stimuli = new List<HearingStimulus>();
        private const int MaxStimuli = 64;
        private const float DefaultMaxAge = 10f;

        /// <summary>Raise a sound at world position with strength (e.g. 1 = normal, 2 = loud).</summary>
        public static void RaiseSound(Vector3 position, float strength = 1f)
        {
            float t = UnityEngine.Time.time;
            _stimuli.Add(new HearingStimulus(position, strength, t));
            while (_stimuli.Count > MaxStimuli)
                _stimuli.RemoveAt(0);
        }

        /// <summary>Get stimuli within range of listener, not older than maxAge seconds. Old entries removed.</summary>
        public static void GetStimuliInRange(Vector3 listenerPosition, float maxRange, float maxAge,
            List<HearingStimulus> outStimuli)
        {
            outStimuli.Clear();
            float now = UnityEngine.Time.time;
            float minTime = now - maxAge;
            float maxRangeSq = maxRange * maxRange;

            for (int i = _stimuli.Count - 1; i >= 0; i--)
            {
                var s = _stimuli[i];
                if (s.Time < minTime)
                {
                    _stimuli.RemoveAt(i);
                    continue;
                }
                float distSq = (s.Position - listenerPosition).sqrMagnitude;
                if (distSq <= maxRangeSq)
                    outStimuli.Add(s);
            }
        }

        /// <summary>Get the most recent stimulus within range (if any). Returns true and fills outStimulus.</summary>
        public static bool GetLastStimulusInRange(Vector3 listenerPosition, float maxRange, float maxAge,
            out HearingStimulus outStimulus)
        {
            var list = new List<HearingStimulus>();
            GetStimuliInRange(listenerPosition, maxRange, maxAge, list);
            if (list.Count == 0)
            {
                outStimulus = default;
                return false;
            }
            HearingStimulus latest = list[0];
            for (int i = 1; i < list.Count; i++)
                if (list[i].Time > latest.Time)
                    latest = list[i];
            outStimulus = latest;
            return true;
        }

        /// <summary>Clear all stimuli (e.g. for tests).</summary>
        public static void Clear()
        {
            _stimuli.Clear();
        }
    }
}
