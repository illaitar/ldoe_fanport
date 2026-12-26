// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.AbortSiegeTreeNode
using Assets.Core.Models.Builder.RaidGraph.Wrappers.LootTarget;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class AbortSiegeTreeNode : BehaviourTreeNode<AbortSiegeTreeNodeDescription>
    {
        // PORTED_RVA: 0x467e45c
        public AbortSiegeTreeNode()
        {
        }

        // PORTED_RVA: 0x467e28c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            IRaidTarget siegeTarget = behaviourOwner.GetTarget<IRaidTarget>(TargetType.Siege);
            if (siegeTarget != null)
            {
                location.ReturnRaidTarget(TargetType.Siege, siegeTarget);
                behaviourOwner.ClearTarget(TargetType.Siege);
            }

            IRaidTarget lootTarget = behaviourOwner.GetTarget<IRaidTarget>(TargetType.Loot);
            if (lootTarget != null)
            {
                behaviourOwner.ClearTarget(TargetType.Loot);
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }
    }
}
