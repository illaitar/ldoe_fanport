// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.LocationActionView`2
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public abstract class LocationActionView<T, TViewDescription> : ILocationActionView
        where T : ILocationAction
        where TViewDescription : LocationActionViewDescriptionBase
    {
        protected readonly GameManager Manager;
        protected readonly BattleController BattleController;
        protected readonly T Action;

        public TViewDescription ViewDescription
        {
            // PORTED_RVA: 0x7456ac0
            get;
        }

        // PORTED_RVA: 0x7456ac8
        protected LocationActionView(GameManager manager, BattleController battleController, T action)
        {
            Manager = manager;
            BattleController = battleController;
            Action = action;
            ViewDescription = Manager.References.LocationActionsView.Get<TViewDescription>(Action.GetDescription().Id);
        }

        protected abstract void OnActionComplete(ILocationAction action);

        // PORTED_RVA: 0x7456c18
        public void Init()
        {
            OnInit();
            Action.OnComplete += OnActionComplete;
        }

        // PORTED_RVA: 0x7456d04
        protected virtual void OnInit()
        {
        }

        // PORTED_RVA: 0x7456d08
        public void Dispose()
        {
            Action.OnComplete -= OnActionComplete;
            OnDispose();
        }

        // PORTED_RVA: 0x7456df4
        protected virtual void OnDispose()
        {
        }
    }
}
