// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CameraShakeLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CameraShakeLocationActionView : LocationActionView<ILocationAction, CameraShakeLocationActionViewDescription>
    {
        // PORTED_RVA: 0x45f2770
        public CameraShakeLocationActionView(GameManager manager, BattleController battleController, ILocationAction action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x45f27e0
        protected override void OnActionComplete(ILocationAction action)
        {
            Manager.ModelView.CameraModelView.Shake(new CameraModelView.ShakeParams(ViewDescription.Power, ViewDescription.Amplitude, ViewDescription.Frequency, ViewDescription.Duration));
        }
    }
}
