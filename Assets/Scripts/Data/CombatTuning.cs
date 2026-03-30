using UnityEngine;

namespace NpcProject.Data
{
    [CreateAssetMenu(fileName = "CombatTuning", menuName = "NPC/Combat Tuning")]
    public class CombatTuning : ScriptableObject
    {
        [Header("Ranges")]
        [Tooltip("Minimum distance (XZ) to consider in melee range. Closer than this = not in range.")]
        [Min(0f)] public float minMeleeRange = 0.3f;
        [Tooltip("Maximum distance (XZ) to consider in melee range. Farther than this = not in range.")]
        [Min(0f)] public float maxMeleeRange = 2f;
        [Min(0f)] public float rangedRange = 15f;

        [Header("Cooldowns")]
        [Min(0f)] public float meleeCooldownDuration = 1.5f;
        [Min(0f)] public float rangedCooldownDuration = 2f;

        public float MinMeleeRange => minMeleeRange;
        public float MaxMeleeRange => maxMeleeRange;
        public float RangedRange => rangedRange;
        public float MeleeCooldownDuration => meleeCooldownDuration;
        public float RangedCooldownDuration => rangedCooldownDuration;
    }
}
