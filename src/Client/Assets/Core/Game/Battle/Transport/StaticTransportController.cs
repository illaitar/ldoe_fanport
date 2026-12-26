// PORTED_CLASS: Assets.Core.Game.Battle.Transport.StaticTransportController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Linq;

namespace Assets.Core.Game.Battle.Transport
{
    public abstract class StaticTransportController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.HeaderAttribute("Required Refs")]
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.StaticTransportContainer _container;
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.TransportRendererController _rendererController;
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.StaticTransportPhysicsController _physicsController;
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.TransportAnimationController _animationController;
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.HeaderAttribute("Optional Refs")]
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.UseTransportController _useTransportController;
        protected global::Assets.Core.Manager.GameManager _manager;
        protected global::Assets.Core.Game.Battle.BattleController _battleController;
        private global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private global::Assets.Core.Any.FollowObject _follow;
        private string _cashedPaintPattern;
        private bool _isRide;
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _dragBoxCell;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _transportLocationObjectController;
        private bool _removed;

        // PORTED_RVA: 0x4a52ad0
        public global::Assets.Core.Game.Battle.Transport.TransportRendererController RendererController => _rendererController;

        // PORTED_RVA: 0x4a52ad8
        public global::Assets.Core.Game.Battle.Transport.TransportAnimationController AnimationController => _animationController;

        // PORTED_RVA: 0x4a52ae0
        public void Init(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Transport.StaticTransportContainer container, global::Assets.Core.Models.Transport.TransportModel transportModel, bool isSelf)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _container = container;
            _battleController = battleController;
            _manager = _battleController.Manager;
            _transportModel = transportModel;
            _dragBoxCell = _transportModel.DragBoxInventories.Cells.FirstOrDefault();
            container.SetBreakdown(_transportModel.IsBroken());
            InitSubordinateControllers(battleController, transportModel);
            OnInit(_manager, battleController, transportModel, isSelf);

            if (_dragBoxCell != null)
            {
                if (!_dragBoxCell.IsEmpty())
                {
                    UpdateDragBox(_dragBoxCell.Stack);
                }

                _dragBoxCell.StackAdded += OnDragBoxAdded;
                _dragBoxCell.StackRemoved += OnDragBoxRemoved;
            }

            _transportModel.Health.AmountChanged += OnHealthChanged;
            InstallUpgradeModuleVisualElements();
        }

        // PORTED_RVA: 0x4a53108
        protected virtual void OnInit(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Transport.TransportModel transportModel, bool isSelf)
        {
        }

        // PORTED_RVA: 0x4a5310c
        private void OnHealthChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            _container.SetBreakdown(_transportModel.IsBroken());
        }

        // PORTED_RVA: 0x4a52fbc
        private void InitSubordinateControllers(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Transport.TransportModel transportModel)
        {
            if (_useTransportController != null)
            {
                _useTransportController.Init(_transportModel, _container, _battleController.BattleContext);
            }

            if (_animationController != null)
            {
                _animationController.Init(battleController, transportModel, _container.RootTransform, null);
            }

            _rendererController.Init(transportModel, battleController.Manager);
            _physicsController.Init(transportModel, battleController);
        }

        public abstract global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController GetBoxSlot();

        // PORTED_RVA: 0x4a53194
        public void SetPositionAndRotation(global::UnityEngine.Vector3 position, global::UnityEngine.Vector3 rotation)
        {
            _container.RootTransform.SetPositionAndRotation(position, global::UnityEngine.Quaternion.Euler(rotation));
            _transportModel.SetPosition(_container.RootTransform.position);
            _transportModel.SetRotation(_container.RootTransform.rotation);
            _transportModel.SetBounds(_container.UseCollider.bounds);
            RefreshBoxSlotPosition();
            OnPositionChanged();
        }

        // PORTED_RVA: 0x4a51448
        public void RefreshBoxSlotPosition()
        {
            global::Assets.Core.Game.Battle.Transport.Motorcycle.BoxSlotController boxSlot = GetBoxSlot();
            boxSlot.RefreshPosition(boxSlot.Container.Transform.position, boxSlot.Container.DragBoxTransform.position);
        }

        // PORTED_RVA: 0x4a5331c
        protected virtual void OnPositionChanged()
        {
        }

        // PORTED_RVA: 0x4a53320
        private void OnDragBoxAdded(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            UpdateDragBox(stack);
        }

        // PORTED_RVA: 0x4a53330
        private void OnDragBoxRemoved(global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell, global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack)
        {
            UpdateDragBox(null);
        }

        protected abstract void UpdateDragBox(global::Assets.Core.Models.InventoryModels.InventoryStack.IInventoryStack stack);

        // PORTED_RVA: 0x4a530cc
        private void InstallUpgradeModuleVisualElements()
        {
            foreach (global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell cell in _transportModel.ModuleBox.Cells)
            {
                if (cell.Stack != null && cell.Stack.GetDescription() is global::Assets.Core.Models.InventoryModels.InventoryStack.IVisualizablePlaceholderAssignableInventoryStackDescription descr)
                {
                    global::Assets.Core.Game.Battle.Transport.TransportUpgradeModuleVisualElementHelper.InstallUpgradeModuleVisualElement(
                        descr.PlaceholderName,
                        descr.PrefabName,
                        _container,
                        _manager.LoadManager);
                }
            }
        }

        // PORTED_RVA: 0x4a538c4
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            if (_transportModel != null)
            {
                _transportModel.Health.AmountChanged -= OnHealthChanged;
            }

            if (_dragBoxCell != null)
            {
                _dragBoxCell.StackAdded -= OnDragBoxAdded;
                _dragBoxCell.StackRemoved -= OnDragBoxRemoved;
            }

            if (_animationController != null)
            {
                _animationController.Dispose();
            }

            if (_useTransportController != null)
            {
                _useTransportController.Dispose();
            }

            _rendererController.Dispose();
            _physicsController.Dispose();
        }

        // PORTED_RVA: 0x4a53c04
        protected StaticTransportController()
        {
        }
    }
}
