// PORTED_CLASS: Assets.Core.Manager.AdsManager
using System;
using Assets.Core.Any;
using Assets.Core.Manager.Ads;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.ThirdParty.IDFAPlugin;
using Client.Manager.Ads.AppLovinMax;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Manager
{
    public class AdsManager : BaseCoreController
    {
        private readonly GameManager _manager;
        private readonly AdsModelView _adsModelView;
        private readonly IdfaController _idfaController;
        private IAdsController _adsController;
        private bool _enable;

        // PORTED_RVA: 0x576de30
        // PORTED_RVA: 0x576decc
        public event AdsAwardedEvent OnAwardedForAds = delegate { };

        // PORTED_RVA: 0x576df68
        // PORTED_RVA: 0x576ebd0
        public AdsManager(GameManager manager)
        {
            _manager = manager;
            _adsModelView = _manager.ModelView.AdsModelView;
            _idfaController = new IdfaController(manager);
            _adsController = BuildAdsController(_manager);
        }

        // PORTED_RVA: 0x576e144
        protected override void OnActivate()
        {
            _adsController.Activate();
            _adsModelView.ShowAdsStarted += ShowAd;
            _adsModelView.CheckAdsAvailable += CheckAvailable;
        }

        // PORTED_RVA: 0x576e2a8
        public void OnApplicationPause(bool pause)
        {
            if (_inited)
            {
                _adsController.OnApplicationPause(pause);
            }
        }

        // PORTED_RVA: 0x576e368
        // PORTED_RVA: 0x576ebd4
        // PORTED_RVA: 0x576f3b4
        private async void ShowAd(IAdsContext context, Action<bool> completeCallback)
        {
            AdsShowResult result;
            if (_adsModelView.CheckSkipAdsAvailable(_manager.EntityContext, context.AdUnit))
            {
                context = new SkipAdsContext(_manager.EntityContext, context);
                result = AdsShowResult.Completed;
            }
            else
            {
                result = await ShowRealAd(context);
            }

            bool awarded = await context.ResolveWatchedAds(result, true);
            if (awarded)
            {
                CallAwardedForAds(context.ActionId);
            }

            completeCallback(awarded);
        }

        // PORTED_RVA: 0x576e440
        private IAwaiter<AdsShowResult> ShowRealAd(IAdsContext context)
        {
            if (!CheckAvailable() || !context.Check() || !_adsController.RewardedShowIsComplete)
            {
                return CompletedAwaiter.Of(AdsShowResult.Failed);
            }

            _manager.PauseResolver.PauseRestartScene();
            return _adsController.ShowRewardedAd(context);
        }

        // PORTED_RVA: 0x576e6e8
        public void InitIdfaController()
        {
            _idfaController.Activate();
        }

        // PORTED_RVA: 0x576e700
        public void SetEnable(bool enable)
        {
            _enable = enable;
        }

        // PORTED_RVA: 0x576e708
        public void ChangeUserUid(string uid)
        {
            if (_inited)
            {
                _adsController.ChangeUserUid(uid);
            }
        }

        // PORTED_RVA: 0x576e0e8
        private IAdsController BuildAdsController(GameManager manager)
        {
            return new AppLovinMediationController(manager);
        }

        // PORTED_RVA: 0x576e624
        private bool CheckAvailable()
        {
            return _inited && _enable && _adsController.IsAvailable;
        }

        // PORTED_RVA: 0x576e7c8
        private void CallAwardedForAds(string actionId)
        {
            OnAwardedForAds(actionId);
        }

        // PORTED_RVA: 0x576e7e8
        public void SetConsent(bool consentGiven)
        {
            _adsController.SetConsent(consentGiven);
        }

        // PORTED_RVA: 0x576e894
        public void RunMediationsDebugger()
        {
            _adsController.RunDebugger();
        }

        // PORTED_RVA: 0x576e938
        public void ValidateIntegration()
        {
            _adsController.ValidateIntegration();
        }

        // PORTED_RVA: 0x576e9dc
        protected override void OnDeactivate()
        {
            _adsModelView.ShowAdsStarted -= ShowAd;
            _adsModelView.CheckAdsAvailable -= CheckAvailable;
            _adsController.Deactivate();
            _idfaController.Deactivate();
            _adsController = null;
        }
    }
}
