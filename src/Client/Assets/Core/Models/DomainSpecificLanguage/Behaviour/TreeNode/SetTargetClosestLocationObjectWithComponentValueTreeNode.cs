// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetTargetClosestLocationObjectWithComponentValueTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetTargetClosestLocationObjectWithComponentValueTreeNode : BehaviourTreeNode<SetTargetClosestLocationObjectWithComponentValueTreeNodeDescription>
    {
        // PORTED_RVA: 0x469ec94
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (string.IsNullOrEmpty(_description.LocationObjectType) || string.IsNullOrEmpty(_description.ComponentId))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            LocationObjectModel closest = null;
            float minSqrDistance = float.MaxValue;
            foreach (LocationObjectModel locationObject in location.LocationObjects)
            {
                if (locationObject.Description.Type != _description.LocationObjectType)
                {
                    continue;
                }

                float sqrDistance = (behaviourOwner.Position - locationObject.Position).sqrMagnitude;
                if (sqrDistance < minSqrDistance && ComponentValueEquals(locationObject, location, _description.ComponentId, _description.ComponentValue))
                {
                    minSqrDistance = sqrDistance;
                    closest = locationObject;
                }
            }

            if (closest == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.UseTarget.Item = closest;
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469f090
        private static bool ComponentValueEquals(LocationObjectModel locationObjectModel, LocationModel location, string componentId, int expectedValue)
        {
            if (!locationObjectModel.Description.Components.TryGetValue(componentId, out IObjectComponentDescription component))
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

        // PORTED_RVA: 0x469f1fc
        public SetTargetClosestLocationObjectWithComponentValueTreeNode()
        {
        }
    }
}
