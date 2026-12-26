// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.BattlerTimerController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Resources;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class BattlerTimerController : BaseCoreController
    {
        private enum AnimationState
        {
            Normal = 0,
            Critical = 1,
        }

        private readonly BattlerTimerContainer _container;
        private readonly MercenariesMainUiTimerDescription _description;
        private readonly GameManager _manager;
        private const string _battlerNormalClip = "BattlerTimerNormal";
        private const string _battlerCriticalClip = "BattlerTimerCritical";
        private AnimationState _currentAnimationState;

        // PORTED_RVA: 0x4cf6ccc
        public BattlerTimerController(BattlerTimerContainer container, GameManager manager, MercenariesMainUiTimerDescription description)
        {
            _container = container;
            _manager = manager;
            _description = description;
            _currentAnimationState = AnimationState.Normal;
        }

        // PORTED_RVA: 0x4cf6d30
        protected override void OnActivate()
        {
            _container.Animation.PlayFromStart(_battlerNormalClip);
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
        }

        // PORTED_RVA: 0x4cf6df4
        private void OnSecondRateTick()
        {
            double leftTime = CalculateTimeLeft();
            _container.TimeText.SetText(TextHelper.ParsTimeDigitsDaysInHours(leftTime));
            if (leftTime > 0.0)
            {
                AnimationState nextState = GetUpdatedAnimationState();
                PlayStateAnimation(_currentAnimationState, nextState);
                _currentAnimationState = nextState;
            }
        }

        // PORTED_RVA: 0x4cf6eac
        private double CalculateTimeLeft()
        {
            if (!_manager.LocationsManager.Current.Resources.TryGetValue(_description.ResourceId, out IResource resource))
            {
                return 0.0;
            }

            return MathHelper.Clamp(resource.GetAmount() - _manager.TsNow.Now, 0.0, double.MaxValue);
        }

        // PORTED_RVA: 0x4cf70ac
        private AnimationState GetUpdatedAnimationState()
        {
            return _description.CriticalAnimationRequirement.Check(_manager.LocationsManager.Current, _manager.GetNewArgs())
                ? AnimationState.Critical
                : AnimationState.Normal;
        }

        // PORTED_RVA: 0x4cf7184
        private void PlayStateAnimation(AnimationState currentState, AnimationState newState)
        {
            if (newState == AnimationState.Critical)
            {
                _container.Animation.PlayFromStart(_battlerCriticalClip);
            }
            else if (currentState == AnimationState.Critical && newState == AnimationState.Normal)
            {
                _container.Animation.PlayFromStart(_battlerNormalClip);
            }
        }

        // PORTED_RVA: 0x4cf7230
        protected override void OnDeactivate()
        {
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
        }
    }
}
