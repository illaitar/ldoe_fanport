// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.TransportDriverLeaveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class TransportDriverLeaveLocationActionView : LocationActionView<TransportDriverLeaveLocationAction, SimpleLocationActionViewDescription>
    {
        private CharacterController _leavingCharacterController;

        // PORTED_RVA: 0x46590e4
        public TransportDriverLeaveLocationActionView(GameManager manager, BattleController battleController, TransportDriverLeaveLocationAction action)
            : base(manager, battleController, action)
        {
            _leavingCharacterController = BattleController.Characters[Action.LeavingCharacter];
        }

        // PORTED_RVA: 0x4659200
        protected override void OnActionComplete(ILocationAction action)
        {
            _leavingCharacterController.DropCharacterFromLocation();
        }
    }
}
