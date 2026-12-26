// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models.BuildingOccupiedCellsLocationComponent
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Descriptions;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models
{
    public class BuildingOccupiedCellsLocationComponent : LocationComponentBase<SimpleLocationComponentDescription>
    {
        private Dictionary<IFurnitureBuilding, IEnumerable<int>> _buildingCells;
        private Dictionary<int, IFurnitureBuilding> _cellsToBuildings;

        // PORTED_RVA: 0x5d33cfc
        // PORTED_RVA: 0x5d33d98
        public event WaterSourceAdded OnBuildingAdded;

        // PORTED_RVA: 0x5d33e34
        // PORTED_RVA: 0x5d33ed0
        public event WaterSourceRemoved OnBuildingRemoved;

        // PORTED_RVA: 0x5d33f6c
        public IEnumerable<int> OccupiedCells => _cellsToBuildings.Keys;

        // PORTED_RVA: 0x5d33fbc
        public BuildingOccupiedCellsLocationComponent(SimpleLocationComponentDescription description, LocationModel location, IDictionary<string, object> initNode)
            : base(description, location, initNode)
        {
        }

        // PORTED_RVA: 0x5d3402c
        public void Init()
        {
            _buildingCells = new Dictionary<IFurnitureBuilding, IEnumerable<int>>();
            _cellsToBuildings = new Dictionary<int, IFurnitureBuilding>();
        }

        // PORTED_RVA: 0x5d340fc
        public IEnumerable<ValueTuple<IFurnitureBuilding, IEnumerable<int>>> IterateBuildingCells()
        {
            foreach (KeyValuePair<IFurnitureBuilding, IEnumerable<int>> kvp in _buildingCells)
            {
                yield return (kvp.Key, kvp.Value);
            }
        }

        // PORTED_RVA: 0x5d341b0
        public void AddBuilding(IFurnitureBuilding building, List<int> cells)
        {
            _buildingCells.Add(building, cells);
            foreach (int cell in cells)
            {
                _cellsToBuildings[cell] = building;
            }
            OnBuildingAdded?.Invoke(building, cells);
        }

        // PORTED_RVA: 0x5d34360
        public void RemoveBuilding(IFurnitureBuilding building)
        {
            IEnumerable<int> cells = _buildingCells[building];
            foreach (int cell in cells)
            {
                _cellsToBuildings.Remove(cell);
            }
            _buildingCells.Remove(building);
            OnBuildingRemoved?.Invoke(building, cells);
        }

        // PORTED_RVA: 0x5d346a8
        public bool IsOccupied(int cellIndex)
        {
            return _cellsToBuildings.ContainsKey(cellIndex);
        }

        // PORTED_RVA: 0x5d34700
        public IEnumerable<int> GetBuildingCells(IFurnitureBuilding building)
        {
            if (_buildingCells.TryGetValue(building, out IEnumerable<int> cells))
            {
                foreach (int cell in cells)
                {
                    yield return cell;
                }
            }
        }

        // PORTED_RVA: 0x5d347d0
        public IFurnitureBuilding GetBuilding(int cellIndex)
        {
            if (!_cellsToBuildings.TryGetValue(cellIndex, out IFurnitureBuilding building))
            {
                return null;
            }
            return building;
        }

        // PORTED_RVA: 0x5d34848
        public void Dispose()
        {
            _buildingCells = null;
            _cellsToBuildings = null;
        }

        // PORTED_RVA: 0x5d34870
        public override void Serialize(ISerializeWriter writer)
        {
            throw new SystemException("Non serializable component");
        }
    }
}
