// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.GetOnTransportPointController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public class GetOnTransportPointController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.SphereCollider _collider;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _battleContext;
        private global::Assets.Core.Models.Transport.TransportModel _transportModel;
        private global::Assets.Core.Models.Transport.TransportUsePointModel _getOnPointLocationObjectModel;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _locationObjectController;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds> _actualBounds;
        private bool _isSelf;

        // PORTED_RVA: 0x4a5bf90
        // PORTED_RVA: 0x4a5c040
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4a5c0f0
        public bool IsInitialized => InitedController;

        // PORTED_RVA: 0x4a5c0f8
        public global::UnityEngine.Collider Collider => _collider;

        // PORTED_RVA: 0x4a5c100
        public float Radius => _collider.radius;

        // PORTED_RVA: 0x4a5c118
        public global::UnityEngine.Transform Transform => transform;

        // PORTED_RVA: 0x4a5c120
        public string ControllerTag => "get_on_transport_point";

        // PORTED_RVA: 0x4a5c160
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _getOnPointLocationObjectModel;

        // PORTED_RVA: 0x4a5c168
        public void Init(global::Assets.Core.Models.Users.LocationObject.BattleContext battleContext, global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Models.Transport.TransportModel transportModel, bool isSelf)
        {
            _manager = manager;
            _battleContext = battleContext;
            _transportModel = transportModel;
            _isSelf = isSelf;
            _getOnPointLocationObjectModel = new global::Assets.Core.Models.Transport.TransportUsePointModel(
                _transportModel.Id,
                _transportModel.TransportDescription.AlternativeGetOnPointLocationObjectId,
                _transportModel.Context,
                _transportModel,
                transform.position,
                _collider.bounds);
            _locationObjectController = new global::Assets.Core.Models.Users.LocationObject.LocationObjectController(_getOnPointLocationObjectModel, battleContext);
            _locationObjectController.Init();
            _actualBounds = _getOnPointLocationObjectModel.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
            CallInited();
        }

        // PORTED_RVA: 0x4a5c3f4
        private global::UnityEngine.Bounds OnUpdateBounds()
        {
            return _collider.bounds;
        }

        // PORTED_RVA: 0x4a5c434
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _isSelf
                ? _getOnPointLocationObjectModel.CheckToSelect(_battleContext, _battleContext.Player.Character)
                : _transportModel.CheckToSelect(_battleContext, _battleContext.Player.Character);
        }

        // PORTED_RVA: 0x4a5c490
        public void RefreshPosition(global::UnityEngine.Vector3 position)
        {
            _getOnPointLocationObjectModel.SetPosition(position, position);
        }

        // PORTED_RVA: 0x4a5c4b4
        public override void Dispose()
        {
            CallDisposed();
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }

            if (_locationObjectController != null)
            {
                _locationObjectController.Dispose();
            }

            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4a5c59c
        public GetOnTransportPointController()
        {
        }
    }
}
