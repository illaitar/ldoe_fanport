// PORTED_CLASS: Models.Message.RentedStorage.SetRentalPlanMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.RentedStorage
{
    public class SetRentalPlanMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _storage = new StringProperty("storage");
        private readonly StringProperty _plan = new StringProperty("plan");

        // PORTED_RVA: 0x8b265a0
        public SetRentalPlanMessage(string storage, string plan)
            : base("set_rental_plan")
        {
            AddProperties();
            _storage.Value = storage;
            _plan.Value = plan;
        }

        // PORTED_RVA: 0x8b266e8
        private void AddProperties()
        {
            _data.AddProperty(_storage);
            _data.AddProperty(_plan);
        }
    }
}
