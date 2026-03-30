using UnityEngine;
using UnityEngine.AI;
using NpcProject.AI;

namespace NpcProject.Combat
{
    /// <summary>
    /// StateMachineBehaviour for melee attack state: freeze agent, apply root motion, signal completion on exit.
    /// Attach to the melee attack state in the Animator. NO animation events required.
    /// </summary>
    public class MeleeAttackStateBehaviour : StateMachineBehaviour
    {
        [Tooltip("Apply root motion while in this state (recommended for melee lunge)")]
        [SerializeField] private bool applyRootMotion = true;

        private NavMeshAgent _agent;
        private NavAgentWrapper _navWrapper;
        private MeleeAttackSignaller _signaller;
        private bool _rootMotionWasEnabled;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            CacheComponents(animator);
            _rootMotionWasEnabled = animator.applyRootMotion;
            if (applyRootMotion)
                animator.applyRootMotion = true;

            if (_navWrapper != null)
                _navWrapper.Stop();
            else if (_agent != null)
            {
                _agent.isStopped = true;
                _agent.ResetPath();
            }
        }

        public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (applyRootMotion)
                animator.applyRootMotion = _rootMotionWasEnabled;

            // Leave agent stopped; BT (Chase) will call MoveTo when player is out of range.
            // So: in range = stay put and attack again; out of range = chase.

            if (_signaller != null)
                _signaller.SetComplete();
        }

        private void CacheComponents(Animator animator)
        {
            if (_signaller == null)
                _signaller = animator.GetComponent<MeleeAttackSignaller>();
            if (_navWrapper == null)
                _navWrapper = animator.GetComponent<NavAgentWrapper>();
            if (_agent == null)
                _agent = animator.GetComponent<NavMeshAgent>();
        }
    }
}
