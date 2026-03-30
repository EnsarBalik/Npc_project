using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Success if distance to blackboard target is less than ranged range.
    /// </summary>
    public class InRangedRangeCondition : BTNode
    {
        private readonly float _rangedRange;

        public InRangedRangeCondition(float rangedRange = 15f)
        {
            _rangedRange = rangedRange;
        }

        public override NodeState Execute(BTContext context)
        {
            if (!context.Blackboard.TryGet<Transform>(out var target) || target == null)
                return NodeState.Failure;
            Vector3 toTarget = target.position - context.AgentTransform.position;
            toTarget.y = 0f;
            float sqDist = toTarget.sqrMagnitude;
            return sqDist <= _rangedRange * _rangedRange ? NodeState.Success : NodeState.Failure;
        }

        public override string GetDebugName() => "InRangedRange";
    }
}
