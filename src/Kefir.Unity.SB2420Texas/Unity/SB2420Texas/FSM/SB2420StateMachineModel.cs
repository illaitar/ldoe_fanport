// PORTED_CLASS: Unity.SB2420Texas.FSM.SB2420StateMachineModel
using Unity.SB2420Texas.Google;
using Unity.SB2420Texas.iOS;
using Unity.SB2420Texas.Samsung;

namespace Unity.SB2420Texas.FSM
{
    public class SB2420StateMachineModel
    {
        // PORTED_RVA: 0x8c5e9b8
        public SB2420PlatformEnum Platform { get; }

        // PORTED_RVA: 0x8c5e9c0
        public BaseStateMachineContext Context { get; }

        // PORTED_RVA: 0x8c5e9c8
        public Sb2420Texas SB2420Texas { get; }

        // PORTED_RVA: 0x8c5e9d0
        // PORTED_RVA: 0x8c5e9d8
        public bool IsEnabled { get; set; }

        // PORTED_RVA: 0x8c5e9e0
        // PORTED_RVA: 0x8c5e9e8
        public bool IsFinished { get; set; }

        // PORTED_RVA: 0x8c5e9f0
        // PORTED_RVA: 0x8c5e9f8
        public Sb2420TexasResultEnum Success { get; set; }

        private ISB2420Settings _sb2420Settings;
        private int _retryMax = 5;
        private int _retryIndex;

        // PORTED_RVA: 0x8c5e76c
        public SB2420StateMachineModel(BaseStateMachineContext context)
        {
            Context = context;
            Platform = context.GetPlatform();
            var factory = new ImplementersFactory();
            IPlatformImplementer implementer = GetImplementer(factory, Platform);
            SB2420Texas = new Sb2420Texas(implementer);
            IsEnabled = true;
            IsFinished = false;
        }

        // PORTED_RVA: 0x8c5ea00
        private IPlatformImplementer GetImplementer(ImplementersFactory factory, SB2420PlatformEnum platform)
        {
            IPlatformImplementer implementer;
            if (platform == SB2420PlatformEnum.Samsung)
            {
                implementer = factory.CreateSamsung();
            }
            else if (platform == SB2420PlatformEnum.Google)
            {
                implementer = factory.CreateGoogle();
            }
            else if (platform == SB2420PlatformEnum.Ios)
            {
                implementer = factory.CreateIos();
            }
            else
            {
                implementer = factory.CreateFake();
            }

            Context.Log(string.Format("implementer: {0}", implementer.GetType()));
            return implementer;
        }

        // PORTED_RVA: 0x8c5e218
        public RequestStateEnum GetRequestState()
        {
            return SB2420Texas.GetRequestState();
        }

        // PORTED_RVA: 0x8c5eae0
        private ISB2420Settings GetSettings()
        {
            if (_sb2420Settings == null)
            {
                _sb2420Settings = Context.GetSettings();
            }

            return _sb2420Settings;
        }

        // PORTED_RVA: 0x8c5ce7c
        public bool CheckIfEnabled()
        {
            return Context.CheckIfEnabled(GetSettings());
        }

