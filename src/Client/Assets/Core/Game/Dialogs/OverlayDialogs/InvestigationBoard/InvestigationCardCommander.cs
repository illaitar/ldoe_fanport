// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationCardCommander
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    public sealed class InvestigationCardCommander
    {
        private readonly Selection<IInvestigationBoardItem> _selection;
        private readonly InvestigationCardContainer _cardContainer;

        // PORTED_RVA: 0x4f86264
        public InvestigationCardCommander(Selection<IInvestigationBoardItem> selection, InvestigationCardContainer cardContainer)
        {
            _cardContainer = cardContainer;
            _selection = selection;
            Attach();
        }

        // PORTED_RVA: 0x4f8af9c
        private void OnRightPageButtonClick()
        {
            if (_selection.Item is IRightPageButtonClickCommandListener listener)
            {
                listener.RightPageButtonCommand();
            }
        }

        // PORTED_RVA: 0x4f8b068
        private void OnLeftPageButtonClick()
        {
            if (_selection.Item is ILeftPageButtonClickCommandListener listener)
            {
                listener.LeftPageButtonClickCommand();
            }
        }

        // PORTED_RVA: 0x4f8b134
        private void OnGetRewardButtonClick()
        {
            if (_selection.Item is IGetCompleteRewardCommandListener listener)
            {
                listener.GetCompleteRewardCommand();
            }
        }

        // PORTED_RVA: 0x4f8b200
        private void OnStartQuestButtonClick()
        {
            if (_selection.Item is IStartQuestCommandListener listener)
            {
                listener.StartQuestCommand();
            }
        }

        // PORTED_RVA: 0x4f8b2cc
        private void OnCancelQuestButtonClick()
        {
            if (_selection.Item is ICancelQuestCommandListener listener)
            {
                listener.CancelQuestCommand();
            }
        }

        // PORTED_RVA: 0x4f8ad9c
        private void Attach()
        {
            _cardContainer.CancelQuestButton.onClick.AddListener(OnCancelQuestButtonClick);
            _cardContainer.StartQuestButton.onClick.AddListener(OnStartQuestButtonClick);
            _cardContainer.GetRewardButton.onClick.AddListener(OnGetRewardButtonClick);
            _cardContainer.LeftPageButton.onClick.AddListener(OnLeftPageButtonClick);
            _cardContainer.RightPageButton.onClick.AddListener(OnRightPageButtonClick);
        }

        // PORTED_RVA: 0x4f8b398
        private void Detach()
        {
            _cardContainer.CancelQuestButton.onClick.RemoveListener(OnCancelQuestButtonClick);
            _cardContainer.StartQuestButton.onClick.RemoveListener(OnStartQuestButtonClick);
            _cardContainer.GetRewardButton.onClick.RemoveListener(OnGetRewardButtonClick);
            _cardContainer.LeftPageButton.onClick.RemoveListener(OnLeftPageButtonClick);
            _cardContainer.RightPageButton.onClick.RemoveListener(OnRightPageButtonClick);
        }

        // PORTED_RVA: 0x4f88308
        public void Dispose()
        {
            Detach();
        }
    }
}
