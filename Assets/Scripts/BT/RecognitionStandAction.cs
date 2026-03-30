using NpcProject.AI;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// When first seeing target (LOS): stop for a configurable duration ("recognize"), then Failure so Selector tries Chase next.
    /// Duration comes from NPCBehaviorTreeBuilder which reads PerceptionTuning.RecognitionDuration. Default 1f.
    /// RecognitionState is cleared when LOS is lost (AlertnessService).
    /// </summary>
    public class RecognitionStandAction : BTNode
    {
        private readonly float _duration;

        public RecognitionStandAction(float duration = 1f)
        {
            _duration = Mathf.Max(0f, duration);
        }

        public override NodeState Execute(BTContext context)
        {
            if (context.NavAgentWrapper == null) return NodeState.Failure;
            if (context.VisionSensor == null || !context.Blackboard.TryGet<Transform>(out var target) || target == null)
                return NodeState.Failure;
            if (!context.VisionSensor.CanSee(target))
                return NodeState.Failure;

            if (!context.Blackboard.TryGet<RecognitionState>(out var state) || state == null)
            {
                state = new RecognitionState();
                context.Blackboard.Set(state);
            }

            if (state.CompletedForCurrentSighting)
                return NodeState.Failure;

            float now = Time.time;

            if (state.RecognitionUntil <= 0f)
                state.RecognitionUntil = now + _duration;

            context.NavAgentWrapper.Stop();

            if (now < state.RecognitionUntil)
                return NodeState.Running;

            state.CompletedForCurrentSighting = true;
            return NodeState.Failure;
        }

        public override string GetDebugName() => "RecognitionStand";
    }
}
