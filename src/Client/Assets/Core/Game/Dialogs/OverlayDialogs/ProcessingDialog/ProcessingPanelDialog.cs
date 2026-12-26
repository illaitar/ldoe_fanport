// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog.ProcessingPanelDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Game.Dialogs.OverlayDialogs.RitualDialog;
using Assets.Core.Models.Content;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using TMPro;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ProcessingDialog
{
    public sealed class ProcessingPanelDialog : ModalDialogController
    {
        [Space]
        [SerializeField]
        private ProcessingPanelContainer _container;
        private ProcessingPanelModelController _modelController;
        private ProcessingPanelDescription _viewDescription;
        private PlayerStorageModel _panelStorageModel;
        private string _dialogId;

        // PORTED_RVA: 0x4f7bcc4
        protected override void OnShow()
        {
            base.OnShow();
            string modelId = GetParam("model_id", "season_17_processing_panel");
            string contentId = GetParam("content_id", "season_17_processing_panel");
            _panelStorageModel = _manager.Player.PlayerStorages.GetModel(modelId);
            ContentView contentView = _manager.References.ContentViews[contentId];
            _viewDescription = new ProcessingPanelDescription(_manager, contentId, contentView.ParamsNode);
            _modelController = new ProcessingPanelModelController(_manager, _panelStorageModel, _viewDescription, _container);
            double resetTs = _viewDescription.ResetTSAmount.Generate(_manager.Player);
            if (resetTs - _manager.TsNow.Now <= 0d)
            {
                ResetTimer();
            }

            SetupStaticView();
            GenerateDialog();
            Attach();
        }

        // PORTED_RVA: 0x4f7c594
        private void GenerateDialog()
        {
            _modelController.SetupDialog();
            SetupUpperPanel();
            (string threatId, int index) = _modelController.GetCurrentSelectedThreat();
            SelectItem(threatId, _container.ItemThreats[index]);
            UpdateStartButtonStatus(
                _viewDescription.CurrencyResource.GetAmount(),
                _viewDescription.StartCostAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            DrawResource(_container.CurrencyAmount, _viewDescription.CurrencyResource.GetAmount());
            UpdateTimer();
        }

        // PORTED_RVA: 0x4f7ce88
        private void SetupUpperPanel()
        {
            int i = 1;
            while (_viewDescription.ExtractorUpgradeResource.GetAmount() >= i && i <= _container.ExtractorsState.Count)
            {
                if (_viewDescription.ExtractorsInfo.TryGetValue(i, out string trigger))
                {
                    _container.ExtractorsState[i - 1].State = _manager.EntityContext.Location.CheckTrigger(trigger) ? 2 : 1;
                }
                else
                {
                    _container.ExtractorsState[i - 1].State = 0;
                }

                i++;
            }

            for (int j = i - 1; j < _container.ExtractorsState.Count; j++)
            {
                _container.ExtractorsState[j].State = 0;
            }
        }

        // PORTED_RVA: 0x4f7c174
        private void SetupStaticView()
        {
            _container.CurrencyIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.CurrencyIcon);
            _container.CurrencyButtonIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.CurrencyIcon);
            _container.BpRewardIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.BattlePassPointsRewardIcon);
            _container.ThirdResourceRewardIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.ThirdResourceIcon);
            _container.LootResourceRewardIcon.sprite = _manager.LoadManager.GetSprite(_viewDescription.LootResourceIcon);
            _container.CurrencyButtonText.SetText(LocalizationManager.GetTermTranslation(_viewDescription.StartButtonTerm, true, 0, true, false, null, null, true));
            _container.CurrencyName.SetText(LocalizationManager.GetTermTranslation(_viewDescription.CurrencyTextTerm, true, 0, true, false, null, null, true));
            string levelFormat = LocalizationManager.GetTermTranslation(_viewDescription.LevelTerm, true, 0, true, false, null, null, true);
            double upgradeAmount = _viewDescription.ExtractorUpgradeResource.GetAmount();
            int levelValue = !double.IsInfinity(upgradeAmount) ? (int)upgradeAmount : int.MinValue;
            _container.LevelLabel.SetText(string.Format(levelFormat, levelValue));
            for (int i = 0; i < _container.ExtractorsNames.Count; i++)
            {
                _container.ExtractorsNames[i].SetText(string.Format("{0}", i + 1));
            }
        }

        // PORTED_RVA: 0x4f7dd4c
        private void UpdateTimer()
        {
            double resetTs = _viewDescription.ResetTSAmount.Generate(_manager.Player);
            double remaining = Math.Max(0d, (resetTs + 1d) - _manager.TsNow.Now);
            _container.Timer.SetText(TextHelper.ParsTimeWithoutSeconds(remaining));
        }

        // PORTED_RVA: 0x4f7df3c
        private void OnStartButtonClicked()
        {
            _manager.SoundManager.PlaySound(_viewDescription.StartRitualButtonSound);
            if (!_viewDescription.StartButtonAction.Check(_manager.Player, _manager.EntityContext.Arguments))
            {
                return;
            }

            _modelController.ProceedStart();
            _viewDescription.StartButtonAction.Make(_manager.Player, _manager.EntityContext.Arguments);
            _container.StartButton.interactable = false;
            _manager.SoundManager.PlaySound(_viewDescription.CloseDialogButtonSound);
            Hide();
        }

        // PORTED_RVA: 0x4f7e388
        private void OnSecondsRateTick()
        {
            double resetTs = _viewDescription.ResetTSAmount.Generate(_manager.Player);
            if (resetTs - _manager.TsNow.Now <= 0d)
            {
                ResetTimer();
                GenerateDialog();
            }

            UpdateTimer();
        }

        // PORTED_RVA: 0x4f7c074
        private void ResetTimer()
        {
            _viewDescription.ResetTimerReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            _modelController.ResetModel();
        }

        // PORTED_RVA: 0x4f7e340
        private void OnCloseButtonClick()
        {
            _manager.SoundManager.PlaySound(_viewDescription.CloseDialogButtonSound);
            Hide();
        }

        // PORTED_RVA: 0x4f7d3cc
        private void SelectItem(string threatId, BaseInteractiveDialogItem itemController)
        {
            foreach (ProcessingThreatInteractiveItem threatItem in _container.ItemThreats)
            {
                threatItem.SetItemSelected(threatItem.Id == threatId);
                threatItem.SetCurrentComplexity(((ProcessingThreatInteractiveItem)itemController).ComplexityIndex, _viewDescription);
            }

            _modelController.SelectThreat(threatId);
            UpdateStartButtonStatus(
                _viewDescription.CurrencyResource.GetAmount(),
                _viewDescription.StartCostAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            (_, int index) = _modelController.GetCurrentSelectedThreat();
            DrawResource(
                _container.CurrencyButtonAmount,
                _viewDescription.StartCostAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            ProcessingRewardDescriptionAccordingThreat rewardDesc = _viewDescription.RewardsAccodringThreats[index];
            DrawResource(_container.BpRewardAmount, rewardDesc.BpPointsAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            DrawResource(_container.LootResourceRewardAmount, rewardDesc.LootResourceAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            DrawResource(_container.ThirdResourceRewardAmount, rewardDesc.ThirdResourceAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            UpdateThirdResource(index);
        }

        // PORTED_RVA: 0x4f7eab4
        private void UpdateThirdResource(int index)
        {
            bool active = _viewDescription.RewardsAccodringThreats[index].ThirdResourceRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            _container.ThirdResourceRewardAmount.gameObject.SetSafeActive(active);
            _container.ThirdResourceRewardIcon.gameObject.SetSafeActive(active);
        }

        // PORTED_RVA: 0x4f7ec74
        private void OnThreatClicked(BaseInteractiveDialogItem itemController, string threatId)
        {
            SelectItem(threatId, itemController);
        }

        // PORTED_RVA: 0x4f7ec84
        private void OnCurrencyResourceChanged(IResource resource, double oldValue, double newValue)
        {
            UpdateStartButtonStatus(
                newValue,
                _viewDescription.StartCostAmount.Generate(_manager.Player, _manager.EntityContext.Arguments));
            DrawResource(_container.CurrencyAmount, newValue);
        }

        // PORTED_RVA: 0x4f7db6c
        private void UpdateStartButtonStatus(double currentResource, double currentCost)
        {
            _container.StartButton.interactable = currentResource >= currentCost &&
                _viewDescription.StartButtonRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
        }

        // PORTED_RVA: 0x4f7dca4
        private void DrawResource(CustomText text, double value)
        {
            int intValue = !double.IsInfinity(value) ? (int)value : int.MinValue;
            text.SetText(string.Format("{0}", intValue));
        }

        // PORTED_RVA: 0x4f7eda4
        protected override void OnNativeReturn()
        {
            Hide();
        }

        // PORTED_RVA: 0x4f7c808
        private void Attach()
        {
            _container.StartButton.onClick.AddListener(OnStartButtonClicked);
            _container.CloseButton.onClick.AddListener(OnCloseButtonClick);
            _viewDescription.CurrencyResource.AmountChanged += OnCurrencyResourceChanged;
            foreach (ProcessingThreatInteractiveItem threatItem in _container.ItemThreats)
            {
                threatItem.ItemClicked += OnThreatClicked;
            }

            _manager.ModelView.SecondsRate.OnTick += OnSecondsRateTick;
        }

        // PORTED_RVA: 0x4f7edb4
        private void Detach()
        {
            if (_container == null)
            {
                return;
            }

            _container.StartButton.onClick.RemoveListener(OnStartButtonClicked);
            _container.CloseButton.onClick.RemoveListener(OnCloseButtonClick);
            _viewDescription.CurrencyResource.AmountChanged -= OnCurrencyResourceChanged;
            foreach (ProcessingThreatInteractiveItem threatItem in _container.ItemThreats)
            {
                threatItem.ItemClicked -= OnThreatClicked;
            }

            _manager.ModelView.SecondsRate.OnTick -= OnSecondsRateTick;
        }

        // PORTED_RVA: 0x4f7f184
        protected override float GetHideAnimationDelay()
        {
            return _viewDescription.HideAnimationTime;
        }

        // PORTED_RVA: 0x4f7f19c
        protected override void OnHidden()
        {
            base.OnHidden();
            _manager.ModelView.TooltipModelView.HideTooltip();
            InnerDispose();
        }

        // PORTED_RVA: 0x4f7f1dc
        private void InnerDispose()
        {
            Detach();
            if (_container != null)
            {
                foreach (ProcessingThreatInteractiveItem threatItem in _container.ItemThreats)
                {
                    threatItem.Dispose();
                }
            }
        }

        // PORTED_RVA: 0x4f7f360
        protected override void OnDispose()
        {
            base.OnDispose();
            InnerDispose();
        }

        // PORTED_RVA: 0x4f7f37c
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4f7f410
        public ProcessingPanelDialog()
        {
        }
    }
}
