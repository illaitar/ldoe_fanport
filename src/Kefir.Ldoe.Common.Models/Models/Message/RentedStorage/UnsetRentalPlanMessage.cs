// PORTED_CLASS: Models.Message.RentedStorage.UnsetRentalPlanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.RentedStorage
{
    public class UnsetRentalPlanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _storage = new StringProperty("storage");

        // PORTED_RVA: 0x8b267a0
        public UnsetRentalPlanMessage(string storage)
            : base("unset_rental_plan")
        {
            AddProperties();
            _storage.Value = storage;
        }

        // PORTED_RVA: 0x8b26888
        private void AddProperties()
        {
            _data.AddProperty(_storage);
        }
    }
}
