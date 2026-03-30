using UnityEngine;
using UnityEngine.AI;
using NpcProject.AI;
using NpcProject.BT;
using NpcProject.IK;

namespace NpcProject.Animation
{
    /// <summary>
    /// Maps NavMeshAgent velocity to Synty Animation Base Locomotion parameters (AC_Sidekick_Masculine).
    /// Drives MoveSpeed, CurrentGait, StrafeDirectionX/Z, ForwardStrafe, IsStopped, IsTurningInPlace, IsGrounded, etc.
    /// Use this driver when NPC uses Synty animator controller instead of the default NPCAnimator.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class SyntyLocomotionAnimatorDriver : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Animator animator;
        [SerializeField] private NavAgentWrapper navWrapper;

        [Header("Speed settings")]
        [SerializeField, Min(0.01f), Tooltip("Walk speed threshold (Gait 1)")]
        private float walkSpeed = 1.4f;
        [SerializeField, Min(0.01f), Tooltip("Run speed threshold (Gait 2)")]
        private float runSpeed = 2.5f;
        [SerializeField, Min(0.01f), Tooltip("Sprint speed threshold (Gait 3). Optional; if 0, max gait is Run.")]
        private float sprintSpeed = 7f;

        [SerializeField, Min(0f), Tooltip("Speed below which NPC is considered stopped (IsStopped=true). Keep low so locomotion transition fires when agent moves.")]
        private float stoppedSpeedThreshold = 0.1f;
        [SerializeField, Tooltip("Enable debug logs for turn-in-place (IsTurningInPlace, CameraRotationOffset)")]
        private bool debugTurnInPlace = false;
        [SerializeField, Tooltip("Stop NavAgentWrapper smooth rotation while IsTurningInPlace=true (only if Synty uses root motion for turn). Usually keep false so NavAgentWrapper handles rotation.")]
        private bool stopRotationDuringTurn = false;

        [Header("Locomotion start")]
        [SerializeField, Tooltip("Enable LocomotionStartDirection calculation (angle to target when starting)")]
        private bool enableLocomotionStartDirection = false;
        [SerializeField, Min(0f), Tooltip("Duration IsStarting stays true after movement begins. Set to match Run_Start animation length (~0.6s) to prevent hitch at end of Idle_ToRun.")]
        private float locomotionStartDuration = 0.65f;

        [Header("Grounded check")]
        [SerializeField, Tooltip("Use raycast for IsGrounded; else use NavMeshAgent.isOnNavMesh")]
        private bool useRaycastGrounded = false;
        [SerializeField] private LayerMask groundLayerMask = -1;
        [SerializeField, Min(0f)] private float groundedRayDistance = 0.3f;

        private NavMeshAgent _agent;
        private float _locomotionStartTimer;
        private bool _wasMoving;
        private bool? _applyRootMotionRestore;

        // Animator parameter hashes
        private int _moveSpeedHash = -1;
        private int _currentGaitHash = -1;
        private int _strafeDirectionXHash = -1;
        private int _strafeDirectionZHash = -1;
        private int _forwardStrafeHash = -1;
        private int _isStoppedHash = -1;
        private int _isTurningInPlaceHash = -1;
        private int _isStrafingHash = -1;
        private int _isCrouchingHash = -1;
        private int _isJumpingHash = -1;
        private int _isGroundedHash = -1;
        private int _fallingDurationHash = -1;
        private int _locomotionStartDirectionHash = -1;
        private int _inclineAngleHash = -1;
        private int _movementInputTappedHash = -1;
        private int _movementInputPressedHash = -1;
        private int _movementInputHeldHash = -1;
        private int _shuffleDirectionXHash = -1;
        private int _shuffleDirectionZHash = -1;
        private int _cameraRotationOffsetHash = -1;
        private int _leanValueHash = -1;
        private int _headLookXHash = -1;
        private int _headLookYHash = -1;
        private int _bodyLookXHash = -1;
        private int _bodyLookYHash = -1;
        private int _isWalkingHash = -1;
        private int _isStartingHash = -1;

        private Animator Anim => animator != null ? animator : (animator = GetComponent<Animator>());
        private NavAgentWrapper Nav => navWrapper != null ? navWrapper : (navWrapper = GetComponent<NavAgentWrapper>());
        private NavMeshAgent Agent => _agent != null ? _agent : (_agent = GetComponent<NavMeshAgent>());

        private bool IsLookOverrideActive()
        {
            var runner = GetComponent<BehaviorTreeRunner>();
            if (runner?.Blackboard == null) return false;
            return runner.Blackboard.TryGet<LookAtOverride>(out var over) && over != null && over.Active;
        }

