using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Blackboard slot for search look-around at last known position.
    /// Used by SearchLookAction; holds timed state and look points.
    /// </summary>
    public class SearchLookState
    {
        public float StartTime { get; set; }
        public int CurrentPointIndex { get; set; }
        public float LastPointChangeTime { get; set; }
        public bool Active { get; set; }
        public Vector3[] LookPoints { get; set; }
    }
}
