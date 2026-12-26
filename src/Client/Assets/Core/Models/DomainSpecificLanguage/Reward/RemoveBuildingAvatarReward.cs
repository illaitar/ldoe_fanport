// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveBuildingAvatarReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveBuildingAvatarReward : Reward
    {
        // PORTED_RVA: 0x4711c80
        public RemoveBuildingAvatarReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x4711c84
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            TurretBuilding building = (TurretBuilding)arguments.GetEntity("building");
            ((LocationModel)entity).Characters.RemoveItem(building.AvatarIndex);
            return new EmptyRewardResult(Type);
        }
    }
}
