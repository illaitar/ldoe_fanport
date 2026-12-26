// PORTED_CLASS: Assets.Core.Game.Battle.Gui.BuilderUI.Tabs.SupplyTabController
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;

namespace Assets.Core.Game.Battle.Gui.BuilderUI.Tabs
{
    public class SupplyTabController : BuilderUiTabControllerBase
    {
        private BuilderModeLocationComponentView _builderModeLocationViewComponent;

        // PORTED_RVA: 0x4cade14
        protected override string SubsectionsType => "supply";

        // PORTED_RVA: 0x4cade54
        protected override void OnInit()
        {
            _builderModeLocationViewComponent = BattleController.LocationModelView.GetLocationViewComponent<BuilderModeLocationComponentView>("builder_mode_component");
        }

        // PORTED_RVA: 0x4caded4
        public override void SetActive(bool state)
        {
            base.SetActive(state);
            SetBuilderMode(state ? BuilderMode.Supply : BuilderMode.None);
        }

        // PORTED_RVA: 0x4cadf4c
        private void OnDisable()
        {
            SetBuilderMode(BuilderMode.None);
        }

        // PORTED_RVA: 0x4cadf04
        private void SetBuilderMode(BuilderMode mode)
        {
            if (mode == BuilderMode.None)
            {
                _builderModeLocationViewComponent.SupplyViewState = SupplyViewState.None;
            }
            _builderModeLocationViewComponent.BuilderMode = mode;
        }

        // PORTED_RVA: 0x4cadf54
        public SupplyTabController()
        {
        }
    }
}
