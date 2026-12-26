// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.OpenIdfaNativeWindowReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class OpenIdfaNativeWindowReward : Reward
    {
        // PORTED_RVA: 0x4706f64
        public OpenIdfaNativeWindowReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4706f68
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            entity.Context.Player.Context.ModelView.IdfaModel.Show();
            return EmptyRewardResult.Instance;
        }
    }
}
