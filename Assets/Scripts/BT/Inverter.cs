namespace NpcProject.BT
{
    /// <summary>
    /// Inverts child result: Success -> Failure, Failure -> Success, Running -> Running.
    /// </summary>
    public class Inverter : DecoratorNode
    {
        public Inverter(BTNode child) : base(child) { }

        public override NodeState Execute(BTContext context)
        {
            if (Child == null) return NodeState.Failure;
            NodeState result = Child.Run(context);
            if (result == NodeState.Success) return NodeState.Failure;
            if (result == NodeState.Failure) return NodeState.Success;
            return NodeState.Running;
        }
    }
}
