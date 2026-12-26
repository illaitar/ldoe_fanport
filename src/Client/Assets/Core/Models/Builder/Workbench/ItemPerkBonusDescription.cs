// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.ItemPerkBonusDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class ItemPerkBonusDescription : Description.Description
    {
        public string Stack { get; }
        public string WeightResource { get; }
        public int Amount { get; }

        // PORTED_RVA: 0x5e83dac
        public ItemPerkBonusDescription(string id, string stack, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Stack = stack;
            WeightResource = descrNode.GetString("weight_resource");
            Amount = descrNode.GetInt("amount");
        }
    }
}
