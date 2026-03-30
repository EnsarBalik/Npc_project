# Synty Locomotion Animator Driver - Setup Guide

## Overview

`SyntyLocomotionAnimatorDriver` is an alternative locomotion driver for NPCs using **Synty Animation Base Locomotion** (e.g., `AC_Sidekick_Masculine.controller`). It maps NavMeshAgent velocity and state to all Synty animator parameters.

Use this instead of `LocomotionAnimatorDriver` when your NPC uses a Synty animator controller.

---

## Quick Start

### 1. Add Component to NPC

1. Select your NPC GameObject in the hierarchy.
2. **Remove or disable** `LocomotionAnimatorDriver` if present (only use one driver at a time).
3. Add component: `SyntyLocomotionAnimatorDriver`.

### 2. Assign References

In the Inspector:
- **Animator**: Drag the NPC's `Animator` component (or leave empty to auto-detect).
- **Nav Wrapper**: Drag the `NavAgentWrapper` component (or leave empty to auto-detect).

### 3. Configure Speed Settings

Adjust these to match your NPC's movement speeds:
- **Walk Speed**: `1.4` (Gait 1 threshold)
- **Run Speed**: `2.5` (Gait 2 threshold)
- **Sprint Speed**: `7.0` (Gait 3 threshold; set to `0` to disable sprint)

These values should match your `NavMeshAgent.speed` at different movement states.

### 4. Configure Turn-in-Place

- **Turn In Place Threshold Deg**: `10` (angle threshold for `IsTurningInPlace` when stopped)
- **Stopped Speed Threshold**: `0.5` (speed below which NPC is considered stopped)

### 5. Optional: Locomotion Start Direction

- **Enable Locomotion Start Direction**: Check this to calculate the angle to target when starting movement (used by Synty start animations).
- **Locomotion Start Duration**: `0.2` (how long the "starting" state lasts)

### 6. Optional: Grounded Check

- **Use Raycast Grounded**: Check to use raycast for `IsGrounded`; otherwise uses `NavMeshAgent.isOnNavMesh`.
- **Ground Layer Mask**: Set to ground layers if using raycast.
- **Grounded Ray Distance**: `0.3` (raycast distance)

---

## Synty Animator Parameters

The driver sets all Synty Animation Base Locomotion parameters:

### Core Locomotion
- **MoveSpeed** (Float): Raw velocity magnitude (Synty expects 0–7 range: 0=idle, ~1.4=walk, ~2.5=run, ~7=sprint).
- **CurrentGait** (Int): 0=Idle, 1=Walk, 2=Run, 3=Sprint (calculated from speed thresholds).
- **StrafeDirectionX** (Float): Velocity X component in local space (dot product with `transform.right`).
- **StrafeDirectionZ** (Float): Velocity Z component in local space (dot product with `transform.forward`).
- **ForwardStrafe** (Float): 1 if moving forward (Z > 0.5), 0 otherwise.

### State Flags
- **IsStopped** (Bool): True when speed < `stoppedSpeedThreshold`.
- **IsTurningInPlace** (Bool): True when stopped and facing away from desired direction (angle > `turnInPlaceThresholdDeg`).
- **IsStrafing** (Float): Always `0` for NPC (player-specific feature).
- **IsCrouching** (Bool): Always `false` (can be extended later).
- **IsJumping** (Bool): Always `false` (can be extended later).
- **IsGrounded** (Bool): True when on NavMesh or raycast hits ground.

