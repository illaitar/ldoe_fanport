// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.TermsPrivacy.TermsPrivacyDialogController
using System;
using System.Reflection;
using Assets.Core.Any;
using Assets.Core.Manager;
using Common.ReactCore;
using Extensions;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs.Overlay.TermsPrivacy
{
    public sealed class TermsPrivacyDialogController : IController
    {
        private readonly GameManager _manager;
        private readonly TermsPrivacyDialogModel _model;
        private readonly TermsPrivacyDialogContainer _view;
        private string _termsUrl;
        private string _privacyUrl;
        private bool _analyticsUrlOpened;

        // PORTED_RVA: 0x4dc7e08
        public TermsPrivacyDialogController(GameManager manager, TermsPrivacyDialogModel model, TermsPrivacyDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4dc8598
        public void Activate()
        {
            var licenseNode = _manager.BaseRawData.GetNode("license").GetNode(Platform.CurrentName);
            _termsUrl = licenseNode.GetString("url", string.Empty);
            _privacyUrl = licenseNode.GetString("privacy_url", string.Empty);

            _view.Backdrop.RegisterCallback<ClickEvent>(OnBackdropClicked);
            _view.TermsButton.clicked += OpenTerms;
            _view.PrivacyButton.clicked += OpenPrivacy;
            _view.AnalyticsOptOutButton.clicked += OpenAnalyticsOptOut;
            _view.GoogleCmpButton.clicked += ReopenCmpForm;
            Application.focusChanged += OnApplicationFocusChanged;

            _view.GoogleCmpButton.style.display = _manager.AnalyticsManager.CheckCmpFormAvailability()
                ? DisplayStyle.Flex
                : DisplayStyle.None;
            _view.TermsButton.Focus();
        }

        // PORTED_RVA: 0x4dc8a08
        public void Deactivate()
        {
            Application.focusChanged -= OnApplicationFocusChanged;
            _view.Backdrop.UnregisterCallback<ClickEvent>(OnBackdropClicked);
            _view.TermsButton.clicked -= OpenTerms;
            _view.PrivacyButton.clicked -= OpenPrivacy;
            _view.AnalyticsOptOutButton.clicked -= OpenAnalyticsOptOut;
            _view.GoogleCmpButton.clicked -= ReopenCmpForm;
        }

        // PORTED_RVA: 0x4dc8c80
        private void OnBackdropClicked(ClickEvent clickEvent)
        {
            if (clickEvent.target == _view.Backdrop)
            {
                _model.Hide();
            }
        }

        // PORTED_RVA: 0x4dc8e78
        private void OpenTerms()
        {
            Application.OpenURL(_termsUrl);
        }

        // PORTED_RVA: 0x4dc8ed4
        private void OpenPrivacy()
        {
            Application.OpenURL(_privacyUrl);
        }

        // PORTED_RVA: 0x4dc8f30
        private void ReopenCmpForm()
        {
            _manager.AnalyticsManager.CmpController.ReOpenCMPForm();
        }

        // PORTED_RVA: 0x4dc8f54
        private void OpenAnalyticsOptOut()
        {
            _view.AnalyticsOptOutButton.SetEnabled(false);
            Type dataPrivacyType = Type.GetType("UnityEngine.Analytics.DataPrivacy, Unity.Analytics.DataPrivacy");
            MethodInfo fetchMethod = dataPrivacyType?.GetMethod("FetchPrivacyUrl", BindingFlags.Public | BindingFlags.Static);
            if (fetchMethod != null)
            {
                fetchMethod.Invoke(null, new object[]
                {
                    new Action<string>(OpenAnalyticsPrivacyUrl),
                    new Action<string>(OnAnalyticsPrivacyUrlFailure)
                });
            }
            else
            {
                OnAnalyticsPrivacyUrlFailure("DataPrivacy module is not available");
            }
        }

        // PORTED_RVA: 0x4dc9028
        private void OpenAnalyticsPrivacyUrl(string url)
        {
            _view.AnalyticsOptOutButton.SetEnabled(true);
            _analyticsUrlOpened = true;
            Application.OpenURL(url);
        }

        // PORTED_RVA: 0x4dc90b4
        private void OnAnalyticsPrivacyUrlFailure(string reason)
        {
            _view.AnalyticsOptOutButton.SetEnabled(true);
            Debug.LogWarning("Failed to get data privacy URL: " + reason);
        }

        // PORTED_RVA: 0x4dc915c
        private void OnApplicationFocusChanged(bool hasFocus)
        {
            if (hasFocus && _analyticsUrlOpened)
            {
                _analyticsUrlOpened = false;
                Type remoteSettingsType = Type.GetType("UnityEngine.RemoteSettings, UnityEngine.UnityAnalyticsModule");
                remoteSettingsType?.GetMethod("ForceUpdate", BindingFlags.Public | BindingFlags.Static)?.Invoke(null, null);
            }
        }
    }
}
