// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.FurnitureReward
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Core.Models.Builder;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class FurnitureReward : Reward
    {
        private readonly string _furniture;
        private readonly IReward _reward;

        // PORTED_RVA: 0x46f35c4
        public FurnitureReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _furniture = descrNode.GetString("furniture", string.Empty);
            _reward = BuildTypedDescription<IReward>(descrNode.GetNode("reward"));
        }

        // PORTED_RVA: 0x46f36b0
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            BuilderModel builder = entity.Get<BuilderModel>("builder");
            if (builder.Furnitures.TypedBuildings.TryGetValue(_furniture, out IList<IFurnitureBuilding> buildings))
            {
                foreach (IFurnitureBuilding building in buildings)
                {
                    _reward.Award(building, arguments);
                }
            }
            return new EmptyRewardResult(Type);
        }
    }
}
