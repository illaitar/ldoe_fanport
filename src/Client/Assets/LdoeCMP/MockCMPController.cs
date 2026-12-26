// PORTED_CLASS: Assets.LdoeCMP.MockCMPController
using Assets.Core.Any;
using Assets.Core.Manager;
using Common.ReactCore;
using Framework.Legacy.Core.Awaiter;

namespace Assets.LdoeCMP
{
    public class MockCMPController : BaseCoreController, ICMPController, IController
    {
        private readonly Awaiter<bool> _initialConsentStatusAwaiter;

        // PORTED_RVA: 0x53cecd8
        public IAwaiter<bool> InitialConsentStatusAwaiter => _initialConsentStatusAwaiter;

        // PORTED_RVA: 0x53cece0
        public MockCMPController(GameManager manager)
        {
            _initialConsentStatusAwaiter = new Awaiter<bool>();
        }

        // PORTED_RVA: 0x53ced68
        protected override void OnActivate()
        {
            _initialConsentStatusAwaiter.Complete(false);
        }

        // PORTED_RVA: 0x53cedbc
        public bool CheckConsentFormAvailability()
        {
            return false;
        }

        // PORTED_RVA: 0x53cedc4
        public void ReOpenCMPForm()
        {
        }

        // PORTED_RVA: 0x53cedc8
        public void ResetConsent()
        {
        }

        // PORTED_RVA: 0x53cedcc
        public bool IsConsentGiven()
        {
            return false;
        }

        // PORTED_RVA: 0x53cedd4
        protected override void OnDeactivate()
        {
        }
    }
}
