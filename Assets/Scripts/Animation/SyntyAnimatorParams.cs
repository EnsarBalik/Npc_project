using UnityEngine;

namespace NpcProject.Animation
{
    /// <summary>
    /// Synty Animation Base Locomotion animator parameter names and hashed IDs.
    /// Use hashes when setting parameters in Update for performance.
    /// Reference: Synty AnimationBaseLocomotion (AC_Sidekick_Masculine controller).
    /// </summary>
    public static class SyntyAnimatorParams
    {
        // Core locomotion
        public const string MoveSpeed = "MoveSpeed";
        public const string CurrentGait = "CurrentGait";
        public const string StrafeDirectionX = "StrafeDirectionX";
        public const string StrafeDirectionZ = "StrafeDirectionZ";
        public const string ForwardStrafe = "ForwardStrafe";

        // State flags
        public const string IsStopped = "IsStopped";
        public const string IsTurningInPlace = "IsTurningInPlace";
        public const string IsStrafing = "IsStrafing";
        public const string IsCrouching = "IsCrouching";
        public const string IsJumping = "IsJumping";
        public const string IsGrounded = "IsGrounded";
        public const string IsWalking = "IsWalking";
        public const string IsStarting = "IsStarting";

        // Advanced
        public const string FallingDuration = "FallingDuration";
        public const string LocomotionStartDirection = "LocomotionStartDirection";
        public const string InclineAngle = "InclineAngle";

        // Input (player-specific, NPC usually sets to false/0)
        public const string MovementInputTapped = "MovementInputTapped";
        public const string MovementInputPressed = "MovementInputPressed";
        public const string MovementInputHeld = "MovementInputHeld";
        public const string ShuffleDirectionX = "ShuffleDirectionX";
        public const string ShuffleDirectionZ = "ShuffleDirectionZ";
        public const string CameraRotationOffset = "CameraRotationOffset";

        // Additive (IK/Look)
        public const string LeanValue = "LeanValue";
        public const string HeadLookX = "HeadLookX";
        public const string HeadLookY = "HeadLookY";
        public const string BodyLookX = "BodyLookX";
        public const string BodyLookY = "BodyLookY";

        // Cached hashes (lazy init)
        private static int _moveSpeedHash = -1;
        private static int _currentGaitHash = -1;
        private static int _strafeDirectionXHash = -1;
        private static int _strafeDirectionZHash = -1;
        private static int _forwardStrafeHash = -1;
        private static int _isStoppedHash = -1;
        private static int _isTurningInPlaceHash = -1;
        private static int _isStrafingHash = -1;
        private static int _isCrouchingHash = -1;
        private static int _isJumpingHash = -1;
        private static int _isGroundedHash = -1;
        private static int _isWalkingHash = -1;
        private static int _isStartingHash = -1;
        private static int _fallingDurationHash = -1;
        private static int _locomotionStartDirectionHash = -1;
        private static int _inclineAngleHash = -1;
        private static int _movementInputTappedHash = -1;
        private static int _movementInputPressedHash = -1;
        private static int _movementInputHeldHash = -1;
        private static int _shuffleDirectionXHash = -1;
        private static int _shuffleDirectionZHash = -1;
        private static int _cameraRotationOffsetHash = -1;
        private static int _leanValueHash = -1;
        private static int _headLookXHash = -1;
        private static int _headLookYHash = -1;
        private static int _bodyLookXHash = -1;
        private static int _bodyLookYHash = -1;

