using NpcProject.Perception;
using NpcProject.IK;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// At last known position: perform a short look-around (2–3 points) for a duration.
    /// Stops the agent, sets LookAtOverride to cycle left/right/forward, then Success.
    /// Use after MoveToLastKnownAction in the same sequence.
    /// </summary>
    public class SearchLookAction : BTNode
    {
        private readonly float _duration;
        private readonly float _radius;
        private readonly float _pointChangeInterval;

        public SearchLookAction(float duration = 2.5f, float radius = 3f, float pointChangeInterval = 0.5f)
        {
            _duration = Mathf.Max(0.1f, duration);
            _radius = Mathf.Max(0.1f, radius);
            _pointChangeInterval = Mathf.Max(0.1f, pointChangeInterval);
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.NavAgentWrapper == null) return NodeState.Failure;

            if (!context.Blackboard.TryGet<SearchLookState>(out var state) || state == null)
            {
                state = new SearchLookState();
                context.Blackboard.Set(state);
            }

            if (state.Active && (Time.time - state.StartTime) >= _duration)
            {
                ClearLookOverride(context);
                state.Active = false;
                return NodeState.Success;
            }

            if (!state.Active)
            {
                context.NavAgentWrapper.Stop();
                state.LookPoints = BuildLookPoints(context.AgentTransform, _radius);
                state.StartTime = Time.time;
                state.LastPointChangeTime = Time.time;
                state.CurrentPointIndex = 0;
                state.Active = true;
            }

            if (Time.time - state.LastPointChangeTime >= _pointChangeInterval && state.LookPoints != null && state.LookPoints.Length > 0)
            {
                state.CurrentPointIndex = (state.CurrentPointIndex + 1) % state.LookPoints.Length;
                state.LastPointChangeTime = Time.time;
            }

            if (!context.Blackboard.TryGet<LookAtOverride>(out var over) || over == null)
            {
                over = new LookAtOverride();
                context.Blackboard.Set(over);
            }
            over.Active = true;
            if (state.LookPoints != null && state.LookPoints.Length > 0)
                over.Position = state.LookPoints[state.CurrentPointIndex];

            return NodeState.Running;
        }

        private static void ClearLookOverride(BTContext context)
        {
            if (context.Blackboard.TryGet<LookAtOverride>(out var o) && o != null)
                o.Active = false;
        }

        private static Vector3[] BuildLookPoints(Transform agent, float radius)
        {
            Vector3 pos = agent.position;
            Vector3 fwd = agent.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, fwd);

            return new[]
            {
                pos + (-right * radius),
                pos + (right * radius),
                pos + (fwd * radius)
            };
        }

        public override string GetDebugName() => "SearchLook";
    }
}
