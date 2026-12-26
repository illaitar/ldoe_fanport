// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ShowMessageNotifyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.OverlayDialogs
{
    public class ShowMessageNotifyDialog : OkNotifyDialog
    {
        [SerializeField]
        private CustomText _header;

        [SerializeField]
        private CustomText _body;

        [SerializeField]
        private Button _closeButton;

        private string _innerHeader = string.Empty;
        private string _innerBody = string.Empty;

        // PORTED_RVA: 0x4f19174
        protected override void OnInit()
        {
            base.OnInit();
            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(OnCloseButtonClicked);
            }
        }

        // PORTED_RVA: 0x4f19258
        public void Setup(string viewId)
        {
            var contentView = _manager.References.ContentViews[viewId];
            _innerHeader = LocalizationManager.GetTermTranslation(contentView.Name);
            _innerBody = LocalizationManager.GetTermTranslation(contentView.Description);
        }

        // PORTED_RVA: 0x4f19378
        public void SetText(string header, string body)
        {
            _innerHeader = header;
            _innerBody = body;
        }

        // PORTED_RVA: 0x4f193a8
        public void SetTerm(string header, string body)
        {
            _innerHeader = LocalizationManager.GetTermTranslation(header);
            _innerBody = LocalizationManager.GetTermTranslation(body);
        }

        // PORTED_RVA: 0x4f19484
        protected override void OnShow()
        {
            base.OnShow();
            UpdateView();
        }

        // PORTED_RVA: 0x4f194a0
        private void UpdateView()
        {
            _header.text = string.IsNullOrEmpty(_innerHeader)
                ? LocalizationManager.GetTermTranslation(GetParam<string>("header"))
                : _innerHeader;
            _body.SetText(string.IsNullOrEmpty(_innerBody)
                ? LocalizationManager.GetTermTranslation(GetParam<string>("body"))
                : _innerBody);
        }

        // PORTED_RVA: 0x4f1962c
        protected override void OnHidden()
        {
            base.OnHidden();
            _header.text = string.Empty;
            _body.SetText(string.Empty);
        }

        // PORTED_RVA: 0x4f1968c
        private void OnCloseButtonClicked()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f19694
        public override void Dispose()
        {
            OnOkClick = null;
            base.Dispose();
            if (_closeButton != null)
            {
                _closeButton.onClick.RemoveListener(OnCloseButtonClicked);
            }
            _header.Release();
            _body.Release();
        }

        // PORTED_RVA: 0x4f10478
        public ShowMessageNotifyDialog()
        {
        }
    }
}