        // PORTED_RVA: 0x8c5d3bc
        public void RequestConsent()
        {
            ISB2420Settings settings = GetSettings();
            if (Platform == SB2420PlatformEnum.Fake)
            {
                Context.Log("RequestConsent Google RequestTestConsent");
                GoogleConsentStatusEnum userStatus = settings.GoogleTestUserStatus;
                if (userStatus == GoogleConsentStatusEnum.NONE)
                {
                    userStatus = GoogleConsentStatusEnum.VERIFIED;
                }

                var data = new GoogleConsentData(
                    userStatus,
                    settings.GoogleTestAgeLower,
                    settings.GoogleTestAgeUpper,
                    settings.GoogleTestApprovalDateInSeconds,
                    settings.GoogleTestInstallId,
                    settings.GoogleTestErrorCode,
                    GoogleCustomRequestErrorEnum.None);
                SB2420Texas.RequestTestConsent(data);
                return;
            }

            if (Platform == SB2420PlatformEnum.Ios)
            {
                if (settings.IsTest)
                {
                    var iosTestData = new IosConsentData(
                        settings.IosTestUserStatus,
                        settings.IosTestAgeLower,
                        settings.IosTestAgeUpper,
                        settings.IosTestAgeRangeDeclaration,
                        settings.IosTestActiveParentalControls,
                        IosCustomRequestErrorEnum.None);
                    Context.Log(string.Format("RequestConsent Ios RequestTestConsent, iosTestData: {0}", iosTestData));
                    SB2420Texas.RequestTestConsent(iosTestData);
                    return;
                }
            }
            else if (Platform == SB2420PlatformEnum.Google)
            {
                if (settings.IsTest)
                {
                    var googleTestData = new GoogleConsentData(
                        settings.GoogleTestUserStatus,
                        settings.GoogleTestAgeLower,
                        settings.GoogleTestAgeUpper,
                        settings.GoogleTestApprovalDateInSeconds,
                        settings.GoogleTestInstallId,
                        settings.GoogleTestErrorCode,
                        GoogleCustomRequestErrorEnum.None);
                    Context.Log(string.Format("RequestConsent Google RequestTestConsent, googleTestData: {0}", googleTestData));
                    SB2420Texas.RequestTestConsent(googleTestData);
                    return;
                }
            }
            else if (Platform == SB2420PlatformEnum.Samsung)
            {
                if (settings.IsTest)
                {
                    var samsungTestData = new SamsungConsentData(
                        settings.SamsungTestUserStatus,
                        settings.SamsungTestAgeLower.ToString(),
                        settings.SamsungTestAgeUpper.ToString(),
                        settings.SamsungTestApprovalDate,
                        settings.SamsungTestInstallId,
                        "",
                        SamsungCustomRequestErrorEnum.None);
                    Context.Log(string.Format("RequestConsent Samsung RequestTestConsent, samsungTestData: {0}", samsungTestData));
                    SB2420Texas.RequestTestConsent(samsungTestData);
                    return;
                }
            }

            Context.Log("RequestConsent");
            SB2420Texas.RequestConsent();
        }

        // PORTED_RVA: 0x8c5e22c
        public Sb2420TexasResultEnum CheckRequestConsentResults()
        {
            IConsentData consentData = SB2420Texas.GetConsentData();
            Context.Log(string.Format("request complete, consentData: {0}", consentData));
            if (consentData.IsConsentGiven())
            {
                Context.Log("request complete, consent given");
                return Sb2420TexasResultEnum.Success;
            }

            if (consentData.IsConsentDeclined())
            {
                Context.Log("request complete, consent declined");
                return Sb2420TexasResultEnum.Fail;
            }

            Sb2420TexasResultEnum result = Context.ErrorsManager.CheckConsent(consentData, Context.GetSettings())
                ? Sb2420TexasResultEnum.Warning
                : Sb2420TexasResultEnum.Fail;
            Context.Log(string.Format("request complete, consent by error: {0}", result));
            return result;
        }

        // PORTED_RVA: 0x8c5e500
        public bool CheckRetry()
        {
            IConsentData consentData = SB2420Texas.GetConsentData();
            bool retryRequested = consentData.IsConsentRetryRequested() && IsRetryAvailable();
            Context.Log(string.Format("retryRequested: {0}", retryRequested));
            return retryRequested;
        }

        // PORTED_RVA: 0x8c5d0f8
        public void RegisterRetry()
        {
            _retryIndex++;
        }

        // PORTED_RVA: 0x8c5eb28
        public bool IsRetryAvailable()
        {
            return _retryIndex <= _retryMax;
        }

        // PORTED_RVA: 0x8c5d108
        public float GetRetryDelay()
        {
            switch (_retryIndex)
            {
                case 0:
                    return 0f;
                case 1:
                    return 0.5f;
                case 2:
                    return 1f;
                case 3:
                    return 2f;
                default:
                    return 3f;
            }
        }

        // PORTED_RVA: 0x8c5eb38
        public IErrorData GetErrorData()
        {
            return Context.GetErrorData(SB2420Texas.GetConsentData(), GetSettings());
        }

        // PORTED_RVA: 0x8c5cea8
        public void Log(string text)
        {
            Context.Log(text);
        }
    }
}
