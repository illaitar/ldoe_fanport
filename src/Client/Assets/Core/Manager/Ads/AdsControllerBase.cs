// PORTED_CLASS: Assets.Core.Manager.Ads.AdsControllerBase
using Extensions;

namespace Assets.Core.Manager.Ads
{
    public abstract class AdsControllerBase : global::Assets.Core.Any.BaseCoreController, global::Assets.Core.Manager.Ads.IAdsController, global::Common.ReactCore.IController
    {
        protected readonly global::Assets.Core.Manager.GameManager _manager;

        // PORTED_RVA: 0x58c7470
        public bool IsInited => _inited;

        public abstract bool RewardedShowIsComplete { get; }
        public abstract bool IsAvailable { get; }

        // PORTED_RVA: 0x58c7478
        protected AdsControllerBase(global::Assets.Core.Manager.GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x58c74a8
        protected string GetAdImpressionCurrencyId()
        {
            return _manager.References.ContentViews["ironsource_settings_for_appsflyer_ad_revenue"].ParamsNode.GetString("currency_id", "");
        }

        // PORTED_RVA: 0x58c7564
        protected void SetMute(bool isSoundMute, bool isMusicMute, bool value)
        {
            if (!isSoundMute)
            {
                _manager.SoundManager.SetSoundMute(value);
            }

            if (!isMusicMute)
            {
                _manager.SoundManager.SetMusicMute(value);
            }
        }

        // PORTED_RVA: 0x58c75d0
        // PORTED_RVA: 0x58c76a0
        protected async global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Models.Unit.Unit> Reconnect()
        {
            while (!_manager.RequestManager.BtlConnection.UdpHost.UdpUserWrapper.IsAuthenticated)
            {
                await global::System.Threading.Tasks.Task.Yield();
            }

            return global::Models.Unit.Unit.unit;
        }

        // PORTED_RVA: 0x58c7698
        protected void Log(string text)
        {
        }

        // PORTED_RVA: 0x58c769c
        protected void LogError(string text)
        {
        }

        public abstract global::Framework.Legacy.Core.Awaiter.IAwaiter<global::Assets.Core.Manager.Ads.AdsShowResult> ShowRewardedAd(global::Assets.Core.Manager.ModelViews.Ads.IAdsContext context);
        public abstract void OnApplicationPause(bool pause);
        public abstract void ChangeUserUid(string uid);
        public abstract void SetConsent(bool consentGiven);
        public abstract void RunDebugger();
        public abstract void ValidateIntegration();
    }
}
