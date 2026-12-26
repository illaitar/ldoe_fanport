// PORTED_CLASS: Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration.ChestToMigrate
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.InventoryModels.Inventory;
using Client.Models.Builder.Building.UpgradeResolvers;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Users.Migrations.ReduceHomeChestsMigration
{
    public class ChestToMigrate
    {
        private readonly string _itemPlace;
        private readonly IDictionary<string, object> _rawNode;
        private readonly References _references;
        private readonly RawInventories _inventories;
        private readonly string _descriptionId;

        // PORTED_RVA: 0x603f5b8
        public string ItemPlace => _itemPlace;

        // PORTED_RVA: 0x603f5c0
        public string DescriptionId => _descriptionId;

        // PORTED_RVA: 0x603ced8
        public ChestToMigrate(string itemPlace, IDictionary<string, object> rawNode, References references)
        {
            _itemPlace = itemPlace;
            _rawNode = rawNode;
            _references = references;
            _descriptionId = _rawNode.GetString("description_id", "");
            IDictionary<string, object> inventoriesNode = _rawNode.GetNode("building").GetNode("inventories");
            _inventories = new RawInventories(inventoriesNode, _references);
        }

        // PORTED_RVA: 0x603d528
        public bool TryUpgrade()
        {
            IFurnitureBuildingDescription furnitureDesc = _references.BuilderFurnitures.Get<IFurnitureBuildingDescription>(_rawNode.GetString("description_id", ""));
            IBuildingUpgraderDescription upgrader = _references.BuildingUpgraders[furnitureDesc.UpgraderId];
            if (upgrader is ChestReplacerBuildingUpgraderDescription replacer)
            {
                if (!(FurnitureReplacerBuildingUpgraderDescription.GetBuildingDescription(replacer.NextBuildingId, _references) is IContainerFurnitureBuildingDescription nextDesc))
                {
                    return false;
                }
                int nextSize = _references.Inventories.Get<InventoryDescription>(nextDesc.Inventory).Cells.Count;
                int currentSize = _inventories.GetSize();
                int diff = nextSize - currentSize;
                if (diff <= 0)
                {
                    return false;
                }
                _rawNode["description_id"] = nextDesc.Id;
                _inventories.AddCells(nextDesc.Inventory, diff);
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x603df0c
        public void ClearChest()
        {
            _inventories.Clear();
        }

        // PORTED_RVA: 0x603e4ac
        public IEnumerable<RawInventoryCell> GetAllCells()
        {
            return _inventories.GetAllCells();
        }

        // PORTED_RVA: 0x603e854
        public IEnumerable<RawInventoryCell> GetFilledCells()
        {
            return _inventories.GetCells(true);
        }

        // PORTED_RVA: 0x603ec08
        public int GetStackAmount(string stackId)
        {
            return _inventories.GetStackAmount(stackId);
        }

        // PORTED_RVA: 0x603f244
        public IEnumerable<RawInventoryCell> GetEmptyCells()
        {
            return _inventories.GetCells(false);
        }

        // PORTED_RVA: 0x603f25c
        public int GetInventorySize()
        {
            return _inventories.GetSize();
        }

        // PORTED_RVA: 0x603f270
        public int GetFilledSize()
        {
            return _inventories.GetFilledSize();
        }

        // PORTED_RVA: 0x603f5c8
        public void Dispose()
        {
            _inventories.Dispose();
        }
    }
}
