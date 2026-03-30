namespace NpcProject.BT
{
    /// <summary>
    /// Success if blackboard has a non-null target (Transform).
    /// </summary>
    public class HasTargetCondition : BTNode
    {
        public override NodeState Execute(BTContext context)
        {
            if (!context.Blackboard.TryGet<UnityEngine.Transform>(out var target) || target == null)
                return NodeState.Failure;
            return NodeState.Success;
        }

        public override string GetDebugName() => "HasTarget";
    }
}
