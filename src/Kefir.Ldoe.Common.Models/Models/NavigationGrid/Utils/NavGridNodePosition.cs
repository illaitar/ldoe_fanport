// PORTED_CLASS: Models.NavigationGrid.Utils.NavGridNodePosition
namespace Models.NavigationGrid.Utils
{
    public struct NavGridNodePosition
    {
        private readonly int _cellIndexX;
        private readonly int _cellIndexY;
        private readonly byte _nodeIndex;

        // PORTED_RVA: 0x8b0d50c
        public int CellIndexX => _cellIndexX;

        // PORTED_RVA: 0x8b0d514
        public int CellIndexY => _cellIndexY;

        // PORTED_RVA: 0x8b0d51c
        public byte NodeIndex => _nodeIndex;

        // PORTED_RVA: 0x8b0d500
        public NavGridNodePosition(int cellIndexX, int cellIndexY, byte nodeIndex)
        {
            _cellIndexX = cellIndexX;
            _cellIndexY = cellIndexY;
            _nodeIndex = nodeIndex;
        }
    }
}
