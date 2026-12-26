// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LookAtTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LookAtTreeNode : BehaviourTreeNode<LookAtTreeNodeDescription>
    {
        // PORTED_RVA: 0x46962ec
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            Vector3 targetPos = _description.Point.Generate(player, location, behaviourOwner);
            Vector3 dir = (targetPos - behaviourOwner.Position).normalized;
            behaviourOwner.SetRotation(dir.RotationVector());
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46964d4
        public LookAtTreeNode()
        {
        }
    }
}
