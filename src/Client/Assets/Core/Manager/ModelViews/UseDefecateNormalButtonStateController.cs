// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseDefecateNormalButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class UseDefecateNormalButtonStateController : UseButtonStateControllerBase<UseDefecateNormalButtonModelState>
    {
        // PORTED_RVA: 0x5855cdc
        public UseDefecateNormalButtonStateController(UseDefecateNormalButtonModelState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x5855d64
        protected override Sprite GetIcon(ILocationObject locationObject)
        {
            if (locationObject == null)
            {
                return _battleController.Manager.LoadManager.GetSprite(State.Icon);
            }
            return base.GetIcon(locationObject);
        }

        // PORTED_RVA: 0x5855dfc
        protected override bool GetAvailable(ILocationObject newitem)
        {
            return true;
        }
    }
}
