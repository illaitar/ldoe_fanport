// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BuilderStructureControllerBase
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.GameCache;
using Assets.Core.Manager;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.Views;
using Assets.Core.Models.DomainSpecificLanguage.Amount.AmountObserver;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.LocationObject.View;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public abstract class BuilderStructureControllerBase : ControllerBase, ILocationObjectViewController
    {
        private static readonly Bounds _emptyBounds;
        public BuilderStructureContainer Container;
        protected GameManager Manager;
        protected BuilderController BuilderController;
        protected BattleController BattleController;
        protected bool IsSiege;
        protected bool IsPositionSet;
        protected BoolProperty IsBombed;
        protected BattleContext BattleContext;
        private LocationObjectController _locationObjectController;
        private BuildingComponentsObjectController _buildingComponentsObjectController;
        private ActualProperty<Vector3> _actualPosition;
        private ActualProperty<Bounds> _actualBounds;
        private BuildingDamageInitController _damageController;
        private ActualProperty<Vector3> _rotationOnSceneProperty;
        private List<BuildingUiHudController> _buildingUiHudControllersList;
        private CommunicationBuildingStateController _buildingCommunicationController;
        private IAmountObserver _viewStateObserver;
        private bool _structurePrefabReleased;

        // PORTED_RVA: 0x4c1a264
        // PORTED_RVA: 0x4c1a314
        public event Action<bool> OnChangedTransparent;

        // PORTED_RVA: 0x4c1a3c4
        // PORTED_RVA: 0x4c1a3cc
        public IBuilding Building { get; private set; }

        // PORTED_RVA: 0x4c1a3d4
        // PORTED_RVA: 0x4c1a3dc
        public StructureView StructureView { get; private set; }

        // PORTED_RVA: 0x4c1a3e4
        public virtual Collider UseCollider => Container.Collider;

        // PORTED_RVA: 0x4c1d5c8
        static BuilderStructureControllerBase()
        {
        }

        // PORTED_RVA: 0x4c1a3fc
        public void Init(GameManager manager, StructureView structureView, BattleController battleController, IBuilding building = null)
        {
            BattleController = battleController;
            BuilderController = BattleController.BuilderController;
            Manager = manager;
            StructureView = structureView;
            Building = building;
            BattleContext = manager.EntityContext.BattleContext;
            IsSiege = BuilderController.LocationModel.CheckTrigger("siege");
            _damageController = new BuildingDamageInitController(Container);
            _buildingUiHudControllersList = new List<BuildingUiHudController>(3);
            _structurePrefabReleased = false;
            OnInit();
            CallInited();
        }

        // PORTED_RVA: 0x4c1a600
        public void SetBombed(bool isBombed)
        {
            IsBombed.Value = isBombed;
        }

        // PORTED_RVA: 0x4c1a620
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x4c1a624
        public virtual void SetVisible(bool state)
        {
            Container.GameObject.SetSafeActive(state);
            UpdateHudControllers(state);
        }

        // PORTED_RVA: 0x4c1a7cc
        public virtual void HideStructure()
        {
            foreach (var renderer in Container.Renderers)
            {
                renderer.gameObject.SetActive(false);
            }

            if (Container.SchemeObject != null)
            {
                Container.SchemeObject.SetActive(false);
            }

            BlueprintViewChanded(false);
            Container.SelectorCollider.TriggerCollider.enabled = false;
        }

        // PORTED_RVA: 0x4c1a9cc
        public virtual void TransparentStructure()
        {
            if (Container.SchemeObject != null)
            {
                Container.SchemeObject.SetActive(true);
                foreach (var renderer in Container.Renderers)
                {
                    renderer.gameObject.SetActive(false);
                }
            }
            else
            {
                foreach (var renderer in Container.Renderers)
                {
                    renderer.gameObject.SetActive(true);
                    renderer.sharedMaterial = Container.DisabledMaterial;
                }

                BlueprintViewChanded(false);
            }

            Container.SelectorCollider.TriggerCollider.enabled = false;
            SetTransparent(true);
        }

        // PORTED_RVA: 0x4c1ad18
        public virtual void ShowStructure()
        {
            if (Container.SchemeObject != null)
            {
                Container.SchemeObject.SetActive(false);
                foreach (var renderer in Container.Renderers)
                {
                    renderer.gameObject.SetActive(true);
                }
            }
            else
            {
                foreach (var renderer in Container.Renderers)
                {
                    renderer.gameObject.SetActive(true);
                    renderer.sharedMaterial = Container.DefaultMaterial;
                }

                BlueprintViewChanded(true);
            }

            Container.SelectorCollider.TriggerCollider.enabled = true;
            SetTransparent(false);
        }

        // PORTED_RVA: 0x4c1b044
        public virtual StructureView GetNextStructureView()
        {
            return StructureView;
        }

        // PORTED_RVA: 0x4c1b04c
        public virtual StructureView GetCurrentStructureView()
        {
            return StructureView;
        }

        // PORTED_RVA: 0x4c11d94
        public void SetPosition(Vector3 position)
        {
            Container.Transform.position = position;
            IsPositionSet = true;
            OnSetPosition(position);
        }

        // PORTED_RVA: 0x4c1b054
        public void SetDraftPosition(Vector3 position)
        {
            Container.Transform.position = position;
            OnSetDraftPosition(position);
        }

        // PORTED_RVA: 0x4c1b0b8
        public virtual void SetSelected(bool value)
        {
            if (BuilderController == null || BuilderController.BuilderContainer == null)
            {
                return;
            }

            if (value)
            {
                BuilderController.BuilderContainer.Selector.Show(Container.RotatorController.Transform, Container.SelectorOffset, Container.SelectorSize);
            }
            else
            {
                BuilderController.BuilderContainer.Selector.Hide();
            }
        }

        // PORTED_RVA: 0x4c1b1d0
        public virtual void SetDraft(bool value)
        {
        }

        // PORTED_RVA: 0x4c1acf8
        public void SetTransparent(bool isTransparent)
        {
            OnChangedTransparent?.Invoke(isTransparent);
        }

        // PORTED_RVA: 0x4c1b1d4
        public virtual bool CanBeSelected()
        {
            return StructureView.SelectedRequirement.Check(Manager.Player, Manager.GetNewArgs());
        }

        // PORTED_RVA: 0x4c1b2b0
        protected virtual void OnSetPosition(Vector3 position)
        {
            foreach (var hud in _buildingUiHudControllersList)
            {
                hud.UpdateFollowUiTarget(Container.transform);
            }

            _buildingCommunicationController.UpdateState();
            UpdateViewState();
        }

        // PORTED_RVA: 0x4c1b594
        protected virtual void OnSetDraftPosition(Vector3 position)
        {
        }

        // PORTED_RVA: 0x4c112ac
        public void Attach(IBuilding building)
        {
            Building = building;
            AttachActualProperties(Building);
            DisposeLocationObjectContorller();
            DisposeBuildingComponentsController();
            _locationObjectController = new LocationObjectController(Building, BattleController.BattleContext);
            _locationObjectController.Init();
            _buildingComponentsObjectController = new BuildingComponentsObjectController(Container, Building, BattleController.BattleContext);
            _buildingComponentsObjectController.Init();
            CreateBuildingUiNotifications(building);
            Building.BrokenStateChanged += OnBrokenStateChanged;
            UpdateBrokenState(Building.IsBroken, true);
            UpdateViewState();
            IsBombed = Building.GetProperty<BoolProperty>("is_bombed");

            foreach (var controller in Container.PhysicalCollisionControllers)
            {
                controller.Init(Building);
                controller.OnPreEnter += OnPreEnter;
                controller.OnEnter += OnEnter;
                controller.OnExit += OnExit;
            }

            _damageController.Init(Manager, Building);
            _rotationOnSceneProperty = Building.Get<ActualProperty<Vector3>>("rotation_on_scene");
            _rotationOnSceneProperty.UpdateProperty += GetRotationOnScene;
            Building.InitOnLocation();
            _buildingCommunicationController = new CommunicationBuildingStateController(Building, Container);
            _buildingCommunicationController.Activate();

            if (Container.StructureElementObject != null)
            {
                Container.StructureElementObject.Init(Building);
            }

            _viewStateObserver = Building == null
                ? (IAmountObserver)new EmptyObserver()
                : FactoryManager.Factory.Build<IAmountObserver>(StructureView.ViewStateValue.Type, Building, StructureView.ViewStateValue);
            _viewStateObserver.Changed += OnViewStateChanged;
            _viewStateObserver.Attach();
            OnAttach();
        }

        // PORTED_RVA: 0x4c1bbcc
        private void OnViewStateChanged(IAmountObserver observer)
        {
            UpdateViewState();
        }

        // PORTED_RVA: 0x4c1b4ec
        private async void UpdateViewState()
        {
            await Task.Yield();
            if (Container == null || Container.GameObject == null)
            {
                return;
            }

            int viewState = (int)StructureView.ViewStateValue.Generate(Building, Manager.Player.Context.Arguments);
            Container.SetViewState(viewState);
            Building.SetStructurePoints(Container.GetStructurePoints());
            OnUpdateViewState(viewState);
        }

        // PORTED_RVA: 0x4c1bbd0
        protected virtual void OnUpdateViewState(int viewState)
        {
        }

        // PORTED_RVA: 0x4c1b82c
        private void CreateBuildingUiNotifications(IBuilding building)
        {
            if (Building.IsConsumer())
            {
                var hud = Manager.CacheManager.Take<BuildingUiHudController>(CacheType.Object, "building_resource_consumer_hud");
                hud.Init(Manager, building);
                _buildingUiHudControllersList.Add(hud);
            }

            if (building.IsProducer())
            {
                var hud = Manager.CacheManager.Take<BuildingUiHudController>(CacheType.Object, "building_resource_producer_hud");
                hud.Init(Manager, building);
                _buildingUiHudControllersList.Add(hud);
            }

            if (building.IsProducer() && building is ShredderBuilding)
            {
                var hud = Manager.CacheManager.Take<BuildingUiHudController>(CacheType.Object, "building_fueled_hud");
                hud.Init(Manager, building);
                _buildingUiHudControllersList.Add(hud);
            }
        }

        // PORTED_RVA: 0x4c1bd30
        private Vector3 GetRotationOnScene()
        {
            if (!(Building is IFurnitureBuilding))
            {
                return Vector3.zero;
            }

            return BuilderController.GetStructureRotation(Container, Building.RotationIndex).eulerAngles;
        }

        // PORTED_RVA: 0x4c1beb4
        private bool OnPreEnter(ILocationObject obj)
        {
            return Building.CallPreEnter(obj);
        }

        // PORTED_RVA: 0x4c1bf60
        private bool OnEnter(ILocationObject obj)
        {
            return Building.CallEnter(obj);
        }

        // PORTED_RVA: 0x4c1c00c
        private bool OnExit(ILocationObject obj)
        {
            return Building.CallExit(obj);
        }

        // PORTED_RVA: 0x4c1c0b8
        protected virtual void AttachActualProperties(IBuilding building)
        {
            _actualPosition = building.GetProperty<ActualProperty<Vector3>>("position");
            _actualPosition.UpdateProperty += OnUpdatePosition;
            _actualBounds = building.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
        }

        // PORTED_RVA: 0x4c1c324
        protected virtual Bounds OnUpdateBounds()
        {
            return UseCollider != null ? UseCollider.bounds : _emptyBounds;
        }

        // PORTED_RVA: 0x4c1c420
        protected virtual Vector3 OnUpdatePosition()
        {
            return Container.UseTransform != null ? Container.UseTransform.position : Vector3.zero;
        }

        // PORTED_RVA: 0x4c1c4ec
        protected virtual void DetachActualProperties()
        {
            if (_actualPosition != null)
            {
                _actualPosition.Value = OnUpdatePosition();
                _actualPosition.UpdateProperty -= OnUpdatePosition;
            }

            if (_actualBounds != null)
            {
                _actualBounds.Value = OnUpdateBounds();
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }
        }

        // PORTED_RVA: 0x4c1c660
        private void OnBrokenStateChanged(IBuilding building, bool brokenState)
        {
            UpdateBrokenState(brokenState, false);
        }

        // PORTED_RVA: 0x4c1c678
        protected virtual void UpdateBrokenState(bool brokenState, bool immediate = false)
        {
            if (Container.BreakingController != null)
            {
                Container.BreakingController.SetBroken(brokenState, immediate);
            }

            if (!brokenState || immediate)
            {
                return;
            }

            SfxDissolveController.Create(Manager.LoadManager, Container.SfxDestroyId, Container.RotatorController.Transform, false, BuilderController.BuilderContainer.DraftsTransform);
            PlayDestroySound();
        }

        protected abstract void OnAttach();

        // PORTED_RVA: 0x4c10118
        public void DestroyObject(bool useSfx = false)
        {
            if (Container.InstantiateDefaultMaterial)
            {
                UnityEngine.Object.Destroy(Container.DefaultMaterial);
            }

            if (Building != null && !Building.IsBroken && useSfx)
            {
                SfxDissolveController.Create(Manager.LoadManager, Container.SfxDestroyId, Container.RotatorController.Transform, false, BuilderController.BuilderContainer.DraftsTransform);
                PlayDestroySound();
            }

            OnDestroyGameObject();
            UnityEngine.Object.Destroy(Container.GameObject);
            ReleaseStructurePrefab();
            Dispose();
        }

        // PORTED_RVA: 0x4c1c91c
        public async IAwaiter<bool> DisassembleBuilding(BattleController battleController)
        {
            return await battleController.BuilderController.DisassembleBuildingInModel(Building, true) == ECheckBuilding.OK;
        }

        // PORTED_RVA: 0x4c1c77c
        private void PlayDestroySound()
        {
            if (StructureView.DestroySound.Count < 1)
            {
                return;
            }

            Manager.SoundManager.PlaySound(StructureView.DestroySound[UnityEngine.Random.Range(0, StructureView.DestroySound.Count)], Container.Transform);
        }

        // PORTED_RVA: 0x4c1ca04
        protected string GetTag(string defaultTag)
        {
            return Building.IsBroken ? "repair_furniture" : defaultTag;
        }

        // PORTED_RVA: 0x4c1b598
        private void DisposeLocationObjectContorller()
        {
            if (_locationObjectController != null)
            {
                _locationObjectController.Dispose();
            }
        }

        // PORTED_RVA: 0x4c1b5ac
        private void DisposeBuildingComponentsController()
        {
            if (_buildingComponentsObjectController != null)
            {
                _buildingComponentsObjectController.Dispose();
            }
        }

        protected abstract void OnDestroyGameObject();

        // PORTED_RVA: 0x4c1c850
        private void ReleaseStructurePrefab()
        {
            if (_structurePrefabReleased || Manager == null || StructureView == null || string.IsNullOrEmpty(StructureView.PrefabAddressable))
            {
                return;
            }

            Manager.LoadManager.GetLoader(LoaderType.Builder).ReleaseAsset(StructureView.PrefabAddressable);
            _structurePrefabReleased = true;
        }

        // PORTED_RVA: 0x4c1cca8
        public virtual void BlueprintViewChanded(bool selectable)
        {
        }

        // PORTED_RVA: 0x4c1ccac
        public override void Dispose()
        {
            DetachActualProperties();
            if (_buildingCommunicationController != null)
            {
                _buildingCommunicationController.Deactivate();
            }

            _damageController.Dispose();
            DisposeHudControllers();

            if (_rotationOnSceneProperty != null)
            {
                _rotationOnSceneProperty.UpdateProperty -= GetRotationOnScene;
            }

            foreach (var controller in Container.PhysicalCollisionControllers)
            {
                controller.Dispose();
                controller.OnPreEnter -= OnPreEnter;
                controller.OnEnter -= OnEnter;
                controller.OnExit -= OnExit;
            }

            if (Building != null)
            {
                Building.BrokenStateChanged -= OnBrokenStateChanged;
            }

            DisposeLocationObjectContorller();
            DisposeBuildingComponentsController();

            if (_viewStateObserver != null)
            {
                _viewStateObserver.Changed -= OnViewStateChanged;
                _viewStateObserver.Detach();
            }

            ReleaseStructurePrefab();
            CallDisposed();
        }

        // PORTED_RVA: 0x4c1d240
        private void DisposeHudControllers()
        {
            foreach (var hud in _buildingUiHudControllersList)
            {
                hud.Dispose();
            }

            _buildingUiHudControllersList.Clear();
        }

        // PORTED_RVA: 0x4c1a664
        private void UpdateHudControllers(bool active)
        {
            foreach (var hud in _buildingUiHudControllersList)
            {
                hud.gameObject.SetSafeActive(active);
                if (active)
                {
                    hud.UpdateView();
                }
            }
        }

        // PORTED_RVA: 0x4c1d3d4
        public virtual void HideByTheRoof(bool hide)
        {
            foreach (var renderer in Container.Renderers)
            {
                renderer.enabled = !hide;
            }

            if (!hide)
            {
                UpdateBrokenState(Building.IsBroken, true);
            }
        }

        // PORTED_RVA: 0x4c1d5c0
        protected BuilderStructureControllerBase()
        {
        }
    }
}
