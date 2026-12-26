// PORTED_CLASS: Unity.SB2420Texas.FSM.IErrorsManager
namespace Unity.SB2420Texas.FSM
{
    public interface IErrorsManager
    {
        bool CheckConsent(IConsentData consentData, ISB2420Settings settings);
        IErrorData GetErrorData(IConsentData data, ISB2420Settings settings);
    }
}
