// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.TryAddPointOfInterestTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class TryAddPointOfInterestTreeNode : BehaviourTreeNode<TryAddPointOfInterestTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a46fc
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            Vector3 point = _description.Point.Generate(player, location, behaviourOwner);
            if (float.IsNaN(point.x) || float.IsInfinity(point.x))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.SetPointOfInterest(_description.Key, point);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a4804
        public TryAddPointOfInterestTreeNode()
        {
        }
    }
}
