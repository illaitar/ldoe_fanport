// PORTED_CLASS: Assets.Core.Manager.ModelViews.UseDefecateCriticalButtonStateController
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.MainUI.Buttons;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Manager.ModelViews
{
    public class UseDefecateCriticalButtonStateController : UseButtonStateControllerBase<UseDefecateCriticalButtonModelState>
    {
        private readonly int _showRedTrigger = Animator.StringToHash("ShowRed");

        // PORTED_RVA: 0x585575c
        public UseDefecateCriticalButtonStateController(UseDefecateCriticalButtonModelState state, UseContainer container, BattleContext context, ILocationObject locationObject, BattleController battleController)
            : base(state, container, context, locationObject, battleController)
        {
        }

        // PORTED_RVA: 0x585580c
        protected override bool SetAvailable(ILocationObject newitem, bool immediate)
        {
            UpdateAnimatorState();
            return true;
        }

        // PORTED_RVA: 0x585582c
        protected override Sprite GetIcon(ILocationObject locationObject)
        {
            return _battleController.Manager.LoadManager.GetSprite(State.Icon);
        }

        // PORTED_RVA: 0x5855890
        protected override void UpdateAnimatorState()
        {
            SetAnimatorState(_showRedTrigger);
        }
    }
}
