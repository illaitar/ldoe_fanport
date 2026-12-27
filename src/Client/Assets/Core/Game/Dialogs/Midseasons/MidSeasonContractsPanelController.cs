// PORTED_CLASS: Assets.Core.Game.Dialogs.Midseasons.MidSeasonContractsPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Users;
using I2.Loc;
using UnityEngine;
using Utils;

namespace Assets.Core.Game.Dialogs.Midseasons
{
    public sealed class MidSeasonContractsPanelController : MidSeasonPanelControllerBase
    {
        [SerializeField]
        private MidSeasonContractsPanelContainer _container;
        private readonly IList<MidSeasonContractCardController> _cardControllers = new List<MidSeasonContractCardController>(8);
        private MidSeasonContractsPanelDescription _description;
        private MidSeasonContractsPanelModelController _modelController;
        private PlayerStorageModel _model;
        private IList<string> _currentContracts;

        // PORTED_RVA: 0x4fb4350
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4fb4354
        protected override void OnShow(MidSeasonViewDescription description)
        {
            _description = description.ContractsPanelDescription;
            _model = _manager.Player.PlayerStorages.GetModel(description.StorageId);
            _modelController = new MidSeasonContractsPanelModelController(_description, _model, _manager);
            if (_modelController.CheckIfTimeIsExpired(_description))
            {
                CollectExpiredFinishedContractsRewards();
            }

            if (_cardControllers.Count == 0)
            {
                foreach (MidSeasonContractCardContainer card in _container.Cards)
                {
                    _cardControllers.Add(new MidSeasonContractCardController(_manager, card, _modelController));
                }
            }

            _container.UpdateContractsButtonIcon.sprite = _manager.LoadManager.GetSprite(_description.RefreshSyncAction.GetResourceIcon(_manager.References));
            UpdateByTime();
            bool isNew = _modelController.GetCurrentShowContracts().Count == 0 ||
                         _description.GenerateNewContractsRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            RefreshCards(isNew);
            Attach();
        }

        // PORTED_RVA: 0x4fb4a8c
        private void CollectExpiredFinishedContractsRewards()
        {
            foreach (string contractId in _modelController.GetUncollectedContracts().Values)
            {
                _modelController.AwardContract(contractId);
            }
        }

        // PORTED_RVA: 0x4fb4dbc
        private void UpdateByTime()
        {
            if (_modelController.CheckIfTimeIsExpired(_description))
            {
                CollectExpiredFinishedContractsRewards();
                _description.ResetTimerReward.Award(_manager.Player, _manager.EntityContext.Arguments);
                _modelController.ProceedResetTimer();
                RefreshCards(true);
            }

            UpdateTimer();
        }

        // PORTED_RVA: 0x4fb4f80
        private void RefreshCards(bool isNew)
        {
            if (isNew)
            {
                foreach (string randomId in _description.ContractRewardRandomIds)
                {
                    _manager.Player.RandomModels[randomId].FromRange(0, 1, true);
                }

                _currentContracts = _modelController.GenerateNewContracts();
                SendAnalyticsOfRefresh();
                _modelController.ClearFinishedContractRewards();
            }
            else
            {
                _currentContracts = _modelController.GetCurrentShowContracts();
            }

            int price = (int)Math.Round(_description.RefreshSyncAction.SyncPrice.GetAmount(_manager.Player, _manager.EntityContext.Arguments));
            _container.UpdateContractsButtonText.SetText(string.Format("{0}", price));
            SetupContractsCard();
            UpdateRefreshButtonState();
        }

        // PORTED_RVA: 0x4fb55c4
        private void Attach()
        {
            _container.UpdateContractsButton.onClick.AddListener(OnBuyButtonClicked);
            _manager.ModelView.SecondsRate.OnTick += OnSecondRateTick;
            _manager.Player.ServerCommandModel.OnActionAdded += OnActionAdded;
            _manager.Player.ServerCommandModel.OnActionClear += OnActionClear;
        }

        // PORTED_RVA: 0x4fb5b60
        private void SendAnalyticsOfRefresh()
        {
            for (int i = 0; i < _currentContracts.Count; i++)
            {
                string contractId = _currentContracts[i];
                if (string.IsNullOrEmpty(contractId))
                {
                    continue;
                }

                MidSeasonContractCardDescription cardDescription = _description.ContractsDescription[contractId];
                SingleRewardInfo rewardInfo = cardDescription.CompleteRewards.First().GetInfo(_manager).FirstOrDefault();
                _manager.AnalyticsManager.CustomTrack(
                    true,
                    true,
                    "event_calendar",
                    "contract_start",
                    cardDescription.Id,
                    (int)rewardInfo.Amount,
                    rewardInfo.Id);
            }
        }

        // PORTED_RVA: 0x4fb5e90
        private void SetupContractsCard()
        {
            bool isPlayerPremium = _description.PlayerPremiumRequirement.Check(_manager.Player, _manager.EntityContext.Arguments);
            for (int i = 0; i < _container.Cards.Length; i++)
            {
                _cardControllers[i].Dispose();
                MidSeasonContractCardDescription cardDescription = _description.ContractsDescription[_currentContracts[i]];
                _cardControllers[i].Init(cardDescription, _description, i, isPlayerPremium);
            }
        }

