// PORTED_CLASS: LdoeClient.Models.SyncPlayerScreenValue
namespace LdoeClient.Models
{
    public struct SyncPlayerScreenValue
    {
        private readonly int _health;
        private readonly int _maxHealth;
        private readonly int _hunger;
        private readonly int _maxHunger;
        private readonly int _thirst;
        private readonly int _maxThirst;

        // PORTED_RVA: 0x894b820
        public int Health => _health;

        // PORTED_RVA: 0x894b828
        public int MaxHealth => _maxHealth;

        // PORTED_RVA: 0x894b830
        public int Hunger => _hunger;

        // PORTED_RVA: 0x894b838
        public int Thirst => _thirst;

        // PORTED_RVA: 0x894b840
        public int MaxHunger => _maxHunger;

        // PORTED_RVA: 0x894b848
        public int MaxThirst => _maxThirst;

        // PORTED_RVA: 0x894b810
        public SyncPlayerScreenValue(int health, int maxHealth, int hunger, int maxHunger, int thirst, int maxThirst)
        {
            _health = health;
            _maxHealth = maxHealth;
            _hunger = hunger;
            _maxHunger = maxHunger;
            _thirst = thirst;
            _maxThirst = maxThirst;
        }
    }
}
