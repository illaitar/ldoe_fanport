// PORTED_CLASS: Assets.Core.Manager.ModelViews.QuickUseDroneDpadButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class QuickUseDroneDpadButtonStateController : QuickUseDroneDpadButtonStateControllerBase
    {
        private readonly IState _usingSecondQuickDpadState;

        // PORTED_RVA: 0x5846404
        public QuickUseDroneDpadButtonStateController(QuickUseDroneActiveButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _usingSecondQuickDpadState = context.Player.Character.States["using_second_quick_dpad"];
        }

        // PORTED_RVA: 0x5846798
        protected override void OnPush()
        {
            if (!CheckPush())
            {
                return;
            }

            _quickButtonContainer.SetDpadControllerVisibility(true);
            base.OnPush();
        }

        // PORTED_RVA: 0x5846828
        protected override bool CheckPush()
        {
            return base.CheckPush() && !_usingSecondQuickDpadState.Activated;
        }
    }
}
