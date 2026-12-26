// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.PlayerLeaveLocationReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class PlayerLeaveLocationReward : Reward
    {
        // PORTED_RVA: 0x470a790
        public PlayerLeaveLocationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x470a794
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Location != null)
            {
                entity.Context.Location.StopOnLeave();
                entity.Context.Player.GlobalMapMovement.SetToGlobalMap();
            }

            return EmptyRewardResult.Instance;
        }
    }
}
