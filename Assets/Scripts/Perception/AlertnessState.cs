using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Blackboard slot for alertness layer: 0 = Calm, ~0.5 = Suspicious, 1 = Alert.
    /// Used by AlertnessService; read by BT/animator for realism behaviors.
    /// </summary>
    public class AlertnessState
    {
        /// <summary>0..1. Calm=0, Suspicious ~0.5, Alert=1.</summary>
        public float Alertness { get; set; }

        /// <summary>Seconds since target was last seen (LOS). 0 when currently seeing.</summary>
        public float TimeSinceLastSeen { get; set; }

        /// <summary>Internal: had LOS on previous update (for capturing LastKnownPos on loss).</summary>
        public bool HadLOSLastFrame { get; set; }

        public AlertnessState()
        {
            Alertness = 0f;
            TimeSinceLastSeen = float.MaxValue;
        }
    }
}
