// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Minimap.MinimapController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Ecs.System;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using Assets.Core.Manager;
using Assets.Core.Models.BoolFlags;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DragBoxObjects;
using Assets.Core.Models.DragBoxObjects.Views;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Client.Models.Common;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Assets.Core.Game.Battle.Gui.MainUI.Minimap
{
    public class MinimapController : ControllerBase, IUpdated
    {
        public MinimapContainer MinimapContainer;
        private const string DragBoxPointerPrefab = "prefab_MiniMapDragBoxPointer";
        private const string PointOfInterestAreaPrefab = "prefab_point_of_interest_area";
        private const float PointerUpdateInterval = 0.1f;

        private readonly List<IMiniMapPointer> _pointers;
        private readonly List<IOrderedMiniMapPointer> _orderedPointers;
        private readonly List<ISmoothMiniMapPointer> _smoothPointers;
        private CharacterModel _playerCharacter;
        private BattleController _battleController;
        private GameManager _manager;
        private LocationModel _locationModel;
        private MiniMapTransportPointer _transportPointer;
        private BoolFlag _navigatorFlag;
        private IMiniMapPointerStrategy _pointerStrategy;
        private Transform _areaContainer;
        private bool _builded;
        private CommonRateSystem<IUpdated> _commonRateSystem;
        private float _pointerUpdateElapsed;
        private Vector3 _smoothUpdatePlayerPosition;
        private Vector3 _playerPositionCached;

        // PORTED_RVA: 0x4cd41e4
        public void Init(GameManager manager, BattleController battleController, CharacterModel playerCharacter)
        {
            _manager = manager;
            _battleController = battleController;
            _playerCharacter = playerCharacter;
            _locationModel = _battleController.Location;
            _areaContainer = _battleController.BattleUiController.Container.gameObject.transform;
            _battleController.LocationMinimapComponentsManager.ComponentAdded += OnComponentAdded;
            _battleController.LocationMinimapComponentsManager.PointerComponentAdded += OnPointerComponentAdded;
            _locationModel.NewDragBox += OnNewDragBox;
            _pointerStrategy = FactoryManager.Factory.Build<IMiniMapPointerStrategy>(_locationModel.Description.MinimapPointerStrategy, Array.Empty<object>());
            FillPointers();
            InitNavigatorFlag();
            OnNavigatorFlagChanged();
            _commonRateSystem = new CommonRateSystem<IUpdated>("minimap_poi", 1f);
            _commonRateSystem.Add(this);
            _manager.Engine.Add(_commonRateSystem);
        }

        // PORTED_RVA: 0x4cd49f8
        public void CallUpdate()
        {
            _pointerUpdateElapsed += Time.deltaTime;
            if (_pointerUpdateElapsed < PointerUpdateInterval)
            {
                return;
            }

            _pointerUpdateElapsed = 0f;
            UpdateMiniMapPointers();
            UpdateTransportMiniMapPointers();
        }

        // PORTED_RVA: 0x4cd4d8c
        private void LateUpdate()
        {
            if (_playerCharacter == null || !_manager.ModelView.UiFrameModelView.DrawAll)
            {
                return;
            }

            Vector3 position = _playerCharacter.Position;
            if (_smoothUpdatePlayerPosition == position)
            {
                return;
            }

            _smoothUpdatePlayerPosition = position;
            for (int i = 0; i < _smoothPointers.Count; i++)
            {
                _smoothPointers[i].UpdateMiniMapPointerTransform();
            }
        }

        // PORTED_RVA: 0x4cd4f0c
        private void OnComponentAdded(MapRadiusComponentController component, Transform transform)
        {
            AddMiniMapPointer(component, transform);
        }

        // PORTED_RVA: 0x4cd50e4
        private void OnPointerComponentAdded(MiniMapPointerComponentController component, Transform transform)
        {
            if (_navigatorFlag != null && _navigatorFlag.IsActive)
            {
                component.MarkAsExplored();
            }

            AddMiniMapPointer(component, transform);
        }

        // PORTED_RVA: 0x4cd4604
        private void FillPointers()
        {
            foreach (MapRadiusComponentController component in _battleController.LocationMinimapComponentsManager.MapComponents.Keys)
            {
                AddMiniMapPointer(component, _battleController.LocationMinimapComponentsManager.MapComponents[component]);
            }

            foreach (MiniMapPointerComponentController component in _battleController.LocationMinimapComponentsManager.PointerComponents.Keys)
            {
                AddMiniMapPointer(component, _battleController.LocationMinimapComponentsManager.PointerComponents[component]);
            }

            AddDragBoxPointers();
        }

        // PORTED_RVA: 0x4cd4f10
        private void AddMiniMapPointer(MapRadiusComponentController component, Transform targetObject)
        {
            BundleLoader loader = _manager.ModelView.LoadManager.GetLoader(LoaderType.Other);
            MiniMapPointerContainer prefab = loader.Get<GameObject>(component.MapRadiusComponentDescription.MapPointerPrefabAddressable).GetComponent<MiniMapPointerContainer>();
            MiniMapPointerContainer instance = Object.Instantiate(prefab, MinimapContainer.PointersRootTransform);
            _pointers.Add(new MiniMapPointer(component, _playerCharacter, targetObject, instance));
        }

        // PORTED_RVA: 0x4cd5134
        private void AddMiniMapPointer(MiniMapPointerComponentController component, Transform targetObject)
        {
            if (!_pointerStrategy.ArePointersEnabled)
            {
                return;
            }

            BundleLoader loader = _manager.ModelView.LoadManager.GetLoader(LoaderType.Other);
            MiniMapDragBoxPointerContainer prefab = loader.Get<GameObject>(component.MapPointerPrefabAddressable).GetComponent<MiniMapDragBoxPointerContainer>();
            MiniMapDragBoxPointerContainer instance = Object.Instantiate(prefab, MinimapContainer.PointersRootTransform);
            MiniMapPointOfInterestAreaContainer areaInstance = CreatePointerAreaContainer(component);
            MiniMapLocationObjectPointer pointer = new MiniMapLocationObjectPointer(_playerCharacter, component, targetObject, instance, areaInstance, _manager, _pointerStrategy);
            _pointers.Add(pointer);
            _orderedPointers.Add(pointer);
            _smoothPointers.Add(pointer);
        }

        // PORTED_RVA: 0x4cd577c
        private MiniMapPointOfInterestAreaContainer CreatePointerAreaContainer(MiniMapPointerComponentController component)
        {
            if (!component.CanBeArea || component.AreaRadius <= 0f)
            {
                return null;
            }

            BundleLoader loader = _manager.ModelView.LoadManager.GetLoader(LoaderType.Other);
            MiniMapPointOfInterestAreaContainer prefab = loader.Get<GameObject>(PointOfInterestAreaPrefab).GetComponent<MiniMapPointOfInterestAreaContainer>();
            return Object.Instantiate(prefab, _areaContainer);
        }

        // PORTED_RVA: 0x4cd58b4
        private void AddMiniMapPointOfInterest(MajorMinorPointOfInterestModel poiModel)
        {
            BundleLoader loader = _manager.ModelView.LoadManager.GetLoader(LoaderType.Other);
            MiniMapPointOfInterestPointerContainer prefab = loader.Get<GameObject>(poiModel.Description.PointerAddressable).GetComponent<MiniMapPointOfInterestPointerContainer>();
            MiniMapPointOfInterestPointerContainer instance = Object.Instantiate(prefab, MinimapContainer.PointersRootTransform);

            BundleLoader areaLoader = _manager.ModelView.LoadManager.GetLoader(LoaderType.Other);
            MiniMapPointOfInterestAreaContainer areaPrefab = areaLoader.Get<GameObject>(poiModel.Description.PointerAddressable + "_area").GetComponent<MiniMapPointOfInterestAreaContainer>();
            MiniMapPointOfInterestAreaContainer areaInstance = Object.Instantiate(areaPrefab, _areaContainer);

            _pointers.Add(new MiniMapPointOfInterestPointer(_manager.Player.Character, poiModel, instance, areaInstance));
        }

        // PORTED_RVA: 0x4cd5b44
        private MiniMapTransportPointer AddMiniMapTransportPointer(TransportModel transportModel)
        {
            BundleLoader loader = _manager.ModelView.LoadManager.GetLoader(LoaderType.Other);
            MiniMapTransportPointerContainer prefab = loader.Get<GameObject>("prefab_transport_minimap").GetComponent<MiniMapTransportPointerContainer>();
            MiniMapTransportPointerContainer instance = Object.Instantiate(prefab, MinimapContainer.PointersRootTransform);
            MiniMapTransportPointer pointer = new MiniMapTransportPointer(_manager.Player.Character, transportModel, instance);
            _pointers.Add(pointer);
            return pointer;
        }

        // PORTED_RVA: 0x4cd48e8
        private void InitNavigatorFlag()
        {
            _manager.Player.BoolFlags.TryGetValue(_locationModel.Description.MinimapNavigatorFlag, out _navigatorFlag);
            if (_navigatorFlag != null)
            {
                _navigatorFlag.Changed += OnNavigatorFlagChanged;
            }
        }

        // PORTED_RVA: 0x4cd49cc
        private void OnNavigatorFlagChanged()
        {
            if (_navigatorFlag != null && _navigatorFlag.IsActive)
            {
                RevealMinimapPointers();
            }

            UpdateMiniMapPointers();
        }

        // PORTED_RVA: 0x4cd5d50
        private void OnNewDragBox(DragBoxObjectModel dragBoxObjectModel, bool isCreated)
        {
            if (dragBoxObjectModel.Taken || dragBoxObjectModel.Broken || !ShouldShowDragBoxPointer(dragBoxObjectModel))
            {
                return;
            }

            if (_navigatorFlag != null && _navigatorFlag.IsActive)
            {
                dragBoxObjectModel.MarkMinimapPointerAsExplored();
            }

            AddMiniMapDragBoxPointer(dragBoxObjectModel);
            UpdateMiniMapPointers();
        }

        // PORTED_RVA: 0x4cd54d4
        private void AddDragBoxPointers()
        {
            foreach (DragBoxObjectModel dragBox in _locationModel.DragBoxObjects)
            {
                if (!dragBox.Taken && !dragBox.Broken && ShouldShowDragBoxPointer(dragBox))
                {
                    AddMiniMapDragBoxPointer(dragBox);
                }
            }
        }

        // PORTED_RVA: 0x4cd5ddc
        private bool ShouldShowDragBoxPointer(DragBoxObjectModel dragBox)
        {
            DragBoxObjectView view = _manager.References.DragBoxObjectViews[dragBox.Id];
            return view.ShouldShowMinimapPointer(_pointerStrategy.ArePointersEnabled, _pointerStrategy.IsIconRequired);
        }

        // PORTED_RVA: 0x4cd5f4c
        private void AddMiniMapDragBoxPointer(DragBoxObjectModel model)
        {
            if (!_pointerStrategy.ArePointersEnabled)
            {
                return;
            }

            BundleLoader loader = _manager.ModelView.LoadManager.GetLoader(LoaderType.Other);
            MiniMapDragBoxPointerContainer prefab = loader.Get<GameObject>(DragBoxPointerPrefab).GetComponent<MiniMapDragBoxPointerContainer>();
            MiniMapDragBoxPointerContainer instance = Object.Instantiate(prefab, MinimapContainer.PointersRootTransform);
            MiniMapDragBoxPointer pointer = new MiniMapDragBoxPointer(_playerCharacter, model, instance, _manager, _pointerStrategy);
            _pointers.Add(pointer);
            _orderedPointers.Add(pointer);
            _smoothPointers.Add(pointer);
        }

        // PORTED_RVA: 0x4cd5d20
        private void RevealMinimapPointers()
        {
            _battleController.LocationMinimapComponentsManager.RevealPointerComponents();
            RevealDragBoxPointers();
        }

        // PORTED_RVA: 0x4cd62ac
        private void RevealDragBoxPointers()
        {
            foreach (IOrderedMiniMapPointer orderedPointer in _orderedPointers)
            {
                if (orderedPointer is MiniMapDragBoxPointer dragBoxPointer)
                {
                    dragBoxPointer.MarkAsExplored();
                    dragBoxPointer.UpdateMiniMapPointer();
                }
            }
        }

        // PORTED_RVA: 0x4cd4a50
        private void UpdateMiniMapPointers()
        {
            for (int i = _pointers.Count - 1; i >= 0; i--)
            {
                IMiniMapPointer pointer = _pointers[i];
                if (pointer.IsDisposed)
                {
                    _pointers.RemoveWithShuffle(i);
                    if (pointer is IOrderedMiniMapPointer orderedPointer)
                    {
                        _orderedPointers.Remove(orderedPointer);
                    }

                    if (pointer is ISmoothMiniMapPointer smoothPointer)
                    {
                        _smoothPointers.Remove(smoothPointer);
                    }
                }
                else
                {
                    pointer.UpdateMiniMapPointer();
                }
            }
        }

        // PORTED_RVA: 0x4cd4c8c
        private void UpdateTransportMiniMapPointers()
        {
            if (!_locationModel.NeedDrawTransportPointer || _transportPointer != null)
            {
                return;
            }

            if (string.IsNullOrEmpty(_manager.Player.Transport.Current))
            {
                return;
            }

            TransportModel transportModel = _manager.Player.Transport.Get<TransportModel>(_manager.Player.Transport.Current);
            if (transportModel == null)
            {
                return;
            }

            _transportPointer = AddMiniMapTransportPointer(transportModel);
        }

        // PORTED_RVA: 0x4cd640c
        void IUpdated.Update(double deltaTime)
        {
            if (_pointers.Count == 0)
            {
                return;
            }

            Vector3 position = _playerCharacter.Position;
            if (_playerPositionCached == position)
            {
                return;
            }

            if ((_playerPositionCached - position).sqrMagnitude <= 10f)
            {
                return;
            }

            _playerPositionCached = position;
            UpdateOrderedPointersOrder();
        }

        // PORTED_RVA: 0x4cd6524
        private void UpdateOrderedPointersOrder()
        {
            for (int i = _orderedPointers.Count - 1; i >= 0; i--)
            {
                if (_orderedPointers[i] is IMiniMapPointer pointer && pointer.IsDisposed)
                {
                    _orderedPointers.RemoveAt(i);
                }
            }

            if (_orderedPointers.Count < 2)
            {
                return;
            }

            _orderedPointers.Sort((a, b) =>
            {
                float sqrDistA = (_playerCharacter.Position - a.PointerWorldPosition).sqrMagnitude;
                float sqrDistB = (_playerCharacter.Position - b.PointerWorldPosition).sqrMagnitude;
                return sqrDistA.CompareTo(sqrDistB);
            });

            for (int i = 0; i < _orderedPointers.Count; i++)
            {
                _orderedPointers[i].SetSiblingOrder(i);
            }
        }

        // PORTED_RVA: 0x4cd678c
        public override void Dispose()
        {
            _battleController.LocationMinimapComponentsManager.ComponentAdded -= OnComponentAdded;
            _battleController.LocationMinimapComponentsManager.PointerComponentAdded -= OnPointerComponentAdded;
            _locationModel.NewDragBox -= OnNewDragBox;
            if (_navigatorFlag != null)
            {
                _navigatorFlag.Changed -= OnNavigatorFlagChanged;
            }

            foreach (IMiniMapPointer pointer in _pointers)
            {
                pointer.Dispose();
            }

            _pointers.Clear();
            _orderedPointers.Clear();
            _smoothPointers.Clear();
            _commonRateSystem.Clear();
            _manager.Engine.Remove(_commonRateSystem);
            _commonRateSystem = null;
        }

        // PORTED_RVA: 0x4cd6c34
        public MinimapController()
        {
            _pointers = new List<IMiniMapPointer>();
            _orderedPointers = new List<IOrderedMiniMapPointer>();
            _smoothPointers = new List<ISmoothMiniMapPointer>();
            _pointerUpdateElapsed = PointerUpdateInterval;
            _smoothUpdatePlayerPosition = Vector3.negativeInfinity;
        }
    }
}
