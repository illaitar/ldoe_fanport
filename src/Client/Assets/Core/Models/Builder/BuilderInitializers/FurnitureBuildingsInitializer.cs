// PORTED_CLASS: Assets.Core.Models.Builder.BuilderInitializers.FurnitureBuildingsInitializer
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Builder.BuilderInitializers.Context;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Description;
using Assets.Core.Models.InventoryModels.Inventory;
using Assets.Core.Models.InventoryModels.SyncSynchronization;
using Client.Models.Builder.Building.UpgradeResolvers;
using Extensions;
using Models.Model.PrimitiveBuilder;
using Models.Model.PrimitiveBuilder.BuilderGrid;

namespace Assets.Core.Models.Builder.BuilderInitializers
{
    public class FurnitureBuildingsInitializer : BuilderBuildingsInitializer<FurnitureBuildingsInitializerDescription>, IFurnitureBuildingsInitializer, IBuilderBuildingsInitializer
    {
        protected readonly Descriptions<IFurnitureBuildingDescription> _descriptions;
        private List<(IFurnitureBuilding, BuildingsInitializerAddRule)> _cache = new List<(IFurnitureBuilding, BuildingsInitializerAddRule)>();

        // PORTED_RVA: 0x5f2a6f0
        public FurnitureBuildingsInitializer(FurnitureBuildingsInitializerDescription description, IBuildingsInitializerContext initializerContext)
            : base(description, initializerContext)
        {
            _descriptions = _context.References.BuilderFurnitures;
        }

        // PORTED_RVA: 0x5f2a7cc
        public virtual IEnumerable<(IFurnitureBuilding, BuildingsInitializerAddRule)> GetBuildings()
        {
            if (_cache.Count == 0)
            {
                _cache = IterateBuildings().ToList();
            }
            return _cache;
        }

        // PORTED_RVA: 0x5f2a890
        protected virtual IEnumerable<(IFurnitureBuilding, BuildingsInitializerAddRule)> IterateBuildings()
        {
            foreach (var building in GetBuildingsFromSyncGrid())
            {
                yield return building;
            }
            foreach (var building in GetSyncPrebuiltBuildings())
            {
                yield return building;
            }
            foreach (var building in GetOnlyClientBuildings())
            {
                yield return building;
            }
        }

        // PORTED_RVA: 0x5f2a944
        private IEnumerable<(IFurnitureBuilding, BuildingsInitializerAddRule)> GetSyncPrebuiltBuildings()
        {
            PrimitiveBuilderModel primitiveBuilderModel = _context.SyncModels.UserEntities.UserEntity.PrimitiveBuilderModel;
            foreach ((string buildingId, IDictionary<string, object> initNode) in Description.GetPrebuiltBuildingsIds())
            {
                if (primitiveBuilderModel.TryGetProperty(buildingId, out IPrimitiveBuilding primitiveBuilding))
                {
                    IDictionary<string, object> rawBuildingItem = _buildingItemsById.TryGetNode(buildingId);
                    if (rawBuildingItem.Count != 0)
                    {
                        yield return GetExistingBuilding(buildingId, rawBuildingItem.GetNode("building"), rawBuildingItem.GetString("index", string.Empty));
                    }
                    else if (_descriptions.TryGetValue(primitiveBuilding.Description.Id, out IFurnitureBuildingDescription description))
                    {
                        yield return (Build(description, initNode), BuildingsInitializerAddRule.NewItem);
                    }
                }
            }
        }

        // PORTED_RVA: 0x5f2a9f8
        private IEnumerable<(IFurnitureBuilding, BuildingsInitializerAddRule)> GetBuildingsFromSyncGrid()
        {
            PrimitiveBuilderGridModel grid = _context.SyncModels.UserEntities.UserEntity.PrimitiveBuilderModel.GetGrid(_gridId, _buildingType).Item2;
            foreach (IPrimitiveBuilding primitiveBuilding in grid)
            {
                if (_guidToBuildingItem.ContainsKey(primitiveBuilding.Id))
                {
                    yield return FillExistingBuildingBySyncData(primitiveBuilding, _guidToBuildingItem.GetNode(primitiveBuilding.Id));
                }
                else if (_descriptions.ContainsKey(primitiveBuilding.Description.Id))
                {
                    SyncSynchronizer.MarkToSynchronize();
                    yield return GetNewBuilding(primitiveBuilding);
                }
            }
        }

