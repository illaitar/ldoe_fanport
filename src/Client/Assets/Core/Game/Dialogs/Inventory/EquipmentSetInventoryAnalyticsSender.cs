// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EquipmentSetInventoryAnalyticsSender
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class EquipmentSetInventoryAnalyticsSender : IInventoryAnalyticsSender
    {
        private readonly GameManager _manager;
        private readonly IInventories _targetInventories;

        // PORTED_RVA: 0x505fd7c
        public EquipmentSetInventoryAnalyticsSender(GameManager manager, IInventories targetInventories)
        {
            _manager = manager;
            _targetInventories = targetInventories;
        }

        // PORTED_RVA: 0x505fdc0
        public void SendMove(IInventories fromInventories, IInventoryStack movedStack, string action)
        {
            if (action != null && movedStack is IDurabilityInventoryStack durabilityStack && (fromInventories == null || _targetInventories == fromInventories))
            {
                _manager.AnalyticsManager.SendUseEquipWardrobe(durabilityStack, action);
            }
        }
    }
}
