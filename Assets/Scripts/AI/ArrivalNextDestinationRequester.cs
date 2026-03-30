using UnityEngine;
using UnityEngine.AI;
using NpcProject.BT;
using NpcProject.Data;

namespace NpcProject.AI
{
    /// <summary>
    /// Subscribes to NavAgentWrapper.OnArrived. When NPC arrives (stops), requests the next destination
    /// at that moment (e.g. next patrol point) and calls MoveTo so PendingDestination is set for turn-in-place.
    /// Requires NavAgentWrapper and optional BehaviorTreeRunner for patrol radius from archetype.
    /// </summary>
    [RequireComponent(typeof(NavAgentWrapper))]
    public class ArrivalNextDestinationRequester : MonoBehaviour
    {
        [Header("Next destination (patrol)")]
        [Tooltip("Patrol radius for random next point. 0 = use archetype PatrolRadius from BehaviorTreeRunner.")]
        [SerializeField, Min(0f)] private float patrolRadiusOverride = 0f;

        private NavAgentWrapper _navWrapper;
        private BehaviorTreeRunner _runner;

        private void Awake()
        {
            _navWrapper = GetComponent<NavAgentWrapper>();
            _runner = GetComponent<BehaviorTreeRunner>();
        }

        private void OnEnable()
        {
            if (_navWrapper != null)
                _navWrapper.OnArrived += RequestNextDestination;
        }

        private void OnDisable()
        {
            if (_navWrapper != null)
                _navWrapper.OnArrived -= RequestNextDestination;
        }

        private void RequestNextDestination()
        {
            if (_navWrapper == null) return;

            float radius = patrolRadiusOverride > 0f
                ? patrolRadiusOverride
                : (_runner?.Archetype?.Locomotion != null ? _runner.Archetype.Locomotion.PatrolRadius : NPCBehaviorTreeBuilder.DefaultPatrolRadius);

            Vector3 center = transform.position;
            for (int i = 0; i < 10; i++)
            {
                Vector3 randomPoint = center + Random.insideUnitSphere * radius;
                randomPoint.y = center.y;
                if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, radius * 0.5f, NavMesh.AllAreas))
                {
                    _navWrapper.MoveTo(hit.position);
                    return;
                }
            }
        }
    }
}
