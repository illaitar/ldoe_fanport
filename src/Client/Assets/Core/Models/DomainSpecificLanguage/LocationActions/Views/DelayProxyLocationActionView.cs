// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DelayProxyLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DelayProxyLocationActionView : LocationActionView<DelayProxyLocationAction, ProcessLocationActionViewDescription>
    {
        private CharacterController _characterController;

        // PORTED_RVA: 0x45ff0bc
        public DelayProxyLocationActionView(GameManager manager, BattleController battleController, DelayProxyLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.Character];
        }

        // PORTED_RVA: 0x45ff1d8
        protected override void OnActionComplete(ILocationAction action)
        {
            _characterController.CharacterContainer.AnimatorController.StopActionStance();
        }
    }
}
