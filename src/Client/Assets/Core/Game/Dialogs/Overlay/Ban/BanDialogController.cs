// PORTED_CLASS: Assets.Core.Game.Dialogs.Overlay.Ban.BanDialogController
using System;
using Client.Game.Dialogs.HelpshiftProvider;
using Common.ReactCore;
using I2.Loc;
using UnityEngine;
using UnityEngine.UIElements;
using Utils;
using Assets.Core.Manager;

namespace Assets.Core.Game.Dialogs.Overlay.Ban
{
    public sealed class BanDialogController : IController
    {
        private const string UidButtonTerm = "ui_settings_uid_copy";
        private const string SupportButtonTerm = "ui_settings_button_support";
        private const long TimerIntervalMs = 1000L;
        private readonly GameManager _manager;
        private readonly BanDialogModel _model;
        private readonly BanDialogContainer _view;
        private IVisualElementScheduledItem _timer;

        // PORTED_RVA: 0x4dc7d48
        public BanDialogController(GameManager manager, BanDialogModel model, BanDialogContainer view)
        {
            _manager = manager;
            _model = model;
            _view = view;
        }

        // PORTED_RVA: 0x4dcab38
        public void Activate()
        {
            _manager.GameSceneManager.CurrentScene?.SceneController?.UiController?.EnableUi(false);
            _view.UidButton.clicked += OnUidButtonClick;
            _view.SupportButton.clicked += OnSupportButtonClick;
            _view.QuitButton.clicked += Application.Quit;
            _model.IsPermanent.Changed += OnIsPermanentChanged;
            _model.Reason.Changed += OnReasonChanged;
            _view.UidButtonLabel.text = ToUpper(LocalizationManager.GetTermTranslation(UidButtonTerm));
            _view.SupportButtonLabel.text = ToUpper(LocalizationManager.GetTermTranslation(SupportButtonTerm));
            SetUidCopiedVisible(false);
            ApplyBanReason();
            ApplyPeriodPanel();
            SetTimerText();
            _timer = _view.schedule.Execute(SetTimerText).Every(TimerIntervalMs);
            SendOpenAnalytics();
        }

        // PORTED_RVA: 0x4dcb600
        public void Deactivate()
        {
            _timer.Pause();
            _model.IsPermanent.Changed -= OnIsPermanentChanged;
            _model.Reason.Changed -= OnReasonChanged;
            _view.QuitButton.clicked -= Application.Quit;
            _view.UidButton.clicked -= OnUidButtonClick;
            _view.SupportButton.clicked -= OnSupportButtonClick;
            _manager.GameSceneManager.CurrentScene?.SceneController?.UiController?.EnableUi(true);
        }

        // PORTED_RVA: 0x4dcb9bc
        private void OnIsPermanentChanged(bool oldValue, bool newValue)
        {
            ApplyPeriodPanel();
            SetTimerText();
        }

        // PORTED_RVA: 0x4dcb9d4
        private void OnReasonChanged(string oldValue, string newValue)
        {
            ApplyBanReason();
        }

        // PORTED_RVA: 0x4dcb2e0
        private void ApplyPeriodPanel()
        {
            if (_model.IsPermanent.Value)
            {
                _view.PeriodPanel.AddToClassList(BanDialogContainer.NoTimerClass);
            }
            else
            {
                _view.PeriodPanel.RemoveFromClassList(BanDialogContainer.NoTimerClass);
            }
        }

        // PORTED_RVA: 0x4dcb204
        private void ApplyBanReason()
        {
            string label = _model.ViewDescription.GetReasonLabel(_model.Reason.Value);
            _view.Description.text = LocalizationManager.GetTermTranslation(label);
        }

        // PORTED_RVA: 0x4dcb35c
        private void SetTimerText()
        {
            string text = _model.IsPermanent.Value
                ? LocalizationManager.GetTermTranslation(_model.ViewDescription.PermanentBanLabel)
                : TextHelper.ParsTime(Math.Max(0.0, (_model.EndTs.Value - _manager.TsNow.Now) / 1000.0));
            _view.Time.text = ToUpper(text);
        }

        // PORTED_RVA: 0x4dcb118
        private void SetUidCopiedVisible(bool isVisible)
        {
            _view.UidCopiedLabel.style.display = isVisible ? DisplayStyle.Flex : DisplayStyle.None;
        }

        // PORTED_RVA: 0x4dcb9d8
        private void OnUidButtonClick()
        {
            UniClipboard.SetText(_manager.GameSessionManager.UidSocket);
            SetUidCopiedVisible(true);
        }

        // PORTED_RVA: 0x4dcba94
        private void OnSupportButtonClick()
        {
            HelpshiftProvider.ShowFaQs(_manager);
        }

        // PORTED_RVA: 0x4dcb540
        private void SendOpenAnalytics()
        {
            int period = _model.IsPermanent.Value ? 0 : (int)(_model.EndTs.Value / 1000);
            _manager.AnalyticsManager.SendBanDialogOpenEvent(_model.Reason.Value, period);
        }

        // PORTED_RVA: 0x4dcb0e0
        private static string ToUpper(string value)
        {
            return string.IsNullOrEmpty(value) ? value : value.ToUpperInvariant();
        }
    }
}
