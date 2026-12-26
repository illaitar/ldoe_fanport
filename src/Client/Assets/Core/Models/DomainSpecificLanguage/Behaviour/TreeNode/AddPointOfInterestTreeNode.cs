// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AddPointOfInterestTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AddPointOfInterestTreeNode : BehaviourTreeNode<AddPointOfInterestTreeNodeDescription>
    {
        // PORTED_RVA: 0x467eb60
        public AddPointOfInterestTreeNode()
        {
        }

        // PORTED_RVA: 0x467ea74
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            Vector3 point = _description.Point.Generate(player, location, behaviourOwner, null);
            behaviourOwner.SetPointOfInterest(_description.Key, point);
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
