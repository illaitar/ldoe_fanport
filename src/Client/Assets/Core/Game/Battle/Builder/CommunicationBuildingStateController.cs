// PORTED_CLASS: Assets.Core.Game.Battle.Builder.CommunicationBuildingStateController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class CommunicationBuildingStateController : global::Assets.Core.Any.BaseCoreController
    {
        private readonly global::Assets.Core.Models.Builder.Building.IBuilding _currentBuilding;
        private readonly global::Assets.Core.Game.Battle.Builder.IBuildingCommunicationContainer _buildingCommunicationContainer;

        // PORTED_RVA: 0x4c25f44
        public CommunicationBuildingStateController(global::Assets.Core.Models.Builder.Building.IBuilding currentBuilding, global::Assets.Core.Game.Battle.Builder.IBuildingCommunicationContainer buildingCommunicationContainer)
        {
            _currentBuilding = currentBuilding;
            _buildingCommunicationContainer = buildingCommunicationContainer;
        }

        // PORTED_RVA: 0x4c25f88
        protected override void OnActivate()
        {
            _currentBuilding.ConsumptionsChanged += OnConsumptionChanged;
            UpdateState();
        }

        // PORTED_RVA: 0x4c26088
        private void OnConsumptionChanged(global::Assets.Core.Models.Builder.Building.IBuilding building)
        {
            if (building.BuildingCommunications.IsProducingEnabled)
            {
                _buildingCommunicationContainer.ShowProductionEnabled();
            }
            else
            {
                _buildingCommunicationContainer.ShowProductionDisabled();
            }

            if (building.BuildingCommunications.IsConsumptionEnabled)
            {
                _buildingCommunicationContainer.ShowConsumptionEnabled();
            }
            else
            {
                _buildingCommunicationContainer.ShowConsumptionDisabled();
            }
        }

        // PORTED_RVA: 0x4c26400
        public void UpdateState()
        {
            OnConsumptionChanged(_currentBuilding);
        }

        // PORTED_RVA: 0x4c26408
        protected override void OnDeactivate()
        {
            _currentBuilding.ConsumptionsChanged -= OnConsumptionChanged;
        }
    }
}
