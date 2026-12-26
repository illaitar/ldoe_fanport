// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestsListInputController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Manager;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestsListInputController
    {
        private readonly QuestsListViewInputReceiver _inputReceiver;
        private readonly QuestsListViewInputHandler _inputHandler;

        // PORTED_RVA: 0x5c6c7f0
        public QuestsListInputController(GameManager manager, QuestsListViewContainer container, IReadOnlyDictionary<string, QuestViewController> itemsControllers)
        {
            _inputReceiver = new QuestsListViewInputReceiver(manager);
            _inputHandler = new QuestsListViewInputHandler(container, itemsControllers);
        }

        // PORTED_RVA: 0x5c6cd60
        public void Init()
        {
            _inputReceiver.QuestsListOpenRequested += OnQuestsListOpenRequested;
            _inputReceiver.QuestFocusRequested += OnQuestFocusRequested;
            _inputReceiver.Init();
        }

        // PORTED_RVA: 0x5c6d190
        private void OnQuestsListOpenRequested()
        {
            _inputHandler.OnQuestsListOpenRequested();
        }

        // PORTED_RVA: 0x5c6d1e8
        private void OnQuestFocusRequested(int zeroBasedIndex)
        {
            _inputHandler.OnQuestFocusRequested(zeroBasedIndex);
        }

        // PORTED_RVA: 0x5c6d464
        public void Dispose()
        {
            _inputReceiver.QuestsListOpenRequested -= OnQuestsListOpenRequested;
            _inputReceiver.QuestFocusRequested -= OnQuestFocusRequested;
            _inputReceiver.Dispose();
        }
    }
}
