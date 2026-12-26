// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseBuilderButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class UseBuilderButtonStateController : ButtonStateController<ButtonModelState>
    {
        // PORTED_RVA: 0x58551ec
        public UseBuilderButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x5855274
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x5855320
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x58553ac
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x58553b0
        protected override void OnDispose()
        {
        }
    }
}
