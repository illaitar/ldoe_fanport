// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.DailyQuestInvestigationBoardItem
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
    public sealed class DailyQuestInvestigationBoardItem : InvestigationQuestItem, IInvestigationItemCompleteSender, ICancelQuestCommandListener, IGetCompleteRewardCommandListener, IStartQuestCommandListener
    {
        private readonly InvestigationQuestViewDescription _viewDescription;
        private readonly GameManager _manager;
        private IQuestInfo _questInfo;

        // PORTED_RVA: 0x4f819e4
        // PORTED_RVA: 0x4f81a94
        public event Action<IInvestigationBoardItem> Completed;

        // PORTED_RVA: 0x4f81b44
        public DailyQuestInvestigationBoardItem(GameManager manager, InvestigationQuestViewDescription viewDescription, InvestigationCardContainer cardContainer, InvestigationBoardItemContainer itemContainer)
            : base(cardContainer, itemContainer)
        {
            _manager = manager;
            _viewDescription = viewDescription;
            _questInfo = _manager.Player.QuestsCollection.GetQuestInfo(_viewDescription.Id);
        }

        // PORTED_RVA: 0x4f81be8
        protected override void OnItemSelect()
        {
            UpdateCardLockedView(false);
            PlaySound(_manager, _viewDescription.SelfSelectionSound);
            _cardContainer.CardTypeState.State = _viewDescription.CardViewState;
            _cardContainer.CompletedState.State = _questInfo.QuestState == QuestNodeState.Completed ? 1 : 0;
            _cardContainer.RewardTypeState.State = _viewDescription.RewardViewState;
            _cardContainer.DailyQuestHeaderText.text = LocalizationManager.GetTermTranslation(_viewDescription.NameTerm, true);
            UpdateQuestInfo();
            UpdateCardView(_manager, _viewDescription, _questInfo);
            UpdateButtons(_manager, _questInfo, _viewDescription);
        }

        // PORTED_RVA: 0x4f82618
        protected override void SetupBoardItemView()
        {
            _itemContainer.CaseNameText.text = LocalizationManager.GetTermTranslation(_viewDescription.BoardNameTerm, true);
            _itemContainer.BoardViewType.State = _viewDescription.BoardItemViewState;
            _itemContainer.ChristmasState.State = _viewDescription.ChristmasViewState;
            _itemContainer.FractionState.State = _viewDescription.FractionViewState;
        }

        // PORTED_RVA: 0x4f8273c
        public void CancelQuestCommand()
        {
            PlaySound(_manager, _viewDescription.CancelStartButtonSound);
            _manager.Player.QuestsCollection.CancelQuest(_questInfo.Id);
            UpdateQuestInfo();
            UpdateCardView(_manager, _viewDescription, _questInfo);
            UpdateButtons(_manager, _questInfo, _viewDescription);
        }

        // PORTED_RVA: 0x4f82844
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

        // PORTED_RVA: 0x4f82ff0
        public void StartQuestCommand()
        {
            PlaySound(_manager, _viewDescription.CancelStartButtonSound);
            _manager.Player.QuestsCollection.StartNewQuest(_questInfo.Id);
            UpdateQuestInfo();
            UpdateButtons(_manager, _questInfo, _viewDescription);
        }

        // PORTED_RVA: 0x4f81b98
        private void UpdateQuestInfo()
        {
            _questInfo = _manager.Player.QuestsCollection.GetQuestInfo(_viewDescription.Id);
        }
    }
}
