namespace NpcProject.BT
{
    /// <summary>
    /// Base for decorators: one child, can modify result or control flow.
    /// </summary>
    public abstract class DecoratorNode : BTNode
    {
        protected BTNode Child { get; }

        protected DecoratorNode(BTNode child)
        {
            Child = child;
        }

        public override void OnEnter(BTContext context)
        {
            Child?.OnEnter(context);
        }

        public override void OnExit(BTContext context)
        {
            Child?.OnExit(context);
        }
    }
}
