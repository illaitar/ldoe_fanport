// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.TransportEmptySlotRequirement
namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class TransportEmptySlotRequirement : global::Assets.Core.Models.DomainSpecificLanguage.Requirement.InventoryEmptySlotRequirement
    {
        // PORTED_RVA: 0x477d118
        public TransportEmptySlotRequirement(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x477d120
        protected override global::Assets.Core.Models.InventoryModels.IInventories GetInventories(global::Assets.Core.Models.Entity.IEntity entity)
        {
            return entity.Get<global::Assets.Core.Models.InventoryModels.IInventories>("slots");
        }
    }
}
