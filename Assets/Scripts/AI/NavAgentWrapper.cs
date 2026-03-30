using UnityEngine;
using UnityEngine.AI;

namespace NpcProject.AI
{
    /// <summary>
    /// Wraps NavMeshAgent: MoveTo, Stop, FaceTarget, orbit/strafe point selection. Debug: draw path + destination.
    /// Runs LateUpdate last (ExecutionOrder 32000) so rotation during pause isn't overridden by Animator/root motion.
    /// </summary>
    [DefaultExecutionOrder(32000)]
    [RequireComponent(typeof(NavMeshAgent))]
    public class NavAgentWrapper : MonoBehaviour
    {
        [SerializeField, Tooltip("Draw nav path and destination in Scene view when selected")]
        private bool drawPathGizmo = true;

        [Header("Arrival")]
        [SerializeField, Min(0.1f), Tooltip("Distance to destination below which NPC is considered arrived. Fires OnArrived at that moment.")]
        private float arrivalThreshold = 0.5f;

        [Header("New path pause")]
        [Tooltip("When NPC gets a new destination, stop for this many seconds before moving. 0 = no pause.")]
        [SerializeField, Min(0f)] public float newPathPauseDurationSeconds = 1f;
        [SerializeField, Min(0.1f), Tooltip("Destination change beyond this distance (m) counts as new path")]
        private float newPathDistanceThreshold = 0.5f;

        private NavMeshAgent _agent;
        private float _lastStrafeAngleDeg;
        private Vector3? _pendingDestination;
        private float _pauseUntil;
        private bool _arrivalFired;
        private bool _updateRotationWasTrue;

        /// <summary>Fired once when NPC arrives at destination (RemainingDistance &lt;= arrivalThreshold). Subscribe to set next destination at that moment.</summary>
        public event System.Action OnArrived;

        /// <summary>Fired as soon as a new path/destination is set (MoveTo called). Parameter = world position of destination. Subscribe to fire turn-in-place trigger at that moment.</summary>
        public event System.Action<Vector3> OnNewPathSet;

        public NavMeshAgent Agent => _agent ??= GetComponent<NavMeshAgent>();
        public bool HasPath => Agent.hasPath;
        public float RemainingDistance => Agent.hasPath ? Agent.remainingDistance : 0f;
        public Vector3 Velocity => Agent.velocity;
        public Vector3 Destination => Agent.destination;

        /// <summary>True while waiting before moving to a new destination (turn-in-place can use PendingDestination).</summary>
        public bool IsInNewPathPause => _pauseUntil > 0f && Time.time < _pauseUntil;
        /// <summary>Seconds left until pause ends; 0 when not in pause.</summary>
        public float RemainingPauseTime => _pauseUntil > 0f && Time.time < _pauseUntil ? Mathf.Max(0.001f, _pauseUntil - Time.time) : 0f;
        /// <summary>Next destination to move to after pause; null when not in pause. Use for rotating toward before moving.</summary>
        public Vector3? PendingDestination => _pendingDestination;

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
        }

        /// <summary>Set destination and start moving. If new path and pause &gt; 0, stops first then moves after timer.</summary>
        public void MoveTo(Vector3 worldPosition)
        {
            bool alreadyPausing = _pauseUntil > 0f && Time.time < _pauseUntil;
            bool isNewPath = !Agent.hasPath || Vector3.SqrMagnitude(worldPosition - Agent.destination) > newPathDistanceThreshold * newPathDistanceThreshold;

            if (isNewPath && newPathPauseDurationSeconds > 0f)
            {
                _pendingDestination = worldPosition;
                OnNewPathSet?.Invoke(worldPosition);
                if (!alreadyPausing)
                {
                    _pauseUntil = Time.time + newPathPauseDurationSeconds;
                    Agent.isStopped = true;
                    _updateRotationWasTrue = Agent.updateRotation;
                    Agent.updateRotation = false;
                    return;
                }
                return;
            }

            _pendingDestination = null;
            _pauseUntil = 0f;
            Agent.isStopped = false;
            Agent.SetDestination(worldPosition);
            OnNewPathSet?.Invoke(worldPosition);
        }

        /// <summary>Stop moving and clear path.</summary>
        public void Stop()
        {
            Agent.isStopped = true;
            Agent.ResetPath();
            if (_pauseUntil > 0f)
                Agent.updateRotation = _updateRotationWasTrue;
            _pendingDestination = null;
            _pauseUntil = 0f;
            _arrivalFired = false;
        }

