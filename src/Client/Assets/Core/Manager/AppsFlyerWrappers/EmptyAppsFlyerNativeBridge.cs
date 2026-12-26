// PORTED_CLASS: Assets.Core.Manager.AppsFlyerWrappers.EmptyAppsFlyerNativeBridge
namespace Assets.Core.Manager.AppsFlyerWrappers
{
    public sealed class EmptyAppsFlyerNativeBridge : global::AppsFlyerSDK.IAppsFlyerNativeBridge
    {
        // PORTED_RVA: 0x58c07d8
        // PORTED_RVA: 0x58c07e0
        public bool isInit { get; set; } = true;

        // PORTED_RVA: 0x58c07e8
        public void startSDK(bool onRequestResponse, string CallBackObjectName)
        {
        }

        // PORTED_RVA: 0x58c07ec
        public void sendEvent(string eventName, global::System.Collections.Generic.Dictionary<string, string> eventValues, bool onInAppResponse, string CallBackObjectName)
        {
        }

        // PORTED_RVA: 0x58c07f0
        public void stopSDK(bool isSDKStopped)
        {
        }

        // PORTED_RVA: 0x58c07f4
        public bool isSDKStopped()
        {
            return true;
        }

        // PORTED_RVA: 0x58c07fc
        public string getSdkVersion()
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x58c0814
        public void setCustomerUserId(string id)
        {
        }

        // PORTED_RVA: 0x58c0818
        public void setAppInviteOneLinkID(string oneLinkId)
        {
        }

        // PORTED_RVA: 0x58c081c
        public void setAdditionalData(global::System.Collections.Generic.Dictionary<string, string> customData)
        {
        }

        // PORTED_RVA: 0x58c0820
        public void setDeepLinkTimeout(long deepLinkTimeout)
        {
        }

        // PORTED_RVA: 0x58c0824
        public void setResolveDeepLinkURLs(params string[] urls)
        {
        }

        // PORTED_RVA: 0x58c0828
        public void setOneLinkCustomDomain(params string[] domains)
        {
        }

        // PORTED_RVA: 0x58c082c
        public void setCurrencyCode(string currencyCode)
        {
        }

        // PORTED_RVA: 0x58c0830
        public void recordLocation(double latitude, double longitude)
        {
        }

        // PORTED_RVA: 0x58c0834
        public void anonymizeUser(bool shouldAnonymizeUser)
        {
        }

        // PORTED_RVA: 0x58c0838
        public string getAppsFlyerId()
        {
            return string.Empty;
        }

        // PORTED_RVA: 0x58c0850
        public void enableTCFDataCollection(bool shouldCollectTcfData)
        {
        }

        // PORTED_RVA: 0x58c0854
        public void setConsentData(global::AppsFlyerSDK.AppsFlyerConsent appsFlyerConsent)
        {
        }

        // PORTED_RVA: 0x58c0858
        public void logAdRevenue(global::AppsFlyerSDK.AFAdRevenueData adRevenueData, global::System.Collections.Generic.Dictionary<string, string> additionalParameters)
        {
        }

        // PORTED_RVA: 0x58c085c
        public void setMinTimeBetweenSessions(int seconds)
        {
        }

        // PORTED_RVA: 0x58c0860
        public void setHost(string hostPrefixName, string hostName)
        {
        }

        // PORTED_RVA: 0x58c0864
        public void setPhoneNumber(string phoneNumber)
        {
        }

        // PORTED_RVA: 0x58c0868
        public void setSharingFilterForAllPartners()
        {
        }

        // PORTED_RVA: 0x58c086c
        public void setSharingFilter(params string[] partners)
        {
        }

        // PORTED_RVA: 0x58c0870
        public void getConversionData(string objectName)
        {
        }

        // PORTED_RVA: 0x58c0874
        public void attributeAndOpenStore(string appID, string campaign, global::System.Collections.Generic.Dictionary<string, string> userParams, global::UnityEngine.MonoBehaviour gameObject)
        {
        }

        // PORTED_RVA: 0x58c0878
        public void recordCrossPromoteImpression(string appID, string campaign, global::System.Collections.Generic.Dictionary<string, string> parameters)
        {
        }

        // PORTED_RVA: 0x58c087c
        public void generateUserInviteLink(global::System.Collections.Generic.Dictionary<string, string> parameters, global::UnityEngine.MonoBehaviour gameObject)
        {
        }

        // PORTED_RVA: 0x58c0880
        public void addPushNotificationDeepLinkPath(params string[] paths)
        {
        }

        // PORTED_RVA: 0x58c0884
        public void setUserEmails(global::AppsFlyerSDK.EmailCryptType cryptType, params string[] userEmails)
        {
        }

        // PORTED_RVA: 0x58c0888
        public void subscribeForDeepLink(string objectName)
        {
        }

        // PORTED_RVA: 0x58c088c
        public void setIsDebug(bool shouldEnable)
        {
        }

        // PORTED_RVA: 0x58c0890
        public void setPartnerData(string partnerId, global::System.Collections.Generic.Dictionary<string, string> partnerInfo)
        {
        }

        // PORTED_RVA: 0x58c07bc
        public EmptyAppsFlyerNativeBridge()
        {
        }
    }
}
