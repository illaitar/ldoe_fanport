// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.VignetteLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class VignetteLocationActionView : LocationActionView<DelayLocationAction<DelayLocationActionDescription>, VignetteLocationActionViewDescription>
    {
#pragma warning disable 0169
        private CharacterController _characterController;
#pragma warning restore 0169

        // PORTED_RVA: 0x46636a0
        public VignetteLocationActionView(GameManager manager, BattleController battleController, DelayLocationAction<DelayLocationActionDescription> action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x4663710
        protected override void OnActionComplete(ILocationAction action)
        {
            if (!ViewDescription.Invert)
            {
                BattleController.BattleUiController.Vignette.Play(ViewDescription.Duration);
            }
            else
            {
                BattleController.BattleUiController.Vignette.PlayInvert(ViewDescription.Duration);
            }
        }
    }
}
