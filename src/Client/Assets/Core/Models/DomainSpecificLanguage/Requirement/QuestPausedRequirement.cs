// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.QuestPausedRequirement
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class QuestPausedRequirement : BaseQuestRequirement
    {
        private readonly string _taskId;

        // PORTED_RVA: 0x4772de0
        public QuestPausedRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _taskId = descrNode.GetString("task", "");
        }

        // PORTED_RVA: 0x4772e70
        protected override QuestNodeState GetQuestNodeState()
        {
            return QuestNodeState.Empty;
        }

        // PORTED_RVA: 0x4772e78
        protected override TaskState GetTaskState()
        {
            return TaskState.Paused;
        }

        // PORTED_RVA: 0x4772e80
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Get<QuestsCollection>("quests_new").ActiveQuests.TryGetValue(Quest, out IQuest quest))
            {
                return false;
            }
            if (string.IsNullOrEmpty(_taskId))
            {
                return quest.Tasks.Values.Any(task => task.State == TaskState.Paused);
            }
            return quest.Tasks[_taskId].State == TaskState.Paused;
        }
    }
}
