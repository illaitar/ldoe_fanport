// PORTED_CLASS: Unity.SB2420Texas.IPlatformImplementer
namespace Unity.SB2420Texas
{
    public interface IPlatformImplementer
    {
        void RequestConsent();
        RequestStateEnum GetRequestState();
        IConsentData GetConsentData();
        void RequestTestConsent(IConsentData data);
    }
}
