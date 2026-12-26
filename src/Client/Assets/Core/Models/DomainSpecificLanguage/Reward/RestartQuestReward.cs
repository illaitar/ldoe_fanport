// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RestartQuestReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RestartQuestReward : Reward
    {
        private readonly string _quest;
        private readonly HashSet<string> _tasks;

        // PORTED_RVA: 0x47196fc
        public RestartQuestReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", "");
            HashSet<string> tasks = descrNode.GetHashSetString("tasks");
            _tasks = tasks != null && tasks.Count != 0 ? tasks : null;
        }

        // PORTED_RVA: 0x47197e4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<QuestsCollection>("quests_new").RestartQuest(_quest, _tasks);
            return new EmptyRewardResult(Type);
        }
    }
}
