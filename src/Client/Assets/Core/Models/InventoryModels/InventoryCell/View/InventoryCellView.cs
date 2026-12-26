using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryCell.View
{
    public class InventoryCellView
    {
        public readonly int MaxAmount;

        public string Id { get; }

        public int Bodypart { get; }

        public InventoryCellView(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Bodypart = descrNode.GetInt("bodypart", -1);
            MaxAmount = descrNode.GetInt("max_amount");
        }
    }
}
