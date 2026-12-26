// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Boat.BoatStaticController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Boat
{
    public sealed class BoatStaticController : global::Assets.Core.Game.Battle.Transport.StaticTransportController
    {
        // PORTED_RVA: 0x4a65d40
        // PORTED_RVA: 0x4a65d48
        public global::Assets.Core.Game.Battle.Transport.Boat.BoatContainer BoatContainer { get; private set; }

        // PORTED_RVA: 0x4a65d50
        // PORTED_RVA: 0x4a65d58
        public global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController DragBoxController { get; private set; }

        // PORTED_RVA: 0x4a65d60
        protected override void OnInit(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Transport.TransportModel transportModel, bool isSelf)
        {
            BoatContainer = (global::Assets.Core.Game.Battle.Transport.Boat.BoatContainer)_container;
            BoatContainer.BoxSlot.Init(battleController.BattleContext, manager, transportModel, isSelf);
            transportModel.TransportDragBoxModel = BoatContainer.BoxSlot.LocationObject as global::Assets.Core.Models.Transport.TransportUsePointModel;
        }

        // PORTED_RVA: 0x4a65e88
        private void Update()
        {
            _animationController.UpdateAnimations();
        }

        // PORTED_RVA: 0x4a65ea4
        public override global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController GetBoxSlot()
        {
            return BoatContainer.BoxSlot;
        }

        // PORTED_RVA: 0x4a65ebc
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

        // PORTED_RVA: 0x4a660a0
        private void DisposeDragBox()
        {
            if (DragBoxController != null)
            {
                DragBoxController.Dispose();
            }

            DragBoxController = null;
        }

        // PORTED_RVA: 0x4a65ec8
        private void TryToCreateDragBox(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            if (DragBoxController != null)
            {
                return;
            }

            global::Assets.Core.Models.DragBoxObjects.Views.DragBoxObjectView view = _manager.References.DragBoxObjectViews[stack.Id];
            DragBoxController = _manager.CacheManager.Take<global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController>(global::Assets.Core.Manager.CacheType.Object, view.PoolId);
            DragBoxController.Init(_manager, view);
            DragBoxController.CachedTransform.SetParent(_container.BoxSlot.Container.DragBoxTransform, false);
        }

        // PORTED_RVA: 0x4a6612c
        public override void Dispose()
        {
            DisposeDragBox();
            BoatContainer.BoxSlot.Dispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x4a66164
        public BoatStaticController()
        {
        }
    }
}
