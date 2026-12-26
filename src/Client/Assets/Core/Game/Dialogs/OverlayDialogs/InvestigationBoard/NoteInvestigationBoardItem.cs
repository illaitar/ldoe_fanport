// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.NoteInvestigationBoardItem
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using I2.Loc;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public sealed class NoteInvestigationBoardItem : InvestigationBoardItem
    {
        private readonly InvestigationNoteViewDescriptions _viewDescription;

        // PORTED_RVA: 0x4f8bc8c
        public NoteInvestigationBoardItem(InvestigationNoteViewDescriptions viewDescription, InvestigationCardContainer cardContainer, InvestigationBoardItemContainer itemContainer)
            : base(cardContainer, itemContainer)
        {
            _viewDescription = viewDescription;
        }

        // PORTED_RVA: 0x4f8bcc0
        protected override void OnItemSelect()
        {
            UpdateCardLockedView(false);
            _cardContainer.CardTypeState.State = _viewDescription.CardViewState;
            _cardContainer.CompletedState.State = 0;
            _cardContainer.NoteHeaderText.text = LocalizationManager.GetTermTranslation(_viewDescription.NameTerm, true);
            _cardContainer.DescriptionText.text = LocalizationManager.GetTermTranslation(_viewDescription.DescriptionTerm, true);
            UpdateButtons();
        }

        // PORTED_RVA: 0x4f8be18
        private void UpdateButtons()
        {
            _cardContainer.CancelQuestButtonActiveState.State = 1;
            _cardContainer.StartQuestButtonActiveState.State = 1;
            _cardContainer.GetRewardButtonActiveState.State = 1;
        }

        // PORTED_RVA: 0x4f8be88
        protected override void SetupBoardItemView()
        {
            _itemContainer.BoardViewType.State = _viewDescription.BoardItemViewState;
            _itemContainer.ChristmasState.State = _viewDescription.ChristmasViewState;
            _itemContainer.FractionState.State = _viewDescription.FractionViewState;
        }
    }
}
