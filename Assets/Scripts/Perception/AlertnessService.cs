using NpcProject.BT;
using NpcProject.Data;
using UnityEngine;

namespace NpcProject.Perception
{
    /// <summary>
    /// Updates alertness and memory each frame: rise with LOS, decay without LOS,
    /// capture LastKnownPos when LOS is lost, optional bump from hearing stimulus.
    /// Add to the same GameObject as BehaviorTreeRunner. Does not change BT behavior by itself.
    /// </summary>
    [RequireComponent(typeof(BehaviorTreeRunner))]
    public class AlertnessService : MonoBehaviour
    {
        [SerializeField, Tooltip("If set, use this tuning; otherwise use runner's archetype perception.")]
        private PerceptionTuning tuningOverride;

        private BehaviorTreeRunner _runner;
        private VisionSensor _vision;
        private Vector3 _lastSeenPosition;

        private const float DefaultRisePerSecond = 2f;
        private const float DefaultDecayPerSecond = 0.4f;
        private const float DefaultHearingBump = 0.15f;

        private void Awake()
        {
            _runner = GetComponent<BehaviorTreeRunner>();
            _vision = GetComponent<VisionSensor>();
        }

        private void Update()
        {
            if (_runner?.Blackboard == null) return;

            if (!_runner.Blackboard.TryGet<AlertnessState>(out var state) || state == null)
            {
                state = new AlertnessState();
                _runner.Blackboard.Set(state);
            }

            if (!_runner.Blackboard.TryGet<PerceptionMemory>(out var memory) || memory == null)
            {
                memory = new PerceptionMemory();
                _runner.Blackboard.Set(memory);
            }

            PerceptionTuning tuning = tuningOverride != null ? tuningOverride : _runner.Archetype?.Perception;
            float riseRate = tuning != null ? GetRiseRate(tuning) : DefaultRisePerSecond;
            float decayRate = tuning != null ? GetDecayRate(tuning) : DefaultDecayPerSecond;
            float hearingBump = tuning != null ? GetHearingBump(tuning) : DefaultHearingBump;

            bool hasLOS = false;
            if (_vision != null && _runner.Blackboard.TryGet<Transform>(out var target) && target != null)
            {
                hasLOS = _vision.CanSee(target);
                if (hasLOS)
                    _lastSeenPosition = target.position;
            }

            if (hasLOS)
            {
                state.Alertness = Mathf.Min(1f, state.Alertness + riseRate * Time.deltaTime);
                state.TimeSinceLastSeen = 0f;
                state.HadLOSLastFrame = true;
            }
            else
            {
                if (state.HadLOSLastFrame)
                {
                    memory.Update(_lastSeenPosition);
                    state.HadLOSLastFrame = false;
                    if (_runner.Blackboard.TryGet<RecognitionState>(out var rec) && rec != null)
                    {
                        rec.CompletedForCurrentSighting = false;
                        rec.RecognitionUntil = 0f;
                    }
                }
                state.Alertness = Mathf.Max(0f, state.Alertness - decayRate * Time.deltaTime);
                state.TimeSinceLastSeen += Time.deltaTime;
            }

            float hearRange = tuning != null ? tuning.HearRange : 20f;
            float hearMaxAge = tuning != null ? tuning.HearMaxAge : 5f;
            if (StimulusSystem.GetLastStimulusInRange(transform.position, hearRange, hearMaxAge, out _))
                state.Alertness = Mathf.Min(1f, state.Alertness + hearingBump);
        }

        private static float GetRiseRate(PerceptionTuning t) => t.AlertnessRisePerSecond;
        private static float GetDecayRate(PerceptionTuning t) => t.AlertnessDecayPerSecond;
        private static float GetHearingBump(PerceptionTuning t) => t.HearingAlertnessBump;
    }
}
