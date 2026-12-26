// PORTED_CLASS: Assets.Core.Game.Battle.Transport.DynamicTransportController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public abstract class DynamicTransportController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.HeaderAttribute("Required Refs")]
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.Motorcycle.DynamicTransportContainer _bikeContainer;
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.Motorcycle.Dynamic.DynamicTransportPhysicsController _physicsController;
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.TransportAnimationController _animationController;
        [global::UnityEngine.SerializeField]
        protected global::Assets.Core.Game.Battle.Transport.TransportRendererController _rendererController;
        [global::UnityEngine.SpaceAttribute]
        protected global::Assets.Core.Models.Transport.TransportModel _model;
        private global::Assets.Core.Manager.GameManager _manager;
        private global::Assets.Core.Any.HpHud.UiHpHudManager _hudsManager;
        private global::Assets.Core.Game.Battle.BattleController _battleController;

        // PORTED_RVA: 0x4a50480
        public global::Assets.Core.Game.Battle.Transport.TransportPhysicsController PhysicsController => _physicsController;

        // PORTED_RVA: 0x4a50488
        public global::Assets.Core.Game.Battle.Transport.TransportAnimationController AnimationController => _animationController;

        // PORTED_RVA: 0x4a50490
        public global::Assets.Core.Game.Battle.Transport.TransportRendererController RendererController => _rendererController;

        // PORTED_RVA: 0x4a50498
        public void Init(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Transport.TransportModel model)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _battleController = battleController;
            _manager = battleController.Manager;
            _model = model;
            _physicsController.Init(model, battleController);
            _rendererController.Init(model, _manager);
            _animationController.Init(battleController, model, _bikeContainer.Transform, _physicsController);
            _hudsManager = new global::Assets.Core.Any.HpHud.UiHpHudManager(_manager);
            _model.Health.AmountChanged += OnHealthChanged;
            OnInit();
        }

        // PORTED_RVA: 0x4a50920
        private void FixedUpdate()
        {
            if (InitedController)
            {
                FixedUpdateTransport();
            }
        }

        protected abstract void FixedUpdateTransport();
        protected abstract void OnInit();

        // PORTED_RVA: 0x4a50938
        private void OnHealthChanged(global::Assets.Core.Models.Resources.IResource resource, double oldvalue, double newvalue)
        {
            double delta = oldvalue - newvalue;
            if (delta == 0.0)
            {
                return;
            }

            global::Assets.Core.Any.HpHud.HpHudType hudType = delta > 0.0
                ? (_manager.Player.Character == _model.Driver ? global::Assets.Core.Any.HpHud.HpHudType.Damage : global::Assets.Core.Any.HpHud.HpHudType.DamageSelf)
                : global::Assets.Core.Any.HpHud.HpHudType.Heal;

            _hudsManager.ShowHud(
                global::System.Math.Abs(delta).ToString(),
                hudType,
                _bikeContainer.DriverPlace,
                _battleController.BattleUiController.MainCanvas,
                _battleController.CameraSystemController.LocationCamera);
            _bikeContainer.SetBreakdown(_model.IsBroken());
            _animationController.BackfireEnable(_model.HasFuel());
        }

        // PORTED_RVA: 0x4a50ba0
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            _model.Health.AmountChanged -= OnHealthChanged;
            _physicsController.Dispose();
            _animationController.Dispose();
            _rendererController.Dispose();
            _hudsManager.Dispose();
        }

        // PORTED_RVA: 0x4a50d00
        protected DynamicTransportController()
        {
        }
    }
}
