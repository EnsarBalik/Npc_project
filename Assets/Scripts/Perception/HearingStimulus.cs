using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Single sound stimulus: position, strength, and time (for decay/range checks).
    /// </summary>
    public struct HearingStimulus
    {
        public Vector3 Position;
        public float Strength;
        public float Time;

        public HearingStimulus(Vector3 position, float strength, float time)
        {
            Position = position;
            Strength = strength;
            Time = time;
        }
    }
}
