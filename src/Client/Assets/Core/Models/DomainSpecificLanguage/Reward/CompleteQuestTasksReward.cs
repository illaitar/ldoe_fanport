// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompleteQuestTasksReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class CompleteQuestTasksReward : Reward
    {
        private readonly string _quest;
        private readonly string _task;
        private bool _avoidQuestLogic;

        // PORTED_RVA: 0x46dc42c
        public CompleteQuestTasksReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", "");
            _task = descrNode.GetString("task", "");
            _avoidQuestLogic = descrNode.GetBool("avoid_quest_logic");
        }

        // PORTED_RVA: 0x46dc530
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            QuestsCollection quests = entity.Get<QuestsCollection>("quests_new");
            if (quests.ActiveQuests.TryGetValue(_quest, out IQuest quest))
            {
                if (string.IsNullOrEmpty(_task))
                {
                    quest.ForceComplete();
                }
                else if (_avoidQuestLogic)
                {
                    quest.Tasks[_task].Complete();
                }
                else
                {
                    quest.CompleteTask(_task);
                }
            }
            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x46dc930
        private void PrintDebug()
        {
            bool _ = string.IsNullOrEmpty(_quest);
        }
    }
}
