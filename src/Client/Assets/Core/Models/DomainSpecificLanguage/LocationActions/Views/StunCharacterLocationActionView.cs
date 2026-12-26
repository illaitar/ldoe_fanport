// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.StunCharacterLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class StunCharacterLocationActionView : LocationActionView<StunCharacterLocationAction, StunCharacterLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4653a84
        public StunCharacterLocationActionView(GameManager manager, BattleController battleController, StunCharacterLocationAction action) : base(manager, battleController, action)
        {
            if (ViewDescription.RunAnimation)
            {
                action.Target.CallAnimation(ViewDescription.Animation, ViewDescription.AnimationIndex, ViewDescription.Sound, ViewDescription.Fx);
            }
        }

        // PORTED_RVA: 0x4653b50
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
