using NpcProject.AI;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Move toward blackboard target; update memory when LOS. Return Success when within successDistance so the tree re-evaluates and MeleeAttack can run.
    /// </summary>
    public class ChaseAction : BTNode
    {
        private readonly float _successWhenWithinDistance;

        public ChaseAction(float successWhenWithinDistance = 2.5f)
        {
            _successWhenWithinDistance = Mathf.Max(0f, successWhenWithinDistance);
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.NavAgentWrapper == null) return NodeState.Failure;
            if (!context.Blackboard.TryGet<Transform>(out var target) || target == null)
                return NodeState.Failure;

            Vector3 toTarget = target.position - context.AgentTransform.position;
            toTarget.y = 0f;
            float dist = toTarget.magnitude;

            if (dist <= _successWhenWithinDistance)
            {
                context.NavAgentWrapper.Stop();
                return NodeState.Success;
            }

            if (context.VisionSensor != null && context.VisionSensor.CanSee(target))
            {
                if (!context.Blackboard.TryGet<PerceptionMemory>(out var memory))
                {
                    memory = new PerceptionMemory();
                    context.Blackboard.Set(memory);
                }
                memory.Update(target.position);
            }

            context.NavAgentWrapper.MoveTo(target.position);
            return NodeState.Running;
        }

        public override string GetDebugName() => "Chase";
    }
}
