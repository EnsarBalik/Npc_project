using UnityEngine;
using NpcProject.Animation;

namespace NpcProject.BT
{
    /// <summary>
    /// Melee attack: if signaller present, set Animator trigger and return Running until SMB signals complete; then set cooldown and Success.
    /// Otherwise set cooldown and return Success (no animation).
    /// Animator: add Trigger "MeleeAttack" and transition Any State -> Melee Attack (condition: MeleeAttack). Add MeleeAttackStateBehaviour to the Melee Attack state.
    /// </summary>
    public class MeleeAttackAction : BTNode
    {
        private readonly float _cooldownDuration;

        public MeleeAttackAction(float cooldownDuration = 1.5f)
        {
            _cooldownDuration = cooldownDuration;
        }

        public override NodeState Execute(BTContext context)
        {
            if (!context.Blackboard.TryGet<CombatCooldowns>(out var cooldowns) || cooldowns == null)
            {
                cooldowns = new CombatCooldowns();
                context.Blackboard.Set(cooldowns);
            }

            if (context.MeleeAttackSignaller == null || context.Animator == null)
            {
                cooldowns.SetMeleeCooldown(_cooldownDuration);
                return NodeState.Success;
            }

            if (context.MeleeAttackSignaller.IsComplete)
            {
                cooldowns.SetMeleeCooldown(_cooldownDuration);
                context.MeleeAttackSignaller.Reset();
                if (context.NavAgentWrapper != null)
                    context.NavAgentWrapper.Stop();
                return NodeState.Success;
            }

            if (!context.MeleeAttackSignaller.InProgress)
            {
                context.Animator.SetTrigger(AnimatorParams.MeleeAttackHash);
                context.MeleeAttackSignaller.MarkStarted();
            }

            return NodeState.Running;
        }

        public override string GetDebugName() => "MeleeAttack";
    }
}
