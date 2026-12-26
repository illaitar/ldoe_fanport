// PORTED_CLASS: LdoeClient.Models.Builder.BuilderGridValue
namespace LdoeClient.Models.Builder
{
    public struct BuilderGridValue
    {
        // PORTED_RVA: 0x89edcc0
        public int Width { get; }

        // PORTED_RVA: 0x89edcc8
        public int Height { get; }

        // PORTED_RVA: 0x89edcd0
        public float CellSize { get; }

        // PORTED_RVA: 0x89edcd8
        public float StartX { get; }

        // PORTED_RVA: 0x89edce0
        public float StartY { get; }

        // PORTED_RVA: 0x89eda90
        public BuilderGridValue(int width, int height, float cellSize, float startX, float startY)
        {
            Width = width;
            Height = height;
            CellSize = cellSize;
            StartX = startX;
            StartY = startY;
        }
    }
}
