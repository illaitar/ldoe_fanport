// PORTED_CLASS: Unity.SB2420Texas.Sb2420Texas
namespace Unity.SB2420Texas
{
    public class Sb2420Texas
    {
        private readonly IPlatformImplementer _implementer;

        // PORTED_RVA: 0x8c5a7ec
        public Sb2420Texas(IPlatformImplementer implementer)
        {
            _implementer = implementer;
        }

        // PORTED_RVA: 0x8c5a81c
        public void RequestConsent()
        {
            _implementer.RequestConsent();
        }

        // PORTED_RVA: 0x8c5a8bc
        public void RequestTestConsent(IConsentData data)
        {
            _implementer.RequestTestConsent(data);
        }

        // PORTED_RVA: 0x8c5a968
        public RequestStateEnum GetRequestState()
        {
            return _implementer.GetRequestState();
        }

        // PORTED_RVA: 0x8c5aa0c
        public IConsentData GetConsentData()
        {
            return _implementer.GetConsentData();
        }
    }
}
