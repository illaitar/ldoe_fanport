// PORTED_CLASS: Assets.Core.Game.Battle.Builder.ConsumerBuildingUiHudController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class ConsumerBuildingUiHudController : global::Assets.Core.Game.Battle.Builder.BuildingUiHudController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Builder.ConsumerBuildingUiHudContainer _container;
        private global::Assets.Core.Manager.ModelViews.BuilderModeModelView _modelView;

        // PORTED_RVA: 0x4c26570
        protected override void OnInit()
        {
            _modelView = _manager.ModelView.BuilderModeModelView;
            UpdateView();
            ChangeDisplayState();
        }

        // PORTED_RVA: 0x4c265ec
        protected override void Attach()
        {
            _currentBuilding.ConsumptionsChanged += OnConsumptionsChanged;
            _battleController.BuilderController.BuilderModeChange += ChangeDisplayState;
            _battleController.BuilderController.BuilderCategoryChanged += OnBuilderCategoryChanged;
        }

        // PORTED_RVA: 0x4c26794
        private void OnConsumptionsChanged(global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c265b8
        private void ChangeDisplayState()
        {
            _container.SetHudObjectActive(_modelView.IsBuilderMode);
        }

        // PORTED_RVA: 0x4c267a4
        private void OnBuilderCategoryChanged()
        {
            UpdateView();
        }

        // PORTED_RVA: 0x4c267b4
        public override void UpdateView()
        {
            var disabledCommunications = _currentBuilding.BuildingCommunications.GetDisabledConsumerCommunications();
            var selectedTab = _battleController.BattleUiController.Container.BuilderUiController.SelectedTab?.Item;
            _container.DisableConsumerDemandHuds();
            if (selectedTab == null)
            {
                return;
            }

            if (!selectedTab.TryGetSelectedSubsectionDescription(out var subsectionDescription))
            {
                return;
            }

            foreach (var communication in disabledCommunications)
            {
                switch (selectedTab.Description.CalcSupplyMark(communication.Description.SupplyId, subsectionDescription.Id))
                {
                    case global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SupplyMarkType.Water:
                        _container.EnableWaterDemand();
                        break;
                    case global::Assets.Core.Models.Builder.BuilderCategories.Descriptions.SupplyMarkType.Electricity:
                        _container.EnableElectricityDemand();
                        break;
                }
            }
        }

        // PORTED_RVA: 0x4c26e18
        protected override void Detach()
        {
            _currentBuilding.ConsumptionsChanged -= OnConsumptionsChanged;
            _battleController.BuilderController.BuilderModeChange -= ChangeDisplayState;
            _battleController.BuilderController.BuilderCategoryChanged -= OnBuilderCategoryChanged;
        }

        // PORTED_RVA: 0x4c26fc0
        public ConsumerBuildingUiHudController()
        {
        }
    }
}
