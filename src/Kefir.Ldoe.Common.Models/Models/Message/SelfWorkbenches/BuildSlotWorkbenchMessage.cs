// PORTED_CLASS: Models.Message.SelfWorkbenches.BuildSlotWorkbenchMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.SelfWorkbenches
{
    public class BuildSlotWorkbenchMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _slotId = new StringProperty("slot_id");
        private readonly StringProperty _slotWorkbench = new StringProperty("slot_workbench");

        // PORTED_RVA: 0x8b261f4
        public BuildSlotWorkbenchMessage(string slotId, string slotWorkbench)
            : base("build_slot_workbench")
        {
            AddProperties();
            _slotId.Value = slotId;
            _slotWorkbench.Value = slotWorkbench;
        }

        // PORTED_RVA: 0x8b2633c
        private void AddProperties()
        {
            _data.AddProperty(_slotId);
            _data.AddProperty(_slotWorkbench);
        }
    }
}
