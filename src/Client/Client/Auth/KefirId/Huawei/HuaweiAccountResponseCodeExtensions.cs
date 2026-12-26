// PORTED_CLASS: Client.Auth.KefirId.Huawei.HuaweiAccountResponseCodeExtensions
namespace Client.Auth.KefirId.Huawei
{
    public static class HuaweiAccountResponseCodeExtensions
    {
        // PORTED_RVA: 0x5398930
        public static HuaweiAccountResponseCode ToHuaweiAccountResponseCode(this int errorCode)
        {
            return (HuaweiAccountResponseCode)errorCode;
        }

        // PORTED_RVA: 0x5398934
        public static HuaweiSignInFailureKind ToSignInFailureKind(this HuaweiAccountResponseCode code)
        {
            switch (code)
            {
                case HuaweiAccountResponseCode.SignInCancelled:
                    return HuaweiSignInFailureKind.Cancelled;
                case HuaweiAccountResponseCode.SignInNetworkError:
                case HuaweiAccountResponseCode.SignInNetworkUnderControlled:
                case HuaweiAccountResponseCode.SignInAuthServerFailed:
                case HuaweiAccountResponseCode.SignInRequestControlled:
                case HuaweiAccountResponseCode.ExecuteTimeout:
                    return HuaweiSignInFailureKind.Network;
                default:
                    return HuaweiSignInFailureKind.SdkError;
            }
        }

        // PORTED_RVA: 0x5398980
        public static bool IsAccountStateError(this HuaweiAccountResponseCode responseCode)
        {
            switch (responseCode)
            {
                case HuaweiAccountResponseCode.NeedUpdateStaticKit:
                case HuaweiAccountResponseCode.SignInUnlogin:
                case HuaweiAccountResponseCode.SignInAuth:
                case HuaweiAccountResponseCode.SignInCheckPassword:
                case HuaweiAccountResponseCode.SignInExecuting:
                case HuaweiAccountResponseCode.IndependentAuthNotAllowed:
                case HuaweiAccountResponseCode.ClientApiInvalid:
                case HuaweiAccountResponseCode.NotInService:
                case HuaweiAccountResponseCode.HmsVersionConfigInvalid:
                    return true;
                default:
                    return false;
            }
        }
    }
}
