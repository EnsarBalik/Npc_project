using UnityEngine;

namespace NpcProject.Data
{
    [CreateAssetMenu(fileName = "LocomotionTuning", menuName = "NPC/Locomotion Tuning")]
    public class LocomotionTuning : ScriptableObject
    {
        [Header("Patrol")]
        [Min(0f)] public float patrolRadius = 10f;
        [Min(0f)] public float arrivalThreshold = 0.5f;

        [Header("Strafe / Keep distance")]
        [Min(0f)] public float strafeDistance = 8f;
        [Range(-180f, 180f)] public float strafeAngleOffsetDeg = 45f;
        [Min(0f)] public float keepDistancePreferred = 8f;

        public float PatrolRadius => patrolRadius;
        public float ArrivalThreshold => arrivalThreshold;
        public float StrafeDistance => strafeDistance;
        public float StrafeAngleOffsetDeg => strafeAngleOffsetDeg;
        public float KeepDistancePreferred => keepDistancePreferred;
    }
}
