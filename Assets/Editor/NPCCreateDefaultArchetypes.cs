using UnityEngine;
using UnityEditor;
using NpcProject.Data;

namespace NpcProject.Editor
{
    public static class NPCCreateDefaultArchetypes
    {
        private const string DataFolder = "Assets/Data/NPC";

        [MenuItem("NPC/Create Default Archetypes (Melee, Ranged, Hybrid)")]
        public static void CreateDefaultArchetypes()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Data"))
                AssetDatabase.CreateFolder("Assets", "Data");
            if (!AssetDatabase.IsValidFolder("Assets/Data/NPC"))
                AssetDatabase.CreateFolder("Assets/Data", "NPC");

            PerceptionTuning perception = GetOrCreateAsset<PerceptionTuning>(DataFolder + "/DefaultPerception.asset", () =>
            {
                var p = ScriptableObject.CreateInstance<PerceptionTuning>();
                p.fovAngleDeg = 90f;
                p.visionRange = 15f;
                p.hearRange = 20f;
                p.hearMaxAge = 5f;
                p.lostTargetTimeout = 5f;
                p.memoryMaxAge = 10f;
                return p;
            });

            LocomotionTuning locomotion = GetOrCreateAsset<LocomotionTuning>(DataFolder + "/DefaultLocomotion.asset", () =>
            {
                var l = ScriptableObject.CreateInstance<LocomotionTuning>();
                l.patrolRadius = 10f;
                l.arrivalThreshold = 0.5f;
                l.strafeDistance = 8f;
                l.strafeAngleOffsetDeg = 45f;
                l.keepDistancePreferred = 8f;
                return l;
            });

            CombatTuning meleeCombat = GetOrCreateAsset<CombatTuning>(DataFolder + "/MeleeCombat.asset", () =>
            {
                var c = ScriptableObject.CreateInstance<CombatTuning>();
                c.minMeleeRange = 0.3f;
                c.maxMeleeRange = 2.5f;
                c.rangedRange = 8f;
                c.meleeCooldownDuration = 1f;
                c.rangedCooldownDuration = 3f;
                return c;
            });

            CombatTuning rangedCombat = GetOrCreateAsset<CombatTuning>(DataFolder + "/RangedCombat.asset", () =>
            {
                var c = ScriptableObject.CreateInstance<CombatTuning>();
                c.minMeleeRange = 0.3f;
                c.maxMeleeRange = 1.5f;
                c.rangedRange = 18f;
                c.meleeCooldownDuration = 2.5f;
                c.rangedCooldownDuration = 1.2f;
                return c;
            });

            CombatTuning hybridCombat = GetOrCreateAsset<CombatTuning>(DataFolder + "/HybridCombat.asset", () =>
            {
                var c = ScriptableObject.CreateInstance<CombatTuning>();
                c.minMeleeRange = 0.3f;
                c.maxMeleeRange = 2f;
                c.rangedRange = 15f;
                c.meleeCooldownDuration = 1.5f;
                c.rangedCooldownDuration = 2f;
                return c;
            });

            CreateArchetype(DataFolder + "/MeleeArchetype.asset", "Melee", perception, locomotion, meleeCombat);
            CreateArchetype(DataFolder + "/RangedArchetype.asset", "Ranged", perception, locomotion, rangedCombat);
            CreateArchetype(DataFolder + "/HybridArchetype.asset", "Hybrid", perception, locomotion, hybridCombat);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            UnityEngine.Debug.Log("NPC default archetypes created in " + DataFolder);
        }

        private static T GetOrCreateAsset<T>(string path, System.Func<T> create) where T : ScriptableObject
        {
            var existing = AssetDatabase.LoadAssetAtPath<T>(path);
            if (existing != null) return existing;
            T asset = create();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static void CreateArchetype(string path, string displayName,
            PerceptionTuning perception, LocomotionTuning locomotion, CombatTuning combat)
        {
            var existing = AssetDatabase.LoadAssetAtPath<EnemyArchetype>(path);
            if (existing != null) return;

            var archetype = ScriptableObject.CreateInstance<EnemyArchetype>();
            archetype.displayName = displayName;

            var so = new SerializedObject(archetype);
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("perception").objectReferenceValue = perception;
            so.FindProperty("locomotion").objectReferenceValue = locomotion;
            so.FindProperty("combat").objectReferenceValue = combat;
            so.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.CreateAsset(archetype, path);
        }
    }
}
