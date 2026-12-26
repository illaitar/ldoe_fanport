// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.NewInventoryStackAnalyticsDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class NewInventoryStackAnalyticsDescription
    {
        // PORTED_RVA: 0x5d7f370
        public string Category { get; }

        // PORTED_RVA: 0x5d7f378
        public string Action { get; }

        // PORTED_RVA: 0x5d7f380
        public int Value { get; }

        // PORTED_RVA: 0x5d7f388
        public bool SendAmount { get; }

        // PORTED_RVA: 0x5d7e10c
        public NewInventoryStackAnalyticsDescription(IDictionary<string, object> descrNode)
        {
            Category = descrNode.GetString("category", "");
            Action = descrNode.GetString("action", "");
            Value = descrNode.GetInt("value", 0);
            SendAmount = descrNode.GetBool("send_amount", false);
        }
    }
}
