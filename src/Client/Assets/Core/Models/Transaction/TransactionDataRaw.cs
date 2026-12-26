// PORTED_CLASS: Assets.Core.Models.Transaction.TransactionDataRaw
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Models.SerializableModels;

namespace Assets.Core.Models.Transaction
{
    public class TransactionDataRaw : ISerializableObject
    {
        private readonly string[] _serverPayloadKeys = new[] { "offer_id", "store_provider_id" };

        // PORTED_RVA: 0x5f6b1c4
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5f6b1cc
        public string ShopActionId { get; }

        // PORTED_RVA: 0x5f6b1d4
        public string OrderId { get; }

        // PORTED_RVA: 0x5f6b1dc
        public long Ts { get; }

        // PORTED_RVA: 0x5f6b1e4
        public IDictionary<string, string> Payload { get; }

        // PORTED_RVA: 0x5f6b1ec
        public TransactionDataRaw(string shopActionId, string orderId, long ts, IDictionary<string, string> payload)
        {
            ShopActionId = shopActionId;
            OrderId = orderId;
            Payload = payload;
            Ts = ts;
        }

        // PORTED_RVA: 0x5f6b314
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("timestamp", Ts);
            writer.NextValue();
            writer.WriteKey("metadata");
            if (Payload != null)
            {
                writer.WriteDictionaryStart();
                bool notFirst = false;
                foreach (KeyValuePair<string, string> pair in Payload)
                {
                    if (!_serverPayloadKeys.Contains(pair.Key) && !string.IsNullOrEmpty(pair.Value))
                    {
                        if (notFirst)
                        {
                            writer.NextValue();
                        }
                        writer.WriteKeyValue(pair.Key, pair.Value);
                        notFirst = true;
                    }
                }
                writer.WriteDictionaryEnd();
            }
            writer.WriteDictionaryEnd();
        }
    }
}
