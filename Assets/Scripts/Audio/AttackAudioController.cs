using UnityEngine;

namespace NpcProject.Audio
{
    /// <summary>
    /// Plays randomized attack sounds (hit/swing) via AnimationEvent or from attack state behaviours.
    /// Add AnimationEvent in melee/ranged attack animations that calls OnAttackSound().
    /// Randomizes from an array of clips to avoid repetitive audio.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AttackAudioController : MonoBehaviour
    {
        [Header("Melee Attack Sounds")]
        [SerializeField, Tooltip("Array of melee hit/swing sounds for randomization")]
        private AudioClip[] meleeAttackClips;

        [Header("Ranged Attack Sounds")]
        [SerializeField, Tooltip("Array of ranged attack sounds (e.g. bow release, gun shot)")]
        private AudioClip[] rangedAttackClips;

        [Header("Randomization")]
        [SerializeField, Range(0f, 0.3f)] private float volumeVariation = 0.15f;
        [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0.1f;

        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
        }

        /// <summary>Called from AnimationEvent in melee attack animation.</summary>
        public void OnMeleeAttackSound()
        {
            PlayRandomFromArray(meleeAttackClips);
        }

        /// <summary>Called from AnimationEvent in ranged attack animation.</summary>
        public void OnRangedAttackSound()
        {
            PlayRandomFromArray(rangedAttackClips);
        }

        /// <summary>Generic method: play random clip from array with variation.</summary>
        private void PlayRandomFromArray(AudioClip[] clips)
        {
            if (clips == null || clips.Length == 0 || _audioSource == null) return;

            AudioClip clip = clips[Random.Range(0, clips.Length)];
            if (clip == null) return;

            float volume = 1f + Random.Range(-volumeVariation, volumeVariation);
            float pitch = 1f + Random.Range(-pitchVariation, pitchVariation);

            _audioSource.pitch = Mathf.Clamp(pitch, 0.5f, 2f);
            _audioSource.PlayOneShot(clip, Mathf.Clamp01(volume));
        }
    }
}
