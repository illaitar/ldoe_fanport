// PORTED_CLASS: Models.Message.TakeInboxItemInBattleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class TakeInboxItemInBattleMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _item = new StringProperty("item");
        private readonly IntProperty _amount = new IntProperty("amount", 0);
        private readonly StringProperty _slot = new StringProperty("slot");

        // PORTED_RVA: 0x8b234b8
        public TakeInboxItemInBattleMessage(string item, int amount, string slot) : base("take_inbox_item_in_battle")
        {
            AddProperties();
            _item.Value = item;
            _amount.Value = amount;
            _slot.Value = slot;
        }

        // PORTED_RVA: 0x8b2368c
        private void AddProperties()
        {
            _data.AddProperty(_item);
            _data.AddProperty(_amount);
            _data.AddProperty(_slot);
        }
    }
}
