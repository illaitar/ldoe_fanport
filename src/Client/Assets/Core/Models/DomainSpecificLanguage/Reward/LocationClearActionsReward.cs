// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.LocationClearActionsReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class LocationClearActionsReward : Reward
    {
        private readonly HashSet<string> _actions = new HashSet<string>();

        // PORTED_RVA: 0x4700ce8
        public LocationClearActionsReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _actions = descrNode.GetHashSet<string>("actions");
        }

        // PORTED_RVA: 0x4700dc8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            ((LocationModel)entity).Actions.DisposeActionsByType(action => _actions.Contains(action));
            return new EmptyRewardResult(Type);
        }
    }
}
