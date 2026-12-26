// PORTED_CLASS: Assets.Core.Manager.ModelViews.SpeedLimitButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class SpeedLimitButtonStateController : ButtonStateController<SpeedLimitModelState>
    {
        private readonly IState _currentLimit;
        private readonly SpeedLimitContainer _speedLimitContainer;
        private double _finishFillButtonTs;

        // PORTED_RVA: 0x584d83c
        public SpeedLimitButtonStateController(SpeedLimitModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _currentLimit = locationObject.GetProperty<IStates>("states")["speed_limit"];
            _currentLimit.Changed += OnStateChanged;
            _speedLimitContainer = (SpeedLimitContainer)Container;
            UpdateSpeedLimitView();
        }

        // PORTED_RVA: 0x584db70
        private void UpdateSpeedLimitView()
        {
            if (_currentLimit.Activated)
            {
                _speedLimitContainer.ActivateSpeedLimit();
            }
            else
            {
                _speedLimitContainer.DeactivateSpeedLimit();
            }
        }

        // PORTED_RVA: 0x584dc40
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x584dcec
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x584dd78
        protected override void OnUpdate()
        {
            double progress = (_finishFillButtonTs - Context.Player.TimeNow) / _speedLimitContainer.FillButtonTime;
            if (progress <= 0.0)
            {
                Container.Cooldown.fillAmount = 1f;
            }
            else if (SystemRequirementHelper.IsLongScreen())
            {
                Container.Cooldown.fillAmount = 1f - (float)progress;
            }
            else
            {
                Container.Cooldown.fillAmount = 0.25f - (float)progress * 0.25f;
            }
        }

        // PORTED_RVA: 0x584de58
        private void OnStateChanged(IState state)
        {
            UpdateSpeedLimitView();
            if (Context.Player.TimeNow < _finishFillButtonTs)
            {
                return;
            }

            _finishFillButtonTs = Context.Player.TimeNow + _speedLimitContainer.FillButtonTime;
        }

        // PORTED_RVA: 0x584decc
        protected override void OnDispose()
        {
            _currentLimit.Changed -= OnStateChanged;
        }
    }
}
