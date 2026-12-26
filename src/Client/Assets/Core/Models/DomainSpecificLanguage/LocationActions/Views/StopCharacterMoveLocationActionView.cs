// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.StopCharacterMoveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class StopCharacterMoveLocationActionView : LocationActionView<StopCharacterMoveLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _character;

        // PORTED_RVA: 0x4653950
        public StopCharacterMoveLocationActionView(GameManager manager, BattleController battleController, StopCharacterMoveLocationAction action) : base(manager, battleController, action)
        {
            _character = battleController.Characters[action.Character];
        }

        // PORTED_RVA: 0x4653a6c
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.UpdateSpeed();
        }
    }
}
