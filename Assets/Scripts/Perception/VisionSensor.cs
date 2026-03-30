using UnityEngine;
using NpcProject.Data;

namespace NpcProject.Perception
{
    /// <summary>
    /// Vision: FOV cone check + LOS raycast. Attach to agent; use layer mask to block LOS.
    /// </summary>
    public class VisionSensor : MonoBehaviour
    {
        [SerializeField, Range(1f, 180f), Tooltip("Full FOV angle in degrees (e.g. 90 = 45° each side)")]
        private float fovAngleDeg = 90f;

        [SerializeField, Min(0.1f)]
        private float range = 15f;

        /// <summary>Apply perception tuning at runtime (e.g. from EnemyArchetype). Overwrites FOV and range.</summary>
        public void ApplyTuning(PerceptionTuning tuning)
        {
            if (tuning == null) return;
            fovAngleDeg = tuning.FovAngleDeg;
            range = tuning.VisionRange;
        }

        [SerializeField, Tooltip("Layers that block line-of-sight (e.g. Default, Environment)")]
        private LayerMask losBlockingLayers = -1;

        [SerializeField, Tooltip("Optional: offset from transform.position for eye height")]
        private Vector3 eyeOffset = Vector3.zero;

        public float FovAngleDeg => fovAngleDeg;
        public float Range => range;
        public LayerMask LosBlockingLayers => losBlockingLayers;
        public Vector3 EyePosition => transform.TransformPoint(eyeOffset);

        /// <summary>True if target is within FOV cone and has clear LOS (no block on losBlockingLayers).</summary>
        public bool CanSee(Transform target)
        {
            if (target == null) return false;
            return CanSeePoint(target.position);
        }

        /// <summary>True if world position is within FOV and has clear LOS.</summary>
        public bool CanSeePoint(Vector3 worldPosition)
        {
            Vector3 eye = EyePosition;
            Vector3 toTarget = worldPosition - eye;
            float distSq = toTarget.sqrMagnitude;
            if (distSq <= 0f || distSq > range * range) return false;

            float halfFovRad = (fovAngleDeg * 0.5f) * Mathf.Deg2Rad;
            Vector3 forward = transform.forward;
            float cosAngle = Vector3.Dot(forward.normalized, toTarget.normalized);
            if (cosAngle < Mathf.Cos(halfFovRad)) return false;

            if (HasLineOfSight(eye, worldPosition) == false) return false;
            return true;
        }

        /// <summary>Raycast from eye to point; returns true if nothing on losBlockingLayers blocks.</summary>
        public bool HasLineOfSight(Vector3 from, Vector3 to)
        {
            Vector3 dir = to - from;
            float dist = dir.magnitude;
            if (dist <= 0f) return true;
            return !UnityEngine.Physics.Raycast(from, dir / dist, dist, losBlockingLayers);
        }

        /// <summary>Convenience: raycast from sensor eye to target; returns true if clear.</summary>
        public bool HasLineOfSightTo(Vector3 worldPosition)
        {
            return HasLineOfSight(EyePosition, worldPosition);
        }
    }
}
