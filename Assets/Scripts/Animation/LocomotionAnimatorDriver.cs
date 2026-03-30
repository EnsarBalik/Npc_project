using UnityEngine;
using UnityEngine.AI;
using NpcProject.AI;
using NpcProject.BT;
using NpcProject.IK;

namespace NpcProject.Animation
{
    /// <summary>
    /// Maps NavMeshAgent velocity to 2D strafe blend (MoveX/MoveY) + Speed.
    /// Animator: add Float params MoveX, MoveY, Speed (or set custom names below). Use 2D Freeform Cartesian blend tree.
    /// If only Idle plays: check (1) parameter names match, (2) NPC has a path and is moving (velocity &gt; 0).
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class LocomotionAnimatorDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private NavAgentWrapper navWrapper;

        [Header("Animator parameters (leave empty to use MoveX, MoveY, Speed)")]
        [Tooltip("Blend tree horizontal / strafe. Default: MoveX")]
        [SerializeField] private string moveXParam = "MoveX";
        [Tooltip("Blend tree forward. Default: MoveY")]
        [SerializeField] private string moveYParam = "MoveY";
        [Tooltip("Speed 0–1 for Idle/Walk/Run. Default: Speed")]
        [SerializeField] private string speedParam = "Speed";

        [Header("Speed normalization")]
        [SerializeField, Min(0.01f)] private float runSpeed = 5f;

        [Header("Rotation")]
        [SerializeField, Tooltip("If true, NavMeshAgent rotates transform; else we rotate with turn smoothing")]
        private bool agentDrivesRotation = false;
        [SerializeField, Min(0f)] private float turnSpeedDegPerSec = 360f;

        [Header("Turn-in-place (when agent does not drive rotation)")]
        [SerializeField, Range(0f, 90f)] private float turn90ThresholdDeg = 70f;
        [SerializeField, Range(90f, 180f)] private float turn180ThresholdDeg = 140f;
        [SerializeField, Min(0f)] private float minSpeedForTurnInPlace = 0.2f;

        private NavMeshAgent _agent;
        private bool _turnInPlaceActive;
        private int _moveXHash = -1;
        private int _moveYHash = -1;
        private int _speedHash = -1;

        private Animator Anim => animator != null ? animator : (animator = GetComponent<Animator>());
        private NavAgentWrapper Nav => navWrapper != null ? navWrapper : (navWrapper = GetComponent<NavAgentWrapper>());
        private NavMeshAgent Agent => _agent != null ? _agent : (_agent = GetComponent<NavMeshAgent>());

        private bool IsLookOverrideActive()
        {
            var runner = GetComponent<BehaviorTreeRunner>();
            if (runner?.Blackboard == null) return false;
            return runner.Blackboard.TryGet<LookAtOverride>(out var over) && over != null && over.Active;
        }

        private void Awake()
        {
            if (Agent != null)
                Agent.updateRotation = agentDrivesRotation;
        }

        private void Update()
        {
            if (Anim == null) return;

            Vector3 velocity = Nav != null ? Nav.Velocity : (Agent != null ? Agent.velocity : Vector3.zero);
            if (Agent != null && Agent.isStopped)
                velocity = Vector3.zero;
            if (IsLookOverrideActive())
                velocity = Vector3.zero;
            velocity.y = 0f;

            float speed = velocity.magnitude;
            float normalizedSpeed = runSpeed > 0f ? Mathf.Clamp01(speed / runSpeed) : 0f;

            Vector3 localMove = Vector3.zero;
            if (speed > 0.001f)
            {
                Vector3 forward = transform.forward;
                forward.y = 0f;
                Vector3 right = transform.right;
                right.y = 0f;
                if (forward.sqrMagnitude > 0.01f && right.sqrMagnitude > 0.01f)
                {
                    forward.Normalize();
                    right.Normalize();
                    localMove.z = Vector3.Dot(velocity.normalized, forward);
                    localMove.x = Vector3.Dot(velocity.normalized, right);
                }
            }

            int moveXId = _moveXHash >= 0 ? _moveXHash : (_moveXHash = Animator.StringToHash(string.IsNullOrEmpty(moveXParam) ? "MoveX" : moveXParam));
            int moveYId = _moveYHash >= 0 ? _moveYHash : (_moveYHash = Animator.StringToHash(string.IsNullOrEmpty(moveYParam) ? "MoveY" : moveYParam));
            int speedId = _speedHash >= 0 ? _speedHash : (_speedHash = Animator.StringToHash(string.IsNullOrEmpty(speedParam) ? "Speed" : speedParam));
            Anim.SetFloat(moveXId, localMove.x);
            Anim.SetFloat(moveYId, localMove.z);
            Anim.SetFloat(speedId, normalizedSpeed);

            if (!agentDrivesRotation)
            {
                if (speed > minSpeedForTurnInPlace)
                {
                    _turnInPlaceActive = false;
                    RotateToward(velocity.normalized, turnSpeedDegPerSec * Time.deltaTime);
                }
                else
                {
                    UpdateTurnInPlace(velocity, speed);
                }
            }
        }

        private void UpdateTurnInPlace(Vector3 velocity, float speed)
        {
            // Note: TurnInPlaceController was removed (only needed for old NPC animator with Turn90L/R/Turn180 triggers)
            // Synty animator uses IsTurningInPlace + CameraRotationOffset instead (see SyntyLocomotionAnimatorDriver)

            Vector3 desiredFacing = GetDesiredFacing();
            if (desiredFacing.sqrMagnitude < 0.0001f) return;

            float angleDeg = AngleSigned(transform.forward, desiredFacing, Vector3.up);
            float absAngle = Mathf.Abs(angleDeg);

            if (_turnInPlaceActive) return;

            if (absAngle >= turn180ThresholdDeg)
            {
                Anim.SetTrigger(AnimatorParams.Turn180Hash);
                _turnInPlaceActive = true;
            }
            else if (absAngle >= turn90ThresholdDeg)
            {
                Anim.SetTrigger(angleDeg > 0f ? AnimatorParams.Turn90RHash : AnimatorParams.Turn90LHash);
                _turnInPlaceActive = true;
            }
            else
            {
                RotateToward(desiredFacing, turnSpeedDegPerSec * Time.deltaTime);
            }
        }

        private Vector3 GetDesiredFacing()
        {
            if (Nav != null && Nav.HasPath)
            {
                Vector3 toDest = Nav.Destination - transform.position;
                toDest.y = 0f;
                if (toDest.sqrMagnitude > 0.01f)
                    return toDest.normalized;
            }
            if (Agent != null && Agent.hasPath)
            {
                Vector3 toSteering = Agent.steeringTarget - transform.position;
                toSteering.y = 0f;
                if (toSteering.sqrMagnitude > 0.01f)
                    return toSteering.normalized;
            }
            return Vector3.zero;
        }

        private void RotateToward(Vector3 worldDirectionXZ, float maxDegrees)
        {
            if (worldDirectionXZ.sqrMagnitude < 0.0001f) return;
            Quaternion targetRot = Quaternion.LookRotation(worldDirectionXZ.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, maxDegrees);
        }

        private static float AngleSigned(Vector3 from, Vector3 to, Vector3 axis)
        {
            from.y = 0f;
            to.y = 0f;
            if (from.sqrMagnitude < 0.0001f || to.sqrMagnitude < 0.0001f) return 0f;
            return Vector3.SignedAngle(from.normalized, to.normalized, axis);
        }

        /// <summary>Call from turn-in-place animation end (e.g. state behaviour) to allow next turn.</summary>
        public void OnTurnInPlaceEnded()
        {
            _turnInPlaceActive = false;
        }
    }
}
