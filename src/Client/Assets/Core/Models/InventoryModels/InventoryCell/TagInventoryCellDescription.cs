using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class TagInventoryCellDescription : InventoryCellDescription
    {
        public string Tag { get; }

        public int EmptyPriority { get; }

        public int FullPriority { get; }

        public int NotFullPriority { get; }

        public TagInventoryCellDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Tag = descrNode.GetString("tag", "");
            FullPriority = descrNode.GetInt("full_priority");
            EmptyPriority = descrNode.GetInt("empty_priority");
            NotFullPriority = descrNode.GetInt("not_full_priority");
        }
    }
}
