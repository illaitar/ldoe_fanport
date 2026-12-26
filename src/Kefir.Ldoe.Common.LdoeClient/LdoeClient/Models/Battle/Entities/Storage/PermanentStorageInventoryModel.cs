// PORTED_CLASS: LdoeClient.Models.Battle.Entities.Storage.PermanentStorageInventoryModel
using LdoeClient.Models.Inventories;

namespace LdoeClient.Models.Battle.Entities.Storage
{
    public class PermanentStorageInventoryModel : BaseStorageInventoryModel
    {
        // PORTED_RVA: 0x8a4ed6c
        public override bool IsPermanent => true;

        // PORTED_RVA: 0x8a4ed74
        public override bool HasPlan => false;

        // PORTED_RVA: 0x8a4ed7c
        public override long TimeLeft => -1L;

        // PORTED_RVA: 0x8a4ed84
        public override long ExpirationTs => -1L;

        // PORTED_RVA: 0x8a4ed8c
        public override string OwnerTagName => string.Empty;

        // PORTED_RVA: 0x8a4ed5c
        public PermanentStorageInventoryModel(IInventoryModel inventory, int index)
            : base(null, inventory, index)
        {
        }
    }
}
