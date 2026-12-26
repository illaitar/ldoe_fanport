// PORTED_CLASS: Unity.SB2420Texas.Samsung.SamsungConsentData
namespace Unity.SB2420Texas.Samsung
{
    public class SamsungConsentData : IConsentData
    {
        // PORTED_RVA: 0x8c5ada0
        public string UserStatus { get; }

        // PORTED_RVA: 0x8c5ada8
        public string AgeLower { get; }

        // PORTED_RVA: 0x8c5adb0
        public string AgeUpper { get; }

        // PORTED_RVA: 0x8c5adb8
        public string ApprovalDate { get; }

        // PORTED_RVA: 0x8c5adc0
        public string InstallID { get; }

        // PORTED_RVA: 0x8c5adc8
        public string ResultMessage { get; }

        // PORTED_RVA: 0x8c5add0
        public SamsungCustomRequestErrorEnum CustomRequestError { get; }

        // PORTED_RVA: 0x8c5add8
        public SamsungConsentData(
            string userStatus,
            string ageLower,
            string ageUpper,
            string approvalDate,
            string installId,
            string resultMessage,
            SamsungCustomRequestErrorEnum customRequestError)
        {
            UserStatus = userStatus;
            AgeLower = ageLower;
            AgeUpper = ageUpper;
            ApprovalDate = approvalDate;
            InstallID = installId;
            ResultMessage = resultMessage;
            CustomRequestError = customRequestError;
        }

        // PORTED_RVA: 0x8c5ae90
        public bool IsConsentGiven()
        {
            return UserStatus == "VERIFIED" || UserStatus == "SUPERVISED";
        }

        // PORTED_RVA: 0x8c5af18
        public bool IsConsentDeclined()
        {
            return UserStatus == "SUPERVISED_APPROVAL_PENDING" || UserStatus == "SUPERVISED_APPROVAL_DENIED";
        }

        // PORTED_RVA: 0x8c5afa0
        public bool IsConsentRetryRequested()
        {
            return false;
        }

        // PORTED_RVA: 0x8c5afa8
        public override string ToString()
        {
            return string.Format(
                "ConsentStatus: '{0}', AgeLower: '{1}', AgeUpper: '{2}', ApprovalDate: '{3}', InstallID: '{4}', ResultMessage: '{5}', CustomRequestError: '{6}'",
                UserStatus,
                AgeLower,
                AgeUpper,
                ApprovalDate,
                InstallID,
                ResultMessage,
                CustomRequestError);
        }
    }
}
