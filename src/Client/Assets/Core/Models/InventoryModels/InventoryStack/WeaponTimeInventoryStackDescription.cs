// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.WeaponTimeInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class WeaponTimeInventoryStackDescription : WeaponInventoryStackDescription
    {
        // PORTED_RVA: 0x5da80b8
        public double Time { get; }

        // PORTED_RVA: 0x5da80c0
        public WeaponTimeInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Time = descrNode.GetDouble("time", 0.0);
        }
    }
}
