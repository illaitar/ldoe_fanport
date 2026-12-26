// PORTED_CLASS: Models.Message.SelfWorkbenches.DestroySlotWorkbenchMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.SelfWorkbenches
{
    public class DestroySlotWorkbenchMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _slotId = new StringProperty("slot_id");

        // PORTED_RVA: 0x8b263f4
        public DestroySlotWorkbenchMessage(string slotId)
            : base("destroy_slot_workbench")
        {
            AddProperties();
            _slotId.Value = slotId;
        }

        // PORTED_RVA: 0x8b264dc
        private void AddProperties()
        {
            _data.AddProperty(_slotId);
        }
    }
}
