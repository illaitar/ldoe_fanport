// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.TransportInventoryUsePointController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public class TransportInventoryUsePointController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.SphereCollider _collider;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _battleContext;
        private global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private global::Assets.Core.Models.Transport.TransportUsePointModel _inventoriesLocationObjectModel;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds> _actualBounds;
        private bool _isSelf;

        // PORTED_RVA: 0x4a6a114
        // PORTED_RVA: 0x4a6a1c4
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4a6a274
        public bool IsInitialized => InitedController;

        // PORTED_RVA: 0x4a6a27c
        public global::UnityEngine.Collider Collider => _collider;

        // PORTED_RVA: 0x4a6a284
        public float Radius => _collider.radius;

        // PORTED_RVA: 0x4a6a29c
        public global::UnityEngine.Transform Transform => transform;

        // PORTED_RVA: 0x4a6a2a4
        public string ControllerTag => "transport_inventories";

        // PORTED_RVA: 0x4a6a2e4
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _inventoriesLocationObjectModel;

        // PORTED_RVA: 0x4a67a30
        public void Init(global::Assets.Core.Models.Users.LocationObject.BattleContext battleContext, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Transport.TransportModel transportModel, bool isSelf)
        {
            _manager = manager;
            _battleContext = battleContext;
            _transportModel = transportModel;
            _isSelf = isSelf;
            _inventoriesLocationObjectModel = new global::Assets.Core.Models.Transport.TransportUsePointModel(
                transportModel.Id,
                transportModel.TransportDescription.InventoriesLocationObjectId,
                transportModel.Context,
                transportModel,
                transform.position,
                _collider.bounds);
            _locationObjectController = new global::Assets.Core.Models.Users.LocationObject.LocationObjectController(_inventoriesLocationObjectModel, battleContext);
            _locationObjectController.Init();
            _actualBounds = _inventoriesLocationObjectModel.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
            CallInited();
        }

        // PORTED_RVA: 0x4a6a2ec
        private global::UnityEngine.Bounds OnUpdateBounds()
        {
            return _collider.bounds;
        }

        // PORTED_RVA: 0x4a6a32c
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            if (_isSelf)
            {
                return _inventoriesLocationObjectModel.CheckToSelect(_battleContext, _battleContext.Player.Character);
            }

            return _transportModel.CheckToSelect(_battleContext, _battleContext.Player.Character);
        }

        // PORTED_RVA: 0x4a67f5c
        public void RefreshPosition(global::UnityEngine.Vector3 position)
        {
            _inventoriesLocationObjectModel.SetPosition(position, position);
        }

        // PORTED_RVA: 0x4a6a388
        public override void Dispose()
        {
            CallDisposed();
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }

            _locationObjectController?.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4a6a470
        public TransportInventoryUsePointController()
        {
        }
    }
}
