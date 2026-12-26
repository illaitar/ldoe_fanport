// PORTED_CLASS: Client.Manager.Ads.AppLovinMax.AppLovinMediationController
using System.Collections.Generic;
using System.Threading.Tasks;
using AppsFlyerSDK;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Manager.Ads;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.Core.Models.Content;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;

namespace Client.Manager.Ads.AppLovinMax
{
    public class AppLovinMediationController : AdsControllerBase
    {
        private IAwaiter<AdsShowResult> _adsShowAwaiter = CompletedAwaiter.Default<AdsShowResult>();
        private bool _maxSdkInitialized;
        private string _currencyId;

        // PORTED_RVA: 0x4ead1b8
        public override bool RewardedShowIsComplete => _adsShowAwaiter.IsCompleted;

        // PORTED_RVA: 0x4ead258
        public override bool IsAvailable => _maxSdkInitialized && RewardedShowIsComplete;

        // PORTED_RVA: 0x4ead278
        public AppLovinMediationController(GameManager manager)
            : base(manager)
        {
        }

        // PORTED_RVA: 0x4ead334
        protected override async void OnActivate()
        {
            MaxSdkBase.SdkConfiguration configuration = await new AppLovinInitIntention().Init().ContinueInMainThread();
            if (!configuration.IsSuccessfullyInitialized)
            {
                return;
            }

            _maxSdkInitialized = true;
            _currencyId = GetAdImpressionCurrencyId();
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += ImpressionSuccessEvent;
            await PreloadPlacement("revive");
        }

        // PORTED_RVA: 0x4ead3dc
        public override async IAwaiter<AdsShowResult> ShowRewardedAd(IAdsContext context)
        {
            if (!_inited)
            {
                return AdsShowResult.Failed;
            }

            IEither<string, string> adUnitEither = ConvertPlacementNameToAppLovinUnitId(context.Placement);
            if (adUnitEither.IsLeft)
            {
                return AdsShowResult.Failed;
            }

            string adUnitId = adUnitEither.AsRight;
            _manager.ModalDialogsManager.ActionInProgressDialog.Show();
            if (!await new AppLovinLoadRewardedAdIntention(adUnitId).LoadRewardedAd().ContinueInMainThread())
            {
                _manager.ModalDialogsManager.ActionInProgressDialog.Hide();
                return AdsShowResult.Failed;
            }

            MaxSdk.SetHasUserConsent(_manager.AnalyticsManager.CmpController.IsConsentGiven());
            bool isSoundMute = _manager.SoundManager.IsMute;
            bool isMusicMute = _manager.SoundManager.IsMuteBattle;
            SetMute(isSoundMute, isMusicMute, true);
            _adsShowAwaiter = ShowRewardedAdAsync(adUnitId, context.Placement);
            AdsShowResult result = await _adsShowAwaiter.ContinueInMainThread();
            SetMute(isSoundMute, isMusicMute, false);
            _manager.ModalDialogsManager.ActionInProgressDialog.Hide();
            return result;
        }

        // PORTED_RVA: 0x4ead4c8
        private void ImpressionSuccessEvent(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            ImpressionAnalyticsEventData impressionData = new ImpressionAnalyticsEventData(
                adUnitId,
                adInfo.NetworkName,
                MediationNetwork.ApplovinMax,
                adInfo.Placement,
                adInfo.Revenue,
                _currencyId);
            _manager.AnalyticsManager.SendImpressionSuccessEvent(impressionData);
        }

        // PORTED_RVA: 0x4ead584
        private async IAwaiter<bool> PreloadPlacement(string placementId)
        {
            IEither<string, string> adUnitEither = ConvertPlacementNameToAppLovinUnitId(placementId);
            if (adUnitEither.IsLeft)
            {
                return false;
            }

            return await new AppLovinLoadRewardedAdIntention(adUnitEither.AsRight).LoadRewardedAd().ContinueInMainThread();
        }

        // PORTED_RVA: 0x4ead66c
        private async IAwaiter<AdsShowResult> ShowRewardedAdAsync(string adUnitId, string placementId)
        {
            (AdsShowResult result, MaxSdkBase.AdInfo _) = await new AppLovinShowRewardedAdIntention(adUnitId, placementId).ShowRewardedAd().ContinueInMainThread();
            await Task.Delay(100).ContinueInMainThread();
            await Reconnect().ContinueInMainThread();
            return result;
        }

        // PORTED_RVA: 0x4ead768
        private IEither<string, string> ConvertPlacementNameToAppLovinUnitId(string placementName)
        {
            if (_manager.References == null || _manager.References.ContentViews == null)
            {
                return new Left<string, string>("References were not initialized");
            }

            if (!_manager.References.ContentViews.TryGetValue("ads_settings", out ContentView contentView))
            {
                return new Left<string, string>("Could not find ads_settings node in content views");
            }

            IDictionary<string, object> convertersNode = contentView.ParamsNode.TryGetNode("placements_to_applovin_ids_converters");
            string platformKey;
            if (Platform.CurrentEnvironment == Platform.Environment.Editor)
            {
                platformKey = "android";
            }
            else if (Platform.CurrentAndroid == Platform.Android.Huawei)
            {
                platformKey = "huawei";
            }
            else if (Platform.CurrentMobile == Platform.Mobile.Android)
            {
                platformKey = "android";
            }
            else if (Platform.CurrentMobile == Platform.Mobile.Ios)
            {
                platformKey = "ios";
            }
            else
            {
                platformKey = "none";
            }

            string adUnitId = convertersNode.TryGetNode(platformKey).GetString(placementName, "");
            if (!string.IsNullOrEmpty(adUnitId))
            {
                return new Right<string, string>(adUnitId);
            }

            return new Left<string, string>("Could not find AppLovin ad unit id by placement " + placementName);
        }

        // PORTED_RVA: 0x4eada44
        public override void OnApplicationPause(bool pause)
        {
        }

        // PORTED_RVA: 0x4eada48
        public override void ChangeUserUid(string uid)
        {
            MaxSdk.SetUserId(uid);
        }

        // PORTED_RVA: 0x4eadaa0
        public override void SetConsent(bool consentGiven)
        {
            MaxSdk.SetHasUserConsent(consentGiven);
        }

        // PORTED_RVA: 0x4eadaf8
        public override void RunDebugger()
        {
            MaxSdk.ShowMediationDebugger();
        }

        // PORTED_RVA: 0x4eadb48
        public override void ValidateIntegration()
        {
        }

        // PORTED_RVA: 0x4eadb4c
        protected override void OnDeactivate()
        {
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= ImpressionSuccessEvent;
            _maxSdkInitialized = false;
        }
    }
}
