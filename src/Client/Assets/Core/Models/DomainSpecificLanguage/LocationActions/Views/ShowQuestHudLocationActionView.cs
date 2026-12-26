// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ShowQuestHudLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any.HpHud;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ShowQuestHudLocationActionView : LocationActionView<ShowQuestHudLocationAction, ShowQuestHudLocationActionViewDescription>
    {
        private readonly CharacterController _character;

        // PORTED_RVA: 0x464959c
        public ShowQuestHudLocationActionView(GameManager manager, BattleController battleController, ShowQuestHudLocationAction action) : base(manager, battleController, action)
        {
            _character = battleController.Characters[action.Character];
        }

        // PORTED_RVA: 0x46496b8
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.ShowQuestHud(ViewDescription.Message, ViewDescription.Sprite);
        }
    }
}
