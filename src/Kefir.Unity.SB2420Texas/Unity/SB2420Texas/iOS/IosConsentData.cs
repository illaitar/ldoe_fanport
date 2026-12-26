// PORTED_CLASS: Unity.SB2420Texas.iOS.IosConsentData
namespace Unity.SB2420Texas.iOS
{
    public class IosConsentData : IConsentData
    {
        // PORTED_RVA: 0x8c5aab0
        public IosConsentStatusEnum UserStatus { get; }

        // PORTED_RVA: 0x8c5aab8
        public int AgeLower { get; }

        // PORTED_RVA: 0x8c5aac0
        public int AgeUpper { get; }

        // PORTED_RVA: 0x8c5aac8
        public IosAgeRangeDeclarationEnum IosAgeRangeDeclaration { get; }

        // PORTED_RVA: 0x8c5aad0
        public int ActiveParentalControls { get; }

        // PORTED_RVA: 0x8c5aad8
        public IosCustomRequestErrorEnum CustomRequestError { get; }

        // PORTED_RVA: 0x8c5aae0
        public IosConsentData(
            IosConsentStatusEnum userStatus,
            int ageLower,
            int ageUpper,
            IosAgeRangeDeclarationEnum iosAgeRangeDeclaration,
            int activeParentalControls,
            IosCustomRequestErrorEnum customRequestError)
        {
            UserStatus = userStatus;
            AgeLower = ageLower;
            AgeUpper = ageUpper;
            IosAgeRangeDeclaration = iosAgeRangeDeclaration;
            ActiveParentalControls = activeParentalControls;
            CustomRequestError = customRequestError;
        }

        // PORTED_RVA: 0x8c5ab34
        public bool IsConsentGiven()
        {
            return UserStatus == IosConsentStatusEnum.Yes;
        }

        // PORTED_RVA: 0x8c5ab44
        public bool IsConsentDeclined()
        {
            return UserStatus == IosConsentStatusEnum.No;
        }

        // PORTED_RVA: 0x8c5ab54
        public bool IsConsentRetryRequested()
        {
            return false;
        }

        // PORTED_RVA: 0x8c5ab5c
        public override string ToString()
        {
            return string.Format(
                "UserStatus: '{0}', AgeLower: '{1}', AgeUpper: '{2}', AgeRangeDeclaration: '{3}', ActiveParentalControls: '{4}'",
                UserStatus,
                AgeLower,
                AgeUpper,
                IosAgeRangeDeclaration,
                ActiveParentalControls);
        }
    }
}
