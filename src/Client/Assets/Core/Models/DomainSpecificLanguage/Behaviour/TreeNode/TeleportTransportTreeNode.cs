// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.TeleportTransportTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class TeleportTransportTreeNode : BehaviourTreeNode<TeleportTransportTreeNodeDescription>
    {
        private bool _teleported;

        // PORTED_RVA: 0x46a4014
        protected override void OnInit()
        {
            _teleported = false;
        }

        // PORTED_RVA: 0x46a401c
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_teleported)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            TransportModel transport = behaviourOwner.Transport;
            if (transport == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            Vector3 position = _description.Point.Generate(player, location, behaviourOwner);
            transport.ResetPosition(position, _description.Rotation);
            _teleported = true;
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x46a413c
        public TeleportTransportTreeNode()
        {
        }
    }
}
