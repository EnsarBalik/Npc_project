using System.Collections.Generic;
using NpcProject.AI;
using NpcProject.Combat;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Holds agent references and blackboard for tree execution. Used for debug path tracking.
    /// </summary>
    public class BTContext
    {
        public Blackboard Blackboard { get; }
        public Transform AgentTransform { get; }
        public GameObject AgentGameObject { get; }
        public VisionSensor VisionSensor { get; }
        public NavAgentWrapper NavAgentWrapper { get; }
        public Animator Animator { get; }
        public MeleeAttackSignaller MeleeAttackSignaller { get; }
        public RangedAttackSignaller RangedAttackSignaller { get; }

        /// <summary>Last root result after a tick (set by runner).</summary>
        public NodeState LastResult { get; set; }

        /// <summary>Last node that returned Failure (for debug overlay).</summary>
        public BTNode LastFailedNode { get; private set; }

        private readonly Stack<BTNode> _executionStack = new Stack<BTNode>();
        private List<BTNode> _lastRunningPath;

        public BTContext(Blackboard blackboard, Transform agentTransform,
            VisionSensor visionSensor = null, NavAgentWrapper navWrapper = null,
            Animator animator = null, MeleeAttackSignaller meleeSignaller = null,
            RangedAttackSignaller rangedSignaller = null)
        {
            Blackboard = blackboard;
            AgentTransform = agentTransform;
            AgentGameObject = agentTransform != null ? agentTransform.gameObject : null;
            VisionSensor = visionSensor;
            NavAgentWrapper = navWrapper;
            Animator = animator;
            MeleeAttackSignaller = meleeSignaller;
            RangedAttackSignaller = rangedSignaller;
        }

        /// <summary>Call when a node starts executing (used for debug path).</summary>
        public void RecordNodeEnter(BTNode node)
        {
            _executionStack.Push(node);
        }

        /// <summary>Call when a node finishes; if result is Running, path is captured.</summary>
        public void RecordNodeExit(BTNode node, NodeState result)
        {
            if (result == NodeState.Running)
                _lastRunningPath = new List<BTNode>(_executionStack); // stack still has this node on top
            if (result == NodeState.Failure)
                LastFailedNode = node;
            if (_executionStack.Count > 0)
                _executionStack.Pop();
        }

        /// <summary>Path from root to the node that returned Running (for debug overlay).</summary>
        public IReadOnlyList<BTNode> GetLastRunningPath()
        {
            return _lastRunningPath ?? (IReadOnlyList<BTNode>)System.Array.Empty<BTNode>();
        }

        public void ClearLastRunningPath()
        {
            _lastRunningPath = null;
        }
    }
}
