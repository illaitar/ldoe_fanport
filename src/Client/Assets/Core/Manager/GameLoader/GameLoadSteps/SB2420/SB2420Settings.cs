using global::Extensions;

namespace Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420
{
    public class SB2420Settings : global::Unity.SB2420Texas.FSM.ISB2420Settings
    {
        private const string _contentViewId = "sb2420_texas";

        public string SB2420TexasEnabledRequirementId { get; }
        public bool ShowWarningDialog { get; }
        public bool IsTest { get; }
        public global::Unity.SB2420Texas.FSM.SB2420PlatformEnum TestPlatform { get; }
        public global::Unity.SB2420Texas.GoogleConsentStatusEnum GoogleTestUserStatus { get; }
        public int GoogleTestAgeLower { get; }
        public int GoogleTestAgeUpper { get; }
        public long GoogleTestApprovalDateInSeconds { get; }
        public string GoogleTestInstallId { get; }
        public global::Unity.SB2420Texas.GoogleErrorCodeEnum GoogleTestErrorCode { get; }
        public bool GoogleCustomRequestErrorSuccessNullResponse { get; }
        public bool GoogleCustomRequestErrorSuccessParsingException { get; }
        public bool GoogleCustomRequestErrorFailWithErrorCode { get; }
        public bool GoogleCustomRequestErrorFailUnhandled { get; }
        public string GoogleCustomRequestErrorSuccessNullResponseTerm { get; }
        public string GoogleCustomRequestErrorSuccessParsingExceptionTerm { get; }
        public string GoogleCustomRequestErrorFailUnhandledTerm { get; }
        public string GoogleApiNotAvailableTerm { get; }
        public string GooglePlayStoreNotFoundTerm { get; }
        public string GoogleNetworkErrorTerm { get; }
        public string GooglePlayServiceNotFoundTerm { get; }
        public string GoogleCannotBindToServerTerm { get; }
        public string GooglePlayStoreVersionOutdatedTerm { get; }
        public string GooglePlayServicesVersionOutdatedTerm { get; }
        public string GoogleClientTransientErrorTerm { get; }
        public string GoogleAppNotOwnedTerm { get; }
        public string GoogleInternalErrorTerm { get; }
        public global::Unity.SB2420Texas.IosConsentStatusEnum IosTestUserStatus { get; }
        public int IosTestAgeLower { get; }
        public int IosTestAgeUpper { get; }
        public global::Unity.SB2420Texas.IosAgeRangeDeclarationEnum IosTestAgeRangeDeclaration { get; }
        public int IosTestActiveParentalControls { get; }
        public bool IosCustomRequestErrorDeclaredAgeRangeUnavailable { get; }
        public bool IosCustomRequestErrorUiViewControllerIsNull { get; }
        public bool IosCustomRequestErrorOsOutdated { get; }
        public bool IosCustomRequestErrorRequestException { get; }
        public bool IosCustomRequestErrorUnknownUserStatus { get; }
        public string IosCustomRequestErrorDeclaredAgeRangeUnavailableTerm { get; }
        public string IosCustomRequestErrorUiViewControllerIsNullTerm { get; }
        public string IosCustomRequestErrorOsOutdatedTerm { get; }
        public string IosCustomRequestErrorRequestExceptionTerm { get; }
        public string IosCustomRequestErrorUnknownUserStatusTerm { get; }
        public string SamsungTestUserStatus { get; }
        public int SamsungTestAgeLower { get; }
        public int SamsungTestAgeUpper { get; }
        public string SamsungTestApprovalDate { get; }
        public string SamsungTestInstallId { get; }
        public bool SamsungCustomRequestErrorProviderUnavailable { get; }
        public bool SamsungCustomRequestErrorRequestException { get; }
        public bool SamsungCustomRequestErrorRequestNullResponse { get; }
        public bool SamsungCustomRequestErrorRequestFailResultCode { get; }
        public string SamsungCustomRequestErrorProviderUnavailableTerm { get; }
        public string SamsungCustomRequestErrorRequestExceptionTerm { get; }
        public string SamsungCustomRequestErrorRequestNullResponseTerm { get; }
        public string SamsungCustomRequestErrorRequestFailResultCodeTerm { get; }
        public string DialogHeaderTerm { get; }
        public string DialogButtonTerm { get; }
        public string SupervisedApprovalPendingTerm { get; }
        public string SupervisedApprovalDeniedTerm { get; }
        public string SupervisedApprovalUnknownTerm { get; }
        public string AgeLowerTerm { get; }
        public string SupervisedApprovalUnhandledTerm { get; }
        public string GoogleErrorCodeUnhandledTerm { get; }

