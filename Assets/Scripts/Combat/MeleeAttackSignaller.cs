using UnityEngine;

namespace NpcProject.Combat
{
    /// <summary>
    /// Signals melee attack start/complete between BT and Animator SMB. Attach to NPC.
    /// </summary>
    public class MeleeAttackSignaller : MonoBehaviour
    {
        private bool _inProgress;
        private bool _complete;

        public bool InProgress => _inProgress;
        public bool IsComplete => _complete;

        public void MarkStarted()
        {
            _inProgress = true;
            _complete = false;
        }

        public void SetComplete()
        {
            _complete = true;
        }

        public void Reset()
        {
            _inProgress = false;
            _complete = false;
        }
    }
}
