// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EmptyInventoryAnalyticsSender
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class EmptyInventoryAnalyticsSender : IInventoryAnalyticsSender
    {
        // PORTED_RVA: 0x505fd70
        public void SendMove(IInventories fromInventories, IInventoryStack movedStack, string action)
        {
        }

        // PORTED_RVA: 0x505fd74
        public EmptyInventoryAnalyticsSender()
        {
        }
    }
}
