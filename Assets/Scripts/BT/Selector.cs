using System.Collections.Generic;

namespace NpcProject.BT
{
    /// <summary>
    /// Runs children in order; returns Success on first Success, Failure if all fail.
    /// Re-evaluates from child 0 each tick so higher-priority behaviors (Chase, Melee)
    /// get a chance when the situation changes (e.g. player comes back into range after Patrol).
    /// </summary>
    public class Selector : BTNode
    {
        private readonly List<BTNode> _children;
        private int _currentIndex;

        public Selector(List<BTNode> children)
        {
            _children = children ?? new List<BTNode>();
        }

        public override NodeState Execute(BTContext context)
        {
            for (int i = 0; i < _children.Count; i++)
            {
                NodeState result = _children[i].Run(context);
                if (result == NodeState.Success)
                {
                    _currentIndex = 0;
                    return NodeState.Success;
                }
                if (result == NodeState.Running)
                {
                    _currentIndex = i;
                    return NodeState.Running;
                }
            }
            _currentIndex = 0;
            return NodeState.Failure;
        }

        public override void OnEnter(BTContext context)
        {
            _currentIndex = 0;
            foreach (BTNode child in _children)
                child.OnEnter(context);
        }

        public override void OnExit(BTContext context)
        {
            foreach (BTNode child in _children)
                child.OnExit(context);
        }
    }
}
