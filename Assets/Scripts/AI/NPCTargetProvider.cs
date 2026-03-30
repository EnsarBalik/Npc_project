using UnityEngine;
using NpcProject.BT;

namespace NpcProject.AI
{
    /// <summary>
    /// Sets the blackboard target for the NPC (e.g. player). Assign runner and target; if target is null, uses tag "Player".
    /// </summary>
    public class NPCTargetProvider : MonoBehaviour
    {
        [SerializeField] private BehaviorTreeRunner runner;
        [SerializeField] private Transform target;
        [SerializeField] private string playerTag = "Player";

        private void Start()
        {
            if (runner == null) runner = GetComponent<BehaviorTreeRunner>();
            if (target == null && !string.IsNullOrEmpty(playerTag))
            {
                var go = GameObject.FindWithTag(playerTag);
                if (go != null) target = go.transform;
            }
        }

        private void Update()
        {
            if (runner == null || target == null) return;
            runner.Blackboard.Set(target);
        }
    }
}