        // PORTED_RVA: 0x4fb61c0
        private void UpdateRefreshButtonState()
        {
            _container.UpdateContractsButtonState.State = _modelController.IsFreeRefresh() ? 0 : 1;
        }

        // PORTED_RVA: 0x4fb6200
        private void OnBuyButtonClicked()
        {
            if (_modelController.HasUncollectedContracts())
            {
                _container.Notify.Show(LocalizationManager.GetTermTranslation(_description.RefreshButtonRestrictionTerm));
                return;
            }

            if (_modelController.IsFreeRefresh())
            {
                _modelController.ProceedFreeRefresh();
                _description.PayRefreshReward.Award(_manager.Player, _manager.EntityContext.Arguments);
                RefreshCards(true);
                UpdateTimer();
            }
            else
            {
                PaidRefresh();
            }
        }

        // PORTED_RVA: 0x4fb6558
        private void UpdateTimer()
        {
            double resetTs = _description.ResetTsAmount.Generate(_manager.Player);
            double remaining = Math.Max(0.0, resetTs + 1.0 - _manager.TsNow.Now);
            _container.TimerText.text = TextHelper.ParsTimeWithoutSeconds(remaining);
        }

        // PORTED_RVA: 0x4fb6740
        private void PaidRefresh()
        {
            if (_description.RefreshSyncAction.Check(_manager.Player))
            {
                RefreshPayAttachCallbacks();
                _description.RefreshSyncAction.Make("midseason_contracts", _manager.Player);
            }
            else
            {
                _manager.ModelView.DialogsModel.HideAllOverlayDialogs(false);
                IDictionary<string, object> dialogParams = new Dictionary<string, object>
                {
                    { "category", "money" },
                    { "action", new Action(() => OnShopHide(_manager, _description.PanelIndexOnShopHide)) }
                };
                _manager.ModelView.DialogsModel.PreinitializedDialogsModelView.ShowDialog("shop", dialogParams);
            }
        }

        // PORTED_RVA: 0x4fb6a38
        private void OnSecondRateTick()
        {
            UpdateByTime();
        }

        // PORTED_RVA: 0x4fb6aa8
        private void RefreshPayAttachCallbacks()
        {
            _manager.Player.ServerCommandModel.OnExecuted += OnCommandExecuted;
        }

        // PORTED_RVA: 0x4fb6ba8
        private void OnShopHide(GameManager manager, int panelIndex)
        {
            IDictionary<string, object> dialogParams = new Dictionary<string, object>
            {
                { "content_id", "midseason_dialog" },
                { "panel_id", panelIndex }
            };
            manager.ModelView.DialogsModel.ShowOverlayDialog(new DialogParams("midseason_dialog", dialogParams));
        }

        // PORTED_RVA: 0x4fb6d3c
        private void OnCommandExecuted()
        {
            RefreshPayDetachCallbacks();
            _description.PayRefreshReward.Award(_manager.Player, _manager.EntityContext.Arguments);
            RefreshCards(true);
            UpdateTimer();
        }

        // PORTED_RVA: 0x4fb6e4c
        private void RefreshPayDetachCallbacks()
        {
            _manager.Player.ServerCommandModel.OnExecuted -= OnCommandExecuted;
        }

        // PORTED_RVA: 0x4fb6f4c
        private void OnActionClear()
        {
            if (_container.UpdateContractsButton != null)
            {
                _container.UpdateContractsButton.interactable = true;
            }
        }

        // PORTED_RVA: 0x4fb6fe4
        private void OnActionAdded(IClientCommand command)
        {
            if (_container.UpdateContractsButton != null)
            {
                _container.UpdateContractsButton.interactable = false;
            }
        }

        // PORTED_RVA: 0x4fb707c
        private void Detach()
        {
            _container.UpdateContractsButton.onClick.RemoveListener(OnBuyButtonClicked);
            _manager.ModelView.SecondsRate.OnTick -= OnSecondRateTick;
            _manager.Player.ServerCommandModel.OnActionAdded -= OnActionAdded;
            _manager.Player.ServerCommandModel.OnActionClear -= OnActionClear;
            RefreshPayDetachCallbacks();
        }

        // PORTED_RVA: 0x4fb7310
        protected override void OnHide()
        {
            Detach();
            foreach (MidSeasonContractCardController card in _cardControllers)
            {
                card.Dispose();
            }
        }

        // PORTED_RVA: 0x4fb75b8
        protected override void OnDispose()
        {
            Detach();
            foreach (MidSeasonContractCardController card in _cardControllers)
            {
                card.Dispose();
            }

            _cardControllers.Clear();
        }

        // PORTED_RVA: 0x4fb78e0
        public MidSeasonContractsPanelController()
        {
        }
    }
}
