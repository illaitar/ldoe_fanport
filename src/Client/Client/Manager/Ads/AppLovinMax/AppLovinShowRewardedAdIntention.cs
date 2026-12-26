// PORTED_CLASS: Client.Manager.Ads.AppLovinMax.AppLovinShowRewardedAdIntention
using System;
using Assets.Core.Extensions;
using Assets.Core.Manager.Ads;
using Framework.Legacy.Core.Awaiter;

namespace Client.Manager.Ads.AppLovinMax
{
    public class AppLovinShowRewardedAdIntention
    {
        private readonly Awaiter<ValueTuple<AdsShowResult, MaxSdkBase.AdInfo>> _showAwaiter = new Awaiter<ValueTuple<AdsShowResult, MaxSdkBase.AdInfo>>();
        private readonly string _adUnitId;
        private readonly string _placementId;

        // PORTED_RVA: 0x4eafb24
        public AppLovinShowRewardedAdIntention(string adUnitId, string placementId)
        {
            _adUnitId = adUnitId;
            _placementId = placementId;
        }

        // PORTED_RVA: 0x4eafbdc
        public async IAwaiter<ValueTuple<AdsShowResult, MaxSdkBase.AdInfo>> ShowRewardedAd()
        {
            if (!MaxSdk.IsRewardedAdReady(_adUnitId))
            {
                _showAwaiter.Complete(new ValueTuple<AdsShowResult, MaxSdkBase.AdInfo>(AdsShowResult.Failed, null));
                return new ValueTuple<AdsShowResult, MaxSdkBase.AdInfo>(AdsShowResult.Failed, null);
            }

            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += OnAdHidden;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += OnDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += OnAdDisplayStart;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += OnAdRewarded;
            MaxSdk.ShowRewardedAd(_adUnitId, _placementId);
            ValueTuple<AdsShowResult, MaxSdkBase.AdInfo> result = await _showAwaiter.ContinueInMainThread();
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= OnAdHidden;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= OnDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= OnAdDisplayStart;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= OnAdRewarded;
            MaxSdk.LoadRewardedAd(_adUnitId);
            return result;
        }

        // PORTED_RVA: 0x4eafcfc
        private void OnAdDisplayStart(string unitId, MaxSdkBase.AdInfo adInfo)
        {
        }

        // PORTED_RVA: 0x4eafd00
        private void OnAdRewarded(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
            _showAwaiter.Complete(new ValueTuple<AdsShowResult, MaxSdkBase.AdInfo>(AdsShowResult.Completed, adInfo));
        }

        // PORTED_RVA: 0x4eafd9c
        private void OnDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            _showAwaiter.Complete(new ValueTuple<AdsShowResult, MaxSdkBase.AdInfo>(AdsShowResult.Failed, adInfo));
        }

        // PORTED_RVA: 0x4eafe38
        private void OnAdHidden(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            _showAwaiter.Complete(new ValueTuple<AdsShowResult, MaxSdkBase.AdInfo>(AdsShowResult.Canceled, adInfo));
        }
    }
}
