using NpcProject.BT;
using UnityEngine;

namespace NpcProject.IK
{
    /// <summary>
    /// Look-at IK (Animator IK): head/body look at target. Per-state blending; disable during attacks/turns.
    /// Target from optional Transform or from BehaviorTreeRunner blackboard.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class LookAtIK : MonoBehaviour
    {
        [Header("Weights")]
        [SerializeField, Range(0f, 1f)] private float lookAtWeight = 1f;
        [SerializeField, Range(0f, 1f)] private float bodyWeight = 0.5f;
        [SerializeField, Range(0f, 1f)] private float headWeight = 1f;
        [SerializeField, Range(0f, 1f)] private float eyesWeight = 0f;
        [SerializeField, Range(0f, 1f)] private float clampWeight = 0.5f;

        [Header("Target")]
        [Tooltip("If set, use this; else use blackboard target from BehaviorTreeRunner")]
        [SerializeField] private Transform targetOverride;

        [Header("Disable IK in these states (base layer)")]
        [SerializeField] private string[] stateNamesDisableIK = { "MeleeAttack", "RangedAttack", "Turn90L", "Turn90R", "Turn180" };

        private Animator _animator;
        private BehaviorTreeRunner _runner;

        private Animator Anim => _animator != null ? _animator : (_animator = GetComponent<Animator>());
        private BehaviorTreeRunner Runner => _runner != null ? _runner : (_runner = GetComponent<BehaviorTreeRunner>());

        private void OnAnimatorIK(int layerIndex)
        {
            if (Anim == null) return;
            if (layerIndex != 0) return;

            float weight = GetIKWeight();
            if (weight <= 0f)
            {
                Anim.SetLookAtWeight(0f);
                return;
            }

            if (!TryGetLookAtTarget(out Vector3 targetPos))
            {
                Anim.SetLookAtWeight(0f);
                return;
            }

            Anim.SetLookAtWeight(weight * lookAtWeight, bodyWeight, headWeight, eyesWeight, clampWeight);
            Anim.SetLookAtPosition(targetPos);
        }

        private bool TryGetLookAtTarget(out Vector3 position)
        {
            if (Runner != null && Runner.Blackboard.TryGet<LookAtOverride>(out var over) && over != null && over.Active)
            {
                position = over.Position;
                return true;
            }
            if (targetOverride != null)
            {
                position = targetOverride.position;
                return true;
            }
            if (Runner != null && Runner.Blackboard.TryGet<Transform>(out var target) && target != null)
            {
                position = target.position;
                return true;
            }
            position = default;
            return false;
        }

        private float GetIKWeight()
        {
            if (stateNamesDisableIK == null || stateNamesDisableIK.Length == 0)
                return lookAtWeight;
            var stateInfo = Anim.GetCurrentAnimatorStateInfo(0);
            for (int i = 0; i < stateNamesDisableIK.Length; i++)
            {
                if (!string.IsNullOrEmpty(stateNamesDisableIK[i]) && stateInfo.IsName(stateNamesDisableIK[i]))
                    return 0f;
            }
            return lookAtWeight;
        }
    }
}
