// PORTED_CLASS: LdoeClient.Models.Inventories.SlotsInventoryModel
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Utils;
using Models.Model.Business;
using Models.Model.Inventory;

namespace LdoeClient.Models.Inventories
{
    public class SlotsInventoryModel : InventoryModel<ISlotsInventory>
    {
        // PORTED_RVA: 0x8986ab4
        public SlotsInventoryModel(
            string entityId,
            IUpdater<IEntity> updater,
            ISlotsInventory inventory,
            LogChannel logChannel,
            IBusinessGradeChecker businessGradeChecker)
            : base(entityId, updater, inventory, logChannel, businessGradeChecker)
        {
        }

        // PORTED_RVA: 0x898d638
        protected override void OnInit()
        {
            _inventory.SlotRemoved += OnSlotRemoved;
            _inventory.SlotAdded += OnSlotAdded;
        }

        // PORTED_RVA: 0x898d7c8
        public override void Dispose()
        {
            _inventory.SlotRemoved -= OnSlotRemoved;
            _inventory.SlotAdded -= OnSlotAdded;
            base.Dispose();
        }
    }
}
