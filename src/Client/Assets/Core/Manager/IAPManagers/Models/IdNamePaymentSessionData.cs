// PORTED_CLASS: Assets.Core.Manager.IAPManagers.Models.IdNamePaymentSessionData
namespace Assets.Core.Manager.IAPManagers.Models
{
    public class IdNamePaymentSessionData : global::Assets.Core.Manager.IAPManagers.Models.IPaymentSessionData
    {
        private readonly string _descriptionId;
        private readonly string _name;

        // PORTED_RVA: 0x5863710
        public global::System.Collections.Generic.IDictionary<string, string> Payload { get; } = new global::System.Collections.Generic.Dictionary<string, string>();

        // PORTED_RVA: 0x5863718
        public IdNamePaymentSessionData(string descriptionId, string name)
        {
            global::Assets.Core.Manager.IAPManagers.Models.TransactionPayloadConverter.FillPayload(Payload, null, string.Empty, "", -1L);
            _descriptionId = descriptionId;
            _name = name;
        }

        // PORTED_RVA: 0x5863810
        public global::System.ValueTuple<string, string> GetDescriptionIdAndName()
        {
            return new global::System.ValueTuple<string, string>(_descriptionId, _name);
        }
    }
}
