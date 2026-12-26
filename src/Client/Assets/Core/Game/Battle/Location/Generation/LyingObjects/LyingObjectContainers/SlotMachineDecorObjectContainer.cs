// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.SlotMachineDecorObjectContainer
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class SlotMachineDecorObjectContainer : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer, global::Assets.Core.Game.Battle.Builder.IPlayerInventoryObjectComponentContainer
    {
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.Animator LightsAnimator;
        private static readonly int ActionStopKey;
        private static readonly int ChestLightWinKey;

        // PORTED_RVA: 0x4af0a60
        public void InitPlayerInventory(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateAnimator(inventories);
        }

        // PORTED_RVA: 0x4af0b6c
        public void UpdatePlayerInventory(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateAnimator(inventories);
        }

        // PORTED_RVA: 0x4af0a64
        private void UpdateAnimator(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            LightsAnimator.SetTrigger(inventories.IsEmpty() ? ActionStopKey : ChestLightWinKey);
        }

        // PORTED_RVA: 0x4af0b70
        public SlotMachineDecorObjectContainer()
        {
        }

        // PORTED_RVA: 0x4af0b78
        static SlotMachineDecorObjectContainer()
        {
            ActionStopKey = global::UnityEngine.Animator.StringToHash("ActionStop");
            ChestLightWinKey = global::UnityEngine.Animator.StringToHash("ChestLightWin");
        }
    }
}
