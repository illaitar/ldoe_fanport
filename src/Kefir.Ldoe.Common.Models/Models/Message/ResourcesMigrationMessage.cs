// PORTED_CLASS: Models.Message.ResourcesMigrationMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class ResourcesMigrationMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly LongProperty _coinsAmount = new LongProperty("coins_amount", 0);
        private readonly LongProperty _energyDrinksAmount = new LongProperty("energy_drinks_amount", 0);
        private readonly LongProperty _coinsLimit = new LongProperty("coins_limit", 0);
        private readonly LongProperty _energyDrinksLimit = new LongProperty("energy_drinks_limit", 0);

        // PORTED_RVA: 0x8b20cf0
        public ResourcesMigrationMessage(long coinsAmount, long energyDrinksAmount, long coinsLimit, long energyDrinksLimit)
            : base("resources_migration")
        {
            AddProperties();
            _coinsAmount.Value = coinsAmount;
            _energyDrinksAmount.Value = energyDrinksAmount;
            _coinsLimit.Value = coinsLimit;
            _energyDrinksLimit.Value = energyDrinksLimit;
        }

        // PORTED_RVA: 0x8b20f00
        private void AddProperties()
        {
            _data.AddProperty(_coinsAmount);
            _data.AddProperty(_coinsLimit);
            _data.AddProperty(_energyDrinksAmount);
            _data.AddProperty(_energyDrinksLimit);
        }
    }
}
