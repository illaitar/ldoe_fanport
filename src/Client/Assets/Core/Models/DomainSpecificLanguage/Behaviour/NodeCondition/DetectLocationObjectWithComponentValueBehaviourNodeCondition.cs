// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.DetectLocationObjectWithComponentValueBehaviourNodeCondition
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class DetectLocationObjectWithComponentValueBehaviourNodeCondition : BehaviourNodeCondition<DetectLocationObjectWithComponentValueBehaviourNodeConditionDescription>
    {
        // PORTED_RVA: 0x46bd42c
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (_description.Radius <= 0f || string.IsNullOrEmpty(_description.LocationObjectType) || string.IsNullOrEmpty(_description.ComponentId))
            {
                return false;
            }

            float radius = _description.Radius;
            foreach (LocationObjectModel locationObject in location.LocationObjects)
            {
                if (locationObject.Description.Type != _description.LocationObjectType)
                {
                    continue;
                }

                if ((behaviourOwner.Position - locationObject.Position).sqrMagnitude <= radius * radius)
                {
                    if (ComponentValueEquals(locationObject, location, _description.ComponentId, _description.ComponentValue))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // PORTED_RVA: 0x46bd7e0
        private static bool ComponentValueEquals(LocationObjectModel locationObjectModel, LocationModel location, string componentId, int expectedValue)
        {
            if (!locationObjectModel.Description.Components.TryGetValue(componentId, out IObjectComponentDescription component) || component == null)
            {
                return false;
            }

            if (component is LocationSbyteObjectComponentDescription sbyteComponent)
            {
                return sbyteComponent.GetAmount(location, locationObjectModel) == expectedValue;
            }

            if (component is LocationIntObjectComponentDescription intComponent)
            {
                return intComponent.GetAmount(location, locationObjectModel) == expectedValue;
            }

            return false;
        }

        // PORTED_RVA: 0x46bd94c
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46bd950
        public DetectLocationObjectWithComponentValueBehaviourNodeCondition()
        {
        }
    }
}
