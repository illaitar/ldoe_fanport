// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DogEnclosureFeedStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Builder
{
    public class DogEnclosureFeedStructureController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        public global::Assets.Core.Game.Battle.Builder.DogEnclosureFeedContainer Container;
        public int MaximumFoodTime;
        public float MinimumHeight;
        public float MaximumHeight;
        private bool _isHome;
        private global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell _feedCell;
        private global::Assets.Core.Models.Builder.Workbench.PetWorkbench _petWorkbench;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.InventoryModels.IInventories _walkAroundInventories;
        private global::Assets.Core.Models.InventoryModels.IInventories _withYouInventories;
        private global::UnityEngine.Coroutine _updateFoodLevelCoroutine;
        private long _lastTs;
        private global::Assets.Core.Models.Resources.IResource _lastFoodResource;
        private global::Assets.Core.Models.Users.LocationObject.SimpleLocationObject _locationObject;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Models.Builder.Building.IBuilding _workbenchFurnitureBuilding;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _actualPosition;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;

        // PORTED_RVA: 0x4c29344
        // PORTED_RVA: 0x4c293f4
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c29288
        public float Radius => Container.Collider.radius;

        // PORTED_RVA: 0x4c292ac
        public string ControllerTag => "feeding";

        // PORTED_RVA: 0x4c292ec
        public global::UnityEngine.Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c29304
        // PORTED_RVA: 0x4c2930c
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c29314
        public global::UnityEngine.Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c2932c
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _locationObject;

        // PORTED_RVA: 0x4c29334
        public global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell FeedCell => _feedCell;

        // PORTED_RVA: 0x4c2933c
        public global::Assets.Core.Models.Builder.Workbench.PetWorkbench PetWorkbench => _petWorkbench;

        // PORTED_RVA: 0x4c2a988
        public DogEnclosureFeedStructureController()
        {
            MaximumFoodTime = 2000;
            MaximumHeight = 0.5f;
        }

        // PORTED_RVA: 0x4c294a4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Builder.Workbench.PetWorkbench workbench, global::Assets.Core.Models.Builder.Building.IBuilding building, bool isHome)
        {
            _workbenchFurnitureBuilding = building;
            _manager = manager;
            _petWorkbench = workbench;
            _isHome = isHome;
            _feedCell = _petWorkbench.InputInventories.InventoryParts[0].Cells[0];
            var petsDialog = _manager.References.Dialogs["pets"];
            var petsView = new global::Assets.Core.Game.Dialogs.Pets.PetsDialogViewDescription(petsDialog.Params);
            _petWorkbench.Started += OnPetWorkbenchStarted;
            _petWorkbench.Stopped += OnPetWorkbenchStoped;
            _petWorkbench.InputInventories.InventoryChanged += OnInventoriesChanged;
            _walkAroundInventories = _manager.Player.PlayerInventories.Get(petsView.PetsWalkAroundInventory);
            _withYouInventories = _manager.Player.PlayerInventories.Get(petsView.PetsWithYouInventory);
            _walkAroundInventories.InventoryChanged += OnInventoriesChanged;
            _withYouInventories.InventoryChanged += OnInventoriesChanged;
            var feedingDialog = _manager.References.Dialogs["feeding"];
            string lastFoodResourceId = feedingDialog.Params.GetString("last_food_resource", string.Empty);
            _lastFoodResource = _manager.Player.Resources[lastFoodResourceId];
            UpdateFoodIcon();
            _workbenchFurnitureBuilding.BrokenStateChanged += BrokenStateChanged;
            _locationObject = new global::Assets.Core.Models.Users.LocationObject.SimpleLocationObject("workbench_dog_enclosure_feeding");
            _locationObject.SetBounds(Container.Collider.bounds);
            _locationObject.SetProperty("workbench", _petWorkbench);
            _locationObject.SetAsPrimitiveProperty("is_broken", _workbenchFurnitureBuilding.IsBroken);
            _usePoint = new global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>(global::UnityEngine.Vector3.zero);
            _usePoint.UpdateProperty += OnUpdateUsePoint;
            _locationObject.SetProperty("use_point", _usePoint);
            _actualPosition = _locationObject.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("position");
            _actualPosition.UpdateProperty += OnUpdatePosition;
            _locationObjectController = new global::Assets.Core.Models.Users.LocationObject.LocationObjectController(_locationObject, ((global::Assets.Core.Game.Battle.BattleController)_manager.GameSceneManager.CurrentScene.SceneController).BattleContext);
            _locationObjectController.Init();
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c2a1d4
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return Container.UseTransform.position;
        }

        // PORTED_RVA: 0x4c2a1f8
        protected virtual global::UnityEngine.Vector3 OnUpdatePosition()
        {
            return Container.LookAtTransform.position;
        }

        // PORTED_RVA: 0x4c2a21c
        private void BrokenStateChanged(global::Assets.Core.Models.Builder.Building.IBuilding building, bool state)
        {
            _locationObject.SetAsPrimitiveProperty("is_broken", building.IsBroken);
        }

        // PORTED_RVA: 0x4c2a304
        private void Update()
        {
            if (!IsInitialized)
            {
                return;
            }

            long ts = (long)_manager.TsNow.Now;
            if (_lastTs == ts)
            {
                return;
            }

            _lastTs = ts;
            int remaining = (int)(_lastFoodResource.GetAmount() - ts);
            float t = global::UnityEngine.Mathf.Clamp01((float)remaining / MaximumFoodTime);
            global::UnityEngine.Vector3 localPosition = Container.FoodMeshTransform.localPosition;
            localPosition.y = global::UnityEngine.Mathf.Lerp(MinimumHeight, MaximumHeight, t);
            Container.FoodMeshTransform.localPosition = localPosition;
        }

        // PORTED_RVA: 0x4c2a508
        private void OnInventoriesChanged(global::Assets.Core.Models.InventoryModels.IInventories inventories)
        {
            UpdateFoodIcon();
        }

        // PORTED_RVA: 0x4c2a50c
        private void OnPetWorkbenchStoped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            UpdateFoodIcon();
        }

        // PORTED_RVA: 0x4c2a510
        private void OnPetWorkbenchStarted(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            UpdateFoodIcon();
        }

        // PORTED_RVA: 0x4c2a010
        private void UpdateFoodIcon()
        {
            bool active = _isHome
                && !_petWorkbench.Working
                && (!_petWorkbench.InputInventories.IsEmpty()
                    || !_walkAroundInventories.IsEmpty()
                    || !_withYouInventories.IsEmpty());
            if (Container.FoodGo.activeSelf != active)
            {
                Container.FoodGo.SetActive(active);
            }
        }

        // PORTED_RVA: 0x4c2a514
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _isHome;
        }

        // PORTED_RVA: 0x4c2a51c
        public override void Dispose()
        {
            if (_actualPosition != null)
            {
                _actualPosition.UpdateProperty -= OnUpdatePosition;
            }

            if (_usePoint != null)
            {
                _usePoint.UpdateProperty -= OnUpdateUsePoint;
            }

            if (_petWorkbench != null)
            {
                _locationObjectController.Dispose();
                _petWorkbench.Started -= OnPetWorkbenchStarted;
                _petWorkbench.Stopped -= OnPetWorkbenchStoped;
                _petWorkbench.InputInventories.InventoryChanged -= OnInventoriesChanged;
                _workbenchFurnitureBuilding.BrokenStateChanged -= BrokenStateChanged;
            }

            if (_walkAroundInventories != null)
            {
                _walkAroundInventories.InventoryChanged -= OnInventoriesChanged;
            }

            if (_withYouInventories != null)
            {
                _withYouInventories.InventoryChanged -= OnInventoriesChanged;
            }

            OnDestroyObject?.Invoke(this);
        }
    }
}
