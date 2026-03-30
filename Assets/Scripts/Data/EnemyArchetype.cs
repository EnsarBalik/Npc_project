using UnityEngine;

namespace NpcProject.Data
{
    [CreateAssetMenu(fileName = "EnemyArchetype", menuName = "NPC/Enemy Archetype")]
    public class EnemyArchetype : ScriptableObject
    {
        [Tooltip("Display name for debug / design")]
        public string displayName = "Enemy";

        [SerializeField] private PerceptionTuning perception;
        [SerializeField] private LocomotionTuning locomotion;
        [SerializeField] private CombatTuning combat;

        public PerceptionTuning Perception => perception;
        public LocomotionTuning Locomotion => locomotion;
        public CombatTuning Combat => combat;
    }
}
