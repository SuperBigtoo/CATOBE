namespace Assets.Scripts.Entities.UnitComponents
{
    public interface IDamageable
    {
        public bool IsAllowDamage { get; }

        void TakeDamage(int damageAmount);
    }
}
