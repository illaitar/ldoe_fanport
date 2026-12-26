// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StartNewQuestReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StartNewQuestReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _quest;

        // PORTED_RVA: 0x472db24
        public StartNewQuestReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", string.Empty);
        }

        // PORTED_RVA: 0x472dbb4
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.QuestsCollection.StartNewQuest(_quest);
            return new EmptyRewardResult(Type);
        }
    }
}
