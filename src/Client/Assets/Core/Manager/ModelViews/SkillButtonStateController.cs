// PORTED_CLASS: Assets.Core.Manager.ModelViews.SkillButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Manager.ModelViews
{
    public class SkillButtonStateController : ButtonStateController<ButtonModelState>
    {
        // PORTED_RVA: 0x584a3d0
        public SkillButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x584a458
        protected override void OnPush()
        {
        }

        // PORTED_RVA: 0x584a45c
        protected override void OnUp()
        {
        }

        // PORTED_RVA: 0x584a460
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x584a464
        protected override void OnDispose()
        {
        }
    }
}
