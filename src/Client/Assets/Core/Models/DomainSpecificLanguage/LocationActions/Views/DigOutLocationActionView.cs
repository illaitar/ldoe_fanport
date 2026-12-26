// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DigOutLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DigOutLocationActionView : UnlockLootObjectLocationActionView
    {
        // PORTED_RVA: 0x4600548
        public DigOutLocationActionView(GameManager manager, BattleController battleController, UnlockLootObjectLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4600550
        protected override void PlayAnimation()
        {
            Character.CharacterContainer.AnimatorController.DigOut();
        }
    }
}
