// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ProducerBuildingUiHudController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ProducerBuildingUiHudController : global::Assets.Core.Game.Battle.Builder.BuildingUiHudController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Builder.ProducerBuildingUiHudContainer _container;
        private global::Assets.Core.Manager.ModelViews.BuilderModeModelView _modelView;

        // PORTED_RVA: 0x4c4219c
        protected override void OnInit()
        {
            _modelView = _manager.ModelView.BuilderModeModelView;
            UpdateView();
            ChangeDisplayState();
        }

        // PORTED_RVA: 0x4c421e8
        protected override void Attach()
        {
            _currentBuilding.ConsumptionsChanged += OnConsumptionsChanged;
            _battleController.BuilderController.BuilderModeChange += ChangeDisplayState;
            _battleController.BuilderController.BuilderCategoryChanged += OnBuilderCategoryChanged;
        }

        // PORTED_RVA: 0x4c421e4
        private void ChangeDisplayState()
        {
            UpdateHud();
        }

        // PORTED_RVA: 0x4c4256c
        private void OnConsumptionsChanged(global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            UpdateHud();
            UpdateView();
        }

        // PORTED_RVA: 0x4c42390
        private void UpdateHud()
        {
            var communications = _currentBuilding.BuildingCommunications;
            _container.SetHudObjectActive(_modelView.IsBuilderMode && communications.IsProducingEnabled && communications.IsConsumptionEnabled);
        }

        // PORTED_RVA: 0x4c42590
        private void OnBuilderCategoryChanged()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c425a0
        public override void UpdateView()
        {
            var producersTable = _currentBuilding.BuildingCommunications.GetProducersTable();
            _container.DisableProducerResourceHuds();
            var selectedTab = _battleController.BattleUiController.Container.BuilderUiController.SelectedTab?.Item;
            if (selectedTab != null && selectedTab.TryGetSelectedSubsectionDescription(out var subsectionDescription))
            {
                bool hasAny = false;
                foreach (var (supplyId, value) in producersTable)
                {
                    switch (selectedTab.Description.CalcSupplyMark(supplyId, subsectionDescription.Id))
                    {
                        case global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SupplyMarkType.Water:
                            hasAny = true;
                            _container.EnableWaterProductionHud(value);
                            break;
                        case global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SupplyMarkType.Electricity:
                            hasAny = true;
                            _container.EnableElectricityProductionHud(value);
                            break;
                    }
                }

                if (hasAny)
                {
                    UpdateHud();
                    return;
                }
            }

            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(_container.gameObject, false);
        }

        // PORTED_RVA: 0x4c42a94
        protected override void Detach()
        {
            _currentBuilding.ConsumptionsChanged -= OnConsumptionsChanged;
            _battleController.BuilderController.BuilderModeChange -= ChangeDisplayState;
            _battleController.BuilderController.BuilderCategoryChanged -= OnBuilderCategoryChanged;
        }

        // PORTED_RVA: 0x4c42c3c
        public ProducerBuildingUiHudController()
        {
        }
    }
}
