using NpcProject.AI;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Set destination to orbit point around target; return Running.
    /// </summary>
    public class StrafeAroundTargetAction : BTNode
    {
        private readonly float _distance;
        private readonly float _angleOffsetDeg;

        public StrafeAroundTargetAction(float distance = 8f, float angleOffsetDeg = 45f)
        {
            _distance = distance;
            _angleOffsetDeg = angleOffsetDeg;
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.NavAgentWrapper == null) return NodeState.Failure;
            if (!context.Blackboard.TryGet<Transform>(out var target) || target == null)
                return NodeState.Failure;

            context.NavAgentWrapper.StrafeAroundTarget(target.position, _distance, _angleOffsetDeg);
            return NodeState.Running;
        }

        public override string GetDebugName() => "StrafeAroundTarget";
    }
}
