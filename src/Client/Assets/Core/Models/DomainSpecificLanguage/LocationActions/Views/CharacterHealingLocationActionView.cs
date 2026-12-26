// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterHealingLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterHealingLocationActionView : LocationActionView<CharacterHealingLocationAction, CharacterHealingLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f4aec
        public CharacterHealingLocationActionView(GameManager manager, BattleController battleController, CharacterHealingLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45f4b5c
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x45f4b60
        protected override void OnDispose()
        {
        }
    }
}
