// PORTED_CLASS: Assets.Core.Manager.ModelViews.SecondQuickUseDpadButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.State;
using Assets.Core.Models.States;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class SecondQuickUseDpadButtonStateController : QuickUseDpadButtonStateControllerBase
    {
        private readonly IState _usingQuickDpadState;

        // PORTED_RVA: 0x5848bf4
        public SecondQuickUseDpadButtonStateController(QuickUseDpadButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
            _usingQuickDpadState = context.Player.Character.GetProperty<IStates>("states")["using_quick_dpad"];
        }

        // PORTED_RVA: 0x5848d4c
        protected override void OnPush()
        {
            if (!CheckPush())
            {
                return;
            }

            _quickButtonContainer.SetDpadControllerVisibility(true);
            base.OnPush();
        }

        // PORTED_RVA: 0x5848d94
        protected override bool CheckPush()
        {
            return base.CheckPush() && !_usingQuickDpadState.Activated;
        }
    }
}
