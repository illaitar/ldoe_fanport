// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CompleteLocationBuildingCollectionReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class CompleteLocationBuildingCollectionReward : Reward
    {
        private readonly string _buildingId;

        // PORTED_RVA: 0x46db960
        public CompleteLocationBuildingCollectionReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _buildingId = descrNode.GetString("building_id", "");
        }

        // PORTED_RVA: 0x46db9f0
        // PORTED_RVA: 0x46dc064
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            if (entity.Context.Location != null)
            {
                List<CollectionFurnitureBuilding> buildings = entity.Context.Location.BuilderModel.Furnitures
                    .GetBuildings(_buildingId)
                    .Select(building => (CollectionFurnitureBuilding)building)
                    .ToList();
                foreach (CollectionFurnitureBuilding building in buildings)
                {
                    building.Collection.FinishComplete(entity, arguments);
                }
            }
            return EmptyRewardResult.Instance;
        }

        // PORTED_RVA: 0x46dbecc
        // PORTED_RVA: 0x46dc0e0
        private string PrintFurnitures(IEnumerable<IFurnitureBuilding> furnitureBuildings)
        {
            return string.Join(",", furnitureBuildings.Select(building => building.Description.Id));
        }
    }
}
