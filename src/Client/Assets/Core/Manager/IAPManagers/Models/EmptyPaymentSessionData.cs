// PORTED_CLASS: Assets.Core.Manager.IAPManagers.Models.EmptyPaymentSessionData
namespace Assets.Core.Manager.IAPManagers.Models
{
    public class EmptyPaymentSessionData : global::Assets.Core.Manager.IAPManagers.Models.IPaymentSessionData
    {
        // PORTED_RVA: 0x58630e0
        // PORTED_RVA: 0x5863590
        public static global::Assets.Core.Manager.IAPManagers.Models.EmptyPaymentSessionData Instance { get; } = new global::Assets.Core.Manager.IAPManagers.Models.EmptyPaymentSessionData();

        // PORTED_RVA: 0x5863138
        public global::System.Collections.Generic.IDictionary<string, string> Payload { get; } = new global::System.Collections.Generic.Dictionary<string, string>();

        // PORTED_RVA: 0x5863140
        protected EmptyPaymentSessionData()
        {
            global::Assets.Core.Manager.IAPManagers.Models.TransactionPayloadConverter.FillPayload(Payload, null, string.Empty, "", -1L);
        }

        // PORTED_RVA: 0x586351c
        public global::System.ValueTuple<string, string> GetDescriptionIdAndName()
        {
            return new global::System.ValueTuple<string, string>("", "");
        }
    }
}
