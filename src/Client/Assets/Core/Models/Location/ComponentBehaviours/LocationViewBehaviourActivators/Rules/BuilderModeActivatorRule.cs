// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules.BuilderModeActivatorRule
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Gui.BuilderUI.Tabs;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviourActivators.Rules
{
    public class BuilderModeActivatorRule : LocationBehaviourRule
    {
        private readonly BuilderModeLocationComponentView _builderModeComponent;
        private readonly SupplyViewState _supplyViewState;

        // PORTED_RVA: 0x5d27f80
        public BuilderModeActivatorRule(BattleController battleController, string viewStateId)
            : base(battleController)
        {
            _builderModeComponent = battleController.LocationModelView.GetLocationViewComponent<BuilderModeLocationComponentView>("builder_mode_component");
            _supplyViewState = viewStateId.GetSupplyViewState();
        }

        // PORTED_RVA: 0x5d2bdb0
        protected override void OnAttach()
        {
            BattleController.BuilderController.BuilderModeChange += CallChanged;
            _builderModeComponent.Changed += CallChanged;
            _builderModeComponent.SupplyModeChanged += OnViewStateChanged;
        }

        // PORTED_RVA: 0x5d2bf98
        private void OnViewStateChanged(SupplyViewState obj)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5d2bfd8
        protected override void OnDetach()
        {
            BattleController.BuilderController.BuilderModeChange -= CallChanged;
            _builderModeComponent.Changed -= CallChanged;
            _builderModeComponent.SupplyModeChanged -= OnViewStateChanged;
        }

        // PORTED_RVA: 0x5d2c1c0
        public override bool Check()
        {
            return BattleController.BuilderController.BuilderMode && _builderModeComponent.SupplyViewState == _supplyViewState;
        }
    }
}
