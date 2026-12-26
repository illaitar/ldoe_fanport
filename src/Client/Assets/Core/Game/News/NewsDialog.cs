// PORTED_CLASS: Assets.Core.Game.News.NewsDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Game.Dialogs;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;

namespace Assets.Core.Game.News
{
    public class NewsDialog : ModalDialogController
    {
        [SerializeField]
        private RectTransform _webViewRect;
        private NewsWebViewController _newsWebViewController;

        // PORTED_RVA: 0x4876cc8
        // PORTED_RVA: 0x4876d64
        public event Action OnClose;

        // PORTED_RVA: 0x4876e00
        protected override void OnInit()
        {
            base.OnInit();
            _newsWebViewController = new NewsWebViewController(_manager, _webViewRect);
        }

        // PORTED_RVA: 0x4877104
        private void Attach()
        {
            _newsWebViewController.OnClose += OnCloseWebView;
            _manager.ModelView.SystemEventsModelView.OnPauseRestartScene += OnPause;
        }

        // PORTED_RVA: 0x4877284
        private void Detach()
        {
            _newsWebViewController.OnClose -= OnCloseWebView;
            _manager.ModelView.SystemEventsModelView.OnPauseRestartScene -= OnPause;
            _newsWebViewController.Detach();
        }

        // PORTED_RVA: 0x4877454
        private void OnPause()
        {
            Hide();
        }

        // PORTED_RVA: 0x487745c
        private void OnCloseWebView()
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x487746c
        protected override void OnShown()
        {
            base.OnShown();
            LoadWebViewController();
            Attach();
        }

        // PORTED_RVA: 0x4877498
        private void LoadWebViewController()
        {
            _newsWebViewController.Start();
        }

        // PORTED_RVA: 0x48774d4
        public void SetActiveShopButtons(bool isActive)
        {
            _newsWebViewController.SetActiveShopButtons(isActive);
        }

        // PORTED_RVA: 0x4877560
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4877570
        private void CallClose()
        {
            OnClose?.Invoke();
        }

        // PORTED_RVA: 0x487758c
        protected override void OnHide()
        {
            base.OnHide();
            Detach();
            CallClose();
        }

        // PORTED_RVA: 0x48775c8
        public override void Dispose()
        {
            _newsWebViewController.Dispose();
            base.Dispose();
        }

        // PORTED_RVA: 0x48777a0
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4877834
        public NewsDialog()
        {
        }
    }
}
