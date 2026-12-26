// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.QuestFailedRequirement
using System.Collections.Generic;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class QuestFailedRequirement : BaseQuestRequirement
    {
        // PORTED_RVA: 0x4772dc8
        public QuestFailedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4772dd0
        protected override QuestNodeState GetQuestNodeState()
        {
            return QuestNodeState.Failed;
        }

        // PORTED_RVA: 0x4772dd8
        protected override TaskState GetTaskState()
        {
            return TaskState.Failed;
        }
    }
}
