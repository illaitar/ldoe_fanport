// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.DropDragBoxLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class DropDragBoxLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, SimpleLocationActionViewDescription>
    {
        private CharacterController _character;

        // PORTED_RVA: 0x4603cf0
        public DropDragBoxLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
            _character = BattleController.Characters[Action.Character];
        }

        // PORTED_RVA: 0x4603e18
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.DragBoxDrop();
        }
    }
}
