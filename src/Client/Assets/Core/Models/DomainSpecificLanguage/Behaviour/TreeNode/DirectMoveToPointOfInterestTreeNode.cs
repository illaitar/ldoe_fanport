// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.DirectMoveToPointOfInterestTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class DirectMoveToPointOfInterestTreeNode : MoveToPointOfInterestTreeNodeBase<DirectMoveToPointOfInterestTreeNodeDescription>
    {
        // PORTED_RVA: 0x46851a4
        public DirectMoveToPointOfInterestTreeNode()
        {
        }

        // PORTED_RVA: 0x4685100
        protected override Vector3[] FindPath(LocationModel location, CharacterModel behaviourOwner, Vector3 sourcePosition, Vector3 targetPosition)
        {
            return new Vector3[]
            {
                sourcePosition,
                targetPosition
            };
        }
    }
}
