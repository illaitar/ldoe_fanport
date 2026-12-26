// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.QuestNewProgressAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class QuestNewProgressAmount : Amount
    {
        private readonly string _quest;
        private readonly string _task;

        // PORTED_RVA: 0x47e270c
        public QuestNewProgressAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", string.Empty);
            _task = descrNode.GetString("task", string.Empty);
        }

        // PORTED_RVA: 0x47e27dc
        private void PrintDebug()
        {
        }

        // PORTED_RVA: 0x47e280c
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            QuestsCollection quests = entity.Context.Player.QuestsCollection;
            if (!quests.ContainsQuest(_quest))
            {
                return 0.0;
            }
            return ((ICountableTask)quests.ActiveQuests[_quest].Tasks[_task]).TaskCounter;
        }
    }
}
