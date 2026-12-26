// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestsCalculatorBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Models.QuestsNew.View
{
    public abstract class QuestsCalculatorBase : IQuestsCalculator
    {
        // PORTED_RVA: 0x5c6bdb0
        public IEnumerable<IQuest> SelectQuests(int quantity, QuestsCollection questsCollection, GameManager manager)
        {
            return questsCollection.ActiveQuests.Values
                .Where(quest => quest.State != QuestNodeState.Completed)
                .Where(quest => quest.IsPinnedByPlayer || IsAppropriate(quest, manager))
                .OrderBy(quest => new QuestInfo(quest))
                .ThenBy(quest => quest.Description.GetSortOrder())
                .ThenByDescending(quest => quest.StartTs)
                .Take(quantity);
        }

        // PORTED_RVA: 0x5c6c24c
        private bool IsAppropriate(IQuest quest, GameManager manager)
        {
            return IsAppropriate(new QuestInfo(quest), manager);
        }

        public abstract bool IsAppropriate(IQuestInfo quest, GameManager manager);

        // PORTED_RVA: 0x5c6b6c4
        protected QuestsCalculatorBase()
        {
        }
    }
}
