// PORTED_CLASS: Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.BuildingRaidTarget
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Core.Models.Typed;

namespace Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget
{
    public class BuildingRaidTarget : global::Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget.RaidTarget
    {
        private readonly global::Assets.Core.Models.Builder.Building.IBuilding _building;
        private readonly global::Assets.Core.Models.InventoryModels.IInventories _inventories;

        public global::Assets.Core.Models.Builder.Building.IBuilding Building
        {
            // PORTED_RVA: 0x5ed60c8
            get => _building;
        }

        public override global::Assets.Core.Models.InventoryModels.IInventories Inventories
        {
            // PORTED_RVA: 0x5ed60d0
            get => _inventories;
        }

        // PORTED_RVA: 0x5ecc050
        public BuildingRaidTarget(global::Client.Models.References.References references, global::Assets.Core.Models.Builder.Building.IBuilding building)
            : base(references)
        {
            _building = building;
            var lootable = global::Assets.Core.Factory.FactoryManager.Factory.Build<global::Assets.Core.Models.Builder.RaidGraph.LootableBuildingWrappers.ILootableBuilding>(((ITyped)building.Description).Type, building);
            _inventories = lootable != null
                ? lootable.LootableInventories
                : new global::Assets.Core.Models.InventoryModels.Inventories(null, false, new global::System.Collections.Generic.Dictionary<string, object>());
        }

        // PORTED_RVA: 0x5ed5afc
        public override float GetRadius()
        {
            return _building.Description.Radius;
        }

        // PORTED_RVA: 0x5ed5c18
        public override global::UnityEngine.Vector3 GetCoordinates(global::Assets.Core.Models.Users.LocationModel location)
        {
            return GetGridCellPosition(location);
        }

        // PORTED_RVA: 0x5ed5c1c
        public global::UnityEngine.Vector3 GetGridCellPosition(global::Assets.Core.Models.Users.LocationModel location)
        {
            return GetBuildingGridHelper(location).GetGridCellPosition(global::Assets.Core.Game.Battle.Builder.BuilderController.GetViewCoords(_building));
        }

        // PORTED_RVA: 0x5ed5d18
        private global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.IBuildingGridHelper GetBuildingGridHelper(global::Assets.Core.Models.Users.LocationModel location)
        {
            var builderModel = location.BuilderModel;
            if (builderModel.Foundations.ContainsBuilding(_building))
            {
                return new global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.FoundationGridHelper(location.Description);
            }
            if (builderModel.Walls.ContainsBuilding(_building))
            {
                return new global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.WallGridHelper(location);
            }
            return new global::Assets.Core.Game.Battle.Builder.BuilderGridHelpers.FurnitureGridHelper(location);
        }

        // PORTED_RVA: 0x5ed5fc0
        public override void SetRaided(global::Assets.Core.Models.Users.Player player, global::Assets.Core.Models.Users.LocationModel location)
        {
            if (_building is global::Assets.Core.Models.Builder.Building.ContainerFurnitureBuilding container)
            {
                container.DamageBuilding(player, location, container.GetHealth(location), false, "raid", string.Empty);
            }
        }
    }
}
