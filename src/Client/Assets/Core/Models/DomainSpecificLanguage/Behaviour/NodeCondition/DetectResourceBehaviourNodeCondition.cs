// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectResourceBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectResourceBehaviourNodeCondition : BehaviourNodeCondition<DetectResourceBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bdb10
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            foreach (ResourceObjectModel resourceObject in location.ResourceObjects)
            {
                if (resourceObject.Amount > 0 && _description.Resources.Contains(resourceObject.Id))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46bddec
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bddf0
        public DetectResourceBehaviourNodeCondition()
        {
        }
    }
}
