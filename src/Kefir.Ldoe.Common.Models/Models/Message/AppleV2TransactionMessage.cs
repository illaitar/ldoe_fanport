// PORTED_CLASS: Models.Message.AppleV2TransactionMessage
using Framework.Legacy.Core.Property;

namespace Models.Message
{
    public class AppleV2TransactionMessage : TransactionMessage
    {
        private readonly ByteArrayProperty _jws = new ByteArrayProperty("jws");
        private readonly ByteArrayProperty _guid = new ByteArrayProperty("guid");

        // PORTED_RVA: 0x8b18130
        public AppleV2TransactionMessage(string transaction, byte[] jws, byte[] guid)
            : base("apple_v2_transaction", transaction)
        {
            _jws.Value = jws;
            _guid.Value = guid;
            AddProperties();
        }

        // PORTED_RVA: 0x8b1827c
        private void AddProperties()
        {
            _data.AddProperty(_jws);
            _data.AddProperty(_guid);
        }
    }
}
