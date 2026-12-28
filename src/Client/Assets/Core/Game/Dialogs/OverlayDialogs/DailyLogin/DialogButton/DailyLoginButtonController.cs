// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton.DailyLoginButtonController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton
{
    public class DailyLoginButtonController : global::Assets.Core.Game.Battle.Gui.MainUI.Buttons.UiPushButtonController
    {
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton.DailyLoginButtonContainer _container;
        private global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DailyLoginModel _model;

        public override string KeyId
        {
            // PORTED_RVA: 0x4f9f318
            get => "daily_login_button";
        }

        // PORTED_RVA: 0x4f9f358
        protected override void OnInit()
        {
            _container = (global::Assets.Core.Game.Dialogs.OverlayDialogs.DailyLogin.DialogButton.DailyLoginButtonContainer)Container;
            _model = Manager.Player.DailyLogin;
            UpdateNotify();
            UpdateButtonVisibility();
            Attach();
        }

        // PORTED_RVA: 0x4f9f9a8
        private void OnClick()
        {
            Manager.ModelView.DialogsModel.ShowOverlayDialog(new global::Assets.Core.Manager.ModelViews.DialogParams("daily_login", null));
        }

        // PORTED_RVA: 0x4f9f44c
        private void UpdateNotify()
        {
            if (_model == null)
            {
                return;
            }
            int unclaimed = _model.GetUnclaimedRewardsCount();
            bool noAds = !Manager.References.Actions.TryGetValue(_model.ViewDescription.AdsActionId, out global::Assets.Core.Models.Actions.IActionDescription adsAction) ||
                         !adsAction.Check(Manager.Player, null);
            string notifyText = string.Empty;
            int skipped = _model.GetSkippedRewardsCount();
            int notifyColorState;
            int notifyState;
            if (!EnableStatusListener.Enabled)
            {
                notifyColorState = 0;
                notifyState = 0;
            }
            else if (unclaimed > 0)
            {
                notifyColorState = 0;
                notifyState = 1;
                notifyText = unclaimed.ToString();
            }
            else if (skipped > 0)
            {
                if (!noAds && _model.HaveAdsSkip())
                {
                    notifyColorState = 0;
                    notifyState = 3;
                }
                else
                {
                    notifyColorState = _model.CurrentSetList.SkipOnlyForAds ? 0 : 2;
                    notifyState = notifyColorState;
                }
                notifyText = skipped.ToString();
            }
            else
            {
                notifyColorState = 0;
                notifyState = 0;
            }
            _container.NotifyText.SetText(notifyText);
            _container.NotifyState.State = notifyState;
            _container.NotifyColorState.State = notifyColorState;
        }

        // PORTED_RVA: 0x4f9fa70
        private void OnRewardClaimed(global::Assets.Core.Models.DailyLogin.DailyLoginDialogItemDescription description)
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x4f9fa74
        private void OnPeriodChanged()
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x4f9fa78
        private void OnCurrentSetListUpdated()
        {
            UpdateButtonVisibility();
            UpdateNotify();
        }

        // PORTED_RVA: 0x4f9fa90
        protected override void OnSetButtonEnable(bool state)
        {
            base.OnSetButtonEnable(state);
            UpdateNotify();
        }

        // PORTED_RVA: 0x4f9f728
        private void UpdateButtonVisibility()
        {
            global::Extensions.StringExtensionCanvasExtension.SetSafeActive(
                _container.Root,
                !(_model.CurrentSetList is global::Assets.Core.Models.DailyLogin.EmptyDailyLoginRewardsSetList));
        }

        // PORTED_RVA: 0x4f9faac
        private void OnCheckedDaysIncreased()
        {
            UpdateNotify();
        }

        // PORTED_RVA: 0x4f9f7c0
        private void Attach()
        {
            _container.Button.onClick.AddListener(OnClick);
            _model.RewardClaimed += OnRewardClaimed;
            _model.CheckedDaysIncreased += OnCheckedDaysIncreased;
            _model.CurrentSetListUpdated += OnCurrentSetListUpdated;
            _model.PeriodChanged += OnPeriodChanged;
        }

        // PORTED_RVA: 0x4f9fab0
        private void Detach()
        {
            if (_container != null && _container.Button != null)
            {
                _container.Button.onClick.RemoveListener(OnClick);
            }
            if (_model != null)
            {
                _model.RewardClaimed -= OnRewardClaimed;
                _model.CheckedDaysIncreased -= OnCheckedDaysIncreased;
                _model.CurrentSetListUpdated -= OnCurrentSetListUpdated;
                _model.PeriodChanged -= OnPeriodChanged;
            }
        }

        // PORTED_RVA: 0x4f9fc98
        protected override void OnDispose()
        {
            Detach();
        }

        // PORTED_RVA: 0x4f9fc9c
        public DailyLoginButtonController()
        {
        }
    }
}
