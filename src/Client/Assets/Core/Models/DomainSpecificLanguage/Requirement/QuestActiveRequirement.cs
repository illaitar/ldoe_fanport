// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.QuestActiveRequirement
using System.Collections.Generic;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class QuestActiveRequirement : BaseQuestRequirement
    {
        // PORTED_RVA: 0x4772d98
        public QuestActiveRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4772da0
        protected override QuestNodeState GetQuestNodeState()
        {
            return QuestNodeState.InProcess;
        }

        // PORTED_RVA: 0x4772da8
        protected override TaskState GetTaskState()
        {
            return TaskState.InProcess;
        }
    }
}
