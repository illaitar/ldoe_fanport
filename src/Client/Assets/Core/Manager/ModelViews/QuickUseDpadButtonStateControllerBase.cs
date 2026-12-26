// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDpadButtonStateControllerBase
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Game.Battle.Gui.MainUI.Dpad;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public abstract class QuickUseDpadButtonStateControllerBase : QuickUseDefaultButtonStateController
    {
        protected readonly QuickButtonContainer _quickButtonContainer;
        private readonly DpadCancellationListener _dpadCancellationListener;
        private readonly IState _defaultState;

        // PORTED_RVA: 0x5844e28
        protected QuickUseDpadButtonStateControllerBase(QuickUseDpadButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _quickButtonContainer = (QuickButtonContainer)container;
            _dpadCancellationListener = new DpadCancellationListener(battleController);
            _dpadCancellationListener.Activate();
            _dpadCancellationListener.Cancelled += () => _quickButtonContainer.SetDpadControllerVisibility(false);
            _defaultState = context.Player.Character.GetProperty<IStates>("states")["default"];
        }

        // PORTED_RVA: 0x58452ac
        protected override void OnUp()
        {
            _quickButtonContainer.SetDpadControllerVisibility(false);
            base.OnUp();
        }

        // PORTED_RVA: 0x58450fc
        protected override void OnPush()
        {
            if (!CheckPush())
            {
                return;
            }

            _quickButtonContainer.SetDpadControllerVisibility(true);
            base.OnPush();
        }

        // PORTED_RVA: 0x5845208
        protected virtual bool CheckPush()
        {
            return _defaultState.Activated;
        }

        // PORTED_RVA: 0x58452d8
        protected override void OnDispose()
        {
            _dpadCancellationListener.Deactivate();
            base.OnDispose();
        }
    }
}
