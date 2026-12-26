// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog.RitualDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog
{
    public sealed class RitualDialogController : ModalDialogController
    {
        [Space]
        [SerializeField]
        private RitualDialogContainer _container;

        private IResource _currencyResource;
        private RitualDialogViewDescription _viewDescription;
        private PlayerStorageModel _ritualStorageModel;
        private string _dialogId;
        private IRitualGetRewardLogic _getRewardLogic;

        // PORTED_RVA: 0x4f3a828
        // PORTED_RVA: 0x4f3a830
        public RitualStagesViewController ViewController { get; private set; }

        // PORTED_RVA: 0x4f3a838
        public RitualDialogViewDescription ViewDescription => _viewDescription;

        // PORTED_RVA: 0x4f3a840
        public RitualDialogContainer Container => _container;

        // PORTED_RVA: 0x4f3a848
        protected override void OnShow()
        {
            base.OnShow();
            _dialogId = GetParam("ritual_dialog", "season_16_ritual_dialog_first_altar");
            _ritualStorageModel = _manager.Player.PlayerStorages.GetModel(_dialogId);
            _viewDescription = new RitualDialogViewDescription(_manager, _dialogId, _manager.References.ContentViews[_dialogId].ParamsNode);
            ViewController = new RitualStagesViewController(_manager, _ritualStorageModel, _viewDescription, _container);
            _currencyResource = _manager.Player.Resources.Get<IResource>(_viewDescription.CurrencyResourceId);
            _getRewardLogic = FactoryManager.Factory.Build<IRitualGetRewardLogic>(_viewDescription.ClaimRewardsLogicType, _manager, this);

            if (_viewDescription.ResetToDefaultRequirement.Check(_manager.Player, GetArgs(_manager)))
            {
                ViewController.ResetDataToCompletedState();
            }

            if (_viewDescription.ResetTSAmount.Generate(_manager.Player) - _manager.TsNow.Now <= 0.0)
            {
                ResetTimer();
            }

            SetupStaticView();
            RegenerateDialog();
            Attach();
        }

        // PORTED_RVA: 0x4f36ff0
        public void RegenerateDialog()
        {
            _container.RitualDialogState.State = ViewController.GetDialogState();
            ViewController.SetupStages();
            DrawThreatDescription(ViewController.GetCurrentThreatId());
            DrawMechanicDescription(_viewDescription.RitualStages[ViewController.GetCurrentCompletedStageIndex()]);
            DrawCurrency(_currencyResource.GetAmount());
            int selectedItemIndex = ViewController.GetCurrentSelectedItemIndex();
            SelectItem(_container.RightStageContainer.ItemRewards[selectedItemIndex].Id, selectedItemIndex);
            UpdateTimer();
        }

        // PORTED_RVA: 0x4f3bee8
        private void SetupStaticView()
        {
            _container.LeftStageContainer.BattlePassAmountIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.BattlePassPointsRewardIcon);
            _container.LeftStageContainer.ExperienceAmountIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.ExperiencePointsRewardIcon);
            _container.RightStageContainer.BattlePassAmountIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.BattlePassPointsRewardIcon);
            _container.RightStageContainer.ExperienceAmountIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.ExperiencePointsRewardIcon);
            _container.RightStageContainer.StartQuestCurrencyIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.CurrencyIcon);
            _container.RitualIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.RitualIcon);
            _container.CurrencyIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.CurrencyIcon);
            _container.CurrencyText.SetText(LocalizationManager.GetTermTranslation(_viewDescription.CurrencyTextTerm));
            _container.NameText.SetText(LocalizationManager.GetTermTranslation(_viewDescription.NameTerm));
            _container.DescriptionText.SetText(LocalizationManager.GetTermTranslation(_viewDescription.DescriptionTerm));
        }

        // PORTED_RVA: 0x4f3cdc4
        private void UpdateTimer()
        {
            double diff = Math.Max(0.0, (_viewDescription.ResetTSAmount.Generate(_manager.Player) + 1.0) - _manager.TsNow.Now);
            _container.Timer.SetText(TextHelper.ParsTimeWithoutSeconds(diff));
        }

        // PORTED_RVA: 0x4f3cfb4
        private void OnStartStageButtonClicked()
        {
            _manager.SoundManager.PlaySound(_viewDescription.StartRitualButtonSound);
            RitualStageDescription stage = _viewDescription.RitualStages[ViewController.GetNextStageIndex()];
            if (!stage.StartButtonAction.Check(_manager.Player, GetArgs(_manager)))
            {
                return;
            }

            stage.StartButtonAction.Make(_manager.Player, GetArgs(_manager));
            ViewController.ProceedStartStage(_currencyResource);
            _container.RightStageContainer.StartQuestButton.interactable = false;
            OnCloseButtonClick();
        }

        // PORTED_RVA: 0x4f3d304
        private void OnGetRewardButtonClicked()
        {
            _getRewardLogic.PressedGetReward();
            _manager.SoundManager.PlaySound(_viewDescription.GetRewardButtonSound);
        }

        // PORTED_RVA: 0x4f3d3c8
        private void OnSecondsRateTick()
        {
            if (_viewDescription.ResetTSAmount.Generate(_manager.Player) - _manager.TsNow.Now <= 0.0)
            {
                ResetTimer();
                RegenerateDialog();
            }

            UpdateTimer();
        }

        // PORTED_RVA: 0x4f3bdec
        private void ResetTimer()
        {
            _viewDescription.ResetTimerReward.Award(_manager.Player, GetArgs(_manager));
            ViewController.ResetDataToCompletedState();
            ViewController.ResetCompletedCount();
        }

        // PORTED_RVA: 0x4f3d2bc
        private void OnCloseButtonClick()
        {
            _manager.SoundManager.PlaySound(_viewDescription.CloseDialogButtonSound);
            Hide();
        }

        // PORTED_RVA: 0x4f3d5b8
        private void OnRewardItemClicked(BaseInteractiveDialogItem itemController, string rewardId)
        {
            SelectItem(rewardId, _container.RightStageContainer.ItemRewards.IndexOf((RitualInteractiveRewardController)itemController));
        }

        // PORTED_RVA: 0x4f3ccf4
        private void SelectItem(string rewardId, int itemIndex)
        {
            for (int i = 0; i < _container.RightStageContainer.ItemRewards.Count; i++)
            {
                _container.RightStageContainer.ItemRewards[i].SetItemSelected(itemIndex == i);
            }

            ViewController.SetCurrentRewardAndActivateButton(rewardId);
        }

        // PORTED_RVA: 0x4f3d7b0
        private void OnThreatClicked(BaseInteractiveDialogItem itemController, string threatId)
        {
            foreach (RitualInteractiveThreatController threat in _container.RightStageContainer.ItemThreats)
            {
                threat.SetItemSelected(threat == itemController);
            }

            DrawThreatDescription(threatId);
        }

        // PORTED_RVA: 0x4f3d964
        private void OnCurrencyResourceChanged(IResource resource, double oldValue, double newValue)
        {
            DrawCurrency(newValue);
        }

        // PORTED_RVA: 0x4f3c96c
        private void DrawThreatDescription(string threatId)
        {
            _container.RightStageContainer.ThreatText.SetText(_viewDescription.Threats[threatId].GetThreatDescription(_manager));
        }

        // PORTED_RVA: 0x4f3ca5c
        private void DrawMechanicDescription(RitualStageDescription description)
        {
            _container.MechanicDescriptionText.SetText(LocalizationManager.GetTermTranslation(description.MechanicDescriptionTerm));
        }

        // PORTED_RVA: 0x4f3cb08
        private void DrawCurrency(double newValue)
        {
            _container.CurrencyAmount.SetText(string.Format("{0}", (int)newValue));
        }

        // PORTED_RVA: 0x4f3db50
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f3c238
        private void Attach()
        {
            _container.RightStageContainer.StartQuestButton.onClick.AddListener(OnStartStageButtonClicked);
            _container.LeftStageContainer.GetRewardButton.onClick.AddListener(OnGetRewardButtonClicked);
            _container.CloseButton.onClick.AddListener(OnCloseButtonClick);
            _currencyResource.AmountChanged += OnCurrencyResourceChanged;
            foreach (RitualInteractiveThreatController threat in _container.RightStageContainer.ItemThreats)
            {
                threat.ItemClicked += OnThreatClicked;
            }

            foreach (RitualInteractiveRewardController reward in _container.RightStageContainer.ItemRewards)
            {
                reward.ItemClicked += OnRewardItemClicked;
            }

            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
        }

        // PORTED_RVA: 0x4f3db60
        private void Detach()
        {
            _container.RightStageContainer.StartQuestButton.onClick.RemoveListener(OnStartStageButtonClicked);
            _container.LeftStageContainer.GetRewardButton.onClick.RemoveListener(OnGetRewardButtonClicked);
            _container.CloseButton.onClick.RemoveListener(OnCloseButtonClick);
            _currencyResource.AmountChanged -= OnCurrencyResourceChanged;
            foreach (RitualInteractiveThreatController threat in _container.RightStageContainer.ItemThreats)
            {
                threat.ItemClicked -= OnThreatClicked;
            }

            foreach (RitualInteractiveRewardController reward in _container.RightStageContainer.ItemRewards)
            {
                reward.ItemClicked -= OnRewardItemClicked;
            }

            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
        }

        // PORTED_RVA: 0x4f36e04
        public static Arguments GetArgs(GameManager manager, IEnumerable<IInventoryStack> rewardStacks = null)
        {
            Arguments arguments = new Arguments();
            arguments.AddEntity("player", manager.Player);
            arguments.AddEntity("location", manager.LocationsManager.Current);
            if (rewardStacks != null)
            {
                arguments.AddObject("inventory_stacks", rewardStacks);
            }

            return arguments;
        }

        // PORTED_RVA: 0x4f3e13c
        protected override void OnHidden()
        {
            base.OnHidden();
            _manager.ModelView.TooltipModelView.HideTooltip();
            ViewController.DisposeViewItems();
            Detach();
            if (_container.LeftStageContainer != null)
            {
                _container.LeftStageContainer.FullInventoryLabelNotifyController.Dispose();
            }
        }

        // PORTED_RVA: 0x4f3e244
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f3e2d8
        public RitualDialogController()
        {
        }
    }
}
