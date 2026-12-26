// PORTED_CLASS: Assets.Core.Game.Battle.Builder.RecycleWorkbenchStructureController
using System.Collections;
using Assets.Core.Game.Battle.Equipment;
using Assets.Core.Manager;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Content;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class RecycleWorkbenchStructureController : WorkbenchStructureController
    {
        private const string DragBoxUseControllerTag = "workbench_recycling_drag_box";
        private RecycleWorkbenchStructureContainer _container;
        private ContentView _view;
        private bool _hasDragBox;
        private DragBoxEquipmentController _dragBoxController;
        private SimpleLocationObject _recycleWorkbench;
        private ActualProperty<Vector3> _recycleWorkbenchActualPosition;
        private ActualProperty<Bounds> _recycleWorkbenchActualBounds;
        private bool _canUse;
        private LocationObjectController _recyclePlaceController;

        // PORTED_RVA: 0x4c4445c
        public override float Radius => 0.65f;

        // PORTED_RVA: 0x4c44468
        public override string ControllerTag => GetTag("recycle_workbench");

        // PORTED_RVA: 0x4c444b4
        public override Collider Collider => _hasDragBox ? _container.DragBoxUseCollider : Container.Collider;

        // PORTED_RVA: 0x4c444ec
        public override Transform Transform => _hasDragBox ? _container.DragBoxUseTransform : Container.UseTransform;

        // PORTED_RVA: 0x4c44524
        public override ILocationObject LocationObject => _hasDragBox ? (ILocationObject)_recycleWorkbench : WorkbenchFurniture;

        // PORTED_RVA: 0x4c4592c
        public RecycleWorkbenchStructureController()
        {
            _canUse = true;
        }

        // PORTED_RVA: 0x4c44540
        public override bool CheckUse(CharacterModel model = null)
        {
            if (!_canUse)
            {
                return false;
            }

            return base.CheckUse(model);
        }

        // PORTED_RVA: 0x4c44558
        protected override void OnInit()
        {
            _container = (RecycleWorkbenchStructureContainer)Container;
            base.OnInit();
        }

        // PORTED_RVA: 0x4c4461c
        private IEnumerator SwithOffForFrames(int frames)
        {
            _canUse = false;
            for (int i = 0; i < frames; i++)
            {
                yield return new WaitForEndOfFrame();
            }

            _canUse = true;
        }

        // PORTED_RVA: 0x4c446c0
        protected override void OnAttach()
        {
            base.OnAttach();
            Manager.Player.Character.DragBox.InventoryChanged += DragBoxOnInventoryChanged;
            _hasDragBox = !Manager.Player.Character.DragBox.IsEmpty();
            WorkbenchFurniture.Workbench.InputInventories.InventoryChanged += OnInventoryChanged;
            Building.BrokenStateChanged += OnBrokenStateChanged;
            UpdateDragBoxInside();

            _recycleWorkbench = new SimpleLocationObject(DragBoxUseControllerTag);
            _recycleWorkbench.SetBounds(_container.DragBoxUseCollider.bounds);
            _recycleWorkbench.SetProperty<IWorkbench>("workbench", WorkbenchFurniture.Workbench);
            _recycleWorkbenchActualPosition = _recycleWorkbench.GetProperty<ActualProperty<Vector3>>("position");
            _recycleWorkbenchActualPosition.UpdateProperty += OnUpdateDragBoxUsePosition;
            _recycleWorkbenchActualBounds = _recycleWorkbench.GetProperty<ActualProperty<Bounds>>("bounds");
            _recycleWorkbenchActualBounds.UpdateProperty += OnUpdateDragBoxUseBounds;

            _recyclePlaceController = new LocationObjectController(_recycleWorkbench, BattleController.BattleContext);
            _recyclePlaceController.Init();
        }

        // PORTED_RVA: 0x4c45314
        private Vector3 OnUpdateDragBoxUsePosition()
        {
            return Transform.position;
        }

        // PORTED_RVA: 0x4c4533c
        private Bounds OnUpdateDragBoxUseBounds()
        {
            return Collider.bounds;
        }

        // PORTED_RVA: 0x4c45388
        private void OnBrokenStateChanged(IBuilding building, bool state)
        {
            UpdateDragBoxInside();
        }

        // PORTED_RVA: 0x4c4538c
        private void DragBoxOnInventoryChanged(IInventories inventories)
        {
            _hasDragBox = !Manager.Player.Character.DragBox.IsEmpty();
            if (Container.isActiveAndEnabled)
            {
                StartCoroutine(SwithOffForFrames(2));
            }
        }

        // PORTED_RVA: 0x4c45498
        private void OnInventoryChanged(IInventories inventories)
        {
            UpdateDragBoxInside();
        }

        // PORTED_RVA: 0x4c44d14
        private void UpdateDragBoxInside()
        {
            var cell = WorkbenchFurniture.Workbench.InputInventories.InventoryParts[0].Cells[0];
            if (cell.IsEmpty() || !cell.Stack.GetDescription().Tags.Contains("drag_box") || Building.IsBroken)
            {
                DisposeDragBox();
                return;
            }

            if (_dragBoxController != null)
            {
                return;
            }

            var view = Manager.References.DragBoxObjectViews[cell.Stack.Id];
            _dragBoxController = Manager.CacheManager.Take<DragBoxEquipmentController>(CacheType.Object, view.PoolId);
            _dragBoxController.Init(Manager, view);
            _dragBoxController.CachedTransform.SetParent(_container.BoxSlot, false);
        }

        // PORTED_RVA: 0x4c4549c
        private void DisposeDragBox()
        {
            if (_dragBoxController != null)
            {
                _dragBoxController.Dispose();
                _dragBoxController = null;
            }
        }

        // PORTED_RVA: 0x4c45534
        public override void Dispose()
        {
            DisposeDragBox();
            if (_recycleWorkbenchActualPosition != null)
            {
                _recycleWorkbenchActualPosition.UpdateProperty -= OnUpdateDragBoxUsePosition;
            }

            if (_recycleWorkbenchActualBounds != null)
            {
                _recycleWorkbenchActualBounds.UpdateProperty -= OnUpdateDragBoxUseBounds;
            }

            if (_recyclePlaceController != null)
            {
                _recyclePlaceController.Dispose();
            }

            if (WorkbenchFurniture != null)
            {
                WorkbenchFurniture.Workbench.InputInventories.InventoryChanged -= OnInventoryChanged;
            }

            if (Building != null)
            {
                Building.BrokenStateChanged -= OnBrokenStateChanged;
            }

            Manager.Player.Character.DragBox.InventoryChanged -= DragBoxOnInventoryChanged;
            base.Dispose();
        }
    }
}
