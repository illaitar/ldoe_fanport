// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.DealInvestigationBoardItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public sealed class DealInvestigationBoardItem : InvestigationBoardItem, IInvestigationItemCompleteSender, IRightPageButtonClickCommandListener, ILeftPageButtonClickCommandListener, IGetCompleteRewardCommandListener
    {
        private readonly PlayerStorageModel _boardStorageModel;
        private readonly GameManager _manager;
        private int _curPageIndex;
        private int _lastAvailablePageIndex;
        private bool _isCompleted;

        // PORTED_RVA: 0x4f830e8
        // PORTED_RVA: 0x4f83198
        public event Action<IInvestigationBoardItem> Completed;

        // PORTED_RVA: 0x4f83248
        public InvestigationDealViewDescription ViewDescription { get; }

        // PORTED_RVA: 0x4f83250
        public bool IsActive { get; }

        // PORTED_RVA: 0x4f83258
        public DealInvestigationBoardItem(GameManager manager, InvestigationDealViewDescription viewDescription, InvestigationCardContainer cardContainer, InvestigationBoardItemContainer itemContainer)
            : base(cardContainer, itemContainer)
        {
            _manager = manager;
            ViewDescription = viewDescription;
            _boardStorageModel = _manager.Player.PlayerStorages.GetModel("investigation_board_model");
            bool timeAvailability = ViewDescription.TimeAvailabilityRequirement.Check(_manager.Player, GetArgs(_manager));
            bool orderAvailability = ViewDescription.OrderAvailabilityRequirement.Check(_manager.Player, GetArgs(_manager));
            _isCompleted = _boardStorageModel.PropertiesNode.GetStringList("completed_deals").Contains(ViewDescription.Id);
            IsActive = timeAvailability && orderAvailability && !_isCompleted;
        }

        // PORTED_RVA: 0x4f8354c
        public void ResetItemContainer(InvestigationBoardItemContainer itemContainer)
        {
            _itemContainer = itemContainer;
        }

        // PORTED_RVA: 0x4f83554
        protected override void SetupBoardItemView()
        {
            _itemContainer.CaseNameText.text = LocalizationManager.GetTermTranslation(ViewDescription.BoardNameTerm, true);
            _itemContainer.NameText.text = LocalizationManager.GetTermTranslation(ViewDescription.CaseTerm, true);
            _itemContainer.WeekText.text = LocalizationManager.GetTermTranslation(ViewDescription.WeekTerm, true);
            _itemContainer.BoardViewType.State = ViewDescription.BoardItemViewState;
            _itemContainer.ChristmasState.State = ViewDescription.ChristmasViewState;
            _itemContainer.FractionState.State = ViewDescription.FractionViewState;
        }

        // PORTED_RVA: 0x4f83718
        protected override void OnItemSelect()
        {
            PlaySound(_manager, ViewDescription.SelfSelectionSound);
            _cardContainer.FullInventoryLabelNotifyController.Dispose();
            _cardContainer.DealHeaderText.text = LocalizationManager.GetTermTranslation(ViewDescription.NameTerm, true);
            _cardContainer.DealTermText.text = LocalizationManager.GetTermTranslation(ViewDescription.CaseTerm, true);
            _cardContainer.CardTypeState.State = ViewDescription.CardViewState;
            _cardContainer.CompletedState.State = _isCompleted ? 1 : 0;
            _cardContainer.RewardTypeState.State = ViewDescription.RewardViewState;
            bool timeAvailability = ViewDescription.TimeAvailabilityRequirement.Check(_manager.Player, GetArgs(_manager));
            bool orderAvailability = ViewDescription.OrderAvailabilityRequirement.Check(_manager.Player, GetArgs(_manager));
            UpdateLockedView(timeAvailability, orderAvailability);
            UpdateRewardView(_manager, ViewDescription);
            ScrollToLastPage();
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f83a34
        private void UpdateLockedView(bool timeAvailability, bool orderAvailability)
        {
            string unavailableTerm = string.Empty;
            if (!timeAvailability)
            {
                unavailableTerm = ViewDescription.TimeUnavailableTerm;
            }
            else if (!orderAvailability)
            {
                unavailableTerm = ViewDescription.OrderUnavailableTerm;
            }

            _cardContainer.UnavailableText.text = LocalizationManager.GetTermTranslation(unavailableTerm, true);
            bool isLocked = !_isCompleted && !IsActive;
            UpdateCardLockedView(isLocked);
        }

        // PORTED_RVA: 0x4f8418c
        private void ScrollToLastPage()
        {
            int index = 0;
            while (index < ViewDescription.QuestOrderedIds.Count)
            {
                string questId = ViewDescription.QuestOrderedIds[index];
                InvestigationQuestViewDescription questView = ViewDescription.QuestsViewDescriptions[questId];
                IQuestInfo questInfo = _manager.Player.QuestsCollection.GetQuestInfo(questView.Id);
                if (questInfo.QuestState != QuestNodeState.Completed)
                {
                    break;
                }

                index++;
            }

            _curPageIndex = index;
            _lastAvailablePageIndex = index;
            SetPageView(index);
            _cardContainer.PagesCountText.text = string.Format("{0} / {1}", index + 1, ViewDescription.QuestOrderedIds.Count);
        }

        // PORTED_RVA: 0x4f84514
        private void UpdateButtons()
        {
            _cardContainer.CancelQuestButtonActiveState.State = 1;
            _cardContainer.StartQuestButtonActiveState.State = 1;
            _cardContainer.GetRewardButtonActiveState.State = _isCompleted ? 1 : 0;
            _cardContainer.GetRewardButton.interactable = !_isCompleted && ViewDescription.ReadyToCompleteRequirement.Check(_manager.Player, GetArgs(_manager));
            _cardContainer.LeftPageButton.interactable = _curPageIndex > 0;
            _cardContainer.RightPageButton.interactable = _curPageIndex < _lastAvailablePageIndex;
        }

        // PORTED_RVA: 0x4f846d8
        protected override void UpdateBoardItemView(bool isSelected)
        {
            base.UpdateBoardItemView(isSelected);
            _itemContainer.DoneGameObject.SetSafeActive(_isCompleted);
            _itemContainer.LockedGameObject.SetSafeActive(!IsActive && !_isCompleted);
        }

        // PORTED_RVA: 0x4f847d0
        private void SetPageView(int pageIndex)
        {
            _cardContainer.DescriptionText.text = LocalizationManager.GetTermTranslation(ViewDescription.PagesDescriptionTerms[pageIndex], true);
            _cardContainer.PageNumberText.text = string.Format("{0}", pageIndex + 1);
        }

        // PORTED_RVA: 0x4f8496c
        public void RightPageButtonCommand()
        {
            PlaySound(_manager, ViewDescription.PageScrollSound);
            _curPageIndex++;
            UpdateButtons();
            SetPageView(_curPageIndex);
        }

        // PORTED_RVA: 0x4f849b0
        public void LeftPageButtonClickCommand()
        {
            PlaySound(_manager, ViewDescription.PageScrollSound);
            _curPageIndex--;
            UpdateButtons();
            SetPageView(_curPageIndex);
        }

        // PORTED_RVA: 0x4f849f4
        public void GetCompleteRewardCommand()
        {
            PlaySound(_manager, ViewDescription.GetRewardButtonSound);
            if (!_isCompleted && CheckInventory())
            {
                SerializeComplete();
                Completed?.Invoke(this);
            }
        }

        // PORTED_RVA: 0x4f84a58
        private bool CheckInventory()
        {
            IActionDescription completeAction = _manager.References.Actions[ViewDescription.CompleteActionId];
            if (completeAction.Check(_manager.Player, GetArgs(_manager)))
            {
                return true;
            }

            _cardContainer.FullInventoryLabelNotifyController.Show(LocalizationManager.GetTermTranslation("ui_notify_inventory_is_full", true));
            return false;
        }

        // PORTED_RVA: 0x4f84c10
        private void SerializeComplete()
        {
            IActionDescription completeAction = _manager.References.Actions[ViewDescription.CompleteActionId];
            completeAction.Make(_manager.Player, GetArgs(_manager));
            IList<string> completedDeals = _boardStorageModel.PropertiesNode.GetStringList("completed_deals");
            if (!completedDeals.Contains(ViewDescription.Id))
            {
                completedDeals.Add(ViewDescription.Id);
            }

            _boardStorageModel.SetProperty("completed_deals", completedDeals);
            _isCompleted = true;
        }
    }
}
