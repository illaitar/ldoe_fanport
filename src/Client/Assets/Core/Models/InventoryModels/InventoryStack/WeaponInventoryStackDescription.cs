// PORTED_CLASS: Assets.Core.Models.InventoryModels.InventoryStack.WeaponInventoryStackDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryStack
{
    public class WeaponInventoryStackDescription : DurabilityInventoryStackDescription
    {
        // PORTED_RVA: 0x5da7708
        public List<string> Slots { get; }

        // PORTED_RVA: 0x5da2eb8
        public WeaponInventoryStackDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Slots = descrNode.GetStringList("slots");
        }
    }
}
