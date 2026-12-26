// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.LookAtTargetTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class LookAtTargetTreeNode : BehaviourTreeNode<LookAtTargetTreeNodeDescription>
    {
        // PORTED_RVA: 0x4696050
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            CharacterModel target = GetTarget(player, location, behaviourOwner);
            if (target == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            Vector3 dir = (target.Position - behaviourOwner.Position).normalized;
            behaviourOwner.SetLookAngle(dir.RotationVector());
            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46961a0
        private CharacterModel GetTarget(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            if (behaviourOwner.TargetPlayer)
            {
                return player.Character;
            }

            if (string.IsNullOrEmpty(behaviourOwner.TargetIndex))
            {
                return null;
            }

            return location.Characters.GetItem(behaviourOwner.TargetIndex);
        }

        // PORTED_RVA: 0x469624c
        public LookAtTargetTreeNode()
        {
        }
    }
}
