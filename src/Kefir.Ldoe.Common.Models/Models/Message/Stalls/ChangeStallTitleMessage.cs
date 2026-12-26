// PORTED_CLASS: Models.Message.Stalls.ChangeStallTitleMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.Stalls
{
    public class ChangeStallTitleMessage : global::Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _title = new StringProperty("title");

        // PORTED_RVA: 0x8b25454
        public ChangeStallTitleMessage(string title) : base("change_stall_title")
        {
            AddProperties();
            _title.Value = title;
        }

        // PORTED_RVA: 0x8b2553c
        private void AddProperties()
        {
            _data.AddProperty(_title);
        }
    }
}
