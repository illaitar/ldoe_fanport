// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.ReplaceBuildingReward
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward.RewardResult;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward
{
    public class ReplaceBuildingReward : Reward
    {
        private readonly string _furnitureId;
        private readonly string _replaceFurnitureId;
        private readonly string _location;
        private readonly IRequirement _requirement;

        // PORTED_RVA: 0x4715714
        public ReplaceBuildingReward(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _location = descrNode.GetString("location", "");
            _furnitureId = descrNode.GetString("furniture_id", "");
            _replaceFurnitureId = descrNode.GetString("replace_furniture_id", "");
            _requirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }

        // PORTED_RVA: 0x4715878
        protected override IRewardResult OnAward(IEntity entity, IArguments arguments = null)
        {
            IEntity player = entity.Context.Player;
            if (entity.Context.GlobalMap.TryGetLocation(_location, out LocationModel location))
            {
                List<IFurnitureBuilding> replacableBuildings = new List<IFurnitureBuilding>();
                IBuilderModel builderModel = location.BuilderModel;
                if (builderModel.Furnitures.TypedBuildings.TryGetValue(_furnitureId, out IList<IFurnitureBuilding> list))
                {
                    replacableBuildings.AddRange(list.Where(building => _requirement.Check(building)));
                }

                if (replacableBuildings.Count != 0)
                {
                    IFurnitureBuildingDescription replaceFurnitureDescription = entity.Context.References.BuilderFurnitures[_replaceFurnitureId];
                    StartReplacing(entity, replacableBuildings, builderModel, player, replaceFurnitureDescription);
                }
            }

            return new EmptyRewardResult(Type);
        }

        // PORTED_RVA: 0x4715d20
        private async void StartReplacing(IEntity entity, IList<IFurnitureBuilding> replacableBuildings, IBuilderModel builderModel, IEntity player, IFurnitureBuildingDescription replaceFurnitureDescription)
        {
            foreach (IFurnitureBuilding building in replacableBuildings)
            {
                int x = building.X;
                int y = building.Y;
                int rotation = building.Get<PrimitiveProperty<int>>("rotation").Value;
                IEither<IValue, IFurnitureBuilding> result = await builderModel.UnsetFurniture(entity, x, y, true, false);
                if (result.IsRight)
                {
                    builderModel.BuildFurniture(player, entity, x, y, rotation, replaceFurnitureDescription, true, true);
                }
            }
        }
    }
}
