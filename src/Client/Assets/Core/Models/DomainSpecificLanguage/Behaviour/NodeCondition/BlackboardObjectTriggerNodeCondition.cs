// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.BlackboardObjectTriggerNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class BlackboardObjectTriggerNodeCondition : BehaviourNodeCondition<BlackboardObjectTriggerNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bad78
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            string key = behaviourOwner.Blackboard.GetValue<string>(_description.BlackboardKey);
            if (string.IsNullOrEmpty(key))
            {
                return false;
            }

            LocationObjectModel locationObject = behaviourOwner.Blackboard.GetValue<LocationObjectModel>(key);
            if (locationObject == null)
            {
                return false;
            }

            foreach (IObjectComponentDescription component in locationObject.Description.Components.Values)
            {
                if (component is ITriggerComponentDescription triggerComponent)
                {
                    return triggerComponent.CheckTrigger(location, locationObject);
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46bb000
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bb004
        public BlackboardObjectTriggerNodeCondition()
        {
        }
    }
}
