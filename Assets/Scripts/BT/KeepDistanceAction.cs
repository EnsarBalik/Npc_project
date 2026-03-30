using NpcProject.AI;
using UnityEngine;
using UnityEngine.AI;

namespace NpcProject.BT
{
    /// <summary>
    /// Move to a point at preferred distance from target (XZ); return Running.
    /// </summary>
    public class KeepDistanceAction : BTNode
    {
        private readonly float _preferredDistance;

        public KeepDistanceAction(float preferredDistance = 8f)
        {
            _preferredDistance = preferredDistance;
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.NavAgentWrapper == null) return NodeState.Failure;
            if (!context.Blackboard.TryGet<Transform>(out var target) || target == null)
                return NodeState.Failure;

            Vector3 toAgent = context.AgentTransform.position - target.position;
            toAgent.y = 0f;
            float dist = toAgent.magnitude;
            if (dist < 0.01f) toAgent = context.AgentTransform.forward;
            else toAgent /= dist;
            Vector3 dest = target.position + toAgent * _preferredDistance;
            if (NavMesh.SamplePosition(dest, out NavMeshHit hit, _preferredDistance * 0.5f, context.NavAgentWrapper.Agent.areaMask))
                dest = hit.position;
            context.NavAgentWrapper.MoveTo(dest);
            return NodeState.Running;
        }

        public override string GetDebugName() => "KeepDistance";
    }
}
