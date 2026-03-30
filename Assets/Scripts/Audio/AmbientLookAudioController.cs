using NpcProject.BT;
using NpcProject.Perception;
using UnityEngine;

namespace NpcProject.Audio
{
    /// <summary>
    /// Plays sounds during ambient look: rustle (hışırtı) when turning head, and "hmm" voice occasionally.
    /// Reads AmbientLookState from blackboard; plays rustleClip when look is active, hmmClip randomly during look.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AmbientLookAudioController : MonoBehaviour
    {
        [Header("Audio Clips")]
        [SerializeField, Tooltip("Rustle/cloth sound when turning head (hışırtı)")]
        private AudioClip rustleClip;
        [SerializeField, Tooltip("'Hmm' voice clip played occasionally during look")]
        private AudioClip hmmClip;

        [Header("Playback")]
        [SerializeField, Range(0f, 1f)] private float rustleVolume = 0.5f;
        [SerializeField, Range(0f, 1f)] private float hmmVolume = 0.7f;
        [SerializeField, Tooltip("Chance (0-1) to play hmm during an ambient look")]
        [Range(0f, 1f)] private float hmmChance = 0.6f;

        private AudioSource _audioSource;
        private BehaviorTreeRunner _runner;
        private bool _wasInAmbientLook;
        private bool _playedRustle;
        private bool _playedHmm;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _runner = GetComponent<BehaviorTreeRunner>();
        }

        private void Update()
        {
            if (_runner == null || _runner.Blackboard == null) return;
            if (!_runner.Blackboard.TryGet<AmbientLookState>(out var state) || state == null)
            {
                _wasInAmbientLook = false;
                return;
            }

            bool inAmbientLook = state.Active && Time.time < state.LookUntil;

            if (!inAmbientLook)
            {
                if (_wasInAmbientLook)
                {
                    _playedRustle = false;
                    _playedHmm = false;
                }
                _wasInAmbientLook = false;
                return;
            }

            if (!_wasInAmbientLook)
            {
                if (rustleClip != null && !_playedRustle)
                {
                    _audioSource.PlayOneShot(rustleClip, rustleVolume);
                    _playedRustle = true;
                }

                if (hmmClip != null && !_playedHmm && Random.value < hmmChance)
                {
                    float delay = Random.Range(0.2f, 0.6f);
                    Invoke(nameof(PlayHmm), delay);
                    _playedHmm = true;
                }
            }

            _wasInAmbientLook = true;
        }

        private void PlayHmm()
        {
            if (hmmClip != null && _audioSource != null)
                _audioSource.PlayOneShot(hmmClip, hmmVolume);
        }
    }
}
