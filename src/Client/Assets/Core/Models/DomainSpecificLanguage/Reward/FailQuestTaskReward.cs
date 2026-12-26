// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FailQuestTaskReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public sealed class FailQuestTaskReward : Reward
    {
        private readonly string _quest;
        private readonly string _task;

        // PORTED_RVA: 0x46ed3dc
        public FailQuestTaskReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", string.Empty);
            _task = descrNode.GetString("task", string.Empty);
        }

        // PORTED_RVA: 0x46ed4ac
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity.Get<QuestsCollection>("quests_new").ActiveQuests.TryGetValue(_quest, out IQuest quest))
            {
                quest.TryFailTask(_task);
            }
            return new EmptyRewardResult(Type);
        }
    }
}