        public static int MoveSpeedHash => _moveSpeedHash != -1 ? _moveSpeedHash : (_moveSpeedHash = Animator.StringToHash(MoveSpeed));
        public static int CurrentGaitHash => _currentGaitHash != -1 ? _currentGaitHash : (_currentGaitHash = Animator.StringToHash(CurrentGait));
        public static int StrafeDirectionXHash => _strafeDirectionXHash != -1 ? _strafeDirectionXHash : (_strafeDirectionXHash = Animator.StringToHash(StrafeDirectionX));
        public static int StrafeDirectionZHash => _strafeDirectionZHash != -1 ? _strafeDirectionZHash : (_strafeDirectionZHash = Animator.StringToHash(StrafeDirectionZ));
        public static int ForwardStrafeHash => _forwardStrafeHash != -1 ? _forwardStrafeHash : (_forwardStrafeHash = Animator.StringToHash(ForwardStrafe));
        public static int IsStoppedHash => _isStoppedHash != -1 ? _isStoppedHash : (_isStoppedHash = Animator.StringToHash(IsStopped));
        public static int IsTurningInPlaceHash => _isTurningInPlaceHash != -1 ? _isTurningInPlaceHash : (_isTurningInPlaceHash = Animator.StringToHash(IsTurningInPlace));
        public static int IsStrafingHash => _isStrafingHash != -1 ? _isStrafingHash : (_isStrafingHash = Animator.StringToHash(IsStrafing));
        public static int IsCrouchingHash => _isCrouchingHash != -1 ? _isCrouchingHash : (_isCrouchingHash = Animator.StringToHash(IsCrouching));
        public static int IsJumpingHash => _isJumpingHash != -1 ? _isJumpingHash : (_isJumpingHash = Animator.StringToHash(IsJumping));
        public static int IsGroundedHash => _isGroundedHash != -1 ? _isGroundedHash : (_isGroundedHash = Animator.StringToHash(IsGrounded));
        public static int IsWalkingHash => _isWalkingHash != -1 ? _isWalkingHash : (_isWalkingHash = Animator.StringToHash(IsWalking));
        public static int IsStartingHash => _isStartingHash != -1 ? _isStartingHash : (_isStartingHash = Animator.StringToHash(IsStarting));
        public static int FallingDurationHash => _fallingDurationHash != -1 ? _fallingDurationHash : (_fallingDurationHash = Animator.StringToHash(FallingDuration));
        public static int LocomotionStartDirectionHash => _locomotionStartDirectionHash != -1 ? _locomotionStartDirectionHash : (_locomotionStartDirectionHash = Animator.StringToHash(LocomotionStartDirection));
        public static int InclineAngleHash => _inclineAngleHash != -1 ? _inclineAngleHash : (_inclineAngleHash = Animator.StringToHash(InclineAngle));
        public static int MovementInputTappedHash => _movementInputTappedHash != -1 ? _movementInputTappedHash : (_movementInputTappedHash = Animator.StringToHash(MovementInputTapped));
        public static int MovementInputPressedHash => _movementInputPressedHash != -1 ? _movementInputPressedHash : (_movementInputPressedHash = Animator.StringToHash(MovementInputPressed));
        public static int MovementInputHeldHash => _movementInputHeldHash != -1 ? _movementInputHeldHash : (_movementInputHeldHash = Animator.StringToHash(MovementInputHeld));
        public static int ShuffleDirectionXHash => _shuffleDirectionXHash != -1 ? _shuffleDirectionXHash : (_shuffleDirectionXHash = Animator.StringToHash(ShuffleDirectionX));
        public static int ShuffleDirectionZHash => _shuffleDirectionZHash != -1 ? _shuffleDirectionZHash : (_shuffleDirectionZHash = Animator.StringToHash(ShuffleDirectionZ));
        public static int CameraRotationOffsetHash => _cameraRotationOffsetHash != -1 ? _cameraRotationOffsetHash : (_cameraRotationOffsetHash = Animator.StringToHash(CameraRotationOffset));
        public static int LeanValueHash => _leanValueHash != -1 ? _leanValueHash : (_leanValueHash = Animator.StringToHash(LeanValue));
        public static int HeadLookXHash => _headLookXHash != -1 ? _headLookXHash : (_headLookXHash = Animator.StringToHash(HeadLookX));
        public static int HeadLookYHash => _headLookYHash != -1 ? _headLookYHash : (_headLookYHash = Animator.StringToHash(HeadLookY));
        public static int BodyLookXHash => _bodyLookXHash != -1 ? _bodyLookXHash : (_bodyLookXHash = Animator.StringToHash(BodyLookX));
        public static int BodyLookYHash => _bodyLookYHash != -1 ? _bodyLookYHash : (_bodyLookYHash = Animator.StringToHash(BodyLookY));
    }
}
