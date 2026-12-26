// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterSpeedUpLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterSpeedUpLocationActionView : LocationActionView<CharacterSpeedUpLocationAction, CharacterSpeedUpLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f53b8
        public CharacterSpeedUpLocationActionView(GameManager manager, BattleController battleController, CharacterSpeedUpLocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45f5428
        protected override void OnActionComplete(ILocationAction action)
        {
        }

        // PORTED_RVA: 0x45f542c
        protected override void OnDispose()
        {
        }
    }
}
