// PORTED_CLASS: Assets.Core.Manager.Ads.DisabledAdsController
namespace Assets.Core.Manager.Ads
{
    public class DisabledAdsController : global::Assets.Core.Manager.Ads.AdsControllerBase
    {
        private readonly global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Assets.Core.Manager.Ads.AdsShowResult> _adsShowWaiter = global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Of(global::Assets.Core.Manager.Ads.AdsShowResult.Failed);

        // PORTED_RVA: 0x58c7b0c
        public override bool RewardedShowIsComplete => true;

        // PORTED_RVA: 0x58c7b14
        public override bool IsAvailable => false;

        // PORTED_RVA: 0x58c7b1c
        public DisabledAdsController(global::Assets.Core.Manager.GameManager manager) : base(manager)
        {
        }

        // PORTED_RVA: 0x58c7b9c
        protected override void OnActivate()
        {
        }

        // PORTED_RVA: 0x58c7ba0
        protected override void OnDeactivate()
        {
        }

        // PORTED_RVA: 0x58c7ba4
        public override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Assets.Core.Manager.Ads.AdsShowResult> ShowRewardedAd(global::Assets.Core.Manager.ModelViews.Ads.IAdsContext context)
        {
            return _adsShowWaiter;
        }

        // PORTED_RVA: 0x58c7bac
        public override void OnApplicationPause(bool pause)
        {
        }

        // PORTED_RVA: 0x58c7bb0
        public override void ChangeUserUid(string uid)
        {
        }

        // PORTED_RVA: 0x58c7bb4
        public override void SetConsent(bool consentGiven)
        {
        }

        // PORTED_RVA: 0x58c7bb8
        public override void RunDebugger()
        {
        }

        // PORTED_RVA: 0x58c7bbc
        public override void ValidateIntegration()
        {
        }
    }
}
