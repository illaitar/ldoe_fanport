// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleStaticController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public sealed class MotorcycleStaticController : global::Assets.Core.Game.Battle.Transport.StaticTransportController
    {
        // PORTED_RVA: 0x4a5e874
        // PORTED_RVA: 0x4a5e87c
        public global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController DragBoxController { get; private set; }

        // PORTED_RVA: 0x4a5e884
        private global::Assets.Core.Game.Battle.Transport.Motorcycle.StaticMotorcycleContainer StaticMotorcycleContainer => (global::Assets.Core.Game.Battle.Transport.Motorcycle.StaticMotorcycleContainer)_container;

        // PORTED_RVA: 0x4a5e8e0
        public override global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController GetBoxSlot()
        {
            return StaticMotorcycleContainer.BoxSlot;
        }

        // PORTED_RVA: 0x4a5e8fc
        protected override void UpdateDragBox(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (stack == null)
            {
                DisposeDragBox();
            }
            else
            {
                TryToCreateDragBox(stack);
            }
        }

        // PORTED_RVA: 0x4a5eaec
        private void DisposeDragBox()
        {
            if (DragBoxController != null)
            {
                DragBoxController.Dispose();
            }

            DragBoxController = null;
        }

        // PORTED_RVA: 0x4a5e908
        private void TryToCreateDragBox(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (DragBoxController != null)
            {
                return;
            }

            global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView view = _manager.References.DragBoxObjectViews[stack.Id];
            DragBoxController = _manager.CacheManager.Take<global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController>(global::Assets.Core.Manager.CacheType.Object, view.PoolId);
            DragBoxController.Init(_manager, view);
            DragBoxController.CachedTransform.SetParent(StaticMotorcycleContainer.BoxSlot.Container.DragBoxTransform, false);
        }

        // PORTED_RVA: 0x4a5eb78
        public MotorcycleStaticController()
        {
        }
    }
}
