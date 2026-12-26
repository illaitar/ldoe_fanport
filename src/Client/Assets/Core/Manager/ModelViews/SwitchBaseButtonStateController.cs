// PORTED_CLASS: Assets.Core.Manager.ModelViews.SwitchBaseButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class SwitchBaseButtonStateController : ButtonStateController<ButtonModelState>
    {
        // PORTED_RVA: 0x584eb80
        public SwitchBaseButtonStateController(ButtonModelState state, PushButtonContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x584ec08
        protected override void OnPush()
        {
            Container.RootTransform.localScale = Vector3.one * 0.9f;
        }

        // PORTED_RVA: 0x584ecb4
        protected override void OnUp()
        {
            Container.RootTransform.localScale = Vector3.one;
        }

        // PORTED_RVA: 0x584ed40
        protected override void OnUpdate()
        {
        }

        // PORTED_RVA: 0x584ed44
        protected override void OnDispose()
        {
        }
    }
}
