// PORTED_CLASS: Assets.Core.Game.Battle.Transport.TransportPhysicsController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public abstract class TransportPhysicsController : global::Assets.Core.Game.ControllerBase
    {
        protected global::Assets.Core.Models.Transport.TransportModel _model;
        protected global::Assets.Core.Game.Battle.BattleController _battleController;
        private readonly global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Users.LocationObject.ILocationObject, int> _locationObjectsInTrigger;

        // PORTED_RVA: 0x4a5069c
        public void Init(global::Assets.Core.Models.Transport.TransportModel model, global::Assets.Core.Game.Battle.BattleController battleController)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            SetupReferences(model, battleController);
            OnInit();
        }

        // PORTED_RVA: 0x4a53c24
        protected void AttachPhysicsControllers(global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController> physicalCollisionControllers)
        {
            foreach (global::Assets.Core.Game.Battle.Location.PhysicalCollisionController controller in physicalCollisionControllers)
            {
                controller.Init(_model);
                controller.OnPreEnter += OnPreEnter;
                controller.OnPreExit += OnPreExit;
                controller.OnEnter += OnEnter;
                controller.OnExit += OnExit;
            }
        }

        // PORTED_RVA: 0x4a53ed4
        protected void DetachPhysicsControllers(global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Location.PhysicalCollisionController> physicalCollisionControllers)
        {
            foreach (global::Assets.Core.Game.Battle.Location.PhysicalCollisionController controller in physicalCollisionControllers)
            {
                controller.Dispose();
                controller.OnPreEnter -= OnPreEnter;
                controller.OnPreExit -= OnPreExit;
                controller.OnEnter -= OnEnter;
                controller.OnExit -= OnExit;
            }
        }

        // PORTED_RVA: 0x4a577fc
        private bool OnExit(global::Assets.Core.Models.Users.LocationObject.ILocationObject owner)
        {
            return _model.CallExit(owner);
        }

        // PORTED_RVA: 0x4a57814
        private bool OnEnter(global::Assets.Core.Models.Users.LocationObject.ILocationObject owner)
        {
            return _model.CallEnter(owner);
        }

        // PORTED_RVA: 0x4a5782c
        private bool OnPreEnter(global::Assets.Core.Models.Users.LocationObject.ILocationObject owner)
        {
            if (!_locationObjectsInTrigger.ContainsKey(owner))
            {
                _locationObjectsInTrigger.Add(owner, 1);
                return _model.CallPreEnter(owner);
            }

            _locationObjectsInTrigger[owner]++;
            return true;
        }

        // PORTED_RVA: 0x4a5792c
        private bool OnPreExit(global::Assets.Core.Models.Users.LocationObject.ILocationObject owner)
        {
            if (!_locationObjectsInTrigger.ContainsKey(owner))
            {
                return true;
            }

            _locationObjectsInTrigger[owner]--;
            if (_locationObjectsInTrigger[owner] <= 0)
            {
                _locationObjectsInTrigger.Remove(owner);
            }

            return true;
        }

        // PORTED_RVA: 0x4a577cc
        private void SetupReferences(global::Assets.Core.Models.Transport.TransportModel model, global::Assets.Core.Game.Battle.BattleController battleController)
        {
            _model = model;
            _battleController = battleController;
        }

        protected abstract void UpdatePhysics();
        public abstract void UpdateController();
        protected abstract void OnDispose();
        protected abstract void OnInit();

        // PORTED_RVA: 0x4a57a30
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _locationObjectsInTrigger.Clear();
            OnDispose();
        }

        // PORTED_RVA: 0x4a54168
        protected TransportPhysicsController()
        {
            _locationObjectsInTrigger = new global::System.Collections.Generic.Dictionary<global::Assets.Core.Models.Users.LocationObject.ILocationObject, int>();
        }
    }
}
