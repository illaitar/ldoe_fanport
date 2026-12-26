// PORTED_CLASS: Assets.Core.Manager.Triggers.Description.QuickSlotEquippedTriggerDescription
using Extensions;

namespace Assets.Core.Manager.Triggers.Description
{
    public class QuickSlotEquippedTriggerDescription : global::Assets.Core.Manager.Triggers.Description.TriggerDescription
    {
        // PORTED_RVA: 0x57d4644
        // PORTED_RVA: 0x57d464c
        public string SlotId { get; private set; }

        // PORTED_RVA: 0x57d4654
        public QuickSlotEquippedTriggerDescription(string id, global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SlotId = descrNode.GetString("slot", "");
        }
    }
}
