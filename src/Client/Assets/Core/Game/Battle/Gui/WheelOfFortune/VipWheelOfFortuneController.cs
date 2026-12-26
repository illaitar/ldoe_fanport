// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneController
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public sealed class VipWheelOfFortuneController : global::Assets.Core.Any.BaseCoreController, global::Assets.Core.Game.Battle.Gui.WheelOfFortune.IWheelOfFortuneController, global::Common.ReactCore.IController
    {
        private readonly global::Assets.Core.Manager.GameManager _manager;
        private readonly global::Assets.Core.Game.Battle.Gui.WheelOfFortune.VipWheelOfFortuneViewDescription _vipWheelOfFortuneViewDescription;
        private readonly global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune.VipWheelOfFortuneObjectContainer _vipWheelOfFortuneContainer;
        private readonly global::Assets.Core.Models.Users.VIP.VipWheelModel _wheelModel;
        private readonly global::Framework.Legacy.Ecs.Resource.IResource _vipWheelSpinsResource;
        private readonly global::Framework.Legacy.Ecs.Resource.IResource _vipPoints;
        private readonly global::Models.Model.GlobalTimers.IGlobalTimer _globalTimer;

        // PORTED_RVA: 0x4c831b4
        // PORTED_RVA: 0x4c83250
        public event global::System.Action SpinCompleted;

        // PORTED_RVA: 0x4c832ec
        // PORTED_RVA: 0x4c83388
        public event global::System.Action AttemptsChanged;

        // PORTED_RVA: 0x4c83424
        // PORTED_RVA: 0x4c8342c
        public bool UiLock { get; private set; }

        public global::System.TimeSpan RemainingTimeToUpdateAttempts
        {
            // PORTED_RVA: 0x4c83434
            get => _globalTimer.GetActivityInfo().Item2;
        }

        public bool IsHasAttempts
        {
            // PORTED_RVA: 0x4c834e0
            get => _vipWheelSpinsResource.Amount == 0L || GetSuperVipSpins() > 0L;
        }

        public int AttemptsCount
        {
            // PORTED_RVA: 0x4c8366c
            get
            {
                int attempts = (int)GetSuperVipSpins();
                if (_vipWheelSpinsResource.Amount == 0L)
                {
                    attempts++;
                }
                return attempts;
            }
        }

        // PORTED_RVA: 0x4c83728
        public VipWheelOfFortuneController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.WheelOfFortune.VipWheelOfFortuneObjectContainer vipWheelOfFortuneContainer)
        {
            _manager = manager;
            _wheelModel = _manager.Player.VipModel.VipWheelModel;
            _vipWheelOfFortuneContainer = vipWheelOfFortuneContainer;
            _vipWheelOfFortuneViewDescription = _vipWheelOfFortuneContainer.VipWheelOfFortuneViewDescription;
            _vipWheelSpinsResource = _manager.Player.Context.SyncModels.UserModel.Resources["vip_wheel_spins"];
            _vipPoints = _manager.Player.Context.SyncModels.UserModel.Resources["vip_points"];
            _globalTimer = _manager.EntityContext.GlobalTimersModelView.GlobalTimers[_vipWheelOfFortuneViewDescription.GlobalTimerId];
        }

        // PORTED_RVA: 0x4c83bc8
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x4c83bcc
        private void Attach()
        {
            _vipWheelOfFortuneContainer.SpinAnimationComplete += OnSpinAnimationAnimationComplete;
            _wheelModel.ServerSpinCompleted += OnServerSpinCompleted;
            _vipWheelSpinsResource.AmountChanged += OnServerResourceChanged;
            _vipPoints.AmountChanged += OnServerResourceChanged;
        }

        // PORTED_RVA: 0x4c835a0
        private long GetSuperVipSpins()
        {
            long vipPoints = _vipPoints.Amount;
            if (vipPoints < _vipWheelOfFortuneViewDescription.LastLevelVipPoints)
            {
                return 0L;
            }
            if (_vipWheelOfFortuneViewDescription.SuperVipSpinCost == 0)
            {
                return 0L;
            }
            return (vipPoints - _vipWheelOfFortuneViewDescription.LastLevelVipPoints) / _vipWheelOfFortuneViewDescription.SuperVipSpinCost;
        }

        // PORTED_RVA: 0x4c83de8
        public void SpinWheel()
        {
            UiLock = true;
            _wheelModel.ServerSpin(_vipWheelOfFortuneContainer.ContentId);
        }

        // PORTED_RVA: 0x4c83e18
        private void OnServerSpinCompleted()
        {
            int? currentSectorId = _wheelModel.CurrentSectorId;
            if (currentSectorId.HasValue)
            {
                _vipWheelOfFortuneContainer.Spin(currentSectorId.Value);
            }
            else
            {
                UiLock = false;
                SpinCompleted?.Invoke();
            }
        }

        // PORTED_RVA: 0x4c83ed0
        private void OnSpinAnimationAnimationComplete()
        {
            UiLock = false;
            int? currentSectorId = _wheelModel.CurrentSectorId;
            if (currentSectorId.HasValue)
            {
                if (_vipWheelOfFortuneViewDescription.FinishSpinRewards.TryGetValue(currentSectorId.Value, out global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward reward))
                {
                    reward.Award(_manager.Player, _manager.Player.Context.Arguments);
                }
                _vipWheelOfFortuneContainer.PlayWin(_wheelModel.CurrentSectorId.Value);
            }
            SpinCompleted?.Invoke();
        }

        // PORTED_RVA: 0x4c840a8
        private void OnServerResourceChanged(global::Framework.Legacy.Ecs.Resource.IResource resource, long oldAmount, long newAmount)
        {
            AttemptsChanged?.Invoke();
        }

        // PORTED_RVA: 0x4c840c4
        private void Detach()
        {
            _vipWheelOfFortuneContainer.SpinAnimationComplete -= OnSpinAnimationAnimationComplete;
            _wheelModel.ServerSpinCompleted -= OnServerSpinCompleted;
            _vipWheelSpinsResource.AmountChanged -= OnServerResourceChanged;
            _vipPoints.AmountChanged -= OnServerResourceChanged;
        }

        // PORTED_RVA: 0x4c842e8
        protected override void OnDeactivate()
        {
            Detach();
        }
    }
}
