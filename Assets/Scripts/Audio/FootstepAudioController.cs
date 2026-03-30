using UnityEngine;

namespace NpcProject.Audio
{
    /// <summary>
    /// Plays randomized footstep sounds via AnimationEvents.
    /// Add this to NPC; in Animator walk/run animations, add AnimationEvent that calls OnFootstep().
    /// Requires AudioSource + RandomAudioPlayer on same GameObject (or assign manually).
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class FootstepAudioController : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField, Tooltip("5-6 footstep clips for randomization")]
        private AudioClip[] footstepClips;

        [Header("Randomization")]
        [SerializeField, Range(0f, 0.3f)] private float volumeVariation = 0.15f;
        [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.1f;

        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        /// <summary>Called from AnimationEvent in walk/run animations.</summary>
        public void OnFootstep()
        {
            if (footstepClips == null || footstepClips.Length == 0 || _audioSource == null) return;

            AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
            if (clip == null) return;

            float volume = 1f + Random.Range(-volumeVariation, volumeVariation);
            float pitch = 1f + Random.Range(-pitchVariation, pitchVariation);

            _audioSource.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            _audioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }
    }
}
