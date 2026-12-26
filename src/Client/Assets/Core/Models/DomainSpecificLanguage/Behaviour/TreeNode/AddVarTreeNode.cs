// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AddVarTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AddVarTreeNode : BehaviourTreeNode<AddVarTreeNodeDescription>
    {
        // PORTED_RVA: 0x467f178
        public AddVarTreeNode()
        {
        }

        // PORTED_RVA: 0x467f064
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            string key = _description.Key;
            double current = behaviourOwner.GetVar(key);
            double add = _description.Value.Generate(behaviourOwner);
            behaviourOwner.SetVar(key, current + add);
            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