### Advanced
- **FallingDuration** (Float): Always `0` (NPC doesn't fall; can be extended).
- **LocomotionStartDirection** (Float): Angle to target when starting movement (if enabled).
- **InclineAngle** (Float): Always `0` (can add slope detection later).

### Input (NPC-specific)
- **MovementInputTapped/Pressed/Held** (Bool): Always `false` (NPC has no input).
- **ShuffleDirectionX/Z** (Float): Always `0` (player-specific shuffle).
- **CameraRotationOffset** (Float): Always `0` (no camera for NPC).

### Additive (IK/Look)
- **LeanValue** (Float): Always `0` (can integrate with IK later).
- **HeadLookX/Y** (Float): Always `0` (can integrate with `LookAtIK` later).
- **BodyLookX/Y** (Float): Always `0` (can integrate with IK later).

---

## Integration with Existing Systems

### NavAgentWrapper
The driver reads velocity from `NavAgentWrapper.Velocity` (which wraps `NavMeshAgent.velocity`). It also checks `NavAgentWrapper.HasPath` and `NavAgentWrapper.Destination` for desired facing direction.

### LookAtOverride (Blackboard)
When `LookAtOverride.Active` is true (e.g., during ambient look), the driver sets velocity to zero so the NPC appears stationary in the animator.

### Turn-in-Place
The driver sets `IsTurningInPlace` (bool) and `CameraRotationOffset` (float) when the NPC needs to rotate toward a new direction. Synty animator uses these to play turn-in-place animations via blend trees.

**How it works:**
- `CameraRotationOffset`: Signed angle to desired direction (degrees). Updated every frame.
- `IsTurningInPlace`: True when stopped (`IsStopped`) and angle exceeds `turnInPlaceThresholdDeg`.
- Synty's TurnInPlace BlendTree uses `CameraRotationOffset` to blend left/right turn animations (-25° to +25° range).

**Note:** `TurnInPlaceController` (trigger-based turn for old NPC animator) is NOT needed for Synty. Remove it if present.

---

## Comparison: LocomotionAnimatorDriver vs SyntyLocomotionAnimatorDriver

| Feature | LocomotionAnimatorDriver | SyntyLocomotionAnimatorDriver |
|---------|--------------------------|-------------------------------|
| **Target Animator** | Custom NPCAnimator (MoveX, MoveY, Speed) | Synty Animation Base Locomotion (AC_Sidekick_Masculine) |
| **Parameters** | MoveX, MoveY, Speed, Turn90L/R/Turn180 | MoveSpeed, CurrentGait, StrafeDirectionX/Z, ForwardStrafe, IsStopped, IsTurningInPlace, IsGrounded, etc. (25+ parameters) |
| **Gait System** | Normalized Speed (0–1) | CurrentGait (0=Idle, 1=Walk, 2=Run, 3=Sprint) |
| **Turn-in-Place** | Triggers (Turn90L/R/Turn180) | Bool (IsTurningInPlace) + LocomotionStartDirection |
| **Rotation** | Optional agent-driven or manual | Assumes agent-driven (NavMeshAgent.updateRotation = true) |
| **Use Case** | Simple custom blend tree | Full Synty locomotion system with start/stop/strafe animations |

---

## Troubleshooting

### NPC only plays Idle animation
- Check that `NavMeshAgent` has a path and is moving (`velocity > 0`).
- Verify `MoveSpeed` parameter exists in Synty animator and is connected to locomotion blend tree.
- Check that `CurrentGait` transitions are set up correctly (Idle → Walk → Run → Sprint).

### Turn-in-place not working
- Ensure `IsTurningInPlace` parameter exists in Synty animator.
- Check `turnInPlaceThresholdDeg` (lower value = more sensitive).
- Verify Synty animator has transitions for `IsTurningInPlace` (usually in Idle state).

### NPC slides/rotates incorrectly
- Ensure `NavMeshAgent.updateRotation = true` (Synty driver assumes agent handles rotation).
- If using `TurnInPlaceController`, consider disabling it or modifying Synty animator to accept triggers.

### Animations play too fast/slow
- Adjust `walkSpeed`, `runSpeed`, `sprintSpeed` to match your `NavMeshAgent.speed`.
- Synty animations are tuned to specific speed ranges (1.4 walk, 2.5 run, 7 sprint); if your agent moves at different speeds, you may need to scale `MoveSpeed` or adjust animation speeds in the Animator.

---

## Future Extensions

### Add Crouch/Jump Support
1. Add a `bool isCrouching` field and set it based on BT state or blackboard.
2. Set `Anim.SetBool(_isCrouchingHash, isCrouching)` in `SetAnimatorParameters()`.
3. Same for `isJumping`.

### Add Slope Detection (InclineAngle)
1. Add raycast forward/back to detect ground slope (similar to Synty sample).
2. Calculate angle and set `Anim.SetFloat(_inclineAngleHash, inclineAngle)`.

### Integrate with LookAtIK (HeadLookX/Y, BodyLookX/Y)
1. Get `LookAtIK` component and read current look direction.
2. Convert to local angles and set `headLookX/Y`, `bodyLookX/Y` parameters.

### Add Lean (LeanValue)
1. Calculate rotation rate (angular velocity) from `transform.forward` delta.
2. Set `leanValue` based on rotation rate (for additive lean animations).

---

## Example Setup

```
NPC GameObject
├── NavMeshAgent (speed: 2.5)
├── NavAgentWrapper
├── Animator (Controller: AC_Sidekick_Masculine)
├── SyntyLocomotionAnimatorDriver
│   ├── Animator: (auto)
│   ├── Nav Wrapper: (auto)
│   ├── Walk Speed: 1.4
│   ├── Run Speed: 2.5
│   ├── Sprint Speed: 7.0
│   ├── Turn In Place Threshold Deg: 10
│   ├── Stopped Speed Threshold: 0.5
│   └── Enable Locomotion Start Direction: false
├── BehaviorTreeRunner
└── ... (other components)
```

---

## Notes

- This driver is **read-only** for animator parameters; it does not modify NavMeshAgent or NavAgentWrapper state.
- Synty animator controllers are complex and include many states (start, stop, pivot, shuffle, etc.). This driver provides all required parameters, but you may need to tune transitions in the animator for best results.
- If you want to use Synty's player-specific features (lock-on, camera-relative movement, shuffle), you'll need to extend this driver or use Synty's sample scripts as a reference.

---

## License

This script is part of the NPC project and follows the same license. Synty Animation Base Locomotion assets are subject to Synty Studios EULA.
