// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetVarRandomTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetVarRandomTreeNode : BehaviourTreeNode<SetVarRandomTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a00ec
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            string key = _description.Key;
            float value = Random.Range((float)_description.Range[0], (float)_description.Range[1]);
            behaviourOwner.SetVar(key, value);
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a01b4
        public SetVarRandomTreeNode()
        {
        }
    }
}
