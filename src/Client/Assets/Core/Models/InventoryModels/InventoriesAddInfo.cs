using System.Collections.Generic;
using Assets.Core.Models.InventoryModels.InventoryCell;

namespace Assets.Core.Models.InventoryModels
{
    public struct InventoriesAddInfo
    {
        public bool Result { get; }

        public int AddedCount { get; }

        public List<InventoryCellInfo> MergedCellInfos { get; }

        public InventoryCellInfo AddedCellInfo { get; }

        public InventoriesAddInfo(bool result, int addedCount, List<InventoryCellInfo> mergedCellInfos, InventoryCellInfo addedCellInfo)
        {
            Result = result;
            AddedCount = addedCount;
            MergedCellInfos = mergedCellInfos;
            AddedCellInfo = addedCellInfo;
        }
    }
}
