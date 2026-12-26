// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.OpenDialogLocationActionView`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public abstract class OpenDialogLocationActionView<T, TViewDescription> : LocationActionView<T, TViewDescription>
        where T : ILocationAction
        where TViewDescription : LocationActionViewDescriptionBase
    {
        // PORTED_RVA: 0x76d4468
        protected OpenDialogLocationActionView(GameManager manager, BattleController battleController, T action)
            : base(manager, battleController, action)
        {
        }

        // PORTED_RVA: 0x76d4478
        protected override void OnActionComplete(ILocationAction action)
        {
            OpenDialog();
        }

        protected abstract void OpenDialog();
    }
}
