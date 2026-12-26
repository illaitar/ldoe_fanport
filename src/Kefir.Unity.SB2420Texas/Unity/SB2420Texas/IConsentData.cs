// PORTED_CLASS: Unity.SB2420Texas.IConsentData
namespace Unity.SB2420Texas
{
    public interface IConsentData
    {
        bool IsConsentGiven();
        bool IsConsentDeclined();
        bool IsConsentRetryRequested();
    }
}
