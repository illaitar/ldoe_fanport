// PORTED_CLASS: Terrain.TerrainPainter
namespace Terrain
{
    public static class TerrainPainter
    {
        private static global::UnityEngine.Color[] _colors;
        private static int _resolution;
        private static float _density;

        // PORTED_RVA: 0x543ddbc
        public static global::UnityEngine.Color[] GetColors()
        {
            return _colors;
        }

        // PORTED_RVA: 0x543de04
        public static void SetColors(global::UnityEngine.Color[] colors, int resolution, float density = 1f)
        {
            _colors = colors;
            _resolution = resolution;
            _density = density;
        }

        // PORTED_RVA: 0x543de88
        public static void ApplyShape(global::Terrain.Shape shape)
        {
            shape.Apply(_colors, _resolution, _density);
        }

        // PORTED_RVA: 0x543def0
        public static void ApplyMultipleShapes(global::Terrain.Shape[] shapes)
        {
            for (int i = 0; i < shapes.Length; i++)
            {
                shapes[i].Apply(_colors, _resolution, _density);
            }
        }

        // PORTED_RVA: 0x543c68c
        public static global::UnityEngine.Vector2Int GetNearest2DIndex(global::UnityEngine.Vector2 point, int sizeX, int sizeY)
        {
            int x = sizeX - global::UnityEngine.Mathf.RoundToInt((point.x + (sizeX / 2f) * _density) / _density);
            int y = sizeY - global::UnityEngine.Mathf.RoundToInt((point.y + (sizeY / 2f) * _density) / _density);
            return new global::UnityEngine.Vector2Int(
                global::UnityEngine.Mathf.Clamp(x, 0, sizeX - 1),
                global::UnityEngine.Mathf.Clamp(y, 0, sizeY - 1));
        }

        // PORTED_RVA: 0x543df98
        public static int GetNearestIndex(global::UnityEngine.Vector2 point, int sizeX, int sizeY)
        {
            global::UnityEngine.Vector2Int idx = GetNearest2DIndex(point, sizeX, sizeY);
            return idx.x + idx.y * sizeX;
        }

        // PORTED_RVA: 0x543dfb4
        [global::UnityEngine.RuntimeInitializeOnLoadMethodAttribute(global::UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _colors = null;
            _resolution = 0;
            _density = 0f;
        }
    }
}
