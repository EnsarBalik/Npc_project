using UnityEngine;

namespace NpcProject.IK
{
    /// <summary>
    /// Blackboard slot for temporary look-at position override (e.g. ambient look-around).
    /// When Active, LookAtIK uses Position instead of target/blackboard.
    /// </summary>
    public class LookAtOverride
    {
        public Vector3 Position { get; set; }
        public bool Active { get; set; }
    }
}
