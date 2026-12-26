// PORTED_CLASS: LdoeClient.Models.Battle.Business.BusinessUpgradeItemPrice
using Models.Model.DescriptionCounter;
using Models.Model.InventoryItem;

namespace LdoeClient.Models.Battle.Business
{
    public class BusinessUpgradeItemPrice : BusinessUpgradePrice, IBusinessUpgradeItemPrice, IBusinessUpgradePrice
    {
        private readonly IDescriptionCounter<IInventoryItemDescription> _descriptionCounter;

        // PORTED_RVA: 0x8a5d6c4
        public IInventoryItemDescription Description => _descriptionCounter.Description;

        // PORTED_RVA: 0x8a5d764
        public override int Amount => _descriptionCounter.Count;

        // PORTED_RVA: 0x8a5d354
        public BusinessUpgradeItemPrice(IDescriptionCounter<IInventoryItemDescription> descriptionCounter, bool isPayed)
            : base(isPayed)
        {
            _descriptionCounter = descriptionCounter;
        }
    }
}
