using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Blackboard slot for melee/ranged cooldown end times.
    /// </summary>
    public class CombatCooldowns
    {
        public float MeleeNextReadyTime { get; set; }
        public float RangedNextReadyTime { get; set; }

        public bool IsMeleeReady => UnityEngine.Time.time >= MeleeNextReadyTime;
        public bool IsRangedReady => UnityEngine.Time.time >= RangedNextReadyTime;

        public void SetMeleeCooldown(float duration)
        {
            MeleeNextReadyTime = UnityEngine.Time.time + duration;
        }

        public void SetRangedCooldown(float duration)
        {
            RangedNextReadyTime = UnityEngine.Time.time + duration;
        }
    }
}
