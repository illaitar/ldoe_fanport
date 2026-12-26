// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportMaker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Transport
{
    public class TransportMaker
    {
        private readonly global::Assets.Core.Game.Battle.Transport.StaticTransportContainer _staticTransportContainer;
        private global::Assets.Core.Game.Battle.Transport.TransportRendererController _currentRenderer;
        private readonly global::UnityEngine.GameObject _stationaryGO;
        private readonly global::UnityEngine.Transform _stationaryTransform;
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.BattleController _battleController;
        private readonly global::Assets.Core.Models.Transport.TransportModel _model;
        private readonly global::Assets.Core.Models.Transport.View.TransportView _transportView;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds> _boundsProperty;
        private string _currentViewKey;
        private global::Assets.Core.Any.IPlaceholderOwner _currentPlaceholderOwner;
        private string _dynamicPrefabAddressable;
        private global::Assets.Core.Any.Addressable.BundleLoader _dynamicTransportBundle;

        // PORTED_RVA: 0x4a55a44
        // PORTED_RVA: 0x4a55a4c
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.DynamicTransportContainer DynamicTransportContainer { get; private set; }

        // PORTED_RVA: 0x4a55a54
        public global::Assets.Core.Game.Battle.Transport.StaticTransportController StaticTransport { get; }

        // PORTED_RVA: 0x4a55a5c
        // PORTED_RVA: 0x4a55a64
        public global::Assets.Core.Game.Battle.Transport.DynamicTransportController DynamicTransport { get; private set; }

        // PORTED_RVA: 0x4a55a6c
        public global::Assets.Core.Any.IPlaceholderOwner CurrentPlaceholderOwner => _currentPlaceholderOwner;

        // PORTED_RVA: 0x4a55a74
        // PORTED_RVA: 0x4a55a80
        public global::UnityEngine.Vector3 DynamicTransportOffset { get; private set; }

        // PORTED_RVA: 0x4a511c0
        public TransportMaker(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Transport.StaticTransportContainer container, global::Assets.Core.Models.Transport.TransportModel model, bool isSelf)
        {
            _currentViewKey = string.Empty;
            _staticTransportContainer = container;
            _currentPlaceholderOwner = container;
            _battleController = battleController;
            _manager = battleController.Manager;
            _model = model;
            _transportView = _manager.References.TransportViews[_model.TransportDescription.Id];
            _stationaryGO = _staticTransportContainer.RootGo;
            _stationaryTransform = _staticTransportContainer.RootTransform;
            StaticTransport = _stationaryGO.GetComponent<global::Assets.Core.Game.Battle.Transport.StaticTransportController>();
            StaticTransport.Init(battleController, container, model, isSelf);
            _currentRenderer = StaticTransport.RendererController;
            _model.UpgradeModuleVisualElementInstalled += OnUpgradeModuleVisualElementInstalled;
            _model.UpgradeModuleVisualElementRemoved += OnUpgradeModuleVisualElementRemoved;
        }

        // PORTED_RVA: 0x4a51574
        public void MakeStaticTransport(bool isSelf)
        {
            if (DynamicTransportContainer == null)
            {
                return;
            }

            _stationaryGO.SetSafeActive(true);
            _staticTransportContainer.RootTransform.position = DynamicTransportContainer.Transform.position - DynamicTransportOffset;
            _staticTransportContainer.RootTransform.eulerAngles = DynamicTransportContainer.Transform.eulerAngles;
            _currentRenderer = StaticTransport.RendererController;
            _boundsProperty.UpdateProperty -= UpdateCharacterBounds;

            if (_model.Driver != null && _battleController.Characters.ContainsKey(_model.Driver))
            {
                _battleController.Characters[_model.Driver].AttachBounds();
            }

            _currentPlaceholderOwner = _staticTransportContainer;
            InstallAllUpgradeModuleVisualElement(false);
            StaticTransport.Init(_battleController, _staticTransportContainer, _model, isSelf);
            SetTransportPaint(_model.PaintPattern);
        }

        // PORTED_RVA: 0x4a5188c
        public void DestroyDynamicTransport()
        {
            DynamicTransportContainer.SoundController.Dispose();
            DynamicTransport.Dispose();
            DynamicTransport = null;
            DynamicTransportContainer.Destroy();
            DynamicTransportContainer = null;

            if (_dynamicTransportBundle != null)
            {
                _dynamicTransportBundle.ReleaseAsset(_dynamicPrefabAddressable, false);
                _dynamicTransportBundle = null;
            }
        }

        // PORTED_RVA: 0x4a51984
        public void MakeDynamicTransport(global::UnityEngine.Transform parent)
        {
            _dynamicTransportBundle = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other);
            _dynamicPrefabAddressable = _transportView.PaintPatternViews[_model.PaintPattern].DynamicPrefabAddressables;
            global::UnityEngine.GameObject prefab = _dynamicTransportBundle.Get<global::UnityEngine.GameObject>(_dynamicPrefabAddressable);
            global::UnityEngine.GameObject instance = global::UnityEngine.Object.Instantiate(prefab);
            DynamicTransportContainer = instance.GetComponent<global::Assets.Core.Game.Battle.Transport.Motorcycle.DynamicTransportContainer>();
            DynamicTransport = instance.GetComponent<global::Assets.Core.Game.Battle.Transport.DynamicTransportController>();
            DynamicTransportOffset = prefab.transform.localPosition;
            DynamicTransportContainer.Transform.position = _stationaryTransform.position + DynamicTransportOffset;
            DynamicTransportContainer.Transform.rotation = _stationaryTransform.rotation;
            DynamicTransportContainer.Transform.SetParent(parent);
            _currentPlaceholderOwner = DynamicTransportContainer;
            InstallAllUpgradeModuleVisualElement(true);
            DynamicTransport.Init(_battleController, _model);
            _currentRenderer = DynamicTransport.RendererController;
            SetTransportPaint(_model.PaintPattern);
            DynamicTransport.AnimationController.GenerateBackfireSfx(
                _manager.References.TransportAssetsContainer.GetTransportViewAsset(_manager.LoadManager, _currentViewKey));
            DynamicTransportContainer.SetBreakdown(_model.IsBroken());
            _stationaryGO.SetSafeActive(false);

            global::Assets.Core.Game.Battle.Character.CharacterController driverController = _battleController.Characters[_model.Driver];
            driverController.DetachBounds();
            _boundsProperty = _model.Driver.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds>>("bounds");
            _boundsProperty.UpdateProperty += UpdateCharacterBounds;
            StaticTransport.Dispose();
        }

        // PORTED_RVA: 0x4a51e28
        public void SetTransportPaint(string paintId)
        {
            global::Assets.Core.Models.PaintPatterns.View.PaintPatternView view = _transportView.PaintPatternViews[paintId];
            _currentViewKey = view.ViewKey;
            _currentRenderer.SetTransportView(_currentViewKey, view.TextureKey);
        }

        // PORTED_RVA: 0x4a55b64
        private global::UnityEngine.Bounds UpdateCharacterBounds()
        {
            return DynamicTransportContainer.Collider.bounds;
        }

        // PORTED_RVA: 0x4a55a8c
        private void InstallAllUpgradeModuleVisualElement(bool useAlternativePrefab = false)
        {
            global::Assets.Core.Game.Battle.Transport.TransportUpgradeModuleVisualElementHelper.InstallAllUpgradeModuleVisualElement(
                _model.ModuleBox.Cells,
                _currentPlaceholderOwner,
                _manager.LoadManager,
                useAlternativePrefab);
        }

        // PORTED_RVA: 0x4a55bd0
        private void OnUpgradeModuleVisualElementInstalled(global::Assets.Core.Models.InventoryModels.InventoryStack.IVisualizablePlaceholderAssignableInventoryStackDescription description)
        {
            global::Assets.Core.Game.Battle.Transport.TransportUpgradeModuleVisualElementHelper.InstallUpgradeModuleVisualElement(
                description.PlaceholderName,
                description.PrefabName,
                _currentPlaceholderOwner,
                global::Assets.Core.Manager.GameManager.Instance.LoadManager);
        }

        // PORTED_RVA: 0x4a55f90
        private void OnUpgradeModuleVisualElementRemoved(global::Assets.Core.Models.InventoryModels.InventoryStack.IVisualizablePlaceholderAssignableInventoryStackDescription description)
        {
            _staticTransportContainer.Remove(description.PrefabName);
            if ((object)_currentPlaceholderOwner != _staticTransportContainer)
            {
                _currentPlaceholderOwner.Remove(description.AlternativePrefabName);
            }
        }

        // PORTED_RVA: 0x4a520d8
        public void Dispose()
        {
            _model.UpgradeModuleVisualElementInstalled -= OnUpgradeModuleVisualElementInstalled;
            _model.UpgradeModuleVisualElementRemoved -= OnUpgradeModuleVisualElementRemoved;
            StaticTransport.Dispose();

            if (DynamicTransport == null)
            {
                return;
            }

            DestroyDynamicTransport();
            _boundsProperty.UpdateProperty -= UpdateCharacterBounds;
        }
    }
}
