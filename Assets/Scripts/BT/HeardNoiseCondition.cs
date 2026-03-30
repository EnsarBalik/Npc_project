using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Success if there is a recent sound stimulus within range of the agent.
    /// </summary>
    public class HeardNoiseCondition : BTNode
    {
        private readonly float _hearRange;
        private readonly float _maxAge;

        public HeardNoiseCondition(float hearRange = 20f, float maxAge = 5f)
        {
            _hearRange = hearRange;
            _maxAge = maxAge;
        }

        public override NodeState Execute(BTContext context)
        {
            bool heard = StimulusSystem.GetLastStimulusInRange(
                context.AgentTransform.position, _hearRange, _maxAge, out _);
            return heard ? NodeState.Success : NodeState.Failure;
        }

        public override string GetDebugName() => "HeardNoise";
    }
}
