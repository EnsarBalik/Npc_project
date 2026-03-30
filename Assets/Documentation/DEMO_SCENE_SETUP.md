# NPC AI Demo — Scene Setup & Recording Checklist

## Demo scene setup

### 1. Environment
- **Floor:** Plane or NavMesh-friendly mesh. Bake NavMesh (Window → AI → Navigation → Bake).
- **Optional:** A few obstacles so the NPC can lose LOS and use "last known position" / investigate.

### 2. Player (target)
- Create a capsule or character. Tag **Player** (or assign as Target on NPCTargetProvider).
- Add **Health** (Combat/Health): Max Health e.g. 100, Enable Death as needed.
- Position so the NPC can patrol, then see and chase the player.

### 3. NPC
- **Model:** Humanoid with Animator using **NPCAnimator** controller.
- **Components (same GameObject):**
  - **NavMeshAgent** (stopping distance will be set from archetype).
  - **NavAgentWrapper**
  - **VisionSensor** (FOV, range, LOS layers).
  - **Animator** (Controller = NPCAnimator).
  - **BehaviorTreeRunner:** Tick **Use NPC Tree**, **Run On Start**, assign **Archetype** (e.g. Melee or Hybrid). Optionally **Show Debug Overlay**.
  - **NPCTargetProvider:** Target = null (uses Player tag) or assign Player transform.
  - **LocomotionAnimatorDriver** (optional: set MoveX/MoveY/Speed param names if different).
  - **MeleeAttackSignaller**, **RangedAttackSignaller**
  - **Health** (so NPC can be damaged; optional).
  - **NPCDebugGizmos** (optional; draw FOV/LOS/last known/target when NPC selected in Scene view).

### 4. Optional
- **FootIK**, **LookAtIK** on NPC.
- **NPC → Setup NPC Animator** menu to add MeleeAttackStateBehaviour / RangedAttackStateBehaviour to the controller states.

---

## 60–90 second recording script (portfolio)

| Time   | What to show |
|--------|----------------|
| 0–15s  | **Patrol:** NPC alone, walking/patrolling. Overlay: "Current path: Patrol", "Last result: Running". |
| 15–25s | **Chase:** Player in view. NPC runs toward player. Overlay: Chase, Dist to target decreasing. |
| 25–40s | **Melee / combat:** NPC in melee range, attack animation plays, cooldowns in overlay. Optional: strafe at range then close in. |
| 40–55s | **Ranged (if applicable):** NPC at range, ranged shot; overlay shows RangedAttack, cooldowns. |
| 55–70s | **Hit react:** Player or another source damages NPC; hit react animation, overlay still on. |
| 70–90s | **Optional:** Death (if Health enabled), or LOS lost → move to last known → investigate. **Gizmos:** Select NPC in Scene view, show FOV cone, LOS line, last known position. |

### Recording tips
- Enable **Show Debug Overlay** on BehaviorTreeRunner so BT node, animator state, distances and cooldowns are visible.
- In Scene view, select the NPC to draw FOV cone, LOS line, last known position, target marker (NPCDebugGizmos).
- Use a fixed camera or follow camera; keep overlay readable (e.g. top-left).
- One continuous take is fine; or cut to 60–90s highlight reel.
