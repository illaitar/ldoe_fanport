// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.StartRecoveryTimerForCoopScoreOnCurrentLocationReward
using System.Collections.Generic;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class StartRecoveryTimerForCoopScoreOnCurrentLocationReward : global::Assets.Core.Models.DomainSpecificLanguage.Reward.Reward
    {
        // PORTED_RVA: 0x472dcb8
        public StartRecoveryTimerForCoopScoreOnCurrentLocationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x472dcc0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            Player player = entity.Context.Player;
            string locationId = entity.Context.Player.GlobalMapMovement.GlobalMapLocationDescription.Id;
            player.ServerCommandModel.AddAction(new StartRecoveryTimerForCoopScoreCommand(player, locationId));
            return EmptyRewardResult.Instance;
        }
    }
}
