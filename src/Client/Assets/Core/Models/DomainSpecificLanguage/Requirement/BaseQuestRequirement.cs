// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.BaseQuestRequirement
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.QuestsNew.Nodes;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public abstract class BaseQuestRequirement : Requirement, IQuestRequirement, IRequirement, ITyped
    {
        private readonly string _task;
        private readonly QuestRequirementObservingState _observingState;

        // PORTED_RVA: 0x474f880
        public string Quest { get; }

        // PORTED_RVA: 0x474f888
        public string Task => _task;

        // PORTED_RVA: 0x474f890
        protected BaseQuestRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Quest = descrNode.GetString("quest", "");
            _task = descrNode.GetString("task", "");
            _observingState = string.IsNullOrEmpty(_task)
                ? QuestRequirementObservingState.ObservingQuest
                : QuestRequirementObservingState.ObservingTask;
        }

        // PORTED_RVA: 0x474f998
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Get<QuestsCollection>("quests_new").ActiveQuests.TryGetValue(Quest, out IQuest quest))
            {
                return false;
            }
            switch (_observingState)
            {
                case QuestRequirementObservingState.ObservingQuest:
                    return quest.State == GetQuestNodeState();
                case QuestRequirementObservingState.ObservingTask:
                    return quest.Tasks[_task].State == GetTaskState();
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        // PORTED_RVA: 0x474fd68
        public override bool Validate(References references, ReferencesLogFunc logFunc, IDictionary<string, object> args)
        {
            if (!references.QuestCatalog.Contains(Quest))
            {
                logFunc(this, "There is no " + Quest + " quest");
                return false;
            }
            if (_observingState == QuestRequirementObservingState.ObservingTask && !references.QuestCatalog.ContainsTask(Quest, _task))
            {
                logFunc(this, "There is no " + _task + " task in " + Quest + " quest");
                return false;
            }
            return true;
        }

        protected abstract QuestNodeState GetQuestNodeState();

        protected abstract TaskState GetTaskState();
    }
}
