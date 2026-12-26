// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CancelQuestReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.QuestsNew;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CancelQuestReward : Reward
    {
        private readonly string _quest;

        // PORTED_RVA: 0x46d83f8
        public CancelQuestReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _quest = descrNode.GetString("quest", "");
        }

        // PORTED_RVA: 0x46d8488
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<QuestsCollection>("quests_new").CancelQuest(_quest);
            return new EmptyRewardResult(Type);
        }
    }
}
