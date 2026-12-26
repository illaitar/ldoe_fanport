// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.RemoveBuildingReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class RemoveBuildingReward : Reward
    {
        private readonly bool _useFx;
        private readonly bool _sendEvent;

        // PORTED_RVA: 0x4711e3c
        public RemoveBuildingReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _useFx = descrNode.GetBool("use_fx", false);
            _sendEvent = descrNode.GetBool("send_event", true);
        }

        // PORTED_RVA: 0x4711ee0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IBuilding building = (IBuilding)entity;
            LocationModel location = (LocationModel)arguments.GetEntity("location");
            IBuilderModel builderModel = location.BuilderModel;
            if (builderModel.Walls.ContainsBuilding(building))
            {
                builderModel.RemoveWall((IGradableBuilding)building, _sendEvent, _useFx);
            }
            else if (builderModel.Foundations.ContainsBuilding(building))
            {
                builderModel.RemoveFoundation((IGradableBuilding)building, _sendEvent, _useFx);
            }
            else if (builderModel.Furnitures.ContainsBuilding(building))
            {
                builderModel.UnsetFurniture(location, (IFurnitureBuilding)building, _sendEvent, _useFx);
            }

            return new EmptyRewardResult("");
        }
    }
}
