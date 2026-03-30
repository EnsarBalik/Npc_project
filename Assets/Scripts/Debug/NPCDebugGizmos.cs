using UnityEngine;
using NpcProject.BT;
using NpcProject.Perception;

namespace NpcProject.Debug
{
    /// <summary>
    /// Draws FOV cone, LOS line to target, last known position, and target marker in Scene view when selected.
    /// </summary>
    [RequireComponent(typeof(BehaviorTreeRunner))]
    public class NPCDebugGizmos : MonoBehaviour
    {
        [SerializeField] private bool drawFovCone = true;
        [SerializeField] private bool drawLosToTarget = true;
        [SerializeField] private bool drawLastKnownPosition = true;
        [SerializeField] private bool drawTargetMarker = true;

        private BehaviorTreeRunner _runner;
        private VisionSensor _vision;
        private const int FovSegments = 24;

        private void OnDrawGizmosSelected()
        {
            _runner = _runner != null ? _runner : GetComponent<BehaviorTreeRunner>();
            _vision = _vision != null ? _vision : GetComponent<VisionSensor>();
            if (_runner == null) return;

            Transform t = transform;
            Vector3 eye = _vision != null ? _vision.EyePosition : t.position + Vector3.up * 1.5f;
            float fovDeg = _vision != null ? _vision.FovAngleDeg : 90f;
            float range = _vision != null ? _vision.Range : 15f;

            if (drawFovCone)
            {
                Gizmos.color = new Color(0f, 1f, 0.5f, 0.15f);
                float halfFovRad = (fovDeg * 0.5f) * Mathf.Deg2Rad;
                Vector3 forward = t.forward;
                forward.y = 0f;
                if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
                forward.Normalize();
                Quaternion left = Quaternion.AngleAxis(-fovDeg * 0.5f, Vector3.up);
                Vector3 dir = left * forward;
                Vector3 prev = eye + dir * range;
                for (int i = 1; i <= FovSegments; i++)
                {
                    float angle = (fovDeg * i) / FovSegments - fovDeg * 0.5f;
                    Quaternion rot = Quaternion.AngleAxis(angle, Vector3.up);
                    Vector3 d = rot * forward * range;
                    Vector3 p = eye + d;
                    Gizmos.DrawLine(eye, p);
                    Gizmos.DrawLine(prev, p);
                    prev = p;
                }
                Gizmos.DrawLine(eye, prev);
            }

            if (!_runner.Blackboard.TryGet<Transform>(out Transform target))
            {
                if (drawLastKnownPosition && _runner.Blackboard.TryGet<PerceptionMemory>(out var memory) && memory != null)
                {
                    Gizmos.color = Color.yellow;
                    Gizmos.DrawWireSphere(memory.LastKnownPosition, 0.4f);
                }
                return;
            }

            if (drawTargetMarker)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(target.position + Vector3.up * 1f, 0.5f);
            }

            if (drawLosToTarget)
            {
                Vector3 toTarget = target.position - eye;
                toTarget.y = 0f;
                float dist = toTarget.magnitude;
                bool hasLos = _vision != null && dist > 0.01f && _vision.HasLineOfSight(eye, target.position + Vector3.up * 1f);
                Gizmos.color = hasLos ? Color.green : Color.red;
                Gizmos.DrawLine(eye, target.position + Vector3.up * 1f);
            }

            if (drawLastKnownPosition && _runner.Blackboard.TryGet<PerceptionMemory>(out var mem) && mem != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(mem.LastKnownPosition, 0.4f);
            }
        }
    }
}
