// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.EnableWorkbenchReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class EnableWorkbenchReward : Reward
    {
        // PORTED_RVA: 0x46e83c0
        public EnableWorkbenchReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46e83c8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IWorkbench>("workbench").Enable();
            return EmptyRewardResult.Instance;
        }
    }
}
