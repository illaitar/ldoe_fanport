// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class UseButtonStateController : UseButtonStateControllerBase<ButtonModelState>
    {
        // PORTED_RVA: 0x58553b4
        public UseButtonStateController(ButtonModelState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }
    }
}
