// PORTED_CLASS: Models.NavigationGrid.NavGridColorsData.ObstacleLayerUtils
namespace Models.NavigationGrid.NavGridColorsData
{
    public static class ObstacleLayerUtils
    {
        // PORTED_RVA: 0x8b11f20
        public static int ToIndex(ObstacleLayer layer)
        {
            byte b = (byte)layer;
            if (b == 0)
            {
                return -1;
            }
            int num = 0;
            while ((b & 1) == 0)
            {
                num++;
                b >>= 1;
            }
            return num;
        }

        // PORTED_RVA: 0x8b11d58
        public static ObstacleLayer FromIndex(int index)
        {
            if (index < 0 || index >= 8)
            {
                return ObstacleLayer.None;
            }
            return (ObstacleLayer)(1 << index);
        }
    }
}