        /// <summary>Rotate toward world position immediately (one-shot).</summary>
        public void FaceTarget(Vector3 worldPosition)
        {
            RotateToward(worldPosition, 360f);
        }

        /// <summary>No-op; kept for API compatibility (SyntyLocomotionAnimatorDriver).</summary>
        public void StopFacingTarget() { }

        private void Update()
        {
            if (Agent.hasPath && Agent.remainingDistance <= arrivalThreshold)
            {
                if (!_arrivalFired)
                {
                    _arrivalFired = true;
                    OnArrived?.Invoke();
                }
            }
            else
                _arrivalFired = false;

            if (_pauseUntil > 0f && Time.time >= _pauseUntil && _pendingDestination.HasValue)
            {
                Agent.SetDestination(_pendingDestination.Value);
                Agent.isStopped = false;
                Agent.updateRotation = _updateRotationWasTrue;
                _pendingDestination = null;
                _pauseUntil = 0f;
            }
        }

        private void LateUpdate()
        {
            if (!IsInNewPathPause || !PendingDestination.HasValue) return;

            Vector3 targetPos = PendingDestination.Value;
            Vector3 pos = transform.position;
            Vector3 toTarget = targetPos - pos;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude < 0.0001f) return;

            Vector3 forward = transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.0001f) return;

            float angleDeg = Vector3.SignedAngle(forward.normalized, toTarget.normalized, Vector3.up);
            float absAngle = Mathf.Abs(angleDeg);
            if (absAngle < 0.5f) return;

            float remainingTime = RemainingPauseTime;
            float speed = remainingTime > 0.001f ? absAngle / remainingTime : absAngle / 0.001f;
            float step = Mathf.Min(speed * Time.deltaTime, absAngle);

            Quaternion targetRot = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, step);
        }

        /// <summary>Rotate transform toward world position (XZ plane).</summary>
        private void RotateToward(Vector3 worldPosition, float maxDegrees)
        {
            Vector3 toTarget = worldPosition - transform.position;
            toTarget.y = 0f;
            if (toTarget.sqrMagnitude < 0.0001f) return;

            Quaternion targetRot = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, maxDegrees);
        }

        /// <summary>Get a point on the XZ circle around center at given distance and angle (deg).</summary>
        public static Vector3 GetOrbitPoint(Vector3 center, float distance, float angleDeg)
        {
            float rad = angleDeg * Mathf.Deg2Rad;
            return center + new Vector3(Mathf.Sin(rad) * distance, 0f, Mathf.Cos(rad) * distance);
        }

        /// <summary>Set destination to a point orbiting targetCenter at distance; angleDeg on XZ circle.</summary>
        public void SetStrafeDestination(Vector3 targetCenter, float distance, float angleDeg)
        {
            Vector3 dest = GetOrbitPoint(targetCenter, distance, angleDeg);
            if (NavMesh.SamplePosition(dest, out NavMeshHit hit, distance * 0.5f, Agent.areaMask))
                dest = hit.position;
            MoveTo(dest);
            _lastStrafeAngleDeg = angleDeg;
        }

        /// <summary>Pick an orbit angle (e.g. relative to current position) and set strafe destination.</summary>
        public void StrafeAroundTarget(Vector3 targetCenter, float distance, float angleOffsetDeg = 0f)
        {
            Vector3 toAgent = transform.position - targetCenter;
            toAgent.y = 0f;
            float currentAngle = Mathf.Atan2(toAgent.x, toAgent.z) * Mathf.Rad2Deg;
            float angle = currentAngle + angleOffsetDeg;
            SetStrafeDestination(targetCenter, distance, angle);
        }

        /// <summary>Last angle used by SetStrafeDestination (for sequential strafe steps).</summary>
        public float LastStrafeAngleDeg => _lastStrafeAngleDeg;

        private void OnDrawGizmos()
        {
            if (Agent == null) return;

            if (_pendingDestination.HasValue)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(_pendingDestination.Value, 0.6f);
                if (transform != null)
                    Gizmos.DrawLine(transform.position, _pendingDestination.Value);
            }

            if (!drawPathGizmo || !Agent.hasPath) return;

            var path = Agent.path;
            if (path.corners.Length < 2) return;

            Gizmos.color = Color.cyan;
            for (int i = 0; i < path.corners.Length - 1; i++)
                Gizmos.DrawLine(path.corners[i], path.corners[i + 1]);

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(Agent.destination, 0.5f);
        }
    }
}
