// PORTED_CLASS: Models.Message.RentedStorage.UpgradeRentedOutStorageMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.RentedStorage
{
    public class UpgradeRentedOutStorageMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _plan = new StringProperty("approve_uid");

        // PORTED_RVA: 0x8b26900
        public UpgradeRentedOutStorageMessage(string plan)
            : base("upgrade_rented_out_storage")
        {
            AddProperties();
            _plan.Value = plan;
        }

        // PORTED_RVA: 0x8b269e8
        private void AddProperties()
        {
            _data.AddProperty(_plan);
        }
    }
}
