using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Sample leaf node: logs a message and returns the configured state (for validating tree tick).
    /// </summary>
    public class LogNode : BTNode
    {
        private readonly string _message;
        private readonly NodeState _returnState;

        public LogNode(string message, NodeState returnState = NodeState.Success)
        {
            _message = message ?? "LogNode";
            _returnState = returnState;
        }

        public override NodeState Execute(BTContext context)
        {
            UnityEngine.Debug.Log($"[BT] {_message}");
            return _returnState;
        }

        public override string GetDebugName() => $"Log:{_message}";
    }
}