        // PORTED_RVA: 0x5f2aaac
        private IEnumerable<(IFurnitureBuilding, BuildingsInitializerAddRule)> GetOnlyClientBuildings()
        {
            foreach (string key in _rawBuildings.Keys)
            {
                IDictionary<string, object> rawItem = _rawBuildings.GetNode(key);
                string descriptionId = rawItem.GetString("description_id", string.Empty);
                if (Description.CheckPrebuiltFilter(descriptionId))
                {
                    yield return GetExistingBuilding(descriptionId, rawItem.GetNode("building"), key);
                }
            }
        }

        // PORTED_RVA: 0x5f2ab60
        private (IFurnitureBuilding, BuildingsInitializerAddRule) GetNewBuilding(IPrimitiveBuilding primitiveBuilding)
        {
            IFurnitureBuildingDescription description = _descriptions[primitiveBuilding.Description.Id];
            IDictionary<string, object> initNode = description.GetDefaultInitNode();
            initNode["x"] = primitiveBuilding.X;
            initNode["y"] = primitiveBuilding.Y;
            initNode["rotation"] = primitiveBuilding.Rotation;
            initNode["guid"] = primitiveBuilding.Id;
            return (Build(description, initNode), BuildingsInitializerAddRule.NewItem);
        }

        // PORTED_RVA: 0x5f2b398
        private (IFurnitureBuilding, BuildingsInitializerAddRule) FillExistingBuildingBySyncData(IPrimitiveBuilding primitiveBuilding, IDictionary<string, object> rawBuildingItem)
        {
            string descriptionId = primitiveBuilding.Description.Id;
            string buildingIndex = rawBuildingItem.GetString("index", string.Empty);
            IDictionary<string, object> rawBuilding = rawBuildingItem.GetNode("building");
            rawBuilding["x"] = primitiveBuilding.X;
            rawBuilding["y"] = primitiveBuilding.Y;
            rawBuilding["rotation"] = primitiveBuilding.Rotation;
            rawBuilding["guid"] = primitiveBuilding.Id;
            return MigrateInventory(GetExistingBuilding(descriptionId, rawBuilding, buildingIndex), descriptionId);
        }

        // PORTED_RVA: 0x5f2ba18
        private (IFurnitureBuilding, BuildingsInitializerAddRule) MigrateInventory((IFurnitureBuilding, BuildingsInitializerAddRule) existingBuilding, string descriptionId)
        {
            if (_descriptions[descriptionId] is ContainerFurnitureBuildingDescription containerDescription)
            {
                IContainerFurnitureBuilding container = (IContainerFurnitureBuilding)existingBuilding.Item1;
                IInventory firstInventory = container.Inventories.InventoryParts.FirstOrDefault();
                if (firstInventory == null || firstInventory.Description.Id != containerDescription.Inventory)
                {
                    new InventoriesReplacer().Run(container.Inventories, container, containerDescription.Inventory, _context.References);
                }
                return (container, existingBuilding.Item2);
            }
            return existingBuilding;
        }

        // PORTED_RVA: 0x5f2b8e8
        private (IFurnitureBuilding, BuildingsInitializerAddRule) GetExistingBuilding(string descriptionId, IDictionary<string, object> rawBuilding, string buildingIndex)
        {
            IFurnitureBuilding building = Build(_descriptions[descriptionId], rawBuilding);
            building.SetUId(buildingIndex);
            return (building, BuildingsInitializerAddRule.ExistItem);
        }

        // PORTED_RVA: 0x5f2b0f8
        protected IFurnitureBuilding Build(IFurnitureBuildingDescription description, IDictionary<string, object> initNode)
        {
            return FactoryManager.Factory.Build<IFurnitureBuilding>(
                description.Type,
                initNode.GetString("guid", string.Empty),
                _context,
                description,
                _context.TsNow,
                initNode);
        }

        // PORTED_RVA: 0x5f2bd84
        protected override void OnClear()
        {
            _cache.Clear();
        }
    }
}
