using NpcProject.AI;
using UnityEngine;
using UnityEngine.AI;

namespace NpcProject.BT
{
    /// <summary>
    /// Move to a random point on NavMesh within radius; Success when arrived.
    /// </summary>
    public class PatrolAction : BTNode
    {
        private readonly float _radius;
        private readonly float _arrivalThreshold;

        public PatrolAction(float radius = 10f, float arrivalThreshold = 0.5f)
        {
            _radius = radius;
            _arrivalThreshold = arrivalThreshold;
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.NavAgentWrapper == null) return NodeState.Failure;

            if (context.NavAgentWrapper.IsInNewPathPause)
                return NodeState.Running;

            bool arrived = context.NavAgentWrapper.HasPath && context.NavAgentWrapper.RemainingDistance <= _arrivalThreshold;
            if (!context.NavAgentWrapper.HasPath || arrived)
            {
                Vector3 center = context.AgentTransform.position;
                for (int i = 0; i < 10; i++)
                {
                    Vector3 randomPoint = center + Random.insideUnitSphere * _radius;
                    randomPoint.y = center.y;
                    if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, _radius * 0.5f, NavMesh.AllAreas))
                    {
                        context.NavAgentWrapper.MoveTo(hit.position);
                        break;
                    }
                }
            }

            return NodeState.Running;
        }

        public override string GetDebugName() => "Patrol";
    }
}
