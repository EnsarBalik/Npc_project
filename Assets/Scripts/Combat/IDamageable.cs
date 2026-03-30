namespace NpcProject.Combat
{
    /// <summary>
    /// Implement on objects that can receive damage (e.g. Health in Step 11).
    /// </summary>
    public interface IDamageable
    {
        void TakeDamage(float amount);
    }
}
