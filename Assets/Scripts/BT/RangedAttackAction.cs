using UnityEngine;
using NpcProject.Animation;

namespace NpcProject.BT
{
    /// <summary>
    /// Ranged attack: if signaller present, set Animator trigger and return Running until SMB signals complete; then set cooldown and Success.
    /// Otherwise set cooldown and return Success (no animation). Hitscan is performed in RangedAttackStateBehaviour (no animation events).
    /// </summary>
    public class RangedAttackAction : BTNode
    {
        private readonly float _cooldownDuration;

        public RangedAttackAction(float cooldownDuration = 2f)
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

            if (context.RangedAttackSignaller == null || context.Animator == null)
            {
                cooldowns.SetRangedCooldown(_cooldownDuration);
                return NodeState.Success;
            }

            if (context.RangedAttackSignaller.IsComplete)
            {
                cooldowns.SetRangedCooldown(_cooldownDuration);
                context.RangedAttackSignaller.Reset();
                return NodeState.Success;
            }

            if (!context.RangedAttackSignaller.InProgress)
            {
                context.Animator.SetTrigger(AnimatorParams.RangedAttackHash);
                context.RangedAttackSignaller.MarkStarted();
            }

            return NodeState.Running;
        }

        public override string GetDebugName() => "RangedAttack";
    }
}
