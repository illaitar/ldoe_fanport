// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.GradableBuildingsInitializer
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.SyncSynchronization;
using Extensions;
using Models.Model.PrimitiveBuilder;
using Models.Model.PrimitiveBuilder.BuilderGrid;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class GradableBuildingsInitializer : BuilderBuildingsInitializer<IBuilderBuildingsInitializerDescription>, IGradableBuildingsInitializer, IBuilderBuildingsInitializer
    {
        protected readonly Descriptions<IGradableBuildingDescription> _buildingDescriptions;
        private List<(IGradableBuilding, BuildingsInitializerAddRule, int)> _cache = new List<(IGradableBuilding, BuildingsInitializerAddRule, int)>();

        // PORTED_RVA: 0x5f2e7dc
        public GradableBuildingsInitializer(IBuilderBuildingsInitializerDescription description, IBuildingsInitializerContext initializerContext)
            : base(description, initializerContext)
        {
            switch (initializerContext.BuildingType)
            {
                case BuildingType.Wall:
                    _buildingDescriptions = _context.References.BuilderWalls;
                    break;
                case BuildingType.Foundation:
                    _buildingDescriptions = _context.References.BuilderFoundaments;
                    break;
                default:
                    throw new ArgumentException("Unexpected BuildingType in GradableBuildingsInitializer");
            }
        }

        // PORTED_RVA: 0x5f2e99c
        public virtual IEnumerable<(IGradableBuilding, BuildingsInitializerAddRule, int)> GetBuildings()
        {
            if (_cache.Count == 0)
            {
                _cache = IterateBuildings().ToList();
            }
            return _cache;
        }

        // PORTED_RVA: 0x5f2ea58
        private IEnumerable<(IGradableBuilding, BuildingsInitializerAddRule, int)> IterateBuildings()
        {
            PrimitiveBuilderGridModel grid = _context.SyncModels.UserEntities.UserEntity.PrimitiveBuilderModel.GetGrid(_gridId, _buildingType).Item2;
            foreach (IPrimitiveBuilding primitiveBuilding in grid)
            {
                if (_guidToBuildingItem.ContainsKey(primitiveBuilding.Id))
                {
                    IDictionary<string, object> rawBuildingItem = _guidToBuildingItem.GetNode(primitiveBuilding.Id);
                    int oldGrade = rawBuildingItem.GetNode("building").GetInt("grade", 0);
                    (IGradableBuilding building, BuildingsInitializerAddRule addRule, int startGradeIndex) existing = FillExistingBuildingBySyncData(primitiveBuilding, rawBuildingItem);
                    if (oldGrade < existing.building.GradeIndex)
                    {
                        yield return (existing.building, BuildingsInitializerAddRule.MissingGrade, oldGrade + 1);
                    }
                    yield return existing;
                }
                else if (_buildingDescriptions.ContainsKey(primitiveBuilding.Description.Id))
                {
                    SyncSynchronizer.MarkToSynchronize();
                    yield return GetNewBuilding(primitiveBuilding);
                }
            }
            foreach (var building in GetPrebuiltBuildings())
            {
                yield return building;
            }
        }

        // PORTED_RVA: 0x5f2eb0c
        private IEnumerable<(IGradableBuilding, BuildingsInitializerAddRule, int)> GetPrebuiltBuildings()
        {
            foreach (string key in _rawBuildings.Keys)
            {
                IDictionary<string, object> rawItem = _rawBuildings.GetNode(key);
                string descriptionId = rawItem.GetString("description_id", string.Empty);
                if (Description.CheckPrebuiltFilter(descriptionId))
                {
                    IDictionary<string, object> buildingNode = rawItem.GetNode("building");
                    buildingNode.GetInt("grade", 0);
                    yield return GetExistingBuilding(string.Empty, descriptionId, buildingNode, key);
                }
            }
        }

        // PORTED_RVA: 0x5f2ebc0
        private (IGradableBuilding, BuildingsInitializerAddRule, int) GetNewBuilding(IPrimitiveBuilding primitiveBuilding)
        {
            IGradableBuildingDescription description = _buildingDescriptions[primitiveBuilding.Description.Id];
            IDictionary<string, object> initNode = description.Grades[primitiveBuilding.Grade].GetDefaultInitNode();
            initNode["x"] = primitiveBuilding.X;
            initNode["y"] = primitiveBuilding.Y;
            initNode["rotation"] = primitiveBuilding.Rotation;
            initNode["grade"] = primitiveBuilding.Grade;
            GradableBuilding building = new GradableBuilding(primitiveBuilding.Id, _context, description, initNode);
            return (building, BuildingsInitializerAddRule.NewItem, building.GradeIndex);
        }

        // PORTED_RVA: 0x5f2f348
        private (IGradableBuilding, BuildingsInitializerAddRule, int) FillExistingBuildingBySyncData(IPrimitiveBuilding primitiveBuilding, IDictionary<string, object> rawBuildingItem)
        {
            string descriptionId = rawBuildingItem.GetString("description_id", string.Empty);
            string buildingIndex = rawBuildingItem.GetString("index", string.Empty);
            IDictionary<string, object> rawBuilding = rawBuildingItem.GetNode("building");
            rawBuilding["x"] = primitiveBuilding.X;
            rawBuilding["y"] = primitiveBuilding.Y;
            rawBuilding["rotation"] = primitiveBuilding.Rotation;
            rawBuilding["grade"] = primitiveBuilding.Grade;
            return GetExistingBuilding(primitiveBuilding.Id, descriptionId, rawBuilding, buildingIndex);
        }

        // PORTED_RVA: 0x5f2f8b4
        private (IGradableBuilding, BuildingsInitializerAddRule, int) GetExistingBuilding(string guid, string descriptionId, IDictionary<string, object> rawBuilding, string buildingIndex)
        {
            GradableBuilding building = new GradableBuilding(guid, _context, _buildingDescriptions[descriptionId], rawBuilding);
            building.SetUId(buildingIndex);
            return (building, BuildingsInitializerAddRule.ExistItem, building.GradeIndex);
        }

        // PORTED_RVA: 0x5f2f9c8
        protected override void OnClear()
        {
            _cache.Clear();
        }
    }
}
