using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Blackboard slot for "first sight" recognition: NPC stops and "recognizes" for a duration before chase/attack.
    /// RecognitionUntil = end time; CompletedForCurrentSighting = already did recognition this sighting.
    /// </summary>
    public class RecognitionState
    {
        /// <summary>Time.time when recognition phase ends. 0 = not in recognition.</summary>
        public float RecognitionUntil { get; set; }

        /// <summary>True after recognition duration completed this sighting; cleared when LOS is lost.</summary>
        public bool CompletedForCurrentSighting { get; set; }
    }
}
