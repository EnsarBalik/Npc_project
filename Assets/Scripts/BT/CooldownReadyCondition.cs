using UnityEngine;

namespace NpcProject.BT
{
    public enum CooldownType { Melee, Ranged }

    /// <summary>
    /// Success if the specified cooldown is ready (CombatCooldowns in blackboard).
    /// </summary>
    public class CooldownReadyCondition : BTNode
    {
        private readonly CooldownType _type;

        public CooldownReadyCondition(CooldownType type)
        {
            _type = type;
        }

        public override NodeState Execute(BTContext context)
        {
            if (!context.Blackboard.TryGet<CombatCooldowns>(out var cooldowns) || cooldowns == null)
                return NodeState.Failure;
            bool ready = _type == CooldownType.Melee ? cooldowns.IsMeleeReady : cooldowns.IsRangedReady;
            return ready ? NodeState.Success : NodeState.Failure;
        }

        public override string GetDebugName() => $"CooldownReady_{_type}";
    }
}
