// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.WaterConsumersBehaviourDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class WaterConsumersBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _waterConsumersComponentId;
        private readonly string _buildingOccupiedCellsComponentId;
        private readonly string _waterFlowComponentId;
        private readonly string _pipesComponentId;

        // PORTED_RVA: 0x5d49778
        public WaterConsumersBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _waterConsumersComponentId = descrNode.GetString("cid_water_consumers", string.Empty);
            _pipesComponentId = descrNode.GetString("cid_pipes_component", string.Empty);
            _buildingOccupiedCellsComponentId = descrNode.GetString("cid_building_occupied_cells", string.Empty);
            _waterFlowComponentId = descrNode.GetString("cid_pipes_water_flow", string.Empty);
        }

        // PORTED_RVA: 0x5d498c8
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _pipesComponentId;
            yield return _waterConsumersComponentId;
            yield return _buildingOccupiedCellsComponentId;
            yield return _waterFlowComponentId;
        }

        // PORTED_RVA: 0x5d4997c
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d499c8
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d49a68
        public BuilderPipesLocationComponent GetPipesLocationComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<BuilderPipesLocationComponent>(_pipesComponentId);
        }

        // PORTED_RVA: 0x5d49ac0
        public BuildingOccupiedCellsLocationComponent GetOccupiedCellsComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<BuildingOccupiedCellsLocationComponent>(_buildingOccupiedCellsComponentId);
        }

        // PORTED_RVA: 0x5d49b18
        public WaterConsumersLocationComponent GetWaterConsumersComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<WaterConsumersLocationComponent>(_waterConsumersComponentId);
        }

        // PORTED_RVA: 0x5d49b70
        public PipeWaterFlowLocationComponent GetPipeWaterFlowLocationComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<PipeWaterFlowLocationComponent>(_waterFlowComponentId);
        }

        // PORTED_RVA: 0x5d49bc8
        public void UpdateConsumers(WaterConsumersLocationComponent consumersComponent, BuildingOccupiedCellsLocationComponent occupiedCellsComponent, PipeWaterFlowLocationComponent waterFlowComponent)
        {
            foreach (int cellIndex in occupiedCellsComponent.OccupiedCells)
            {
                IFurnitureBuilding building = occupiedCellsComponent.GetBuilding(cellIndex);
                IEnumerable<int> buildingCells = occupiedCellsComponent.GetBuildingCells(building);
                consumersComponent.AddBuildingEntry(building, buildingCells);
            }
        }

        // PORTED_RVA: 0x5d49ec4
        public void OnBuildingRemoved(WaterConsumersLocationComponent consumersComponent, IFurnitureBuilding building, IEnumerable<int> cells)
        {
            consumersComponent.Remove(building);
        }

        // PORTED_RVA: 0x5d49ee0
        public void OnBuildingAdded(WaterConsumersLocationComponent consumersComponent, PipeWaterFlowLocationComponent waterFlowComponent, IFurnitureBuilding building, IEnumerable<int> cells)
        {
            if (cells.Any(waterFlowComponent.IsConnected))
            {
                consumersComponent.Remove(building);
                consumersComponent.AddBuildingEntry(building, cells);
            }
        }

        // PORTED_RVA: 0x5d49fcc
        public void OnConsumptionChainChanged(ConsumptionChain chain)
        {
            if (chain.IsEnable)
            {
                ProceedConnect(chain);
            }
            else
            {
                ProceedDisconnect(chain);
            }
        }

        // PORTED_RVA: 0x5d4a3c4
        private void ProceedDisconnect(ConsumptionChain chain)
        {
            foreach (IBuilding building in chain.Consumers)
            {
                building.BuildingCommunications.DisableConsumersCommunication(chain.SupplyId);
            }
        }

        // PORTED_RVA: 0x5d4a000
        private void ProceedConnect(ConsumptionChain chain)
        {
            foreach (IBuilding building in chain.Consumers)
            {
                building.BuildingCommunications.EnableConsumersCommunication(chain.SupplyId);
            }
        }
    }
}
