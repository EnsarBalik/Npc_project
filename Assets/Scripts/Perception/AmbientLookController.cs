using NpcProject.AI;
using NpcProject.BT;
using NpcProject.Data;
using NpcProject.IK;
using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Occasionally makes the NPC stop and look around (left → right → forward) when calm.
    /// Uses LookAtOverride on blackboard; requires LookAtIK and NavAgentWrapper on the same GameObject.
    /// </summary>
    [RequireComponent(typeof(BehaviorTreeRunner))]
    public class AmbientLookController : MonoBehaviour
    {
        [Header("Enable / Disable")]
        [Tooltip("Uncheck to disable ambient look (e.g. for inspection). Check again to re-enable.")]
        [SerializeField] private bool enableAmbientLook = false;

        [SerializeField, Tooltip("If set, use this tuning; else use runner's archetype perception.")]
        private PerceptionTuning tuningOverride;

        [Header("Ambient look duration (seconds)")]
        [SerializeField, Min(0.1f), Tooltip("Min seconds the NPC stays still and looks around.")]
        private float ambientLookDurationMin = 1f;
        [SerializeField, Min(0.1f), Tooltip("Max seconds the NPC stays still and looks around.")]
        private float ambientLookDurationMax = 2.5f;

        private BehaviorTreeRunner _runner;
        private NavAgentWrapper _navWrapper;
        private float _nextAmbientTime;
        private float _lookUntil;

        private void Awake()
        {
            _runner = GetComponent<BehaviorTreeRunner>();
            _navWrapper = GetComponent<NavAgentWrapper>();
            _nextAmbientTime = Time.time + 2f;
        }

        private void Update()
        {
            if (_runner?.Blackboard == null) return;

            if (!enableAmbientLook)
            {
                ClearAmbientLookState();
                ClearLookOverride();
                return;
            }

            if (Time.time < _lookUntil)
            {
                UpdateDuringLook();
                return;
            }

            ClearAmbientLookState();
            ClearLookOverride();

            if (Time.time < _nextAmbientTime) return;

            PerceptionTuning tuning = tuningOverride != null ? tuningOverride : _runner.Archetype?.Perception;
            float intervalMin = tuning != null ? tuning.AmbientLookIntervalMin : 6f;
            float intervalMax = tuning != null ? tuning.AmbientLookIntervalMax : 14f;
            float alertnessMax = tuning != null ? tuning.AmbientAlertnessMaxForLook : 0.4f;

            if (!_runner.Blackboard.TryGet<AlertnessState>(out var state) || state == null)
            {
                _nextAmbientTime = Time.time + Random.Range(intervalMin, intervalMax);
                return;
            }
            if (state.Alertness > alertnessMax)
            {
                _nextAmbientTime = Time.time + 1f;
                return;
            }

            float duration = Random.Range(ambientLookDurationMin, ambientLookDurationMax);
            _lookUntil = Time.time + duration;
            if (_navWrapper != null)
                _navWrapper.Stop();
            _nextAmbientTime = Time.time + Random.Range(intervalMin, intervalMax);
            SetAmbientLookState(true, _lookUntil, Time.time);
            UpdateDuringLook();
        }

        private void LateUpdate()
        {
            if (!enableAmbientLook || Time.time >= _lookUntil || _navWrapper == null) return;
            _navWrapper.Stop();
        }

        private void SetAmbientLookState(bool active, float lookUntil, float startTime)
        {
            if (!_runner.Blackboard.TryGet<AmbientLookState>(out var state) || state == null)
            {
                state = new AmbientLookState();
                _runner.Blackboard.Set(state);
            }
            state.Active = active;
            state.LookUntil = lookUntil;
            state.StartTime = startTime;
        }

        private void ClearAmbientLookState()
        {
            if (_runner.Blackboard.TryGet<AmbientLookState>(out var state) && state != null)
                state.Active = false;
        }

        private void UpdateDuringLook()
        {
            if (_navWrapper != null)
                _navWrapper.Stop();
        }

        private void ClearLookOverride()
        {
            if (_runner.Blackboard.TryGet<LookAtOverride>(out var over) && over != null)
                over.Active = false;
        }
    }
}
