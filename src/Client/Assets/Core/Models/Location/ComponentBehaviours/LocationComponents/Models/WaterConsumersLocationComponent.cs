// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.WaterConsumersLocationComponent
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class WaterConsumersLocationComponent : LocationComponentBase<SimpleLocationComponentDescription>
    {
        private readonly HashSet<ConsumptionChain> _consumptionChains = new HashSet<ConsumptionChain>();
        private readonly Dictionary<int, ConsumptionChain> _cellsToConsumptionChain = new Dictionary<int, ConsumptionChain>();
        private readonly Dictionary<IFurnitureBuilding, IEnumerable<int>> _buildings = new Dictionary<IFurnitureBuilding, IEnumerable<int>>();

        // PORTED_RVA: 0x5d3b444
        // PORTED_RVA: 0x5d3b4f4
        public event Action<IFurnitureBuilding, IEnumerable<int>> BuildingAdded;

        // PORTED_RVA: 0x5d3b5a4
        // PORTED_RVA: 0x5d3b654
        public event Action<IFurnitureBuilding, IEnumerable<int>> BuildingRemoved;

        // PORTED_RVA: 0x5d3b704
        // PORTED_RVA: 0x5d3b7b4
        public event Action<ConsumptionChain> ConsumptionChainChanged;

        // PORTED_RVA: 0x5d3b864
        public WaterConsumersLocationComponent(SimpleLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
        }

        // PORTED_RVA: 0x5d3b9c8
        public void Remove(IFurnitureBuilding building)
        {
            if (_buildings.TryGetValue(building, out IEnumerable<int> cells))
            {
                _buildings.Remove(building);
                if (TryToRemoveBuildingFromChains(building))
                {
                    BuildingRemoved?.Invoke(building, cells);
                }
            }
        }

        // PORTED_RVA: 0x5d3bbf4
        public void AddBuildingEntry(IFurnitureBuilding building, IEnumerable<int> buildingCells)
        {
            Remove(building);
            if (TryToAddBuildingToChains(building, buildingCells))
            {
                _buildings[building] = buildingCells;
                BuildingAdded?.Invoke(building, buildingCells);
            }
        }

        // PORTED_RVA: 0x5d3bcac
        private bool TryToAddBuildingToChains(IFurnitureBuilding building, IEnumerable<int> buildingCells)
        {
            bool added = false;
            foreach (ConsumptionChain chain in _consumptionChains)
            {
                added |= chain.TryToAddBuilding(building, buildingCells);
            }
            return added;
        }

        // PORTED_RVA: 0x5d3ba90
        private bool TryToRemoveBuildingFromChains(IFurnitureBuilding building)
        {
            bool removed = false;
            foreach (ConsumptionChain chain in _consumptionChains)
            {
                removed |= chain.TryToRemoveBuilding(building);
            }
            return removed;
        }

        // PORTED_RVA: 0x5d3be20
        public void ClearAllSourceChains()
        {
            foreach (ConsumptionChain chain in _consumptionChains)
            {
                chain.Changed -= OnConsumptionChanged;
                chain.Dispose();
            }
            _consumptionChains.Clear();
            _cellsToConsumptionChain.Clear();
        }

        // PORTED_RVA: 0x5d3bff8
        public void AddChain(PipesChain pipeChain)
        {
            ConsumptionChain chain = new ConsumptionChain(pipeChain);
            chain.Changed += OnConsumptionChanged;
            _consumptionChains.Add(chain);
            foreach (int cell in chain.Cells)
            {
                _cellsToConsumptionChain[cell] = chain;
            }
            foreach (KeyValuePair<IFurnitureBuilding, IEnumerable<int>> kvp in _buildings)
            {
                chain.TryToAddBuilding(kvp.Key, kvp.Value);
            }
        }

        // PORTED_RVA: 0x5d3c48c
        private void OnConsumptionChanged(ConsumptionChain chain)
        {
            ConsumptionChainChanged?.Invoke(chain);
        }

        // PORTED_RVA: 0x5d3bbd8
        private void CallBuildingRemoved(IFurnitureBuilding building, IEnumerable<int> cells)
        {
            BuildingRemoved?.Invoke(building, cells);
        }

        // PORTED_RVA: 0x5d3be04
        private void CallBuildingAdded(IFurnitureBuilding building, IEnumerable<int> buildingCells)
        {
            BuildingAdded?.Invoke(building, buildingCells);
        }

        // PORTED_RVA: 0x5d3c4a8
        public override void Serialize(ISerializeWriter writer)
        {
            throw new Exception("No serializable");
        }
    }
}
