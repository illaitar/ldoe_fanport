// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.QuestCompletedRequirement
using System.Collections.Generic;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class QuestCompletedRequirement : BaseQuestRequirement
    {
        // PORTED_RVA: 0x4772db0
        public QuestCompletedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4772db8
        protected override QuestNodeState GetQuestNodeState()
        {
            return QuestNodeState.Completed;
        }

        // PORTED_RVA: 0x4772dc0
        protected override TaskState GetTaskState()
        {
            return TaskState.Completed;
        }
    }
}
