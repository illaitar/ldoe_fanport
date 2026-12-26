namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class InventoryCellInfo
    {
        public int PartIndex { get; private set; }

        public int CellIndex { get; private set; }

        public IInventoryCell Cell { get; private set; }

        public InventoryCellInfo(int partIndex, int cellIndex, IInventoryCell cell)
        {
            Cell = cell;
            PartIndex = partIndex;
            CellIndex = cellIndex;
        }
    }
}
