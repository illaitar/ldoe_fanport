// PORTED_CLASS: Assets.Core.Game.Battle.Builder.DogEnclosureBreedingStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class DogEnclosureBreedingStructureController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        public global::Assets.Core.Game.Battle.Builder.DogEnclosureBreedingContainer Container;
        private bool _isHome;
        private global::Assets.Core.Models.Builder.Workbench.PetWorkbench _petWorkbench;
        private global::Assets.Core.Models.Users.LocationObject.SimpleLocationObject _locationObject;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Models.Builder.Building.IBuilding _workbenchFurnitureBuilding;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _actualPosition;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;

        // PORTED_RVA: 0x4c28844
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c28790
        public global::Assets.Core.Models.Builder.Workbench.PetWorkbench PetWorkbench
        {
            get => _petWorkbench;
        }

        // PORTED_RVA: 0x4c28798
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get => _locationObject;
        }

        // PORTED_RVA: 0x4c287a0
        public float Radius
        {
            get => Container.Collider.radius;
        }

        // PORTED_RVA: 0x4c287c4
        public string ControllerTag
        {
            get => "breeding";
        }

        // PORTED_RVA: 0x4c28804
        public global::UnityEngine.Transform Transform
        {
            get => Container.UseTransform;
        }

        // PORTED_RVA: 0x4c2881c
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c2882c
        public global::UnityEngine.Collider Collider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c289a4
        public void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Builder.Workbench.PetWorkbench workbench, global::Assets.Core.Models.Builder.Building.IBuilding building, bool isHome)
        {
            _workbenchFurnitureBuilding = building;
            _isHome = isHome;
            _petWorkbench = workbench;
            _workbenchFurnitureBuilding.BrokenStateChanged += OnBrokenStateChanged;
            _locationObject = new global::Assets.Core.Models.Users.LocationObject.SimpleLocationObject("workbench_dog_enclosure_breeding");
            _locationObject.SetBounds(Container.Collider.bounds);
            _locationObject.SetProperty("workbench", _petWorkbench);
            _locationObject.SetAsPrimitiveProperty("is_broken", _workbenchFurnitureBuilding.IsBroken);
            _locationObject.SetAsPrimitiveProperty("use_point", Container.UseTransform.position);
            _usePoint = new global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>(global::UnityEngine.Vector3.zero);
            _usePoint.UpdateProperty += OnUpdateUsePoint;
            _locationObject.SetProperty("use_point", _usePoint);
            _actualPosition = _locationObject.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("position");
            _actualPosition.UpdateProperty += OnUpdatePosition;
            var battleController = (global::Assets.Core.Game.Battle.BattleController)manager.GameSceneManager.CurrentScene.SceneController;
            _locationObjectController = new global::Assets.Core.Models.Users.LocationObject.LocationObjectController(_locationObject, battleController.BattleContext);
            _locationObjectController.Init();
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c28f58
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            return Container.UseTransform.position;
        }

        // PORTED_RVA: 0x4c28f7c
        private void OnBrokenStateChanged(global::Assets.Core.Models.Builder.Building.IBuilding building, bool state)
        {
            _locationObject.SetAsPrimitiveProperty("is_broken", building.IsBroken);
        }

        // PORTED_RVA: 0x4c29064
        protected virtual global::UnityEngine.Vector3 OnUpdatePosition()
        {
            return Container.LookAtTransform.position;
        }

        // PORTED_RVA: 0x4c29088
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _isHome;
        }

        // PORTED_RVA: 0x4c29090
        public override void Dispose()
        {
            IsInitialized = false;
            if (_actualPosition != null)
            {
                _actualPosition.UpdateProperty -= OnUpdatePosition;
            }

            if (_usePoint != null)
            {
                _usePoint.UpdateProperty -= OnUpdateUsePoint;
            }

            _workbenchFurnitureBuilding.BrokenStateChanged -= OnBrokenStateChanged;
            _locationObjectController.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c29278
        public DogEnclosureBreedingStructureController()
        {
        }
    }
}
