// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ImpactExpandingAreaLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character.ExtensionCharacterControllers.Containers;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class ImpactExpandingAreaLocationActionView : LocationActionView<ImpactExpandingAreaLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly ScalableDecalContainer _container;

        // PORTED_RVA: 0x4611a64
        public ImpactExpandingAreaLocationActionView(GameManager manager, BattleController battleController, ImpactExpandingAreaLocationAction action)
            : base(manager, battleController, action)
        {
            _container = battleController.Characters[action.Character].gameObject.GetComponentInChildren<ScalableDecalContainer>();
        }

        // PORTED_RVA: 0x4611be4
        protected override void OnInit()
        {
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x4611c88
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
        }

        // PORTED_RVA: 0x4611d2c
        private void OnUpdate(double deltaTime)
        {
            if (_container != null)
            {
                _container.SetRadius(Action.CurrentRadius);
            }
        }

        // PORTED_RVA: 0x4611dbc
        protected override void OnActionComplete(ILocationAction action)
        {
        }
    }
}
