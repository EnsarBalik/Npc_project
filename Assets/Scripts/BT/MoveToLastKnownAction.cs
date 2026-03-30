using NpcProject.AI;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Move to last known target position from memory; Success when arrived. Failure if no valid memory.
    /// </summary>
    public class MoveToLastKnownAction : BTNode
    {
        private readonly float _arrivalThreshold;
        private readonly float _memoryMaxAge;

        public MoveToLastKnownAction(float arrivalThreshold = 1f, float memoryMaxAge = 10f)
        {
            _arrivalThreshold = arrivalThreshold;
            _memoryMaxAge = memoryMaxAge;
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.NavAgentWrapper == null) return NodeState.Failure;
            if (!context.Blackboard.TryGet<PerceptionMemory>(out var memory) || memory == null || !memory.IsValid(_memoryMaxAge))
                return NodeState.Failure;

            float sqDist = (memory.LastKnownPosition - context.AgentTransform.position).sqrMagnitude;
            if (sqDist <= _arrivalThreshold * _arrivalThreshold)
                return NodeState.Success;

            context.NavAgentWrapper.MoveTo(memory.LastKnownPosition);
            return NodeState.Running;
        }

        public override string GetDebugName() => "MoveToLastKnown";
    }
}
