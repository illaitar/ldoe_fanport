// PORTED_CLASS: Models.Damage.Damage
using Models.Model.HealthChange;

namespace Models.Damage
{
    public class Damage : IDamage
    {
        private bool IsMissed { get; }
        private bool IsStealth { get; }
        private int DamageAmount { get; }
        private int CriticalDamageAmount { get; }
        private int StealthDamageAmount { get; }
        private HealthChangeFlags HealthChangeFlags { get; }

        // PORTED_RVA: 0x8c46588
        public Damage(bool isMissed, bool isStealth, int damageAmount, int criticalDamageAmount, int stealthDamageAmount, HealthChangeFlags healthChangeFlags)
        {
            IsMissed = isMissed;
            IsStealth = isStealth;
            DamageAmount = damageAmount;
            CriticalDamageAmount = criticalDamageAmount;
            StealthDamageAmount = stealthDamageAmount;
            HealthChangeFlags = healthChangeFlags;
        }

        // PORTED_RVA: 0x8c465e4
        public Damage(int damageAmount)
        {
            IsMissed = false;
            IsStealth = false;
            DamageAmount = damageAmount;
            CriticalDamageAmount = 0;
            StealthDamageAmount = 0;
            HealthChangeFlags = default;
        }
    }
}
