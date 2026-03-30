using UnityEngine;
using UnityEngine.AI;
using NpcProject.AI;
using NpcProject.BT;

namespace NpcProject.Combat
{
    /// <summary>
    /// StateMachineBehaviour for ranged fire state: freeze agent, hitscan raycast (no animation events), aim layer weight, signal completion on exit.
    /// </summary>
    public class RangedAttackStateBehaviour : StateMachineBehaviour
    {
        [Header("Hitscan")]
        [Tooltip("Optional: origin of ray (default = animator transform)")]
        [SerializeField] private Transform firePoint;
        [SerializeField, Min(0f)] private float damage = 10f;
        [SerializeField] private LayerMask hitLayers = -1;
        [Tooltip("Normalized time in state (0–1) when raycast fires")]
        [SerializeField, Range(0f, 1f)] private float fireAtNormalizedTime = 0.3f;

        [Header("Aim layer")]
        [Tooltip("Animator layer index for upper-body aim. -1 = don't set weight")]
        [SerializeField] private int aimLayerIndex = -1;
        [SerializeField, Range(0f, 1f)] private float aimLayerWeight = 1f;

        private NavMeshAgent _agent;
        private NavAgentWrapper _navWrapper;
        private RangedAttackSignaller _signaller;
        private BehaviorTreeRunner _runner;
        private bool _hasFired;
        private float _aimWeightPrev = -1f;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            CacheComponents(animator);
            _hasFired = false;

            if (aimLayerIndex >= 0 && aimLayerIndex < animator.layerCount)
            {
                _aimWeightPrev = animator.GetLayerWeight(aimLayerIndex);
                animator.SetLayerWeight(aimLayerIndex, aimLayerWeight);
            }

            if (_navWrapper != null)
                _navWrapper.Stop();
            else if (_agent != null)
            {
                _agent.isStopped = true;
                _agent.ResetPath();
            }
        }

        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (_hasFired) return;
            if (stateInfo.normalizedTime < fireAtNormalizedTime) return;

            _hasFired = true;
            PerformHitscan(animator);
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (aimLayerIndex >= 0 && aimLayerIndex < animator.layerCount && _aimWeightPrev >= 0f)
                animator.SetLayerWeight(aimLayerIndex, _aimWeightPrev);

            if (_navWrapper != null)
                _navWrapper.Agent.isStopped = false;
            else if (_agent != null)
                _agent.isStopped = false;

            if (_signaller != null)
                _signaller.SetComplete();
        }

        private void PerformHitscan(Animator animator)
        {
            Transform origin = firePoint != null ? firePoint : animator.transform;
            Vector3 from = origin.position;
            Vector3 direction;
            Transform target = _runner != null ? _runner.Blackboard.Get<Transform>() : null;
            if (target != null)
            {
                direction = (target.position - from).normalized;
                direction.y = 0f;
                if (direction.sqrMagnitude < 0.01f)
                    direction = origin.forward;
                else
                    direction.Normalize();
            }
            else
                direction = origin.forward;

            if (Physics.Raycast(from, direction, out RaycastHit hit, 1000f, hitLayers))
            {
                var damageable = hit.collider.GetComponentInParent<IDamageable>();
                if (damageable != null)
                    damageable.TakeDamage(damage);
            }
        }

        private void CacheComponents(Animator animator)
        {
            if (_signaller == null)
                _signaller = animator.GetComponent<RangedAttackSignaller>();
            if (_navWrapper == null)
                _navWrapper = animator.GetComponent<NavAgentWrapper>();
            if (_agent == null)
                _agent = animator.GetComponent<NavMeshAgent>();
            if (_runner == null)
                _runner = animator.GetComponent<BehaviorTreeRunner>();
        }
    }
}
