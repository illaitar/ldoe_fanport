// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetBlackboardVector3TreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetBlackboardVector3TreeNode : BehaviourTreeNode<SetBlackboardVector3TreeNodeDescription>
    {
        // PORTED_RVA: 0x4680968
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            Vector3 value = _description.Value.Generate(player, location, behaviourOwner);
            behaviourOwner.SetBlackboardValue(_description.Key, value);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x4680a6c
        public SetBlackboardVector3TreeNode()
        {
        }
    }
}
