using UnityEngine;

namespace NpcProject.Audio
{
    /// <summary>
    /// Utility to play a random AudioClip from an array with optional pitch/volume variation.
    /// Used for footsteps, attack sounds, etc. to avoid repetitive audio.
    /// </summary>
    public class RandomAudioPlayer : MonoBehaviour
    {
        [Header("Audio Source")]
        [SerializeField, Tooltip("If null, uses GetComponent<AudioSource>()")]
        private AudioSource audioSource;

        [Header("Clips")]
        [SerializeField, Tooltip("Array of clips to choose from randomly")]
        private AudioClip[] clips;

        [Header("Randomization")]
        [SerializeField, Range(0f, 1f), Tooltip("Volume randomization range (e.g. 0.1 = ±10%)")]
        private float volumeVariation = 0.1f;
        [SerializeField, Range(0f, 1f), Tooltip("Pitch randomization range (e.g. 0.1 = ±10%)")]
        private float pitchVariation = 0.1f;

        private AudioSource Source => audioSource != null ? audioSource : (audioSource = GetComponent<AudioSource>());

        /// <summary>Play a random clip from the array with volume/pitch variation.</summary>
        public void PlayRandom()
        {
            if (clips == null || clips.Length == 0 || Source == null) return;

            AudioClip clip = clips[Random.Range(0, clips.Length)];
            if (clip == null) return;

            float volume = 1f + Random.Range(-volumeVariation, volumeVariation);
            float pitch = 1f + Random.Range(-pitchVariation, pitchVariation);

            Source.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            Source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        /// <summary>Play a specific clip with volume/pitch variation.</summary>
        public void Play(AudioClip clip)
        {
            if (clip == null || Source == null) return;

            float volume = 1f + Random.Range(-volumeVariation, volumeVariation);
            float pitch = 1f + Random.Range(-pitchVariation, pitchVariation);

            Source.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            Source.PlayOneShot(clip, Mathf.Clamp01(volume));
        }

        /// <summary>Called from AnimationEvent (e.g. footstep event in walk/run animations).</summary>
        public void OnFootstep()
        {
            PlayRandom();
        }
    }
}
