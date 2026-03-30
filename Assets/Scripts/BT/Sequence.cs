using System.Collections.Generic;

namespace NpcProject.BT
{
    /// <summary>
    /// Runs children in order; returns Failure on first Failure, Success if all succeed.
    /// </summary>
    public class Sequence : BTNode
    {
        private readonly List<BTNode> _children;
        private int _currentIndex;

        public Sequence(List<BTNode> children)
        {
            _children = children ?? new List<BTNode>();
        }

        public override NodeState Execute(BTContext context)
        {
            for (int i = _currentIndex; i < _children.Count; i++)
            {
                NodeState result = _children[i].Run(context);
                if (result == NodeState.Failure)
                {
                    _currentIndex = 0;
                    return NodeState.Failure;
                }
                if (result == NodeState.Running)
                {
                    _currentIndex = i;
                    return NodeState.Running;
                }
            }
            _currentIndex = 0;
            return NodeState.Success;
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
