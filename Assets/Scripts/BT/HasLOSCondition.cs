using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Success if vision sensor can see the blackboard target.
    /// </summary>
    public class HasLOSCondition : BTNode
    {
        public override NodeState Execute(BTContext context)
        {
            if (context.VisionSensor == null) return NodeState.Failure;
            if (!context.Blackboard.TryGet<Transform>(out var target) || target == null)
                return NodeState.Failure;
            return context.VisionSensor.CanSee(target) ? NodeState.Success : NodeState.Failure;
        }

        public override string GetDebugName() => "HasLOS";
    }
}
