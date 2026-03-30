using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Success if distance to blackboard target (XZ) is between minMeleeRange and maxMeleeRange (inclusive).
    /// Too close (dist &lt; min) or too far (dist &gt; max) = not in range.
    /// </summary>
    public class InMeleeRangeCondition : BTNode
    {
        private readonly float _minMeleeRange;
        private readonly float _maxMeleeRange;

        public InMeleeRangeCondition(float minMeleeRange = 0.3f, float maxMeleeRange = 2f)
        {
            _minMeleeRange = Mathf.Max(0f, minMeleeRange);
            _maxMeleeRange = Mathf.Max(_minMeleeRange, maxMeleeRange);
        }

        public override NodeState Execute(BTContext context)
        {
            if (!context.Blackboard.TryGet<Transform>(out var target) || target == null)
                return NodeState.Failure;
            Vector3 toTarget = target.position - context.AgentTransform.position;
            toTarget.y = 0f;
            float dist = toTarget.magnitude;
            return (dist >= _minMeleeRange && dist <= _maxMeleeRange) ? NodeState.Success : NodeState.Failure;
        }

        public override string GetDebugName() => "InMeleeRange";
    }
}
