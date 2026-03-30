using UnityEngine;
using UnityEngine.AI;
using NpcProject.Animation;
using NpcProject.AI;
using NpcProject.BT;

namespace NpcProject.Combat
{
    /// <summary>
    /// Health component: implements IDamageable, triggers Hit react and optional Death. No animation events.
    /// </summary>
    public class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maxHealth = 100f;
        [SerializeField] private bool enableDeath = true;
        [SerializeField] private Animator animator;
        [SerializeField] private BehaviorTreeRunner runner;
        [SerializeField] private NavAgentWrapper navWrapper;

        private float _currentHealth;
        private bool _dead;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => maxHealth;
        public bool IsDead => _dead;

        public event System.Action<Health> OnDamaged;
        public event System.Action<Health> OnDeath;

        private void Awake()
        {
            _currentHealth = maxHealth;
            if (animator == null) animator = GetComponent<Animator>();
            if (runner == null) runner = GetComponent<BehaviorTreeRunner>();
            if (navWrapper == null) navWrapper = GetComponent<NavAgentWrapper>();
        }

        public void TakeDamage(float amount)
        {
            if (_dead) return;
            amount = Mathf.Max(0f, amount);
            _currentHealth = Mathf.Max(0f, _currentHealth - amount);
            OnDamaged?.Invoke(this);

            if (animator != null)
            {
                if (_currentHealth > 0f)
                    animator.SetTrigger(AnimatorParams.HitHash);
                else if (enableDeath)
                    animator.SetTrigger(AnimatorParams.DeathHash);
            }

            if (_currentHealth <= 0f && enableDeath)
            {
                _dead = true;
                if (runner != null) runner.StopTree();
                if (navWrapper != null) navWrapper.Stop();
                var agent = GetComponent<NavMeshAgent>();
                if (agent != null) agent.enabled = false;
                OnDeath?.Invoke(this);
            }
        }

        public void Heal(float amount)
        {
            if (_dead) return;
            _currentHealth = Mathf.Min(maxHealth, _currentHealth + Mathf.Max(0f, amount));
        }
    }
}
