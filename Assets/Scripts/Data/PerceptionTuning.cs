using UnityEngine;

namespace NpcProject.Data
{
    [CreateAssetMenu(fileName = "PerceptionTuning", menuName = "NPC/Perception Tuning")]
    public class PerceptionTuning : ScriptableObject
    {
        [Header("Vision")]
        [Range(1f, 180f)] public float fovAngleDeg = 90f;
        [Min(0.1f)] public float visionRange = 15f;

        [Header("Hearing")]
        [Min(0f)] public float hearRange = 20f;
        [Min(0f)] public float hearMaxAge = 5f;

        [Header("Memory")]
        [Min(0f)] public float lostTargetTimeout = 5f;
        [Min(0f)] public float memoryMaxAge = 10f;

        [Header("Recognition (first sight)")]
        [Tooltip("Seconds to stand still and \"recognize\" when first seeing the player. Inspector-tunable.")]
        [Min(0f)] public float recognitionDuration = 1f;

        [Header("Alertness (realism)")]
        [Tooltip("Alertness rise per second when target has LOS. 0..1 scale.")]
        [Min(0f)] public float alertnessRisePerSecond = 2f;
        [Tooltip("Alertness decay per second when no LOS.")]
        [Min(0f)] public float alertnessDecayPerSecond = 0.4f;
        [Tooltip("Alertness bump when a sound stimulus is heard in range.")]
        [Min(0f)] public float hearingAlertnessBump = 0.15f;

        [Header("Ambient look (realism)")]
        [Tooltip("Min seconds between ambient look-arounds when calm.")]
        [Min(0f)] public float ambientLookIntervalMin = 6f;
        [Tooltip("Max seconds between ambient look-arounds.")]
        [Min(0f)] public float ambientLookIntervalMax = 14f;
        [Tooltip("Min duration of one look-around (seconds).")]
        [Min(0f)] public float ambientLookDurationMin = 0.8f;
        [Tooltip("Max duration of one look-around (seconds).")]
        [Min(0f)] public float ambientLookDurationMax = 2.2f;
        [Tooltip("Distance in front of NPC for look points (left/right/forward).")]
        [Min(0.1f)] public float ambientLookRadius = 3f;
        [Tooltip("Only do ambient look when alertness is below this (0..1).")]
        [Range(0f, 1f)] public float ambientAlertnessMaxForLook = 0.4f;

        [Header("Search look (after losing target)")]
        [Tooltip("Duration of look-around at last known position (seconds).")]
        [Min(0.1f)] public float searchLookDuration = 2.5f;
        [Tooltip("Distance for look points (left/right/forward) at last known.")]
        [Min(0.1f)] public float searchLookRadius = 3f;
        [Tooltip("Seconds between switching look direction during search.")]
        [Min(0.1f)] public float searchLookPointInterval = 0.5f;

        public float FovAngleDeg => fovAngleDeg;
        public float VisionRange => visionRange;
        public float HearRange => hearRange;
        public float HearMaxAge => hearMaxAge;
        public float LostTargetTimeout => lostTargetTimeout;
        public float MemoryMaxAge => memoryMaxAge;
        public float RecognitionDuration => recognitionDuration;
        public float AlertnessRisePerSecond => alertnessRisePerSecond;
        public float AlertnessDecayPerSecond => alertnessDecayPerSecond;
        public float HearingAlertnessBump => hearingAlertnessBump;
        public float AmbientLookIntervalMin => ambientLookIntervalMin;
        public float AmbientLookIntervalMax => ambientLookIntervalMax;
        public float AmbientLookDurationMin => ambientLookDurationMin;
        public float AmbientLookDurationMax => ambientLookDurationMax;
        public float AmbientLookRadius => ambientLookRadius;
        public float AmbientAlertnessMaxForLook => ambientAlertnessMaxForLook;
        public float SearchLookDuration => searchLookDuration;
        public float SearchLookRadius => searchLookRadius;
        public float SearchLookPointInterval => searchLookPointInterval;
    }
}
