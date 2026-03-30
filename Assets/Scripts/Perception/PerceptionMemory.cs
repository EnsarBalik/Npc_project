using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Memory slot for last known target: position + time. Stored in blackboard; valid for maxAge seconds.
    /// </summary>
    public class PerceptionMemory
    {
        public Vector3 LastKnownPosition { get; set; }
        public float LastKnownTime { get; set; }

        public PerceptionMemory() { }

        public PerceptionMemory(Vector3 position, float time)
        {
            LastKnownPosition = position;
            LastKnownTime = time;
        }

        /// <summary>True if memory is still valid (not older than maxAge seconds).</summary>
        public bool IsValid(float maxAge)
        {
            return (UnityEngine.Time.time - LastKnownTime) <= maxAge;
        }

        /// <summary>Update memory with new position and current time.</summary>
        public void Update(Vector3 position)
        {
            LastKnownPosition = position;
            LastKnownTime = UnityEngine.Time.time;
        }
    }
}
