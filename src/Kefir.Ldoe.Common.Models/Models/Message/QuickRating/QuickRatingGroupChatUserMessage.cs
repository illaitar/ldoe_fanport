// PORTED_CLASS: Models.Message.QuickRating.QuickRatingGroupChatUserMessage
using Framework.Legacy.Core.Property;

namespace Models.Message.QuickRating
{
    public class QuickRatingGroupChatUserMessage : Framework.Legacy.Core.Message.Message
    {
        private readonly StringProperty _text = new StringProperty("text");

        // PORTED_RVA: 0x8b26d0c
        public QuickRatingGroupChatUserMessage(string text)
            : base("quick_rating_group_chat_user")
        {
            AddProperties();
            _text.Value = text;
        }

        // PORTED_RVA: 0x8b26df4
        private void AddProperties()
        {
            _data.AddProperty(_text);
        }
    }
}
