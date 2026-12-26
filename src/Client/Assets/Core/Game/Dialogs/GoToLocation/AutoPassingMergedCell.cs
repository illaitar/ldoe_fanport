// PORTED_CLASS: Assets.Core.Game.Dialogs.GoToLocation.AutoPassingMergedCell
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Game.Dialogs.GoToLocation
{
    public class AutoPassingMergedCell
    {
        // PORTED_RVA: 0x50000dc
        // PORTED_RVA: 0x4ffe358
        public int Count { get; private set; }

        // PORTED_RVA: 0x4ffe368
        public List<string> CellIds { get; }

        // PORTED_RVA: 0x4ffe370
        public AutoPassingCellType CellType { get; }

        // PORTED_RVA: 0x4ffe2cc
        public AutoPassingMergedCell(AutoPassingCellType cellType)
        {
            CellIds = new List<string>();
            CellType = cellType;
        }

        // PORTED_RVA: 0x4ffe360
        public void AddCell(IInventoryCell cell)
        {
            CellIds.Add(cell.Id);
            Count += cell.Stack.GetAmount();
        }
    }
}
