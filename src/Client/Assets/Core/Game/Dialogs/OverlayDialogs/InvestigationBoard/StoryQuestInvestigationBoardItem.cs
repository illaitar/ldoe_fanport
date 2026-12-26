// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.StoryQuestInvestigationBoardItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Actions;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public sealed class StoryQuestInvestigationBoardItem : InvestigationQuestItem, IInvestigationItemCompleteSender, ICancelQuestCommandListener, IGetCompleteRewardCommandListener, IStartQuestCommandListener
    {
        private readonly InvestigationQuestViewDescription _viewDescription;
        private IQuestInfo _questInfo;
        private readonly GameManager _manager;

        // PORTED_RVA: 0x4f8bf78
        // PORTED_RVA: 0x4f8c028
        public event Action<IInvestigationBoardItem> Completed;

        // PORTED_RVA: 0x4f88ebc
        public StoryQuestInvestigationBoardItem(GameManager manager, DealInvestigationBoardItem activeDeal, InvestigationCardContainer cardContainer, InvestigationBoardItemContainer itemContainer)
            : base(cardContainer, itemContainer)
        {
            _manager = manager;
            foreach (InvestigationQuestViewDescription description in activeDeal.ViewDescription.QuestsViewDescriptions.Values)
            {
                if (description.ShowRequirement.Check(_manager.Player))
                {
                    _viewDescription = description;
                    UpdateQuestInfo();
                    break;
                }
            }
        }

        // PORTED_RVA: 0x4f8c128
        protected override void SetupBoardItemView()
        {
            _itemContainer.CaseNameText.text = LocalizationManager.GetTermTranslation(_viewDescription.BoardNameTerm, true);
            _itemContainer.BoardViewType.State = _viewDescription.BoardItemViewState;
            _itemContainer.ChristmasState.State = _viewDescription.ChristmasViewState;
            _itemContainer.FractionState.State = _viewDescription.FractionViewState;
        }

        // PORTED_RVA: 0x4f8c24c
        protected override void OnItemSelect()
        {
            PlaySound(_manager, _viewDescription.SelfSelectionSound);
            UpdateCardLockedView(false);
            _cardContainer.StoryQuestHeaderText.text = LocalizationManager.GetTermTranslation(_viewDescription.NameTerm, true);
            _cardContainer.CardTypeState.State = _viewDescription.CardViewState;
            _cardContainer.CompletedState.State = _questInfo.QuestState == QuestNodeState.Completed ? 1 : 0;
            _cardContainer.RewardTypeState.State = _viewDescription.RewardViewState;
            UpdateQuestInfo();
            UpdateCardView(_manager, _viewDescription, _questInfo);
            UpdateButtons(_manager, _questInfo, _viewDescription);
        }

        // PORTED_RVA: 0x4f8c42c
        public void CancelQuestCommand()
        {
            PlaySound(_manager, _viewDescription.CancelStartButtonSound);
            _manager.Player.QuestsCollection.CancelQuest(_questInfo.Id);
            UpdateQuestInfo();
            UpdateCardView(_manager, _viewDescription, _questInfo);
            UpdateButtons(_manager, _questInfo, _viewDescription);
        }

        // PORTED_RVA: 0x4f8c534
        public void GetCompleteRewardCommand()
        {
            PlaySound(_manager, _viewDescription.GetRewardButtonSound);
            if (_questInfo.IsCompleted || !CheckInventory(_manager, _viewDescription))
            {
                return;
            }

            if (!_questInfo.IsActive)
            {
                return;
            }

            IQuest activeQuest = _manager.Player.QuestsCollection.GetActiveQuest(_questInfo.Id);
            if (activeQuest.Tasks.Any())
            {
                activeQuest.Tasks.First().Value.Complete();
            }

            IActionDescription completeAction = _manager.References.Actions[_viewDescription.CompleteActionId];
            completeAction.Make(_manager.Player, GetArgs(_manager));
            UpdateQuestInfo();
            UpdateButtons(_manager, _questInfo, _viewDescription);
            Completed?.Invoke(this);
        }

        // PORTED_RVA: 0x4f8ca6c
        public void StartQuestCommand()
        {
            PlaySound(_manager, _viewDescription.CancelStartButtonSound);
            _manager.Player.QuestsCollection.StartNewQuest(_questInfo.Id);
            UpdateQuestInfo();
            UpdateButtons(_manager, _questInfo, _viewDescription);
        }

        // PORTED_RVA: 0x4f8c0d8
        private void UpdateQuestInfo()
        {
            _questInfo = _manager.Player.QuestsCollection.GetQuestInfo(_viewDescription.Id);
        }
    }
}
