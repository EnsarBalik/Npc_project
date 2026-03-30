namespace NpcProject.BT
{
    /// <summary>
    /// Base class for all behavior tree nodes. Run() wraps Execute with debug lifecycle; use Run() when ticking.
    /// </summary>
    public abstract class BTNode
    {
        /// <summary>Execute one tick. Called by Run() which handles debug path recording.</summary>
        public abstract NodeState Execute(BTContext context);

        public virtual void OnEnter(BTContext context) { }
        public virtual void OnExit(BTContext context) { }

        /// <summary>Display name for debug overlay (default: type name).</summary>
        public virtual string GetDebugName() => GetType().Name;

        /// <summary>Call this to tick the node; records enter/exit for debug path.</summary>
        public NodeState Run(BTContext context)
        {
            context.RecordNodeEnter(this);
            NodeState result = Execute(context);
            context.RecordNodeExit(this, result);
            return result;
        }
    }
}
