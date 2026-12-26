using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryItemBehaviour
{
    public class RandomInventoryItemDescription
    {
        public string Item { get; }

        public object Data { get; }

        public float Weight { get; }

        public RandomInventoryItemDescription(IDictionary<string, object> descrNode)
        {
            Item = descrNode.GetString("item", "");
            Data = descrNode.TryGetNode("data");
            Weight = descrNode.GetFloat("weight");
        }
    }
}
