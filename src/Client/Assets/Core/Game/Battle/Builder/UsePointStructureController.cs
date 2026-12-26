// PORTED_CLASS: Assets.Core.Game.Battle.Builder.UsePointStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class UsePointStructureController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        [global::UnityEngine.SerializeField]
        private string _locationObjectId = "weapon_environment";
        public global::Assets.Core.Game.Battle.Builder.UsePointStructureContainer Container;
        private bool _isHome;
        private global::Assets.Core.Models.Users.LocationObject.SimpleLocationObject _locationObject;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;

        // PORTED_RVA: 0x4c4eb2c
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c4ec8c
        public float Radius
        {
            get => Container.Collider.radius;
        }

        // PORTED_RVA: 0x4c4ecb0
        public string ControllerTag
        {
            get => _locationObjectId;
        }

        // PORTED_RVA: 0x4c4ecb8
        public global::UnityEngine.Transform Transform
        {
            get => Container.UseTransform;
        }

        // PORTED_RVA: 0x4c4ecd0
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c4ece0
        public global::UnityEngine.Collider Collider
        {
            get => Container.Collider;
        }

        // PORTED_RVA: 0x4c4ed48
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject
        {
            get
            {
                if (_locationObject != null)
                {
                    return _locationObject;
                }

                _locationObject = new global::Assets.Core.Models.Users.LocationObject.SimpleLocationObject(_locationObjectId);
                _locationObject.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("position").Value = Container.UseTransform.position;
                _locationObject.GetProperty<global::Assets.Core.Models.Property.IPrimitiveProperty<global::UnityEngine.Bounds>>("bounds").Value = Container.Collider.bounds;
                var battleController = (global::Assets.Core.Game.Battle.BattleController)global::Assets.Core.Manager.GameManager.Instance.GameSceneManager.CurrentScene.SceneController;
                _locationObjectController = new global::Assets.Core.Models.Users.LocationObject.LocationObjectController(_locationObject, battleController.BattleContext);
                _locationObjectController.Init();
                return _locationObject;
            }
        }

        // PORTED_RVA: 0x4c4ecf8
        public void Init(global::Assets.Core.Manager.GameManager manager)
        {
            _isHome = manager.Player.GlobalMapMovement.IsHomeLocation;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c4ed40
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _isHome;
        }

        // PORTED_RVA: 0x4c4f024
        public void UpdatePosition()
        {
            if (!IsInitialized)
            {
                return;
            }

            LocationObject.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("position").Value = Container.UseTransform.position;
            LocationObject.GetProperty<global::Assets.Core.Models.Property.IPrimitiveProperty<global::UnityEngine.Bounds>>("bounds").Value = Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4c4f2b8
        public override void Dispose()
        {
            _locationObjectController?.Dispose();
            _locationObject = null;
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c4f318
        public UsePointStructureController()
        {
        }
    }
}
