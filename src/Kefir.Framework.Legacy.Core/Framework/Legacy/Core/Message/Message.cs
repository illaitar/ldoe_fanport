// PORTED_CLASS: Framework.Legacy.Core.Message.Message
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Core.Typed;

namespace Framework.Legacy.Core.Message
{
    public class Message : Replicated<ArrayProperty>, IMessage, IProperty, IIdentified, ITyped
    {
        private readonly StringProperty _type = new StringProperty("type");

        public string Type
        {
            // PORTED_RVA: 0x88ed958
            get => _type.Value;
        }

        // PORTED_RVA: 0x88ed7d4
        public Message()
            : base(new ArrayProperty(null))
        {
            _data.AddProperty(_type);
        }

        // PORTED_RVA: 0x88ed8f8
        public Message(string type)
            : this()
        {
            _type.Value = type;
        }
    }
}
