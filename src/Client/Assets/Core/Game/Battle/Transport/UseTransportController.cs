// PORTED_CLASS: Assets.Core.Game.Battle.Transport.UseTransportController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public class UseTransportController : global::Assets.Core.Game.ControllerBase, global::Assets.Core.Game.Battle.Target.IUseTargetController, global::Assets.Core.Game.Battle.Target.ITargetController, global::Assets.Core.Game.Battle.Target.ILocationObjectTargetController
    {
        private global::Assets.Core.Models.Transport.TransportModel _model;
        private global::Assets.Core.Game.Battle.Transport.StaticTransportContainer _container;
        private global::Assets.Core.Models.Users.LocationObject.BattleContext _context;

        // PORTED_RVA: 0x4a5905c
        // PORTED_RVA: 0x4a5910c
        public event global::System.Action<global::Assets.Core.Game.Battle.Target.ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4a591bc
        // PORTED_RVA: 0x4a591c4
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4a591cc
        public float Radius => _container.UseCollider.radius;

        // PORTED_RVA: 0x4a591f0
        public string ControllerTag => "transport";

        // PORTED_RVA: 0x4a59230
        public global::UnityEngine.Transform Transform => _container.UseTransform;

        // PORTED_RVA: 0x4a59248
        public global::UnityEngine.Collider Collider => _container.UseCollider;

        // PORTED_RVA: 0x4a59260
        public global::Assets.Core.Models.Users.LocationObject.ILocationObject LocationObject => _model;

        // PORTED_RVA: 0x4a53140
        public void Init(global::Assets.Core.Models.Transport.TransportModel model, global::Assets.Core.Game.Battle.Transport.StaticTransportContainer container, global::Assets.Core.Models.Users.LocationObject.BattleContext context)
        {
            _context = context;
            _model = model;
            _container = container;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4a59268
        public bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = default)
        {
            return _model.CheckToSelect(_context, _context.Player.Character);
        }

        // PORTED_RVA: 0x4a59298
        private void OnEnable()
        {
            if (_model != null)
            {
                _container.SetBreakdown(_model.IsBroken());
            }
        }

        // PORTED_RVA: 0x4a592d4
        public override void Dispose()
        {
            if (IsInitialized)
            {
                OnDestroyObject?.Invoke(this);
                IsInitialized = false;
            }
        }

        // PORTED_RVA: 0x4a5930c
        public UseTransportController()
        {
        }
    }
}