        public SB2420Settings(global::Assets.Core.Models.Content.ContentViews contentViews)
        {
            global::System.Collections.Generic.IDictionary<string, object> paramsNode =
                contentViews.TryGetValue(_contentViewId, out global::Assets.Core.Models.Content.ContentView contentView)
                    ? contentView.ParamsNode
                    : new global::System.Collections.Generic.Dictionary<string, object>();

            SB2420TexasEnabledRequirementId = paramsNode.GetString("SB2420TexasEnabledRequirementId", "");
            ShowWarningDialog = paramsNode.GetBool("ShowWarningDialog", true);
            IsTest = paramsNode.GetBool("IsTest", false);
            GoogleTestUserStatus = (global::Unity.SB2420Texas.GoogleConsentStatusEnum)paramsNode.GetInt("GoogleTestUserStatus", -1);
            TestPlatform = (global::Unity.SB2420Texas.FSM.SB2420PlatformEnum)paramsNode.GetInt("TestUserPlatform", 0);
            GoogleTestAgeLower = paramsNode.GetInt("GoogleTestAgeLower", -1);
            GoogleTestAgeUpper = paramsNode.GetInt("GoogleTestAgeUpper", -1);
            GoogleTestApprovalDateInSeconds = paramsNode.GetLong("GoogleTestApprovalDateInSeconds", -1L);
            GoogleTestInstallId = paramsNode.GetString("GoogleTestInstallId", "fake_install_id");
            GoogleTestErrorCode = (global::Unity.SB2420Texas.GoogleErrorCodeEnum)paramsNode.GetInt("GoogleTestErrorCode", 0);
            GoogleCustomRequestErrorSuccessNullResponse = paramsNode.GetBool("GoogleCustomRequestErrorSuccessNullResponse", true);
            GoogleCustomRequestErrorSuccessParsingException = paramsNode.GetBool("GoogleCustomRequestErrorSuccessParsingException", true);
            GoogleCustomRequestErrorFailWithErrorCode = paramsNode.GetBool("GoogleCustomRequestErrorFailWithErrorCode", true);
            GoogleCustomRequestErrorFailUnhandled = paramsNode.GetBool("GoogleCustomRequestErrorFailUnhandled", true);
            GoogleCustomRequestErrorSuccessNullResponseTerm = paramsNode.GetString("GoogleCustomRequestErrorSuccessNullResponseTerm", "");
            GoogleCustomRequestErrorSuccessParsingExceptionTerm = paramsNode.GetString("GoogleCustomRequestErrorSuccessParsingExceptionTerm", "");
            GoogleCustomRequestErrorFailUnhandledTerm = paramsNode.GetString("GoogleCustomRequestErrorFailUnhandledTerm", "");
            GoogleApiNotAvailableTerm = paramsNode.GetString("GoogleApiNotAvailableTerm", "");
            GooglePlayStoreNotFoundTerm = paramsNode.GetString("GooglePlayStoreNotFoundTerm", "");
            GoogleNetworkErrorTerm = paramsNode.GetString("GoogleNetworkErrorTerm", "");
            GooglePlayServiceNotFoundTerm = paramsNode.GetString("GooglePlayServiceNotFoundTerm", "");
            GoogleCannotBindToServerTerm = paramsNode.GetString("GoogleCannotBindToServerTerm", "");
            GooglePlayStoreVersionOutdatedTerm = paramsNode.GetString("GooglePlayStoreVersionOutdatedTerm", "");
            GooglePlayServicesVersionOutdatedTerm = paramsNode.GetString("GooglePlayServicesVersionOutdatedTerm", "");
            GoogleClientTransientErrorTerm = paramsNode.GetString("GoogleClientTransientErrorTerm", "");
            GoogleAppNotOwnedTerm = paramsNode.GetString("GoogleAppNotOwnedTerm", "");
            GoogleInternalErrorTerm = paramsNode.GetString("GoogleInternalErrorTerm", "");
            GoogleErrorCodeUnhandledTerm = paramsNode.GetString("GoogleErrorCodeUnhandledTerm", "");
            IosTestUserStatus = (global::Unity.SB2420Texas.IosConsentStatusEnum)paramsNode.GetInt("IosTestUserStatus", 0);
            IosTestAgeLower = paramsNode.GetInt("IosTestAgeLower", -1);
            IosTestAgeUpper = paramsNode.GetInt("IosTestAgeUpper", -1);
            IosTestAgeRangeDeclaration = (global::Unity.SB2420Texas.IosAgeRangeDeclarationEnum)paramsNode.GetInt("IosAgeRangeDeclaration", 0);
            IosTestActiveParentalControls = paramsNode.GetInt("IosActiveParentalControls", 0);
            IosCustomRequestErrorDeclaredAgeRangeUnavailable = paramsNode.GetBool("IosCustomRequestErrorDeclaredAgeRangeUnavailable", true);
            IosCustomRequestErrorUiViewControllerIsNull = paramsNode.GetBool("IosCustomRequestErrorUiViewControllerIsNull", true);
            IosCustomRequestErrorOsOutdated = paramsNode.GetBool("IosCustomRequestErrorOsOutdated", true);
            IosCustomRequestErrorRequestException = paramsNode.GetBool("IosCustomRequestErrorRequestException", true);
            IosCustomRequestErrorUnknownUserStatus = paramsNode.GetBool("IosCustomRequestErrorUnknownUserStatus", true);
            IosCustomRequestErrorDeclaredAgeRangeUnavailableTerm = paramsNode.GetString("IosCustomRequestErrorDeclaredAgeRangeUnavailableTerm", "");
            IosCustomRequestErrorUiViewControllerIsNullTerm = paramsNode.GetString("IosCustomRequestErrorUiViewControllerIsNullTerm", "");
            IosCustomRequestErrorOsOutdatedTerm = paramsNode.GetString("IosCustomRequestErrorOsOutdatedTerm", "");
            IosCustomRequestErrorRequestExceptionTerm = paramsNode.GetString("IosCustomRequestErrorRequestExceptionTerm", "");
            IosCustomRequestErrorUnknownUserStatusTerm = paramsNode.GetString("IosCustomRequestErrorUnknownUserStatusTerm", "");
            SamsungTestUserStatus = paramsNode.GetString("SamsungTestUserStatus", "VERIFIED");
            SamsungTestAgeLower = paramsNode.GetInt("SamsungTestAgeLower", -1);
            SamsungTestAgeUpper = paramsNode.GetInt("SamsungTestAgeUpper", -1);
            SamsungTestApprovalDate = paramsNode.GetString("SamsungTestApprovalDate", "");
            SamsungTestInstallId = paramsNode.GetString("SamsungTestInstallId", "fake_install_id");
            SamsungCustomRequestErrorProviderUnavailable = paramsNode.GetBool("SamsungCustomRequestErrorProviderUnavailable", true);
            SamsungCustomRequestErrorRequestException = paramsNode.GetBool("SamsungCustomRequestErrorRequestException", true);
            SamsungCustomRequestErrorRequestNullResponse = paramsNode.GetBool("SamsungCustomRequestErrorRequestNullResponse", true);
            SamsungCustomRequestErrorRequestFailResultCode = paramsNode.GetBool("SamsungCustomRequestErrorRequestFailResultCode", true);
            SamsungCustomRequestErrorProviderUnavailableTerm = paramsNode.GetString("SamsungCustomRequestErrorProviderUnavailableTerm", "");
            SamsungCustomRequestErrorRequestExceptionTerm = paramsNode.GetString("SamsungCustomRequestErrorRequestExceptionTerm", "");
            SamsungCustomRequestErrorRequestNullResponseTerm = paramsNode.GetString("SamsungCustomRequestErrorRequestNullResponseTerm", "");
            SamsungCustomRequestErrorRequestFailResultCodeTerm = paramsNode.GetString("SamsungCustomRequestErrorRequestFailResultCodeTerm", "");
            SupervisedApprovalPendingTerm = paramsNode.GetString("SupervisedApprovalPendingTerm", "");
            SupervisedApprovalDeniedTerm = paramsNode.GetString("SupervisedApprovalDeniedTerm", "");
            SupervisedApprovalUnknownTerm = paramsNode.GetString("SupervisedApprovalUnknownTerm", "");
            SupervisedApprovalUnhandledTerm = paramsNode.GetString("SupervisedApprovalUnhandledTerm", "");
            AgeLowerTerm = paramsNode.GetString("AgeLowerTerm", "");
            DialogHeaderTerm = paramsNode.GetString("DialogHeaderTerm", "");
            DialogButtonTerm = paramsNode.GetString("DialogButtonTerm", "");
        }
    }
}
