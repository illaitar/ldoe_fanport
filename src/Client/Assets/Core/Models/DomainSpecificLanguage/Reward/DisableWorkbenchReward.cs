// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.DisableWorkbenchReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Workbench;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class DisableWorkbenchReward : Reward
    {
        // PORTED_RVA: 0x46e5c58
        public DisableWorkbenchReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46e5c60
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Get<IWorkbench>("workbench").Disable();
            return EmptyRewardResult.Instance;
        }
    }
}
