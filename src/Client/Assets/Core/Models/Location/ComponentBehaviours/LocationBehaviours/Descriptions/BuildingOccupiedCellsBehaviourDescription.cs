// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions.BuildingOccupiedCellsBehaviourDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Builder.Building.BuildingCommunications.Description;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponents.Models;
using Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Controllers;
using Assets.Core.Models.Users;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationBehaviours.Descriptions
{
    public class BuildingOccupiedCellsBehaviourDescription : LocationBehaviourDescriptionBase
    {
        private readonly string _buildingOccupiedCellsComponentId;
        private readonly HashSet<string> _communicationTags;

        // PORTED_RVA: 0x5d3e854
        public BuildingOccupiedCellsBehaviourDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _buildingOccupiedCellsComponentId = descrNode.GetString("cid_building_occupied_cells", string.Empty);
            _communicationTags = descrNode.GetHashSetString("communications");
        }

        // PORTED_RVA: 0x5d3e928
        public override IEnumerable<string> GetComponentIds()
        {
            yield return _buildingOccupiedCellsComponentId;
        }

        // PORTED_RVA: 0x5d3e9dc
        public override IEnumerable<Tuple<string, string>> GetDynamicComponentIds(string uid)
        {
            throw new Exception("Not using dynamic components");
        }

        // PORTED_RVA: 0x5d3ea28
        public override IEnumerable<string> GetComponentViewIds()
        {
            yield break;
        }

        // PORTED_RVA: 0x5d3eac8
        public BuildingOccupiedCellsLocationComponent GetOccupiedCellsComponent(LocationModel locationModel)
        {
            return locationModel.GetLocationComponent<BuildingOccupiedCellsLocationComponent>(_buildingOccupiedCellsComponentId);
        }

        // PORTED_RVA: 0x5d3eb20
        public void FillByExistedBuildings(LocationModel location, BuildingOccupiedCellsLocationComponent waterSourcesComponent)
        {
            LocationDescription locationDescription = location.Description;
            foreach (IFurnitureBuilding furniture in location.BuilderModel.Furnitures)
            {
                TryToAddFurnitureCells(waterSourcesComponent, furniture, locationDescription);
            }
        }

        // PORTED_RVA: 0x5d3f03c
        public void OnAddFurniture(LocationDescription locationDescription, BuildingOccupiedCellsLocationComponent waterSourcesComponent, IFurnitureBuilding furniture)
        {
            TryToAddFurnitureCells(waterSourcesComponent, furniture, locationDescription);
        }

        // PORTED_RVA: 0x5d3f050
        public void OnRemoveFurniture(BuildingOccupiedCellsLocationComponent waterSourcesComponent, IFurnitureBuilding furniture)
        {
            if (furniture.Description.CommunicationsDescription.ContainsAnyCommunication(_communicationTags))
            {
                waterSourcesComponent.RemoveBuilding(furniture);
            }
        }

        // PORTED_RVA: 0x5d3ee58
        private void TryToAddFurnitureCells(BuildingOccupiedCellsLocationComponent waterSourcesComponent, IFurnitureBuilding furniture, LocationDescription locationDescription)
        {
            if (furniture.Description.CommunicationsDescription.ContainsAnyCommunication(_communicationTags))
            {
                List<int> buildingCellIndexes = GetBuildingCellIndexes(locationDescription, furniture);
                waterSourcesComponent.AddBuilding(furniture, buildingCellIndexes);
            }
        }

        // PORTED_RVA: 0x5d3f220
        private List<int> GetBuildingCellIndexes(LocationDescription locationDescription, IFurnitureBuilding furniture)
        {
            List<int> result = new List<int>();
            RectInt rect = furniture.FurnitureDescription.CalcNecessaryPlace(furniture.X, furniture.Y, furniture.RotationIndex);
            ICommunicationsBuildingDescription communicationsDescription = furniture.FurnitureDescription.CommunicationsDescription;
            for (int x = rect.xMin; x < rect.xMax; x++)
            {
                for (int y = rect.yMin; y < rect.yMax; y++)
                {
                    if (communicationsDescription.IsConnectionCell((x - rect.xMin) + (y - rect.yMin) * rect.size.x))
                    {
                        result.Add(LBViewHelper.GetCellIndex(locationDescription, x, y));
                    }
                }
            }
            return result;
        }
    }
}
