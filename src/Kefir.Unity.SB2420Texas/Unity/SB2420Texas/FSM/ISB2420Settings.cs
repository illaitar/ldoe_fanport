// PORTED_CLASS: Unity.SB2420Texas.FSM.ISB2420Settings
namespace Unity.SB2420Texas.FSM
{
    public interface ISB2420Settings
    {
        bool IsTest { get; }
        GoogleConsentStatusEnum GoogleTestUserStatus { get; }
        int GoogleTestAgeLower { get; }
        int GoogleTestAgeUpper { get; }
        long GoogleTestApprovalDateInSeconds { get; }
        string GoogleTestInstallId { get; }
        GoogleErrorCodeEnum GoogleTestErrorCode { get; }
        bool GoogleCustomRequestErrorSuccessNullResponse { get; }
        bool GoogleCustomRequestErrorSuccessParsingException { get; }
        bool GoogleCustomRequestErrorFailWithErrorCode { get; }
        bool GoogleCustomRequestErrorFailUnhandled { get; }
        IosConsentStatusEnum IosTestUserStatus { get; }
        int IosTestAgeLower { get; }
        int IosTestAgeUpper { get; }
        IosAgeRangeDeclarationEnum IosTestAgeRangeDeclaration { get; }
        int IosTestActiveParentalControls { get; }
        bool IosCustomRequestErrorDeclaredAgeRangeUnavailable { get; }
        bool IosCustomRequestErrorUiViewControllerIsNull { get; }
        bool IosCustomRequestErrorOsOutdated { get; }
        bool IosCustomRequestErrorRequestException { get; }
        bool IosCustomRequestErrorUnknownUserStatus { get; }
        string SamsungTestUserStatus { get; }
        int SamsungTestAgeLower { get; }
        int SamsungTestAgeUpper { get; }
        string SamsungTestApprovalDate { get; }
        string SamsungTestInstallId { get; }
        bool SamsungCustomRequestErrorProviderUnavailable { get; }
        bool SamsungCustomRequestErrorRequestException { get; }
        bool SamsungCustomRequestErrorRequestNullResponse { get; }
        bool SamsungCustomRequestErrorRequestFailResultCode { get; }
    }
}
