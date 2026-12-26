// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.DriveTimeDurabilityInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class DriveTimeDurabilityInventoryStackDescription : DurabilityInventoryStackDescription
    {
        // PORTED_RVA: 0x5d7b8f0
        public double DecreaseTime { get; }

        // PORTED_RVA: 0x5d7b8f8
        public int DecreaseAmount { get; }

        // PORTED_RVA: 0x5d7b900
        public string NecessaryState { get; }

        // PORTED_RVA: 0x5d7b908
        public DriveTimeDurabilityInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DecreaseTime = descrNode.GetFloat("decrease_time", 0f);
            DecreaseAmount = descrNode.GetInt("decrease_amount", 0);
            NecessaryState = descrNode.GetString("necessary_state", "");
        }
    }
}
