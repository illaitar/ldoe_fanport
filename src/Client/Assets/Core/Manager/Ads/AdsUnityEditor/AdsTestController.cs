// PORTED_CLASS: Assets.Core.Manager.Ads.AdsUnityEditor.AdsTestController
namespace Assets.Core.Manager.Ads.AdsUnityEditor
{
    public class AdsTestController : global::Assets.Core.Manager.Ads.AdsControllerBase
    {
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Assets.Core.Manager.Ads.AdsShowResult> _adsShowWaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<global::Assets.Core.Manager.Ads.AdsShowResult>();
        private global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> _adsGapWaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<bool>();
        private readonly global::Assets.Core.Models.Property.PeriodicUpdateProperty<bool> _isRewardedVideoAvailable;

        // PORTED_RVA: 0x58c7bc0
        public override bool RewardedShowIsComplete => _adsShowWaiter.IsCompleted;

        // PORTED_RVA: 0x58c7c60
        public override bool IsAvailable => _inited && RewardedShowIsComplete && _isRewardedVideoAvailable.Value;

        // PORTED_RVA: 0x58c7cac
        // PORTED_RVA: 0x58c8298
        public AdsTestController(global::Assets.Core.Manager.GameManager manager) : base(manager)
        {
            _isRewardedVideoAvailable = new global::Assets.Core.Models.Property.PeriodicUpdateProperty<bool>(false, manager.ModelView.Timers.BuildTimer(1.0, false));
            _isRewardedVideoAvailable.SetHandler(() => _adsGapWaiter.IsCompleted);
        }

        // PORTED_RVA: 0x58c7ef4
        protected override void OnActivate()
        {
            global::Framework.Legacy.Core.Awaiter.Awaiter<global::Assets.Core.Manager.Ads.AdsShowResult> awaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<global::Assets.Core.Manager.Ads.AdsShowResult>();
            awaiter.Complete(global::Assets.Core.Manager.Ads.AdsShowResult.Failed);
            _adsShowWaiter = awaiter;
            global::Framework.Legacy.Core.Awaiter.Awaiter<bool> gapAwaiter = new global::Framework.Legacy.Core.Awaiter.Awaiter<bool>();
            gapAwaiter.Complete(false);
            _adsGapWaiter = gapAwaiter;
        }

        // PORTED_RVA: 0x58c8010
        // PORTED_RVA: 0x58c87a4
        public override async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Assets.Core.Manager.Ads.AdsShowResult> ShowRewardedAd(global::Assets.Core.Manager.ModelViews.Ads.IAdsContext context)
        {
            _manager.ModalDialogsManager.ActionInProgressDialog.Show();
            await global::System.Threading.Tasks.Task.Delay(100);
            _manager.OnApplicationPause(true);
            _adsShowWaiter = global::Assets.Core.Manager.Ads.AdsUnityEditor.Core.AdsTestHelper.ShowAdsPlaceholder(context.Placement, context.ActionId, 3f);
            global::Assets.Core.Manager.Ads.AdsShowResult showAdsResult = await _adsShowWaiter;
            _manager.OnApplicationPause(false);
            _adsGapWaiter = StartWaitGapBetweenShow(10);
            _manager.ModalDialogsManager.ActionInProgressDialog.Hide();
            await global::System.Threading.Tasks.Task.Delay(500);
            await Reconnect();
            return showAdsResult;
        }

        // PORTED_RVA: 0x58c80fc
        public override void OnApplicationPause(bool pause)
        {
        }

        // PORTED_RVA: 0x58c8100
        public override void ChangeUserUid(string uid)
        {
        }

        // PORTED_RVA: 0x58c8104
        public override void SetConsent(bool consentGiven)
        {
        }

        // PORTED_RVA: 0x58c8108
        public override void RunDebugger()
        {
        }

        // PORTED_RVA: 0x58c810c
        public override void ValidateIntegration()
        {
        }

        // PORTED_RVA: 0x58c8110
        // PORTED_RVA: 0x58c9154
        private async global::Framework.Legacy.Core.Awaiter.IAwaiter<bool> StartWaitGapBetweenShow(int seconds)
        {
            await global::System.Threading.Tasks.Task.Delay(seconds * 1000);
            return true;
        }

        // PORTED_RVA: 0x58c81cc
        // PORTED_RVA: 0x58c8338
        private new async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> Reconnect()
        {
            while (!_manager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper.IsAuthenticated)
            {
                await global::System.Threading.Tasks.Task.Yield();
            }

            return global::Models.Unit.Unit.unit;
        }

        // PORTED_RVA: 0x58c8294
        protected override void OnDeactivate()
        {
        }
    }
}
