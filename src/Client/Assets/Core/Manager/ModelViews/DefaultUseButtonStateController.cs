// PORTED_CLASS: Assets.Core.Manager.ModelViews.DefaultUseButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class DefaultUseButtonStateController : UseButtonStateControllerBase<UseDefaultButtonModelState>
    {
        // PORTED_RVA: 0x5839b6c
        public DefaultUseButtonStateController(UseDefaultButtonModelState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x5839bf4
        protected override Sprite GetIcon(ILocationObject locationObject)
        {
            return base.GetIcon(locationObject);
        }
    }
}
