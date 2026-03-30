using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Success when we have lost the target for longer than timeout (no LOS and memory expired).
    /// </summary>
    public class LostTargetTimeoutCondition : BTNode
    {
        private readonly float _timeout;

        public LostTargetTimeoutCondition(float timeout = 5f)
        {
            _timeout = timeout;
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.VisionSensor != null && context.Blackboard.TryGet<Transform>(out var target) && target != null
                && context.VisionSensor.CanSee(target))
                return NodeState.Failure; // still have LOS

            if (!context.Blackboard.TryGet<PerceptionMemory>(out var memory) || memory == null)
                return NodeState.Success; // no memory = consider lost
            return memory.IsValid(_timeout) ? NodeState.Failure : NodeState.Success; // expired = lost timeout
        }

        public override string GetDebugName() => "LostTargetTimeout";
    }
}
