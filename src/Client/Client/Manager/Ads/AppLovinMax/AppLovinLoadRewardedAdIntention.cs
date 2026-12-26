// PORTED_CLASS: Client.Manager.Ads.AppLovinMax.AppLovinLoadRewardedAdIntention
using System.Diagnostics;
using Assets.Core.Extensions;
using Framework.Legacy.Core.Awaiter;

namespace Client.Manager.Ads.AppLovinMax
{
    public class AppLovinLoadRewardedAdIntention
    {
        private readonly Awaiter<bool> _loadAwaiter = new Awaiter<bool>();
        private readonly string _adUnitId;

        // PORTED_RVA: 0x4eaca28
        public AppLovinLoadRewardedAdIntention(string adUnitId)
        {
            _adUnitId = adUnitId;
        }

        // PORTED_RVA: 0x4eacac4
        public async IAwaiter<bool> LoadRewardedAd()
        {
            if (MaxSdk.IsRewardedAdReady(_adUnitId))
            {
                return true;
            }

            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += RewardedAdLoaded;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += OnAdLoadFailedEvent;
            MaxSdk.LoadRewardedAd(_adUnitId);
            bool result = await _loadAwaiter.ContinueInMainThread();
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent -= RewardedAdLoaded;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent -= OnAdLoadFailedEvent;
            return result;
        }

        // PORTED_RVA: 0x4eacb8c
        private void RewardedAdLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            _loadAwaiter.Complete(_adUnitId == adUnitId);
        }

        // PORTED_RVA: 0x4eacbf8
        private void OnAdLoadFailedEvent(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            _loadAwaiter.Complete(false);
        }

        // PORTED_RVA: 0x4eacc4c
        [Conditional("LDOE_LOGS")]
        private void Log(string text)
        {
        }
    }
}
