// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterSneakLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    internal class CharacterSneakLocationActionView : LocationActionView<CharacterSneakLocationAction, CharacterSneakLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f5340
        public CharacterSneakLocationActionView(GameManager manager, BattleController battleController, CharacterSneakLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45f53b0
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x45f53b4
        protected override void OnDispose()
        {
        }
    }
}
