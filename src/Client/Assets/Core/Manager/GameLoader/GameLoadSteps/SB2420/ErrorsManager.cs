namespace Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420
{
    public class ErrorsManager : global::Unity.SB2420Texas.FSM.IErrorsManager
    {
        public bool CheckConsent(global::Unity.SB2420Texas.IConsentData consentData, global::Unity.SB2420Texas.FSM.ISB2420Settings settings)
        {
            if (consentData is global::Unity.SB2420Texas.Google.GoogleConsentData googleData)
            {
                return CheckGoogleConsent(googleData, settings);
            }

            if (consentData is global::Unity.SB2420Texas.iOS.IosConsentData iosData)
            {
                return CheckIosConsent(iosData, settings);
            }

            if (consentData is global::Unity.SB2420Texas.Samsung.SamsungConsentData samsungData)
            {
                return CheckSamsungConsent(samsungData, settings);
            }

            return true;
        }

        public global::Unity.SB2420Texas.FSM.IErrorData GetErrorData(global::Unity.SB2420Texas.IConsentData data, global::Unity.SB2420Texas.FSM.ISB2420Settings settings)
        {
            global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings sb2420Settings =
                (global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings)settings;
            string description = GetErrorDescription(data, sb2420Settings);
            return new global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.ErrorData(
                sb2420Settings.DialogHeaderTerm,
                description,
                sb2420Settings.DialogButtonTerm);
        }

        private bool CheckGoogleConsent(global::Unity.SB2420Texas.Google.GoogleConsentData data, global::Unity.SB2420Texas.FSM.ISB2420Settings settings)
        {
            switch (data.CustomRequestError)
            {
                case global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.SuccessNullResponse:
                    return settings.GoogleCustomRequestErrorSuccessNullResponse;
                case global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.SuccessParsingException:
                    return settings.GoogleCustomRequestErrorSuccessParsingException;
                case global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.FailWithErrorCode:
                    return settings.GoogleCustomRequestErrorFailWithErrorCode;
                case global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.FailUnhandled:
                    return settings.GoogleCustomRequestErrorFailUnhandled;
                default:
                    return true;
            }
        }

        private bool CheckIosConsent(global::Unity.SB2420Texas.iOS.IosConsentData data, global::Unity.SB2420Texas.FSM.ISB2420Settings settings)
        {
            switch (data.CustomRequestError)
            {
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.DeclaredAgeRangeUnavailable:
                    return settings.IosCustomRequestErrorDeclaredAgeRangeUnavailable;
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.UiViewControllerIsNull:
                    return settings.IosCustomRequestErrorUiViewControllerIsNull;
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.OsOutdated:
                    return settings.IosCustomRequestErrorOsOutdated;
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.RequestException:
                    return settings.IosCustomRequestErrorRequestException;
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.UnknownUserStatus:
                    return settings.IosCustomRequestErrorUnknownUserStatus;
                default:
                    return true;
            }
        }

        private bool CheckSamsungConsent(global::Unity.SB2420Texas.Samsung.SamsungConsentData data, global::Unity.SB2420Texas.FSM.ISB2420Settings settings)
        {
            switch (data.CustomRequestError)
            {
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.ProviderUnavailable:
                    return settings.SamsungCustomRequestErrorProviderUnavailable;
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.RequestException:
                    return settings.SamsungCustomRequestErrorRequestException;
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.RequestNullResponse:
                    return settings.SamsungCustomRequestErrorRequestNullResponse;
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.RequestFailResultCode:
                    return settings.SamsungCustomRequestErrorRequestFailResultCode;
                default:
                    return true;
            }
        }

        private string GetErrorDescription(global::Unity.SB2420Texas.IConsentData consentData, global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings settings)
        {
            if (consentData is global::Unity.SB2420Texas.Google.GoogleConsentData googleData)
            {
                return GetGoogleTerm(googleData, settings);
            }

            if (consentData is global::Unity.SB2420Texas.iOS.IosConsentData iosData)
            {
                return GetIosTerm(iosData, settings);
            }

            if (consentData is global::Unity.SB2420Texas.Samsung.SamsungConsentData samsungData)
            {
                return GetSamsungTerm(samsungData, settings);
            }

            return "";
        }

        private string GetGoogleTerm(global::Unity.SB2420Texas.Google.GoogleConsentData googleConsentData, global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings settings)
        {
            switch (googleConsentData.CustomRequestError)
            {
                case global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.None:
                    switch (googleConsentData.UserStatus)
                    {
                        case global::Unity.SB2420Texas.GoogleConsentStatusEnum.NONE:
                        case global::Unity.SB2420Texas.GoogleConsentStatusEnum.VERIFIED:
                        case global::Unity.SB2420Texas.GoogleConsentStatusEnum.SUPERVISED:
                            return "";
                        case global::Unity.SB2420Texas.GoogleConsentStatusEnum.SUPERVISED_APPROVAL_PENDING:
                            return settings.SupervisedApprovalPendingTerm;
                        case global::Unity.SB2420Texas.GoogleConsentStatusEnum.SUPERVISED_APPROVAL_DENIED:
                            return settings.SupervisedApprovalDeniedTerm;
                        case global::Unity.SB2420Texas.GoogleConsentStatusEnum.UNKNOWN:
                            return settings.SupervisedApprovalUnknownTerm;
                        default:
                            return settings.SupervisedApprovalUnhandledTerm;
                    }
                case global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.SuccessNullResponse:
                    return settings.GoogleCustomRequestErrorSuccessNullResponseTerm;
                case global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.SuccessParsingException:
                    return settings.GoogleCustomRequestErrorSuccessParsingExceptionTerm;
                case global::Unity.SB2420Texas.GoogleCustomRequestErrorEnum.FailWithErrorCode:
                    switch (googleConsentData.ErrorCode)
                    {
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.API_NOT_AVAILABLE:
                            return settings.GoogleApiNotAvailableTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.PLAY_STORE_NOT_FOUND:
                            return settings.GooglePlayStoreNotFoundTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.NETWORK_ERROR:
                            return settings.GoogleNetworkErrorTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.PLAY_SERVICES_NOT_FOUND:
                            return settings.GooglePlayServiceNotFoundTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.CANNOT_BIND_TO_SERVICE:
                            return settings.GoogleCannotBindToServerTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.PLAY_STORE_VERSION_OUTDATED:
                            return settings.GooglePlayStoreVersionOutdatedTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.PLAY_SERVICES_VERSION_OUTDATED:
                            return settings.GooglePlayServicesVersionOutdatedTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.CLIENT_TRANSIENT_ERROR:
                            return settings.GoogleClientTransientErrorTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.APP_NOT_OWNED:
                            return settings.GoogleAppNotOwnedTerm;
                        case global::Unity.SB2420Texas.GoogleErrorCodeEnum.INTERNAL_ERROR:
                            return settings.GoogleInternalErrorTerm;
                        default:
                            return settings.GoogleErrorCodeUnhandledTerm;
                    }
                default:
                    return settings.GoogleCustomRequestErrorFailUnhandledTerm;
            }
        }

        private string GetIosTerm(global::Unity.SB2420Texas.iOS.IosConsentData data, global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings settings)
        {
            switch (data.CustomRequestError)
            {
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.None:
                    switch (data.UserStatus)
                    {
                        case global::Unity.SB2420Texas.IosConsentStatusEnum.None:
                        case global::Unity.SB2420Texas.IosConsentStatusEnum.Yes:
                            return "";
                        case global::Unity.SB2420Texas.IosConsentStatusEnum.No:
                            return settings.SupervisedApprovalDeniedTerm;
                        default:
                            return settings.SupervisedApprovalUnhandledTerm;
                    }
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.DeclaredAgeRangeUnavailable:
                    return settings.IosCustomRequestErrorDeclaredAgeRangeUnavailableTerm;
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.UiViewControllerIsNull:
                    return settings.IosCustomRequestErrorUiViewControllerIsNullTerm;
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.OsOutdated:
                    return settings.IosCustomRequestErrorOsOutdatedTerm;
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.RequestException:
                    return settings.IosCustomRequestErrorRequestExceptionTerm;
                case global::Unity.SB2420Texas.IosCustomRequestErrorEnum.UnknownUserStatus:
                    return settings.IosCustomRequestErrorUnknownUserStatusTerm;
                default:
                    return "";
            }
        }

        private string GetSamsungTerm(global::Unity.SB2420Texas.Samsung.SamsungConsentData data, global::Assets.Core.Manager.GameLoader.GameLoadSteps.SB2420.SB2420Settings settings)
        {
            switch (data.CustomRequestError)
            {
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.None:
                    switch (data.UserStatus)
                    {
                        case "VERIFIED":
                        case "SUPERVISED":
                            return "";
                        case "SUPERVISED_APPROVAL_PENDING":
                            return settings.SupervisedApprovalPendingTerm;
                        case "SUPERVISED_APPROVAL_DENIED":
                            return settings.SupervisedApprovalDeniedTerm;
                        case "UNKNOWN":
                            return settings.SupervisedApprovalUnknownTerm;
                        default:
                            return settings.SupervisedApprovalUnhandledTerm;
                    }
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.ProviderUnavailable:
                    return settings.SamsungCustomRequestErrorProviderUnavailableTerm;
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.RequestException:
                    return settings.SamsungCustomRequestErrorRequestExceptionTerm;
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.RequestNullResponse:
                    return settings.SamsungCustomRequestErrorRequestNullResponseTerm;
                case global::Unity.SB2420Texas.SamsungCustomRequestErrorEnum.RequestFailResultCode:
                    return settings.SamsungCustomRequestErrorRequestFailResultCodeTerm;
                default:
                    return "";
            }
        }

        public ErrorsManager()
        {
        }
    }
}
