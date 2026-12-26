// PORTED_CLASS: Assets.LdoeCMP.BaseSfbxCMPController
using Assets.Core.Any;
using Assets.Core.Manager;
using Common.ReactCore;
using Framework.Legacy.Core.Awaiter;
using SFBX.AppConsent;

namespace Assets.LdoeCMP
{
    public abstract class BaseSfbxCMPController : BaseCoreController, ICMPController, IController
    {
        protected readonly GameManager _manager;
        protected ACNotice _bridge;
        public Awaiter<bool> _initialConsentStatusAwaiter;

        // PORTED_RVA: 0x53cebe4
        public IAwaiter<bool> InitialConsentStatusAwaiter => _initialConsentStatusAwaiter;

        // PORTED_RVA: 0x53cd678
        public BaseSfbxCMPController(GameManager manager)
        {
            _manager = manager;
            _bridge = new ACNotice(GetAppKey());
            _initialConsentStatusAwaiter = new Awaiter<bool>();
        }

        // PORTED_RVA: 0x53cebec
        private string GetAppKey()
        {
            return "cb2af7b7-aead-4885-bef1-86d2f3c2e320";
        }

        // PORTED_RVA: 0x53cec2c
        public bool CheckConsentFormAvailability()
        {
            return _bridge.IsSubjectToGDPR();
        }

        // PORTED_RVA: 0x53cec44
        public void ReOpenCMPForm()
        {
            if (_bridge.ShowSettings())
            {
                SendConsentWindowShowAnalytics();
            }
        }

        // PORTED_RVA: 0x53cec78
        public void ResetConsent()
        {
            _bridge.ClearConsents();
        }

        // PORTED_RVA: 0x53cec90
        public bool IsConsentGiven()
        {
            if (_bridge == null)
            {
                return false;
            }
            return !_bridge.IsSubjectToGDPR() || _bridge.ConsentGiven();
        }

        // PORTED_RVA: 0x53cea60
        protected void ManageAdsSdkConsent(bool consentGiven)
        {
            _manager.AdsManager.SetConsent(consentGiven);
        }

        // PORTED_RVA: 0x53cea88
        protected void CompleteInitialAwaiter(bool success)
        {
            _initialConsentStatusAwaiter.Complete(success);
        }

        // PORTED_RVA: 0x53ceae0
        protected void SendConsentWindowShowAnalytics()
        {
            _manager.AnalyticsManager.CustomTrack(true, true, "ads", "consent_window", "show", 1, "", null);
        }

        // PORTED_RVA: 0x53cecd0
        protected void Log(string text)
        {
        }

        // PORTED_RVA: 0x53cecd4
        protected void LogError(string text)
        {
        }
    }
}
