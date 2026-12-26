// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.WeaponInventoryAnalyticsSender
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public class WeaponInventoryAnalyticsSender : IInventoryAnalyticsSender
    {
        private readonly GameManager _manager;
        private readonly IInventories _targetInventories;

        // PORTED_RVA: 0x5061234
        public WeaponInventoryAnalyticsSender(GameManager manager, IInventories targetInventories)
        {
            _manager = manager;
            _targetInventories = targetInventories;
        }

        // PORTED_RVA: 0x5061278
        public void SendMove(IInventories fromInventories, IInventoryStack movedStack, string action)
        {
            if (action == null || !(movedStack is IDurabilityInventoryStack durabilityStack) || (fromInventories != null && _targetInventories != fromInventories))
            {
                return;
            }
            _manager.AnalyticsManager.SendUseWeaponWardrobe(durabilityStack, action);
        }
    }
}
