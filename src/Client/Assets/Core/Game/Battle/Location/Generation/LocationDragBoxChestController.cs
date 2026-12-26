// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationDragBoxChestController
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.InventoryModels.InventoryStack;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationDragBoxChestController : global::Assets.Core.Game.Battle.Location.Generation.LocationChestController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.LocationDragBoxChestContainer _container;
        private global::Assets.Core.Game.Battle.Equipment.DragBoxEquipmentController _dragBoxController;

        // PORTED_RVA: 0x4ad1fb0
        public override string ControllerTag => LootModel.UnlockModel.IsUnlocked ? "take_drag_box_chest" : "drag_box_chest";

        // PORTED_RVA: 0x4ad202c
        public override void Init(global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.LyingObjectContainer container, global::Assets.Core.Models.Users.LocationObject.ILocationObject locationObject, global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Manager.IViewContext viewContext)
        {
            _container = (LocationDragBoxChestContainer)Container;
            base.Init(container, locationObject, context, viewContext);
            LootModel.Inventories.InventoryChanged += OnInventoryChanged;
            UpdateDragBoxInside();
        }

        // PORTED_RVA: 0x4ad272c
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return base.CheckUse(model) && !LootModel.Inventories.IsEmpty();
        }

        // PORTED_RVA: 0x4ad27f8
        private void OnInventoryChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateDragBoxInside();
        }

        // PORTED_RVA: 0x4ad21dc
        private void UpdateDragBoxInside()
        {
            if (LootModel.Inventories.IsEmpty())
            {
                DisposeDragBox();
                return;
            }
            if (_dragBoxController == null)
            {
                IInventoryStack stack = LootModel.Inventories.InventoryParts[0].Cells[0].Stack;
                DragBoxObjectView dragBoxObjectView = _context.References.DragBoxObjectViews[stack.Id];
                _dragBoxController = _viewContext.CacheManager.Take<DragBoxEquipmentController>(CacheType.Object, dragBoxObjectView.PoolId);
                _dragBoxController.Init(_viewContext.CacheManager);
                _dragBoxController.CachedTransform.SetParent(_container.BoxSlot, false);
            }
        }

        // PORTED_RVA: 0x4ad2894
        public override void UpdateViewStateByLockCount(bool isInstant)
        {
            if (_container.OpenAnimation != null)
            {
                _container.OpenAnimation.Play();
            }
            if (_container.OpenTweenAnimation != null)
            {
                _container.OpenTweenAnimation.Play();
            }
            if (!isInstant && LootModel.UnlockModel.LockedCount == Container.LockCountForOpenSfx && Container.OpenSfx != null)
            {
                Container.OpenSfx.Activate(false, Vector3.zero, Container.UseTransform.position);
            }
        }

        // PORTED_RVA: 0x4ad27fc
        private void DisposeDragBox()
        {
            if (_dragBoxController != null)
            {
                _dragBoxController.Dispose();
                _dragBoxController = null;
            }
        }

        // PORTED_RVA: 0x4ad2a88
        public override void Dispose()
        {
            DisposeDragBox();
            if (LootModel != null)
            {
                LootModel.Inventories.InventoryChanged -= OnInventoryChanged;
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4ad2b8c
        public LocationDragBoxChestController()
        {
        }
    }
}
