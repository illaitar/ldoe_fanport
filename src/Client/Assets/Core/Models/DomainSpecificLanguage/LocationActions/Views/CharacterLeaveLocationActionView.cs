// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterLeaveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterLeaveLocationActionView : LocationActionView<CharacterLeaveLocationAction, CharacterLeaveLocationActionViewDescription>
    {
        private readonly CharacterController _leavingCharacterController;

        // PORTED_RVA: 0x45f4b64
        public CharacterLeaveLocationActionView(GameManager manager, BattleController battleController, CharacterLeaveLocationAction action)
            : base(manager, battleController, action)
        {
            _leavingCharacterController = battleController.Characters[action.LeavingCharacter];
        }

        // PORTED_RVA: 0x45f4c8c
        protected override void OnActionComplete(ILocationAction action)
        {
            _leavingCharacterController.Dispose();
        }
    }
}
