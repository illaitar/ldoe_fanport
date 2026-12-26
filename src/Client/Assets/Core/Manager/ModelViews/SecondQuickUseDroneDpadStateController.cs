// PORTED_CLASS: Assets.Core.Manager.ModelViews.SecondQuickUseDroneDpadStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class SecondQuickUseDroneDpadStateController : QuickUseDroneDpadButtonStateControllerBase
    {
        private readonly IState _usingQuickDpadState;

        // PORTED_RVA: 0x5848e58
        public SecondQuickUseDroneDpadStateController(QuickUseDroneActiveButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _usingQuickDpadState = context.Player.Character.States["using_quick_dpad"];
        }

        // PORTED_RVA: 0x5848f7c
        protected override void OnPush()
        {
            if (!CheckPush())
            {
                return;
            }

            _quickButtonContainer.SetDpadControllerVisibility(true);
            base.OnPush();
        }

        // PORTED_RVA: 0x5848fc4
        protected override bool CheckPush()
        {
            return base.CheckPush() && !_usingQuickDpadState.Activated;
        }
    }
}
