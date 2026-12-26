// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.RemoveAllTracesFromLocationWithFadeActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class RemoveAllTracesFromLocationWithFadeActionView : LocationActionView<RemoveAllTracesFromLocationWithFade, SimpleLocationActionViewDescription>
    {
        // PORTED_RVA: 0x4645680
        public RemoveAllTracesFromLocationWithFadeActionView(GameManager manager, BattleController battleController, RemoveAllTracesFromLocationWithFade action)
            : base(manager, battleController, action)
        {
            Attach();
        }

        // PORTED_RVA: 0x46456f8
        private void Attach()
        {
            Action.Lerp += OnLerp;
        }

        // PORTED_RVA: 0x4645788
        private void Detach()
        {
            Action.Lerp -= OnLerp;
        }

        // PORTED_RVA: 0x4645818
        private void OnLerp(double lerpCoefficient)
        {
            BattleController.LocationController.RoadsController.LerpTracesTexture((float)lerpCoefficient, Action.Description.TracesChannelMask, true);
        }

        // PORTED_RVA: 0x4645904
        protected override void OnActionComplete(ILocationAction action)
        {
            BattleController.LocationController.RoadsController.EraseAll((ChannelMask)Action.Description.TracesChannelMask);
        }

        // PORTED_RVA: 0x46459dc
        protected override void OnDispose()
        {
            Detach();
        }
    }
}