        private void Update()
        {
            if (Anim == null) return;

            // Get velocity (zero if stopped or look override active)
            Vector3 velocity = Nav != null ? Nav.Velocity : (Agent != null ? Agent.velocity : Vector3.zero);
            if (Agent != null && Agent.isStopped)
                velocity = Vector3.zero;
            if (IsLookOverrideActive())
                velocity = Vector3.zero;
            velocity.y = 0f;

            float speed = velocity.magnitude;

            // --- MoveSpeed: Synty uses 0–1.4 range (0=idle, 1.4=walk, 2.5=run, 7=sprint) ---
            // We'll scale by runSpeed to get a normalized value, then multiply to match Synty's expected range.
            // Synty MoveSpeed: typically 0 (idle), ~1.4 (walk), ~2.5 (run), ~7 (sprint).
            // We'll just pass the raw speed; Synty blend trees are tuned to these values.
            float moveSpeed = speed;

            // --- CurrentGait: 0=Idle, 1=Walk, 2=Run, 3=Sprint ---
            int currentGait = CalculateGait(speed);

            // --- StrafeDirectionX / StrafeDirectionZ: normalized velocity in local space ---
            Vector3 strafeDir = Vector3.zero;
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
                    strafeDir.z = Vector3.Dot(velocity.normalized, forward);
                    strafeDir.x = Vector3.Dot(velocity.normalized, right);
                }
            }

            // --- ForwardStrafe: 1 if moving forward-ish, 0 if not (Synty uses this for blend) ---
            float forwardStrafe = strafeDir.z > 0.5f ? 1f : 0f;

            // --- IsStopped: true when speed is very low ---
            bool isStopped = speed < stoppedSpeedThreshold;

            // --- IsTurningInPlace & CameraRotationOffset: Synty uses both for turn-in-place ---
            // IsTurningInPlace (bool): true when stopped and need to turn
            // CameraRotationOffset (float): signed angle to desired direction (for TurnInPlace BlendTree)
            bool isTurningInPlace = false;
            float cameraRotationOffset = 0f;
            
            Vector3 desiredFacing = GetDesiredFacing();
            if (desiredFacing.sqrMagnitude > 0.0001f)
            {
                float angleDeg = Vector3.SignedAngle(transform.forward, desiredFacing, Vector3.up);
                
                // CameraRotationOffset: always set to angle (used by TurnInPlace BlendTree)
                // Synty BlendTree uses -25 to +25 range, but we can pass full angle
                cameraRotationOffset = angleDeg;
                
                // IsTurningInPlace: true when stopped and there's any meaningful angle to turn (> 1°)
                if (isStopped && Mathf.Abs(angleDeg) > 1f)
                {
                    isTurningInPlace = true;
                    
                    if (Nav != null && Nav.IsInNewPathPause && !_applyRootMotionRestore.HasValue)
                    {
                        _applyRootMotionRestore = Anim.applyRootMotion;
                        Anim.applyRootMotion = false;
                    }
                    
                    if (stopRotationDuringTurn && Nav != null)
                        Nav.StopFacingTarget();
                }
            }
            else if (debugTurnInPlace && isStopped)
            {
                UnityEngine.Debug.Log($"[SyntyDriver] Stopped but no desiredFacing (speed={speed:F2})");
            }

            if (!isTurningInPlace && _applyRootMotionRestore.HasValue)
            {
                Anim.applyRootMotion = _applyRootMotionRestore.Value;
                _applyRootMotionRestore = null;
            }

            // --- IsStrafing: NPC doesn't strafe like player; set to 0 ---
            float isStrafing = 0f;

            // --- IsWalking: Synty uses this in some transitions; true when in walk gait ---
            bool isWalking = (currentGait == 1);

            // --- IsCrouching, IsJumping: NPC doesn't crouch/jump (yet); false ---
            bool isCrouching = false;
            bool isJumping = false;

            // --- IsGrounded: NavMeshAgent.isOnNavMesh or raycast ---
            bool isGrounded = true;
            if (useRaycastGrounded)
            {
                Vector3 origin = transform.position + Vector3.up * 0.1f;
                isGrounded = Physics.Raycast(origin, Vector3.down, groundedRayDistance, groundLayerMask, QueryTriggerInteraction.Ignore);
            }
            else if (Agent != null)
            {
                isGrounded = Agent.isOnNavMesh;
            }

            // --- FallingDuration: 0 (NPC doesn't fall) ---
            float fallingDuration = 0f;

            // --- LocomotionStartDirection: angle to target when starting movement ---
            float locomotionStartDirection = 0f;
            if (enableLocomotionStartDirection)
            {
                bool isMoving = speed > 0.1f;
                if (isMoving && !_wasMoving)
                {
                    // Just started moving - use desiredFacing calculated above
                    if (desiredFacing.sqrMagnitude > 0.0001f)
                    {
                        locomotionStartDirection = Vector3.SignedAngle(transform.forward, desiredFacing, Vector3.up);
                        _locomotionStartTimer = locomotionStartDuration;
                    }
                }
                _wasMoving = isMoving;
                if (_locomotionStartTimer > 0f)
                    _locomotionStartTimer -= Time.deltaTime;
            }

            // --- InclineAngle: 0 (optional, can add raycast slope detection later) ---
            float inclineAngle = 0f;

            // --- MovementInput: Synty Idle->Locomotion uses MovementInputHeld; set true when moving so transition fires ---
            bool hasMovement = speed > 0.05f;
            bool movementInputTapped = false;
            bool movementInputPressed = false;
            bool movementInputHeld = hasMovement;

            // --- Shuffle: NPC doesn't shuffle; 0 ---
            float shuffleDirectionX = 0f;
            float shuffleDirectionZ = 0f;
            // CameraRotationOffset: set above (angle to desired direction for TurnInPlace BlendTree)

            // --- Additive: LeanValue, HeadLookX/Y, BodyLookX/Y: 0 (can add IK later) ---
            float leanValue = 0f;
            float headLookX = 0f;
            float headLookY = 0f;
            float bodyLookX = 0f;
            float bodyLookY = 0f;

            // --- IsStarting: true briefly when movement begins (Synty start animations) ---
            bool isStarting = enableLocomotionStartDirection && _locomotionStartTimer > 0f;

            // Set all animator parameters
            SetAnimatorParameters(
                moveSpeed, currentGait, strafeDir.x, strafeDir.z, forwardStrafe,
                isStopped, isTurningInPlace, isStrafing, isWalking, isStarting,
                isCrouching, isJumping, isGrounded, fallingDuration, locomotionStartDirection, inclineAngle,
                movementInputTapped, movementInputPressed, movementInputHeld,
                shuffleDirectionX, shuffleDirectionZ, cameraRotationOffset,
                leanValue, headLookX, headLookY, bodyLookX, bodyLookY
            );
        }

        private int CalculateGait(float speed)
        {
            // Gait: 0=Idle, 1=Walk, 2=Run, 3=Sprint
            // Thresholds: midpoint between walk/run, run/sprint
            if (speed < 0.01f)
                return 0; // Idle

            float runThreshold = (walkSpeed + runSpeed) / 2f;
            if (speed < runThreshold)
                return 1; // Walk

            if (sprintSpeed > 0f)
            {
                float sprintThreshold = (runSpeed + sprintSpeed) / 2f;
                if (speed < sprintThreshold)
                    return 2; // Run
                else
                    return 3; // Sprint
            }
            else
            {
                return 2; // Run (no sprint)
            }
        }

        private Vector3 GetDesiredFacing()
        {
            // Get desired facing direction from NavAgentWrapper or NavMeshAgent
            // Priority: PendingDestination (during pause) > current path destination > steering target
            
            // 1. Check PendingDestination first (during new path pause, path not yet set)
            if (Nav != null && Nav.IsInNewPathPause && Nav.PendingDestination.HasValue)
            {
                Vector3 toPending = Nav.PendingDestination.Value - transform.position;
                toPending.y = 0f;
                if (toPending.sqrMagnitude > 0.01f)
                    return toPending.normalized;
            }
            
            // 2. Current path destination
            if (Nav != null && Nav.HasPath)
            {
                Vector3 toDest = Nav.Destination - transform.position;
                toDest.y = 0f;
                if (toDest.sqrMagnitude > 0.01f)
                    return toDest.normalized;
            }
            
            // 3. NavMeshAgent steering target
            if (Agent != null && Agent.hasPath)
            {
                Vector3 toSteering = Agent.steeringTarget - transform.position;
                toSteering.y = 0f;
                if (toSteering.sqrMagnitude > 0.01f)
                    return toSteering.normalized;
            }
            
            return Vector3.zero;
        }

        private void SetAnimatorParameters(
            float moveSpeed, int currentGait, float strafeDirectionX, float strafeDirectionZ, float forwardStrafe,
            bool isStopped, bool isTurningInPlace, float isStrafing, bool isWalking, bool isStarting,
            bool isCrouching, bool isJumping, bool isGrounded, float fallingDuration, float locomotionStartDirection, float inclineAngle,
            bool movementInputTapped, bool movementInputPressed, bool movementInputHeld,
            float shuffleDirectionX, float shuffleDirectionZ, float cameraRotationOffset,
            float leanValue, float headLookX, float headLookY, float bodyLookX, float bodyLookY
        )
        {
            // Cache hashes on first use (match AC_Sidekick_Masculine.controller parameter names)
            if (_moveSpeedHash == -1)
            {
                _moveSpeedHash = Animator.StringToHash("MoveSpeed");
                _currentGaitHash = Animator.StringToHash("CurrentGait");
                _strafeDirectionXHash = Animator.StringToHash("StrafeDirectionX");
                _strafeDirectionZHash = Animator.StringToHash("StrafeDirectionZ");
                _forwardStrafeHash = Animator.StringToHash("ForwardStrafe");
                _isStoppedHash = Animator.StringToHash("IsStopped");
                _isTurningInPlaceHash = Animator.StringToHash("IsTurningInPlace");
                _isStrafingHash = Animator.StringToHash("IsStrafing");
                _isWalkingHash = Animator.StringToHash("IsWalking");
                _isStartingHash = Animator.StringToHash("IsStarting");
                _isCrouchingHash = Animator.StringToHash("IsCrouching");
                _isJumpingHash = Animator.StringToHash("IsJumping");
                _isGroundedHash = Animator.StringToHash("IsGrounded");
                _fallingDurationHash = Animator.StringToHash("FallingDuration");
                _locomotionStartDirectionHash = Animator.StringToHash("LocomotionStartDirection");
                _inclineAngleHash = Animator.StringToHash("InclineAngle");
                _movementInputTappedHash = Animator.StringToHash("MovementInputTapped");
                _movementInputPressedHash = Animator.StringToHash("MovementInputPressed");
                _movementInputHeldHash = Animator.StringToHash("MovementInputHeld");
                _shuffleDirectionXHash = Animator.StringToHash("ShuffleDirectionX");
                _shuffleDirectionZHash = Animator.StringToHash("ShuffleDirectionZ");
                _cameraRotationOffsetHash = Animator.StringToHash("CameraRotationOffset");
                _leanValueHash = Animator.StringToHash("LeanValue");
                _headLookXHash = Animator.StringToHash("HeadLookX");
                _headLookYHash = Animator.StringToHash("HeadLookY");
                _bodyLookXHash = Animator.StringToHash("BodyLookX");
                _bodyLookYHash = Animator.StringToHash("BodyLookY");
            }

            // Set all parameters (types match controller: Float=1, Int=3, Bool=4)
            Anim.SetFloat(_moveSpeedHash, moveSpeed);
            Anim.SetInteger(_currentGaitHash, currentGait);
            Anim.SetFloat(_strafeDirectionXHash, strafeDirectionX);
            Anim.SetFloat(_strafeDirectionZHash, strafeDirectionZ);
            Anim.SetFloat(_forwardStrafeHash, forwardStrafe);
            Anim.SetBool(_isStoppedHash, isStopped);
            Anim.SetBool(_isTurningInPlaceHash, isTurningInPlace);
            Anim.SetFloat(_isStrafingHash, isStrafing);
            Anim.SetBool(_isWalkingHash, isWalking);
            Anim.SetBool(_isStartingHash, isStarting);
            Anim.SetBool(_isCrouchingHash, isCrouching);
            Anim.SetBool(_isJumpingHash, isJumping);
            Anim.SetBool(_isGroundedHash, isGrounded);
            Anim.SetFloat(_fallingDurationHash, fallingDuration);
            Anim.SetFloat(_locomotionStartDirectionHash, locomotionStartDirection);
            Anim.SetFloat(_inclineAngleHash, inclineAngle);
            Anim.SetBool(_movementInputTappedHash, movementInputTapped);
            Anim.SetBool(_movementInputPressedHash, movementInputPressed);
            Anim.SetBool(_movementInputHeldHash, movementInputHeld);
            Anim.SetFloat(_shuffleDirectionXHash, shuffleDirectionX);
            Anim.SetFloat(_shuffleDirectionZHash, shuffleDirectionZ);
            Anim.SetFloat(_cameraRotationOffsetHash, cameraRotationOffset);
            Anim.SetFloat(_leanValueHash, leanValue);
            Anim.SetFloat(_headLookXHash, headLookX);
            Anim.SetFloat(_headLookYHash, headLookY);
            Anim.SetFloat(_bodyLookXHash, bodyLookX);
            Anim.SetFloat(_bodyLookYHash, bodyLookY);
        }
    }
}
