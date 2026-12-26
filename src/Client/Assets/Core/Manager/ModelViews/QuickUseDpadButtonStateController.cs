// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDpadButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickUseDpadButtonStateController : QuickUseDpadButtonStateControllerBase
    {
        private readonly IState _usingSecondQuickDpadState;

        // PORTED_RVA: 0x5844cd0
        public QuickUseDpadButtonStateController(QuickUseDpadButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _usingSecondQuickDpadState = context.Player.Character.GetProperty<IStates>("states")["using_second_quick_dpad"];
        }

        // PORTED_RVA: 0x58450b4
        protected override void OnPush()
        {
            if (!CheckPush())
            {
                return;
            }

            _quickButtonContainer.SetDpadControllerVisibility(true);
            base.OnPush();
        }

        // PORTED_RVA: 0x5845144
        protected override bool CheckPush()
        {
            return base.CheckPush() && !_usingSecondQuickDpadState.Activated;
        }
    }
}
