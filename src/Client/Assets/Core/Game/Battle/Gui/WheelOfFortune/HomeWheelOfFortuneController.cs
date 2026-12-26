// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.HomeWheelOfFortuneController
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public sealed class HomeWheelOfFortuneController : global::Assets.Core.Any.BaseCoreController, global::Assets.Core.Game.Battle.Gui.WheelOfFortune.IWheelOfFortuneController, global::Common.ReactCore.IController
    {
        public enum ViewState
        {
            SpinOff = 0,
            SpinOn = 1,
        }

        private readonly global::Assets.Core.Models.Users.Player _player;
        private readonly global::Assets.Core.Manager.SoundManager _soundManager;
        private readonly global::Assets.Core.Game.Battle.Gui.WheelOfFortune.HomeWheelOfFortuneViewDescription _description;
        private readonly global::Assets.Core.Game.Battle.Builder.WorkbenchAnimatedStructureContainer _container;
        private readonly global::UnityEngine.Animator _animator;
        private readonly global::Assets.Core.Models.Randoms.IRandomModel _randomModel;
        private readonly global::Assets.Core.Models.Resources.IResource _spinAttemptsResource;
        private readonly global::Models.Model.GlobalTimers.IGlobalTimer _globalTimer;
        private readonly int _startIdParameterKey = global::UnityEngine.Animator.StringToHash("Start");
        private readonly int _sectorIdParameterKey = global::UnityEngine.Animator.StringToHash("End");
        private global::Assets.Core.Any.SimpleCancellationToken _spinAnimationCancellationToken;

        // PORTED_RVA: 0x4c815ec
        // PORTED_RVA: 0x4c81688
        public event global::System.Action SpinCompleted;

        // PORTED_RVA: 0x4c81724
        // PORTED_RVA: 0x4c817c0
        public event global::System.Action AttemptsChanged;

        // PORTED_RVA: 0x4c8185c
        // PORTED_RVA: 0x4c81864
        public bool UiLock { get; private set; }

        public global::System.TimeSpan RemainingTimeToUpdateAttempts
        {
            // PORTED_RVA: 0x4c8186c
            get => _globalTimer.GetActivityInfo().Item2;
        }

        public bool IsHasAttempts
        {
            // PORTED_RVA: 0x4c81918
            get => AttemptsCount > 0;
        }

        public int AttemptsCount
        {
            // PORTED_RVA: 0x4c81930
            get => (int)_spinAttemptsResource.GetAmount();
        }

        // PORTED_RVA: 0x4c819f0
        public HomeWheelOfFortuneController(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.Gui.WheelOfFortune.HomeWheelOfFortuneViewDescription description, global::Assets.Core.Game.Battle.Builder.WorkbenchAnimatedStructureContainer container)
        {
            _player = manager.Player;
            _soundManager = manager.SoundManager;
            _description = description;
            _container = container;
            _animator = container.WorkAnimator;
            _randomModel = _player.RandomModels[description.RandomId];
            _spinAttemptsResource = _player.Resources[description.SpinAttemptsResourceId];
            _globalTimer = _player.Context.GlobalTimersModelView.GlobalTimers[description.GlobalTimerId];
        }

        // PORTED_RVA: 0x4c81c80
        protected override void OnActivate()
        {
            Attach();
        }

        // PORTED_RVA: 0x4c81c84
        private void Attach()
        {
            _spinAttemptsResource.AmountChanged += OnSpinAttemptsResourceChanged;
        }

        // PORTED_RVA: 0x4c81d74
        private void OnSpinAttemptsResourceChanged(global::Assets.Core.Models.Resources.IResource resource, double oldValue, double newValue)
        {
            AttemptsChanged?.Invoke();
        }

        // PORTED_RVA: 0x4c81d90
        // PORTED_RVA: 0x4c82060
        public async void SpinWheel()
        {
            global::System.ValueTuple<global::System.Collections.Generic.Dictionary<int, int>, int> weights =
                _description.VariantsDescription.GetVariantsWeights(_player, _player.Context.Arguments);
            float targetWeight = _randomModel.FromRange(global::UnityEngine.Mathf.Epsilon, weights.Item2, true);
            int sectorId = global::Assets.Core.Game.Battle.Gui.SlotMachine.SlotsMachineVariantsDescription.GetVariantIdByTarget(targetWeight, weights.Item1);
            _player.References.Rewards[_description.VariantsDescription.Variants[sectorId].RewardId].Reward.Award(_player, _player.Context.Arguments);
            _spinAttemptsResource.AddAmount(-1.0);
            _spinAttemptsResource.AcceptAddedAmount();
            _soundManager.PlaySound(_description.StartSpinSoundId);
            _animator.SetInteger(_sectorIdParameterKey, sectorId);
            _animator.SetTrigger(_startIdParameterKey);
            UiLock = true;
            _spinAnimationCancellationToken?.Cancel();
            _spinAnimationCancellationToken = new global::Assets.Core.Any.SimpleCancellationToken();
            await WaitSpinAnimationAsync(sectorId, _spinAnimationCancellationToken);
            SetSpinActive(_spinAttemptsResource.GetAmount() > 0.0);
            UiLock = false;
            if (!_spinAnimationCancellationToken.IsCancelled)
            {
                if (_description.FinishSpinRewards.TryGetValue(sectorId, out global::Assets.Core.Models.DomainSpecificLanguage.Reward.IReward finishReward))
                {
                    finishReward.Award(_player, _player.Context.Arguments);
                }
                SpinCompleted?.Invoke();
            }
        }

        // PORTED_RVA: 0x4c81e34
        // PORTED_RVA: 0x4c82a24
        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> WaitSpinAnimationAsync(int sectorId, global::Assets.Core.Any.SimpleCancellationToken cancellationToken)
        {
            string endStateName = string.Format("Fortune_Wheel_8_End_{0}", sectorId + 1);
            bool started = false;
            bool ended = false;
            while (!started || !ended)
            {
                await global::System.Threading.Tasks.Task.Yield();
                if (cancellationToken.IsCancelled)
                {
                    break;
                }
                _container.SetViewState(1);
                global::UnityEngine.AnimatorStateInfo stateInfo = _animator.GetCurrentAnimatorStateInfo(0);
                started |= stateInfo.IsName("Fortune_Wheel_8_Start");
                if (started)
                {
                    ended |= stateInfo.IsName(endStateName) && stateInfo.normalizedTime >= 1f;
                }
            }
            return global::Models.Unit.Unit.unit;
        }

        // PORTED_RVA: 0x4c81f28
        private void SetSpinActive(bool active)
        {
            _container.SetViewState(active ? 1 : 0);
        }

        // PORTED_RVA: 0x4c81f44
        private void Detach()
        {
            _spinAttemptsResource.AmountChanged -= OnSpinAttemptsResourceChanged;
        }

        // PORTED_RVA: 0x4c82038
        protected override void OnDeactivate()
        {
            Detach();
            _spinAnimationCancellationToken?.Cancel();
        }
    }
}
