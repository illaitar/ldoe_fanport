// PORTED_CLASS: Assets.Core.Game.Battle.Builder.FueledBuildingUiHudController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class FueledBuildingUiHudController : global::Assets.Core.Game.Battle.Builder.BuildingUiHudController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Builder.FueledBuildingUiHudContainer _container;
        private global::Assets.Core.Manager.ModelViews.BuilderModeModelView _modelView;

        // PORTED_RVA: 0x4c37a60
        protected override void OnInit()
        {
            _modelView = _manager.ModelView.BuilderModeModelView;
            UpdateView();
            ChangeDisplayState();
        }

        // PORTED_RVA: 0x4c37adc
        protected override void Attach()
        {
            _currentBuilding.ConsumptionsChanged += OnConsumptionsChanged;
            _battleController.BuilderController.BuilderModeChange += ChangeDisplayState;
            _battleController.BuilderController.BuilderCategoryChanged += OnBuilderCategoryChanged;
        }

        // PORTED_RVA: 0x4c37c84
        private void OnConsumptionsChanged(global::Assets.Core.Models.Builder.Building.IBuilding obj)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c37aa8
        private void ChangeDisplayState()
        {
            _container.SetHudObjectActive(_modelView.IsBuilderMode);
        }

        // PORTED_RVA: 0x4c37c94
        private void OnBuilderCategoryChanged()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c37ca4
        public override void UpdateView()
        {
            _container.DisableFuelDemand();
            if (!IsWaterTabOpened() && global::Assets.Core.Extensions.BuildingExtensions.IsProducer(_currentBuilding) && _currentBuilding is global::Assets.Core.Models.Builder.Building.ShredderBuilding shredderBuilding && !shredderBuilding.Workbench.Working)
            {
                _container.EnableFuelDemand();
            }
        }

        // PORTED_RVA: 0x4c37d8c
        private bool IsWaterTabOpened()
        {
            if (!_manager.ModelView.BuilderModeModelView.IsBuilderMode)
            {
                return false;
            }

            var selectedTab = _battleController.BattleUiController.Container.BuilderUiController.SelectedTab?.Item;
            if (selectedTab != null && selectedTab.TryGetSelectedSubsectionDescription(out var subsectionDescription))
            {
                return selectedTab.Description.HasSupply(global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SupplyMarkType.Water, subsectionDescription.Id);
            }

            return false;
        }

        // PORTED_RVA: 0x4c37f80
        protected override void Detach()
        {
            _currentBuilding.ConsumptionsChanged -= OnConsumptionsChanged;
            _battleController.BuilderController.BuilderModeChange -= ChangeDisplayState;
            _battleController.BuilderController.BuilderCategoryChanged -= OnBuilderCategoryChanged;
        }

        // PORTED_RVA: 0x4c38128
        public FueledBuildingUiHudController()
        {
        }
    }
}
