// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.UseLyingObjectLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class UseLyingObjectLocationActionView : LocationActionView<UseLyingObjectLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _character;

        // PORTED_RVA: 0x4660e38
        public UseLyingObjectLocationActionView(GameManager manager, BattleController battleController, UseLyingObjectLocationAction action)
            : base(manager, battleController, action)
        {
            _character = BattleController.Characters[Action.Character];
            _character.CharacterContainer.AnimatorController.GatherHands();
        }

        // PORTED_RVA: 0x4660f7c
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.CharacterContainer.AnimatorController.StopActionStance();
        }
    }
}
