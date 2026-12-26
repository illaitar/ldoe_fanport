// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FindAndRemoveBuildingOnCurrentLocationReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FindAndRemoveBuildingOnCurrentLocationReward : Reward
    {
        private readonly bool _useFx;
        private readonly string _buildingId;

        // PORTED_RVA: 0x46efdb8
        public FindAndRemoveBuildingOnCurrentLocationReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _useFx = descrNode.GetBool("use_fx", false);
            _buildingId = descrNode.GetString("building_id", string.Empty);
        }

        // PORTED_RVA: 0x46efe80
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = entity.Context.Location;
            IBuilderModel builderModel = location.BuilderModel;
            IBuilding building = builderModel.IterateBuildings().FirstOrDefault(curBuilding => curBuilding.Description.Id == _buildingId);
            if (building == null)
            {
                return new EmptyRewardResult(Type);
            }
            if (builderModel.Walls.ContainsBuilding(building) && building is IGradableBuilding wall)
            {
                builderModel.RemoveWall(wall, true, _useFx);
            }
            else if (builderModel.Foundations.ContainsBuilding(building) && building is IGradableBuilding foundation)
            {
                builderModel.RemoveFoundation(foundation, true, _useFx);
            }
            else if (builderModel.Furnitures.ContainsBuilding(building) && building is IFurnitureBuilding furniture)
            {
                builderModel.UnsetFurniture(location, furniture, true, _useFx);
            }
            building.Description.RemoveReward.Award(entity.Context.Player);
            return new EmptyRewardResult(string.Empty);
        }
    }
}
