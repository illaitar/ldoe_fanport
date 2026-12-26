// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.SetLastHitTargetTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Companions;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class SetLastHitTargetTreeNode : BehaviourTreeNode<EmptyTreeNodeDescription>
    {
        // PORTED_RVA: 0x469e610
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            CharacterModel attacker = behaviourOwner.GetLastHitAggressionCharacter();
            if (attacker == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (attacker == player.Character)
            {
                behaviourOwner.SetPlayerTarget();
                if (attacker == behaviourOwner.LastHitCharacter)
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }
            }
            else
            {
                if (!location.Characters.TryGetIndex(attacker, out string index))
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }

                behaviourOwner.SetTarget(index);
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x469e6f4
        public SetLastHitTargetTreeNode()
        {
        }
    }
}
