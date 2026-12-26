// PORTED_CLASS: Client.Helpers.UpgradeBuildingHelper
namespace Client.Helpers
{
    public static class UpgradeBuildingHelper
    {
        // PORTED_RVA: 0x4ebad3c
        public static global::System.ValueTuple<bool, global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription> GetBuildingUpgrader(global::Assets.Core.Manager.GameManager manager, string locationId, string buildingUid)
        {
            global::System.ValueTuple<bool, global::Assets.Core.Models.Builder.IBuilderModel, global::Assets.Core.Models.Builder.Building.IBuilding> pair = GetBuilderModelAndBuilding(manager, locationId, buildingUid);
            if (!pair.Item1)
            {
                return new global::System.ValueTuple<bool, global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription>(false, null);
            }

            bool found = manager.References.BuildingUpgraders.TryGetValue(pair.Item3.Description.UpgraderId, out global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription upgrader);
            return new global::System.ValueTuple<bool, global::Client.Models.Builder.Building.UpgradeResolvers.IBuildingUpgraderDescription>(found, upgrader);
        }

        // PORTED_RVA: 0x4ebaf24
        public static global::System.ValueTuple<bool, global::Assets.Core.Models.Builder.IBuilderModel, global::Assets.Core.Models.Builder.Building.IBuilding> GetBuilderModelAndBuilding(global::Assets.Core.Manager.GameManager manager, string locationId, string buildingUid)
        {
            if (string.IsNullOrEmpty(locationId))
            {
                return new global::System.ValueTuple<bool, global::Assets.Core.Models.Builder.IBuilderModel, global::Assets.Core.Models.Builder.Building.IBuilding>(false, null, null);
            }

            if (!manager.Player.Context.GlobalMap.TryGetLocation(locationId, out global::Assets.Core.Models.Users.LocationModel location))
            {
                return new global::System.ValueTuple<bool, global::Assets.Core.Models.Builder.IBuilderModel, global::Assets.Core.Models.Builder.Building.IBuilding>(false, null, null);
            }

            global::Assets.Core.Models.Builder.IBuilderModel builderModel = location.BuilderModel;
            if (builderModel == null)
            {
                return new global::System.ValueTuple<bool, global::Assets.Core.Models.Builder.IBuilderModel, global::Assets.Core.Models.Builder.Building.IBuilding>(false, null, null);
            }

            bool found = builderModel.Furnitures.TryGetBuilding(buildingUid, out global::Assets.Core.Models.Builder.Building.IBuilding building);
            return new global::System.ValueTuple<bool, global::Assets.Core.Models.Builder.IBuilderModel, global::Assets.Core.Models.Builder.Building.IBuilding>(found, builderModel, building);
        }

        // PORTED_RVA: 0x4ebb144
        public static bool TryGetBuildingsOrNextGrade(global::Client.Models.References.References references, global::Assets.Core.Models.Users.LocationModel locationModel, string buildingId, out global::System.Collections.Generic.IList<global::Assets.Core.Models.Builder.Building.IFurnitureBuilding> buildings)
        {
            while (true)
            {
                if (locationModel == null || string.IsNullOrEmpty(buildingId))
                {
                    buildings = null;
                    return false;
                }

                if (locationModel.BuilderModel.Furnitures.TypedBuildings.TryGetValue(buildingId, out buildings))
                {
                    return true;
                }

                string upgraderId = references.BuilderFurnitures[buildingId].UpgraderId;
                if (string.IsNullOrEmpty(upgraderId))
                {
                    return false;
                }

                buildingId = references.BuildingUpgraders[upgraderId].NextBuildingId;
            }
        }
    }
}
