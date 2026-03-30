using NpcProject.BT;
using NpcProject.IK;
using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// During ambient look: drives LookAtOverride so the NPC looks left-right within FOV angle
    /// instead of staring at a single point. Runs every frame for smooth sweep.
    /// Requires BehaviorTreeRunner (blackboard), AmbientLookState set by AmbientLookController.
    /// </summary>
    public class AmbientLookSweepController : MonoBehaviour
    {
        [SerializeField, Min(0.1f), Tooltip("Distance in front of NPC for the look-at point (sweep arc).")]
        private float lookRadius = 3f;

        private BehaviorTreeRunner _runner;
        private bool _wasInAmbientLook;

        private BehaviorTreeRunner Runner => _runner != null ? _runner : (_runner = GetComponent<BehaviorTreeRunner>());

        private void Update()
        {
            if (Runner == null || Runner.Blackboard == null) return;
            if (!Runner.Blackboard.TryGet<AmbientLookState>(out var state) || state == null)
            {
                _wasInAmbientLook = false;
                return;
            }

            bool inAmbientLook = state.Active && Time.time < state.LookUntil;

            if (!inAmbientLook)
            {
                if (_wasInAmbientLook)
                    ClearLookOverride();
                _wasInAmbientLook = false;
                return;
            }
            _wasInAmbientLook = true;

            float duration = state.LookUntil - state.StartTime;
            if (duration <= 0f) return;

            float progress = (Time.time - state.StartTime) / duration;
            float fovDeg = Runner.Archetype?.Perception != null
                ? Runner.Archetype.Perception.FovAngleDeg
                : 90f;
            float halfFov = fovDeg * 0.5f;
            float angleDeg = Mathf.Sin(progress * 2f * Mathf.PI) * halfFov;

            Vector3 fwd = transform.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
            fwd.Normalize();
            Quaternion rot = Quaternion.Euler(0f, angleDeg, 0f);
            Vector3 lookDir = rot * fwd;
            Vector3 lookPosition = transform.position + lookDir * lookRadius;

            if (!Runner.Blackboard.TryGet<LookAtOverride>(out var over) || over == null)
            {
                over = new LookAtOverride();
                Runner.Blackboard.Set(over);
            }
            over.Active = true;
            over.Position = lookPosition;
        }

        private void ClearLookOverride()
        {
            if (Runner?.Blackboard == null) return;
            if (Runner.Blackboard.TryGet<LookAtOverride>(out var o) && o != null)
                o.Active = false;
        }
    }
}
