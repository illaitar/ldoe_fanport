// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker.ChiefBikerDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price.SyncPrices;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker
{
    public class ChiefBikerDialog : ModalDialogController
    {
        public CustomText Message;
        public CustomText InfoLabel;
        public CustomText ReadyLabel;
        public CustomText TimerLabel;

        [Space]
        public GameObject StatusReadyGo;
        public GameObject StatusTimerGo;

        [Space]
        public Button StartButton;

        private ChiefBikerWeekViewDescription _week;
        private ChiefBikerViewDescription _description;
        private ISyncPriceAction _actionDescription;
        private int _time;
        private bool _timerActive;

        // PORTED_RVA: 0x4fab8d4
        public void Setup(string contentId)
        {
            _description = new ChiefBikerViewDescription(_manager.References.ContentViews[contentId].ParamsNode);
            _week = null;
            _timerActive = false;
            foreach (ChiefBikerWeekViewDescription week in _description.Weeks)
            {
                if (_manager.References.Requirements[week.RequirementId].Requirement.Check(_manager.Player))
                {
                    _week = week;
                    break;
                }
            }

            if (_week == null)
            {
                return;
            }

            Message.text = LocalizationManager.GetTermTranslation(_week.Message, true);
            _actionDescription = _manager.References.SyncActions[_description.SkipActionId];
            bool questsCompleted = _manager.References.Requirements[_week.QuestsRequirementId].Requirement.Check(_manager.Player);
            bool robberyCompleted = _manager.References.Requirements[_week.RobberyRequirementId].Requirement.Check(_manager.Player);
            if (questsCompleted && robberyCompleted)
            {
                InfoLabel.enabled = false;
                ReadyLabel.enabled = true;
                StatusReadyGo.SetSafeActive(false);
                StatusTimerGo.SetSafeActive(true);
                StartButton.interactable = true;
                _timerActive = true;
                _time = (int)_manager.References.Amounts[_week.TimerAmountId].Amount.Generate(_manager.Player);
                TimerLabel.text = TextHelper.ParsTimeFull(_time);
            }
            else if (robberyCompleted)
            {
                InfoLabel.enabled = true;
                ReadyLabel.enabled = false;
                StatusReadyGo.SetSafeActive(false);
                StatusTimerGo.SetSafeActive(true);
                StartButton.interactable = false;
                _timerActive = true;
                _time = (int)_manager.References.Amounts[_week.TimerAmountId].Amount.Generate(_manager.Player);
                TimerLabel.text = TextHelper.ParsTimeFull(_time);
                double questsAmount = _manager.References.Amounts[_week.QuestsAmountId].Amount.Generate(_manager.Player);
                InfoLabel.text = LocalizationManager.GetTranslation("season_07_chief_biker_complete_all_quests", true)
                    + string.Format(" ({0}/{1})", questsAmount, _week.QuestsCount);
            }
            else if (questsCompleted)
            {
                InfoLabel.enabled = false;
                ReadyLabel.enabled = true;
                StatusReadyGo.SetSafeActive(true);
                StatusTimerGo.SetSafeActive(false);
                StartButton.interactable = true;
            }
            else
            {
                InfoLabel.enabled = true;
                ReadyLabel.enabled = false;
                StatusReadyGo.SetSafeActive(true);
                StatusTimerGo.SetSafeActive(false);
                StartButton.interactable = false;
                double questsAmount = _manager.References.Amounts[_week.QuestsAmountId].Amount.Generate(_manager.Player);
                InfoLabel.text = LocalizationManager.GetTranslation("season_07_chief_biker_complete_all_quests", true)
                    + string.Format(" ({0}/{1})", questsAmount, _week.QuestsCount);
            }

            Attach();
        }

        // PORTED_RVA: 0x4facc6c
        private void OnStartClick()
        {
            _manager.SoundManager.PlaySound("sounds_interface_main_click");
            StartButton.interactable = false;
            if (_timerActive)
            {
                ConfirmDonateDialog dialog = _manager.ModelView.DialogsModel.OverlayDialogs.Get<ConfirmDonateDialog>("confirm_donate");
                dialog.SetText(
                    "chief_biker_dialog_reset_location_dialog",
                    _actionDescription.SyncPrice.GetAmount(_manager.Player).ToString(CultureInfo.InvariantCulture));
                dialog.AddOnConfirm(OnBuyDialogClose);
                dialog.Show();
                return;
            }

            StartReward();
        }

        // PORTED_RVA: 0x4facf48
        private void StartReward()
        {
            Arguments args = new Arguments();
            args.AddEntity("location", _manager.LocationsManager.Current);
            _manager.References.Rewards[_week.StartRewardId].Reward.Award(_manager.Player, args);
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4fad144
        private void SecondsRateOnOnTick()
        {
            if (!_timerActive)
            {
                return;
            }

            if (_time <= 0)
            {
                _timerActive = false;
                StatusReadyGo.SetSafeActive(true);
                StatusTimerGo.SetSafeActive(false);
            }

            TimerLabel.text = TextHelper.ParsTimeFull(_time--);
        }

        // PORTED_RVA: 0x4fad208
        private void OnBuyDialogClose(bool result)
        {
            if (!result)
            {
                StartButton.interactable = true;
                return;
            }

            if (_actionDescription.Check(_manager.Player))
            {
                _actionDescription.Make("chief_biker_dialog", _manager.Player);
                _manager.SoundManager.PlaySound("sounds_other_coin");
                StartReward();
            }
            else if (!_actionDescription.CheckPrice(_manager.Player))
            {
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    { "category", "money" }
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", param);
                OnBackgroundButtonClick();
            }
        }

        // PORTED_RVA: 0x4fad560
        protected override void OnHide()
        {
            Detach();
        }

        // PORTED_RVA: 0x4fad678
        protected override void OnNativeReturn()
        {
            OnBackgroundButtonClick();
        }

        // PORTED_RVA: 0x4facb70
        private void Attach()
        {
            _manager.ModelView.SecondsRate.OnTick += SecondsRateOnOnTick;
            StartButton.onClick.AddListener(OnStartClick);
        }

        // PORTED_RVA: 0x4fad57c
        private void Detach()
        {
            _manager.ModelView.SecondsRate.OnTick -= SecondsRateOnOnTick;
            StartButton.onClick.RemoveListener(OnStartClick);
        }

        // PORTED_RVA: 0x4fad688
        public override void Dispose()
        {
            Detach();
            base.Dispose();
        }

        // PORTED_RVA: 0x4fad6a4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4fad738
        public ChiefBikerDialog()
        {
        }
    }
}
