// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.TeleportTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class TeleportTreeNode : BehaviourTreeNode<TeleportTreeNodeDescription>
    {
        // PORTED_RVA: 0x46a4274
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            Vector3 position = _description.Point.Generate(player, location, behaviourOwner);
            behaviourOwner.SetPosition(position, true, true, true);
            if (!behaviourOwner.Has("spawn_position"))
            {
                behaviourOwner.SpawnPosition = position;
            }
            else
            {
                behaviourOwner.TryGet<Vector3Property>("spawn_position").Value = position;
            }

            return EBehaviourTreeNodeResult.SUCCESS;
        }

        // PORTED_RVA: 0x46a4434
        public TeleportTreeNode()
        {
        }
    }
}
