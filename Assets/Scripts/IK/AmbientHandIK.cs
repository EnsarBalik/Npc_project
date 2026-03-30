using NpcProject.BT;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.IK
{
    /// <summary>
    /// During ambient look: drives one hand (e.g. right) to a target Transform near the head (forehead)
    /// so the NPC raises hand to forehead ("looking around"). Uses Animator IK.
    /// Create an empty GameObject near the NPC's head and assign it as Forehead Target.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class AmbientHandIK : MonoBehaviour
    {
        [Header("Target")]
        [Tooltip("Empty GameObject placed near the NPC's head/forehead. Hand will move to this position during ambient look.")]
        [SerializeField] private Transform foreheadTarget;

        [Header("Weights")]
        [SerializeField, Range(0f, 1f)] private float handPositionWeight = 1f;
        [SerializeField, Range(0f, 1f)] private float handRotationWeight = 0f;

        [Header("Disable IK in these states (base layer)")]
        [SerializeField] private string[] stateNamesDisableIK = { "MeleeAttack", "RangedAttack", "Turn90L", "Turn90R", "Turn180" };

        private Animator _animator;
        private BehaviorTreeRunner _runner;

        private Animator Anim => _animator != null ? _animator : (_animator = GetComponent<Animator>());
        private BehaviorTreeRunner Runner => _runner != null ? _runner : (_runner = GetComponent<BehaviorTreeRunner>());

        private void OnAnimatorIK(int layerIndex)
        {
            if (Anim == null || foreheadTarget == null) return;
            if (layerIndex != 0) return;

            if (!IsInAmbientLook())
            {
                Anim.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f);
                Anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);
                return;
            }

            float weight = GetIKWeight();
            if (weight <= 0f)
            {
                Anim.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f);
                Anim.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f);
                return;
            }

            Anim.SetIKPositionWeight(AvatarIKGoal.RightHand, weight * handPositionWeight);
            Anim.SetIKRotationWeight(AvatarIKGoal.RightHand, weight * handRotationWeight);
            Anim.SetIKPosition(AvatarIKGoal.RightHand, foreheadTarget.position);
            if (handRotationWeight > 0f)
                Anim.SetIKRotation(AvatarIKGoal.RightHand, foreheadTarget.rotation);
        }

        private bool IsInAmbientLook()
        {
            if (Runner == null || Runner.Blackboard == null) return false;
            if (!Runner.Blackboard.TryGet<AmbientLookState>(out var state) || state == null) return false;
            return state.Active && Time.time < state.LookUntil;
        }

        private float GetIKWeight()
        {
            if (stateNamesDisableIK == null || stateNamesDisableIK.Length == 0)
                return 1f;
            var stateInfo = Anim.GetCurrentAnimatorStateInfo(0);
            for (int i = 0; i < stateNamesDisableIK.Length; i++)
            {
                if (!string.IsNullOrEmpty(stateNamesDisableIK[i]) && stateInfo.IsName(stateNamesDisableIK[i]))
                    return 0f;
            }
            return 1f;
        }
    }
}
