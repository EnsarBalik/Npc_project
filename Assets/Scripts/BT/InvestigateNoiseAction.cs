using NpcProject.AI;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Move to last heard stimulus position; Success when arrived. Failure if no stimulus.
    /// </summary>
    public class InvestigateNoiseAction : BTNode
    {
        private readonly float _hearRange;
        private readonly float _maxAge;
        private readonly float _arrivalThreshold;

        public InvestigateNoiseAction(float hearRange = 20f, float maxAge = 5f, float arrivalThreshold = 1f)
        {
            _hearRange = hearRange;
            _maxAge = maxAge;
            _arrivalThreshold = arrivalThreshold;
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.NavAgentWrapper == null) return NodeState.Failure;
            if (!StimulusSystem.GetLastStimulusInRange(context.AgentTransform.position, _hearRange, _maxAge, out var stimulus))
                return NodeState.Failure;

            float sqDist = (stimulus.Position - context.AgentTransform.position).sqrMagnitude;
            if (sqDist <= _arrivalThreshold * _arrivalThreshold)
                return NodeState.Success;

            context.NavAgentWrapper.MoveTo(stimulus.Position);
            return NodeState.Running;
        }

        public override string GetDebugName() => "InvestigateNoise";
    }
}
