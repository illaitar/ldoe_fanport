// PORTED_CLASS: Assets.Core.Manager.IAPManagers.Models.GiftPaymentSessionData
namespace Assets.Core.Manager.IAPManagers.Models
{
    public class GiftPaymentSessionData : global::Assets.Core.Manager.IAPManagers.Models.IPaymentSessionData
    {
        // PORTED_RVA: 0x58635f4
        public global::System.Collections.Generic.IDictionary<string, string> Payload { get; } = new global::System.Collections.Generic.Dictionary<string, string>();

        // PORTED_RVA: 0x58635fc
        public GiftPaymentSessionData(string destinationTagName, long destinationTagIndex)
        {
            global::Assets.Core.Manager.IAPManagers.Models.TransactionPayloadConverter.FillPayload(Payload, null, "", destinationTagName, destinationTagIndex);
        }

        // PORTED_RVA: 0x58636c4
        public global::System.ValueTuple<string, string> GetDescriptionIdAndName()
        {
            throw new global::System.NotImplementedException("Gift description id and name are not implemented in GiftPaymentSessionData");
        }
    }
}
