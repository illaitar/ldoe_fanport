// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.AddBuildingReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class AddBuildingReward : Reward
    {
        private readonly string _buildingId;
        private readonly int _positionX;
        private readonly int _positionY;
        private readonly int _rotationIndex;
        private readonly IReward _buildingReward;

        // PORTED_RVA: 0x46d0634
        public AddBuildingReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _buildingId = descrNode.GetString("building_id", "");
            _positionX = (int)descrNode.GetLong("position_x");
            _positionY = (int)descrNode.GetLong("position_y");
            _rotationIndex = (int)descrNode.GetLong("rotation_index");
            _buildingReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("building_reward"));
        }

        // PORTED_RVA: 0x46d07b8
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            InnerAwardAsync(entity, arguments);
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46d0930
        protected override IAwaiter<IRewardResult> OnAwardAsync(IEntity entity, IArguments arguments = null)
        {
            return InnerAwardAsync(entity, arguments);
        }

        // PORTED_RVA: 0x46d0834
        // PORTED_RVA: 0x46d0934
        // PORTED_RVA: 0x46d1630
        private async IAwaiter<IRewardResult> InnerAwardAsync(IEntity entity, IArguments arguments = null)
        {
            LocationModel location = (LocationModel)entity;
            int positionX = arguments.ContainsKey("position_x") ? (int)arguments.GetLong("position_x") : _positionX;
            int positionY = arguments.ContainsKey("position_y") ? (int)arguments.GetLong("position_y") : _positionY;
            int rotationIndex = arguments.ContainsKey("rotation_index") ? (int)arguments.GetLong("rotation_index") : _rotationIndex;
            IFurnitureBuildingDescription description = References.Instance.BuilderFurnitures[_buildingId];
            IEither<IValue, IFurnitureBuilding> result = await location.BuilderModel.BuildFurniture(entity.Context.Player, location, positionX, positionY, rotationIndex, description, true);
            if (result.IsRight)
            {
                await _buildingReward.AwardAsync(result.AsRight, arguments);
            }
            return EmptyRewardResult.Instance;
        }
    }
}
