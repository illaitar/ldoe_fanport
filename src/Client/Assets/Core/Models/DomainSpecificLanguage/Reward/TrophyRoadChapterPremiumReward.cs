// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.TrophyRoadChapterPremiumReward
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class TrophyRoadChapterPremiumReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        private readonly string _chapter;

        // PORTED_RVA: 0x4733e8c
        public TrophyRoadChapterPremiumReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _chapter = descrNode.GetString("chapter", string.Empty);
        }

        // PORTED_RVA: 0x4733f1c
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Player.TrophyRoad.TryGetChapter(_chapter, out ITrophyRoadChapter chapter))
            {
                chapter.UnlockPremium();
            }

            return new EmptyRewardResult(Type);
        }
    }
}
