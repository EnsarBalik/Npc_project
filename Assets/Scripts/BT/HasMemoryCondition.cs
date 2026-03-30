using NpcProject.Perception;

namespace NpcProject.BT
{
    /// <summary>
    /// Success if blackboard has perception memory that is still valid for the given max age.
    /// </summary>
    public class HasMemoryCondition : BTNode
    {
        private readonly float _maxAge;

        public HasMemoryCondition(float maxAge = 10f)
        {
            _maxAge = maxAge;
        }

        public override NodeState Execute(BTContext context)
        {
            if (!context.Blackboard.TryGet<PerceptionMemory>(out var memory) || memory == null)
                return NodeState.Failure;
            return memory.IsValid(_maxAge) ? NodeState.Success : NodeState.Failure;
        }

        public override string GetDebugName() => "HasMemory";
    }
}
