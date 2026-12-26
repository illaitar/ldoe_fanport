// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.QuestTaskActiveRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class QuestTaskActiveRequirement : Requirement, IQuestRequirement, IRequirement, ITyped
    {
        // PORTED_RVA: 0x4773448
        public string Quest { get; }

        // PORTED_RVA: 0x4773450
        public string Task { get; }

        // PORTED_RVA: 0x4773458
        public QuestTaskActiveRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Quest = descrNode.GetString("quest", "");
            Task = descrNode.GetString("task", "");
        }

        // PORTED_RVA: 0x4773540
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Get<QuestsCollection>("quests_new").ActiveQuests.TryGetValue(Quest, out IQuest quest))
            {
                return false;
            }
            if (!quest.Tasks.TryGetValue(Task, out ITask task))
            {
                return false;
            }
            return task.State == TaskState.Paused || task.State == TaskState.InProcess;
        }

        // PORTED_RVA: 0x4773848
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!references.QuestCatalog.Contains(Quest))
            {
                logFunc(this, "There is no " + Quest + " quest");
                return false;
            }
            if (!references.QuestCatalog.ContainsTask(Quest, Task))
            {
                logFunc(this, "There is no " + Task + " task in " + Quest + " quest");
                return false;
            }
            return true;
        }
    }
}
