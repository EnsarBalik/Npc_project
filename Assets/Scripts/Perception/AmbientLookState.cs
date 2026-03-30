using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Blackboard state for ambient look: when the NPC is in "stop and look around" phase.
    /// Set by AmbientLookController; read by AmbientLookSweepController and AmbientHandIK.
    /// </summary>
    public class AmbientLookState
    {
        public bool Active { get; set; }
        public float LookUntil { get; set; }
        public float StartTime { get; set; }
    }
}
