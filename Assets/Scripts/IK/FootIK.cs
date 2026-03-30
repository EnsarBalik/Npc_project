using UnityEngine;

namespace NpcProject.IK
{
    /// <summary>
    /// Foot IK: raycast from foot bones to ground, set IK position/rotation. Per-state blending; disable during attacks/turns.
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class FootIK : MonoBehaviour
    {
        [Header("Weights")]
        [SerializeField, Range(0f, 1f)] private float footIKWeight = 1f;
        [SerializeField, Range(0f, 1f)] private float footRotationWeight = 0.5f;

        [Header("Raycast")]
        [SerializeField] private LayerMask groundLayers = -1;
        [SerializeField] private float raycastDistance = 1f;
        [SerializeField] private float footOffset = 0.05f;

        [Header("Disable IK in these states (base layer)")]
        [Tooltip("State names that disable foot IK (e.g. MeleeAttack, RangedAttack, Turn90L)")]
        [SerializeField] private string[] stateNamesDisableIK = { "MeleeAttack", "RangedAttack", "Turn90L", "Turn90R", "Turn180" };

        private Animator _animator;

        private Animator Anim => _animator != null ? _animator : (_animator = GetComponent<Animator>());

        private void OnAnimatorIK(int layerIndex)
        {
            if (Anim == null) return;
            if (layerIndex != 0) return;

            float weight = GetIKWeight();
            if (weight <= 0f) return;

            Anim.SetIKPositionWeight(AvatarIKGoal.LeftFoot, weight * footIKWeight);
            Anim.SetIKPositionWeight(AvatarIKGoal.RightFoot, weight * footIKWeight);
            Anim.SetIKRotationWeight(AvatarIKGoal.LeftFoot, weight * footRotationWeight);
            Anim.SetIKRotationWeight(AvatarIKGoal.RightFoot, weight * footRotationWeight);

            ApplyFootIK(AvatarIKGoal.LeftFoot, weight);
            ApplyFootIK(AvatarIKGoal.RightFoot, weight);
        }

        private void ApplyFootIK(AvatarIKGoal foot, float weight)
        {
            Vector3 footPos = Anim.GetIKPosition(foot);
            Vector3 rayOrigin = footPos + Vector3.up * raycastDistance * 0.5f;
            if (Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, raycastDistance, groundLayers))
            {
                Anim.SetIKPosition(foot, hit.point + Vector3.up * footOffset);
                Quaternion rot = Quaternion.LookRotation(transform.forward, hit.normal);
                Anim.SetIKRotation(foot, rot);
            }
        }

        private float GetIKWeight()
        {
            if (stateNamesDisableIK == null || stateNamesDisableIK.Length == 0)
                return footIKWeight;
            var stateInfo = Anim.GetCurrentAnimatorStateInfo(0);
            for (int i = 0; i < stateNamesDisableIK.Length; i++)
            {
                if (!string.IsNullOrEmpty(stateNamesDisableIK[i]) && stateInfo.IsName(stateNamesDisableIK[i]))
                    return 0f;
            }
            return footIKWeight;
        }
    }
}
