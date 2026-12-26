// PORTED_CLASS: Assets.Core.Manager.ModelViews.DropDragBoxButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class DropDragBoxButtonStateController : UseButtonStateControllerBase<DropDragBoxButtonState>
    {
        // PORTED_RVA: 0x583ea10
        public DropDragBoxButtonStateController(DropDragBoxButtonState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x583ea98
        protected override bool SetAvailable(ILocationObject newitem, bool immediate)
        {
            UpdateAnimatorState();
            return true;
        }

        // PORTED_RVA: 0x583eab8
        protected override Sprite GetIcon(ILocationObject locationObject)
        {
            if (locationObject != null && locationObject.LocationObjectId == "bunker_lift")
            {
                return _useContainer.DefaultSprite;
            }

            return _useContainer.DropSprite;
        }

        // PORTED_RVA: 0x583eba0
        protected override void UpdateAnimatorState()
        {
            SetAnimatorState(_showTrigger);
        }
    }
}
