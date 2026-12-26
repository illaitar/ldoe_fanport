// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectFurnitureBehaviourNodeCondition
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectFurnitureBehaviourNodeCondition : BehaviourNodeCondition<DetectFurnitureBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bcebc
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (IBuilding building in location.BuilderModel.IterateBuildings())
            {
                if (!building.IsBroken && _description.Buildings.Contains(building.Id))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46bd33c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bd340
        public DetectFurnitureBehaviourNodeCondition()
        {
        }
    }
}
