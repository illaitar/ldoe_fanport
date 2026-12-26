// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard.InvestigationBoardItemGenerator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.InvestigationBoard
{
    internal class InvestigationBoardItemGenerator : IInvestigationBoardItemGenerator
    {
        private readonly List<IInvestigationBoardItem> _boardItems;
        private DealInvestigationBoardItem _activeDeal;
        private readonly GameManager _manager;
        private readonly InvestigationBoardDialogContainer _container;

        // PORTED_RVA: 0x4f88584
        public IList<IInvestigationBoardItem> Items => _boardItems;

        // PORTED_RVA: 0x4f862b0
        public InvestigationBoardItemGenerator(GameManager manager, InvestigationBoardDialogContainer container)
        {
            _boardItems = new List<IInvestigationBoardItem>();
            _manager = manager;
            _container = container;
        }

        // PORTED_RVA: 0x4f8858c
        public void GenerateItems(InvestigationBoardViewDescription viewDescription, PlayerStorageModel storageModel)
        {
            DisposeItems();
            GenerateDeals(viewDescription);
            GenerateStoryQuest(viewDescription);
            GenerateDailyQuestsResetTsAndPlugs(viewDescription, storageModel);
        }

        // PORTED_RVA: 0x4f88644
        private void GenerateDeals(InvestigationBoardViewDescription viewDescription)
        {
            int index = 0;
            foreach (KeyValuePair<string, InvestigationDealViewDescription> entry in viewDescription.DealsViewDescriptions)
            {
                DealInvestigationBoardItem deal = new DealInvestigationBoardItem(
                    _manager,
                    entry.Value,
                    _container.CardContainer,
                    _container.ItemContainers[index]);
                _boardItems.Add(deal);
                SetupActiveDeal(deal, index);
                index++;
            }
        }

        // PORTED_RVA: 0x4f88bbc
        private void SetupActiveDeal(DealInvestigationBoardItem deal, int index)
        {
            if (deal.IsActive)
            {
                _activeDeal = deal;
                PlaceActiveDealAtFirstSpot(index, deal);
            }
        }

        // PORTED_RVA: 0x4f88c10
        private void PlaceActiveDealAtFirstSpot(int index, DealInvestigationBoardItem deal)
        {
            if (index == 0)
            {
                return;
            }

            ((DealInvestigationBoardItem)_boardItems[0]).ResetItemContainer(_container.ItemContainers[index]);
            deal.ResetItemContainer(_container.ItemContainers[0]);
        }

        // PORTED_RVA: 0x4f88a24
        private void GenerateStoryQuest(InvestigationBoardViewDescription viewDescription)
        {
            if (!IsAvailableQuestInActiveDeal())
            {
                return;
            }

            StoryQuestInvestigationBoardItem storyQuest = new StoryQuestInvestigationBoardItem(
                _manager,
                _activeDeal,
                _container.CardContainer,
                _container.ItemContainers[viewDescription.StoryQuestBoardPosition]);
            _boardItems.Add(storyQuest);
        }

        // PORTED_RVA: 0x4f88d7c
        private bool IsAvailableQuestInActiveDeal()
        {
            if (_activeDeal == null)
            {
                return false;
            }

            return _activeDeal.ViewDescription.QuestsViewDescriptions.Values.Any(
                description => description.ShowRequirement.Check(_manager.Player));
        }

        // PORTED_RVA: 0x4f88b74
        private void GenerateDailyQuestsResetTsAndPlugs(InvestigationBoardViewDescription viewDescription, PlayerStorageModel storageModel)
        {
            IList<string> quests = viewDescription.GenerateDailyQuests(_manager, storageModel);
            GenerateDailyQuests(quests, viewDescription);
            GeneratePlugs(viewDescription);
        }

        // PORTED_RVA: 0x4f894c8
        private void GenerateDailyQuests(IList<string> quests, InvestigationBoardViewDescription viewDescription)
        {
            foreach (string questId in quests)
            {
                InvestigationQuestViewDescription questView = viewDescription.DailyQuestsViewDescriptions[questId];
                DailyQuestInvestigationBoardItem questItem = new DailyQuestInvestigationBoardItem(
                    _manager,
                    questView,
                    _container.CardContainer,
                    _container.ItemContainers[_boardItems.Count]);
                _boardItems.Add(questItem);
            }
        }

        // PORTED_RVA: 0x4f8992c
        private void GeneratePlugs(InvestigationBoardViewDescription viewDescription)
        {
            while (_boardItems.Count < viewDescription.ItemsOnBoard)
            {
                EmptyInvestigationBoardItem plug = new EmptyInvestigationBoardItem(_container.ItemContainers[_boardItems.Count]);
                _boardItems.Add(plug);
            }
        }

        // PORTED_RVA: 0x4f885d4
        public void DisposeItems()
        {
            _boardItems.Clear();
        }
    }
}
