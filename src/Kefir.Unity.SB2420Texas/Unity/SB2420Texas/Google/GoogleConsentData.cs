// PORTED_CLASS: Unity.SB2420Texas.Google.GoogleConsentData
namespace Unity.SB2420Texas.Google
{
    public class GoogleConsentData : IConsentData
    {
        // PORTED_RVA: 0x8c5bc48
        public GoogleConsentStatusEnum UserStatus { get; }

        // PORTED_RVA: 0x8c5bc50
        public int AgeLower { get; }

        // PORTED_RVA: 0x8c5bc58
        public int AgeUpper { get; }

        // PORTED_RVA: 0x8c5bc60
        public long MostRecentApprovalDate { get; }

        // PORTED_RVA: 0x8c5bc68
        public string InstallID { get; }

        // PORTED_RVA: 0x8c5bc70
        public GoogleErrorCodeEnum ErrorCode { get; }

        // PORTED_RVA: 0x8c5bc78
        public GoogleCustomRequestErrorEnum CustomRequestError { get; }

        // PORTED_RVA: 0x8c5bc80
        public GoogleConsentData(
            GoogleConsentStatusEnum userStatus,
            int ageLower,
            int ageUpper,
            long mostRecentApprovalDate,
            string installId,
            GoogleErrorCodeEnum errorCode,
            GoogleCustomRequestErrorEnum customRequestError)
        {
            UserStatus = userStatus;
            AgeLower = ageLower;
            AgeUpper = ageUpper;
            MostRecentApprovalDate = mostRecentApprovalDate;
            InstallID = installId;
            ErrorCode = errorCode;
            CustomRequestError = customRequestError;
        }

        // PORTED_RVA: 0x8c5bcf4
        public bool IsConsentGiven()
        {
            if (UserStatus == GoogleConsentStatusEnum.NONE)
            {
                return CustomRequestError == GoogleCustomRequestErrorEnum.None;
            }

            return UserStatus == GoogleConsentStatusEnum.VERIFIED
                || UserStatus == GoogleConsentStatusEnum.SUPERVISED
                || UserStatus == GoogleConsentStatusEnum.DECLARED;
        }

        // PORTED_RVA: 0x8c5bd24
        public bool IsConsentDeclined()
        {
            return UserStatus == GoogleConsentStatusEnum.SUPERVISED_APPROVAL_PENDING
                || UserStatus == GoogleConsentStatusEnum.SUPERVISED_APPROVAL_DENIED;
        }

        // PORTED_RVA: 0x8c5bd38
        public bool IsConsentRetryRequested()
        {
            return ErrorCode == GoogleErrorCodeEnum.API_NOT_AVAILABLE
                || ErrorCode == GoogleErrorCodeEnum.PLAY_STORE_NOT_FOUND
                || ErrorCode == GoogleErrorCodeEnum.NETWORK_ERROR
                || ErrorCode == GoogleErrorCodeEnum.PLAY_SERVICES_NOT_FOUND
                || ErrorCode == GoogleErrorCodeEnum.CANNOT_BIND_TO_SERVICE
                || ErrorCode == GoogleErrorCodeEnum.PLAY_STORE_VERSION_OUTDATED
                || ErrorCode == GoogleErrorCodeEnum.PLAY_SERVICES_VERSION_OUTDATED
                || ErrorCode == GoogleErrorCodeEnum.CLIENT_TRANSIENT_ERROR
                || ErrorCode == GoogleErrorCodeEnum.INTERNAL_ERROR;
        }

        // PORTED_RVA: 0x8c5bd4c
        public override string ToString()
        {
            return string.Format(
                "UserStatus: '{0}', AgeLower: '{1}', AgeUpper: '{2}', MostRecentApprovalDate: '{3}', InstallID: '{4}', ErrorCode: '{5}', CustomRequestError: '{6}'",
                UserStatus,
                AgeLower,
                AgeUpper,
                MostRecentApprovalDate,
                InstallID,
                ErrorCode,
                CustomRequestError);
        }
    }
}
