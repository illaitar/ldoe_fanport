// PORTED_CLASS: Client.Models.Builder.BuilderHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Models.Builder;
using Models.Model.PrimitiveBuilder.Descriptions;

namespace Client.Models.Builder
{
    public static class BuilderHelper
    {
        // PORTED_RVA: 0x4d7b174
        public static BuildingType GetBuildingTypeByStringType(string stringType)
        {
            if (stringType == "foundation")
            {
                return BuildingType.Foundation;
            }
            if (stringType == "wall")
            {
                return BuildingType.Wall;
            }
            if (stringType == "furniture")
            {
                return BuildingType.Furniture;
            }
            if (stringType == "pipes")
            {
                return BuildingType.Pipes;
            }
            if (stringType == "wires")
            {
                return BuildingType.Wires;
            }
            if (stringType == "wall_decor")
            {
                return BuildingType.WallDecor;
            }
            throw new Exception("There is no '" + stringType + "' building type");
        }

        // PORTED_RVA: 0x4d7b328
        public static bool TryConvertStringToECheckBuilding(string stringError, out ECheckBuilding enumError)
        {
            switch (stringError)
            {
                case "ok":
                    enumError = ECheckBuilding.OK;
                    return true;
                case "default_error":
                    enumError = ECheckBuilding.ERROR;
                    return true;
                case "price":
                    enumError = ECheckBuilding.ERROR_PRICE;
                    return true;
                case "requirement":
                    enumError = ECheckBuilding.ERROR_REQUIREMENT;
                    return true;
                case "room_requirement":
                    enumError = ECheckBuilding.ERROR_ROOM_REQUIREMENT;
                    return true;
                case "move_requirement":
                    enumError = ECheckBuilding.ERROR_MOVE_REQUIREMENT;
                    return true;
                case "inventory_is_full":
                    enumError = ECheckBuilding.ERROR_NO_INVENTORY_PLACE;
                    return true;
                case "not_pickable":
                    enumError = ECheckBuilding.ERROR_NOT_PICKABLE;
                    return true;
                case "not_empty":
                    enumError = ECheckBuilding.ERROR_SOMETHING_INSIDE;
                    return true;
                case "broken":
                    enumError = ECheckBuilding.ERROR_BROKEN;
                    return true;
                case "limit":
                    enumError = ECheckBuilding.ERROR_LIMIT;
                    return true;
                case "place":
                    enumError = ECheckBuilding.ERROR_PLACE;
                    return true;
                case "foundation_level":
                    enumError = ECheckBuilding.ERROR_FOUNDAMENT_LEVEL;
                    return true;
                case "wall_level":
                    enumError = ECheckBuilding.ERROR_WALL_LEVEL;
                    return true;
                case "intersection_furniture_and_wall_decor":
                    enumError = ECheckBuilding.ERROR_INTERSECTION_FURNITURE_AND_WALL_DECOR;
                    return true;
                case "furniture_on_foundation":
                    enumError = ECheckBuilding.ERROR_FURNITURE_ON_FOUNDATION;
                    return true;
                case "unremovable_wall_on_foundation":
                    enumError = ECheckBuilding.ERROR_UNREMOVABLE_WALL_ON_FOUNDATION;
                    return true;
                case "wall_decor_on_wall":
                    enumError = ECheckBuilding.ERROR_WALL_DECOR_ON_WALL;
                    return true;
                case "pipe_is_blocked":
                    enumError = ECheckBuilding.ERROR_PIPE_IS_BLOCKED;
                    return true;
                case "workbench_is_working":
                    enumError = ECheckBuilding.ERROR_WORKBENCH_IS_WORKING;
                    return true;
                case "cell_locked":
                    enumError = ECheckBuilding.ERROR_CELL_LOCKED;
                    return true;
                case "cell_disabled":
                    enumError = ECheckBuilding.ERROR_CELL_DISABLED;
                    return true;
                case "wall_decor_on_wall_pick_up":
                    enumError = ECheckBuilding.ERROR_WALL_DECOR_ON_WALL_PICK_UP;
                    return true;
                case "furniture_on_foundation_pick_up":
                    enumError = ECheckBuilding.ERROR_FURNITURE_ON_FOUNDATION_PICK_UP;
                    return true;
                case "supporting_wall_on_foundation_pick_up":
                    enumError = ECheckBuilding.ERROR_SUPPORTING_WALL_ON_FOUNDATION_PICK_UP;
                    return true;
                default:
                    enumError = ECheckBuilding.OK;
                    return false;
            }
        }

        // PORTED_RVA: 0x4d7ba90
        public static string ConvertECheckBuildingToString(ECheckBuilding enumError)
        {
            switch (enumError)
            {
                case ECheckBuilding.OK:
                    return "ok";
                case ECheckBuilding.ERROR:
                    return "default_error";
                case ECheckBuilding.ERROR_PRICE:
                    return "price";
                case ECheckBuilding.ERROR_REQUIREMENT:
                    return "requirement";
                case ECheckBuilding.ERROR_ROOM_REQUIREMENT:
                    return "room_requirement";
                case ECheckBuilding.ERROR_MOVE_REQUIREMENT:
                    return "move_requirement";
                case ECheckBuilding.ERROR_NO_INVENTORY_PLACE:
                    return "inventory_is_full";
                case ECheckBuilding.ERROR_NOT_PICKABLE:
                    return "not_pickable";
                case ECheckBuilding.ERROR_SOMETHING_INSIDE:
                    return "not_empty";
                case ECheckBuilding.ERROR_BROKEN:
                    return "broken";
                case ECheckBuilding.ERROR_LIMIT:
                    return "limit";
                case ECheckBuilding.ERROR_PLACE:
                    return "place";
                case ECheckBuilding.ERROR_FOUNDAMENT_LEVEL:
                    return "foundation_level";
                case ECheckBuilding.ERROR_WALL_LEVEL:
                    return "wall_level";
                case ECheckBuilding.ERROR_INTERSECTION_FURNITURE_AND_WALL_DECOR:
                    return "intersection_furniture_and_wall_decor";
                case ECheckBuilding.ERROR_FURNITURE_ON_FOUNDATION:
                    return "furniture_on_foundation";
                case ECheckBuilding.ERROR_UNREMOVABLE_WALL_ON_FOUNDATION:
                    return "unremovable_wall_on_foundation";
                case ECheckBuilding.ERROR_WALL_DECOR_ON_WALL:
                    return "wall_decor_on_wall";
                case ECheckBuilding.ERROR_PIPE_IS_BLOCKED:
                    return "pipe_is_blocked";
                case ECheckBuilding.ERROR_WORKBENCH_IS_WORKING:
                    return "workbench_is_working";
                case ECheckBuilding.ERROR_CELL_LOCKED:
                    return "cell_locked";
                case ECheckBuilding.ERROR_CELL_DISABLED:
                    return "cell_disabled";
                case ECheckBuilding.ERROR_WALL_DECOR_ON_WALL_PICK_UP:
                    return "wall_decor_on_wall_pick_up";
                case ECheckBuilding.ERROR_FURNITURE_ON_FOUNDATION_PICK_UP:
                    return "furniture_on_foundation_pick_up";
                case ECheckBuilding.ERROR_SUPPORTING_WALL_ON_FOUNDATION_PICK_UP:
                    return "supporting_wall_on_foundation_pick_up";
                default:
                    throw new ArgumentOutOfRangeException("enumError", enumError, null);
            }
        }
    }
}
