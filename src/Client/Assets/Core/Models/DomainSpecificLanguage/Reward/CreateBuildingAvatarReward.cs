// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CreateBuildingAvatarReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CreateBuildingAvatarReward : Reward
    {
        // PORTED_RVA: 0x46e005c
        public CreateBuildingAvatarReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x46e0064
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            TurretBuilding building = (TurretBuilding)arguments.GetEntity("building");
            building.CreateAvatar(entity.Context.Player, location);
            return new EmptyRewardResult(Type);
        }
    }
}
