using NpcProject.BT;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.Audio
{
    /// <summary>
    /// Plays an alert sound when the NPC first sees the player (recognition phase starts).
    /// Monitors RecognitionState and plays alertClip once when recognition begins.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AlertAudioController : MonoBehaviour
    {
        [Header("Audio Clip")]
        [SerializeField, Tooltip("Alert sound when NPC spots the player (e.g. '!', gasp)")]
        private AudioClip alertClip;

        [Header("Playback")]
        [SerializeField, Range(0f, 1f)] private float alertVolume = 0.8f;

        private AudioSource _audioSource;
        private BehaviorTreeRunner _runner;
        private bool _wasInRecognition;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _runner = GetComponent<BehaviorTreeRunner>();
        }

        private void Update()
        {
            if (_runner == null || _runner.Blackboard == null) return;
            if (!_runner.Blackboard.TryGet<RecognitionState>(out var state) || state == null)
            {
                _wasInRecognition = false;
                return;
            }

            bool inRecognition = state.RecognitionUntil > 0f
                && Time.time < state.RecognitionUntil
                && !state.CompletedForCurrentSighting;

            if (inRecognition && !_wasInRecognition)
            {
                if (alertClip != null && _audioSource != null)
                    _audioSource.PlayOneShot(alertClip, alertVolume);
            }

            _wasInRecognition = inRecognition;
        }
    }
}
