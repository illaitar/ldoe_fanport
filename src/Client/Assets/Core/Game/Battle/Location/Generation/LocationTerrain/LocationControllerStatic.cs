// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerStatic
namespace Assets.Core.Game.Battle.Location.Generation.LocationTerrain
{
    public static class LocationControllerStatic
    {
        // PORTED_RVA: 0x4b5e91c
        public static int ObjectsSlotsSortZoneA(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot a, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot b)
        {
            if (a.ValueA > b.ValueA)
            {
                return -1;
            }
            if (b.ValueA > a.ValueA)
            {
                return 1;
            }
            return 0;
        }

        // PORTED_RVA: 0x4b5e95c
        public static int ObjectsSlotsSortZoneB(global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot a, global::Assets.Core.Game.Battle.Location.Generation.LocationTerrain.LocationControllerGeneratorObjectSlot b)
        {
            if (a.ValueB > b.ValueB)
            {
                return -1;
            }
            if (b.ValueB > a.ValueB)
            {
                return 1;
            }
            return 0;
        }

        // PORTED_RVA: 0x4b5e99c
        public static int GrassInfosSortOrder(global::Assets.Core.Game.Battle.Location.Generation.ProceduralHelper.GrassInfo a, global::Assets.Core.Game.Battle.Location.Generation.ProceduralHelper.GrassInfo b)
        {
            if (a.OrderZ < b.OrderZ)
            {
                return 1;
            }
            if (a.OrderZ > b.OrderZ)
            {
                return -1;
            }
            if (a.OrderX < b.OrderX)
            {
                return -1;
            }
            if (b.OrderX < a.OrderX)
            {
                return 1;
            }
            return 0;
        }
    }
}
