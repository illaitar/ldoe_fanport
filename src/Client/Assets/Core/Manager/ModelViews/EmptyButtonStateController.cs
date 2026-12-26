// PORTED_CLASS: Assets.Core.Manager.ModelViews.EmptyButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Manager.ModelViews
{
    public class EmptyButtonStateController : ButtonStateController<ButtonModelState>
    {
        // PORTED_RVA: 0x583ec38
        public EmptyButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x583ecc0
        protected override void OnInit()
        {
            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x583ed10
        protected override void OnPush()
        {
        }

        // PORTED_RVA: 0x583ed14
        protected override void OnUp()
        {
        }

        // PORTED_RVA: 0x583ed18
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x583ed1c
        protected override void OnDispose()
        {
        }
    }
}
