// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AddLocationPointOfInterestTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AddLocationPointOfInterestTreeNode : BehaviourTreeNode<AddLocationPointOfInterestTreeNodeDescription>
    {
        // PORTED_RVA: 0x467e918
        public AddLocationPointOfInterestTreeNode()
        {
        }

        // PORTED_RVA: 0x467e82c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            Vector3 point = _description.Point.Generate(player, location, behaviourOwner, null);
            location.AddPointOfInterest(_description.Key, point);
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
