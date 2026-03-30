using System.Collections.Generic;
using NpcProject.Data;
using UnityEngine;

namespace NpcProject.BT
{
    /// <summary>
    /// Builds the full NPC behavior tree: Patrol → InvestigateNoise → Chase → Strafe/KeepDistance → Melee/Ranged.
    /// Uses EnemyArchetype tuning when provided; otherwise defaults.
    /// </summary>
    public static class NPCBehaviorTreeBuilder
    {
        public const float DefaultMinMeleeRange = 0.3f;
        public const float DefaultMaxMeleeRange = 2f;
        public const float DefaultRangedRange = 15f;
        public const float DefaultStrafeDistance = 8f;
        public const float DefaultLostTargetTimeout = 5f;
        public const float DefaultHearRange = 20f;
        public const float DefaultHearMaxAge = 5f;
        public const float DefaultMeleeCooldown = 1.5f;
        public const float DefaultRangedCooldown = 2f;
        public const float DefaultPatrolRadius = 10f;
        public const float DefaultMemoryMaxAge = 10f;
        public const float DefaultArrivalThreshold = 0.5f;
        public const float DefaultStrafeAngleOffset = 45f;

        /// <summary>Set to false to disable Chase (e.g. for debugging). Re-enable by setting to true.</summary>
        public static bool ChaseEnabled = true;

        /// <summary>Set to false to disable InvestigateNoise. Re-enable by setting to true.</summary>
        public static bool InvestigateNoiseEnabled = true;

        /// <summary>Set to false to disable Patrol. Re-enable by setting to true.</summary>
        public static bool PatrolEnabled = true;

        /// <summary>Build and set the NPC tree on the runner. Uses archetype tuning if assigned.</summary>
        public static void SetNPCTree(BehaviorTreeRunner runner, EnemyArchetype archetype = null)
        {
            if (runner == null) return;

            if (!runner.Blackboard.TryGet<CombatCooldowns>(out _))
                runner.Blackboard.Set(new CombatCooldowns());
            if (!runner.Blackboard.TryGet<NpcProject.Perception.PerceptionMemory>(out _))
                runner.Blackboard.Set(new NpcProject.Perception.PerceptionMemory());
            if (!runner.Blackboard.TryGet<NpcProject.Perception.AlertnessState>(out _))
                runner.Blackboard.Set(new NpcProject.Perception.AlertnessState());
            if (!runner.Blackboard.TryGet<NpcProject.Perception.RecognitionState>(out _))
                runner.Blackboard.Set(new NpcProject.Perception.RecognitionState());

            BTNode root = Build(archetype);
            runner.SetTree(root);
        }

        /// <summary>Build the NPC tree root using optional archetype tuning.</summary>
        public static BTNode Build(EnemyArchetype archetype = null)
        {
            float minMeleeRange = archetype?.Combat != null ? archetype.Combat.MinMeleeRange : DefaultMinMeleeRange;
            float maxMeleeRange = archetype?.Combat != null ? archetype.Combat.MaxMeleeRange : DefaultMaxMeleeRange;
            float rangedRange = archetype?.Combat != null ? archetype.Combat.RangedRange : DefaultRangedRange;
            float strafeDistance = archetype?.Locomotion != null ? archetype.Locomotion.StrafeDistance : DefaultStrafeDistance;
            float strafeAngle = archetype?.Locomotion != null ? archetype.Locomotion.StrafeAngleOffsetDeg : DefaultStrafeAngleOffset;
            float lostTimeout = archetype?.Perception != null ? archetype.Perception.LostTargetTimeout : DefaultLostTargetTimeout;
            float hearRange = archetype?.Perception != null ? archetype.Perception.HearRange : DefaultHearRange;
            float hearMaxAge = archetype?.Perception != null ? archetype.Perception.HearMaxAge : DefaultHearMaxAge;
            float memoryMaxAge = archetype?.Perception != null ? archetype.Perception.MemoryMaxAge : DefaultMemoryMaxAge;
            float meleeCooldown = archetype?.Combat != null ? archetype.Combat.MeleeCooldownDuration : DefaultMeleeCooldown;
            float rangedCooldown = archetype?.Combat != null ? archetype.Combat.RangedCooldownDuration : DefaultRangedCooldown;
            float patrolRadius = archetype?.Locomotion != null ? archetype.Locomotion.PatrolRadius : DefaultPatrolRadius;
            float arrivalThreshold = archetype?.Locomotion != null ? archetype.Locomotion.ArrivalThreshold : DefaultArrivalThreshold;

            var meleeAttack = new Sequence(new List<BTNode>
            {
                new HasLOSCondition(),
                new InMeleeRangeCondition(minMeleeRange, maxMeleeRange),
                new CooldownReadyCondition(CooldownType.Melee),
                new MeleeAttackAction(meleeCooldown)
            });
            var rangedAttack = new Sequence(new List<BTNode>
            {
                new HasLOSCondition(),
                new InRangedRangeCondition(rangedRange),
                new CooldownReadyCondition(CooldownType.Ranged),
                new RangedAttackAction(rangedCooldown)
            });
            float recognitionDuration = archetype?.Perception != null ? archetype.Perception.RecognitionDuration : 1f;
            var recognition = new Sequence(new List<BTNode>
            {
                new HasTargetCondition(),
                new HasLOSCondition(),
                new RecognitionStandAction(recognitionDuration)
            });
            var chase = new Sequence(new List<BTNode>
            {
                new HasTargetCondition(),
                new HasLOSCondition(),
                new ChaseAction(maxMeleeRange * 1.1f)
            });
            var strafe = new Sequence(new List<BTNode>
            {
                new HasTargetCondition(),
                new InRangedRangeCondition(rangedRange),
                new StrafeAroundTargetAction(strafeDistance, strafeAngle)
            });
            float searchLookDuration = archetype?.Perception != null ? archetype.Perception.SearchLookDuration : 2.5f;
            float searchLookRadius = archetype?.Perception != null ? archetype.Perception.SearchLookRadius : 3f;
            float searchLookPointInterval = archetype?.Perception != null ? archetype.Perception.SearchLookPointInterval : 0.5f;

            var moveToLastKnown = new Sequence(new List<BTNode>
            {
                new HasTargetCondition(),
                new LostTargetTimeoutCondition(lostTimeout),
                new HasMemoryCondition(memoryMaxAge),
                new MoveToLastKnownAction(1f, memoryMaxAge),
                new SearchLookAction(searchLookDuration, searchLookRadius, searchLookPointInterval)
            });
            var investigateNoise = new Sequence(new List<BTNode>
            {
                new HeardNoiseCondition(hearRange, hearMaxAge),
                new InvestigateNoiseAction(hearRange, hearMaxAge, 1f)
            });
            var patrol = new PatrolAction(patrolRadius, arrivalThreshold);

            var rootChildren = new List<BTNode> { meleeAttack, rangedAttack };
            rootChildren.Add(recognition);
            if (ChaseEnabled)
                rootChildren.Add(chase);
            rootChildren.Add(strafe);
            rootChildren.Add(moveToLastKnown);
            if (InvestigateNoiseEnabled)
                rootChildren.Add(investigateNoise);
            if (PatrolEnabled)
                rootChildren.Add(patrol);
            var root = new Selector(rootChildren);

            return root;
        }
    }
}
