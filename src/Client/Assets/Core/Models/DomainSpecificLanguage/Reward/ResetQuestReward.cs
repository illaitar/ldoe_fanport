// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ResetQuestReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ResetQuestReward : Reward
    {
        private readonly string _quest;

        // PORTED_RVA: 0x47191f8
        public ResetQuestReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", "");
        }

        // PORTED_RVA: 0x4719284
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.QuestsCollection.CancelQuest(_quest);
            entity.Context.Player.QuestsCollection.StartNewQuest(_quest);
            return new EmptyRewardResult(Type);
        }
    }
}
