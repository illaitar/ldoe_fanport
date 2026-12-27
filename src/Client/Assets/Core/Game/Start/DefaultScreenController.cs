// PORTED_CLASS: Assets.Core.Game.Start.DefaultScreenController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Any;
using Assets.Core.Any.BuildExtensions;
using Assets.Core.Game.Dialogs;
using Assets.Core.Manager;
using Common.ReactCore;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Game.Start
{
    public class DefaultScreenController : LoadingScreenController
    {
        [SerializeField]
        private float _showLoadStepDelay = 90f;
        private SupportButtonController _supportButtonController;
        private ValueTuple<IAwaiter<Unit>, SimpleCancellationToken> _showSupportButton;
        private DateTime _startTime;
        private bool _overlayMode;
        private IController _devSaveResetGesture;

        // PORTED_RVA: 0x480ffac
        private DefaultScreenContainer Container => (DefaultScreenContainer)View;

        // PORTED_RVA: 0x480fd98
        public override void Init(GameManager manager)
        {
            base.Init(manager);
            _supportButtonController = new SupportButtonController(manager, new UiToolkitSupportButtonView(Container.SupportButton));
            _supportButtonController.Activate();
            _devSaveResetGesture = BuildSaveResetController();
            _devSaveResetGesture.Activate();
            LoadingScreenRoot.SetActive(Container.GooglePlayCup, Manager.Platform == "android");
            LoadingScreenRoot.SetActive(Container.LoadStepLabel, false);
            _startTime = DateTime.UtcNow;
            ShowSupportButtonAsync();
        }

        // PORTED_RVA: 0x4810008
        private IController BuildSaveResetController()
        {
            if (!ResetProgressIntent.IsManualResetAvailable)
            {
                return BaseEmptyController.Instance;
            }

            return new DevSaveResetGestureController(Container.VersionLabel);
        }

        // PORTED_RVA: 0x48103b0
        protected override void OnShow()
        {
            base.OnShow();
            RestartLoadStepTimer();
            ApplyOverlayMode();
        }

        // PORTED_RVA: 0x4810504
        public override void SetOverlayMode(bool overlay)
        {
            _overlayMode = overlay;
            RestartLoadStepTimer();
            ApplyOverlayMode();
        }

        // PORTED_RVA: 0x4810438
        private void RestartLoadStepTimer()
        {
            _startTime = DateTime.UtcNow;
            LoadingScreenRoot.SetActive(Container.LoadStepLabel, false);
        }

        // PORTED_RVA: 0x48104ac
        private void ApplyOverlayMode()
        {
            LoadingScreenRoot.SetActive(Container.ProgressRoot, !_overlayMode);
            if (!_overlayMode)
            {
                ShowSupportButtonAsync();
                return;
            }

            CancelSupportButtonShowing();
            _supportButtonController.Hide();
        }

        // PORTED_RVA: 0x48105ac
        protected override void OnUpdate()
        {
            base.OnUpdate();
            if (InitedController && !_overlayMode && (DateTime.UtcNow - _startTime).TotalSeconds >= _showLoadStepDelay)
            {
                LoadingScreenRoot.SetActive(Container.LoadStepLabel, true);
                Container.SetLoadStepText(Manager.CurrentLoadStepId);
            }
        }

        // PORTED_RVA: 0x4810738
        public override void UpdateAlphaVersion(bool isAlpha)
        {
            LoadingScreenRoot.SetActive(Container.AlphaVersionLabel, Manager.IsAlphaVersion);
        }

        // PORTED_RVA: 0x481077c
        public void SetSplash(Sprite sprite)
        {
            Container.Splash.Sprite = sprite;
        }

        // PORTED_RVA: 0x48107a8
        public void SetLoadingInfo(string text)
        {
            Container.LoadingInfoLabel.text = text;
        }

        // PORTED_RVA: 0x48107dc
        public void SetLoadingInfoActive(bool isActive)
        {
            LoadingScreenRoot.SetActive(Container.LoadingInfoLabel, isActive);
        }

        // PORTED_RVA: 0x48101d4
        private void ShowSupportButtonAsync()
        {
            if (_showSupportButton.Item1 != null && !_showSupportButton.Item1.IsCompleted)
            {
                return;
            }

            SimpleCancellationToken cancellationToken = new SimpleCancellationToken();
            _showSupportButton = (_supportButtonController.ShowAsync(cancellationToken), cancellationToken);
        }

        // PORTED_RVA: 0x4810520
        private void CancelSupportButtonShowing()
        {
            if (_showSupportButton.Item2 != null && !_showSupportButton.Item2.IsCancelled)
            {
                _showSupportButton.Item2.Cancel();
                _showSupportButton = default;
            }
        }

        // PORTED_RVA: 0x4810800
        protected override void OnHidden()
        {
            CancelSupportButtonShowing();
            _supportButtonController.Hide();
            base.OnHidden();
        }

        // PORTED_RVA: 0x481084c
        public override void Dispose()
        {
            base.Dispose();
            CancelSupportButtonShowing();
            _supportButtonController.Deactivate();
            _devSaveResetGesture.Deactivate();
        }

        // PORTED_RVA: 0x4810910
        public DefaultScreenController()
        {
        }
    }
}
