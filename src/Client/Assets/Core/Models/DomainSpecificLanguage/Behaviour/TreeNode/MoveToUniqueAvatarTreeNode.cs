// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.MoveToUniqueAvatarTreeNode
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class MoveToUniqueAvatarTreeNode : BehaviourTreeNode<MoveToUniqueAvatarTreeNodeDescription>
    {
        private AIMovePathLocationAction _action;
        private CharacterModel _targetAvatar;

        // PORTED_RVA: 0x4697e70
        protected override void OnInit()
        {
            _action = null;
            _targetAvatar = null;
        }

        // PORTED_RVA: 0x4697e98
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_targetAvatar == null)
            {
                foreach (CharacterModel character in location.Characters)
                {
                    if (character.AvatarDescription.Id == _description.Avatar)
                    {
                        _targetAvatar = character;
                        break;
                    }
                }

                if (_targetAvatar == null)
                {
                    return EBehaviourTreeNodeResult.RUNNING;
                }
            }

            if ((behaviourOwner.Position - _targetAvatar.Position).sqrMagnitude <= 0f)
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (_action != null)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            float indent = _description.GetIndent(_targetAvatar);
            Vector3[] path = location.FindPath(behaviourOwner.Position, _targetAvatar.Position, indent, behaviourOwner.AvatarDescription.AreaMask);
            if (path == null)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = path;
            MovePathLocationActionDescription descr = player.References.LocationActions.Get<MovePathLocationActionDescription>("move_path");
            _action = new AIMovePathLocationAction(descr, context, behaviourOwner, null, _description.SpeedModifier, _description.AdjustSpeed, false, null);
            location.Actions.AddAction(_action);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x469865c
        public MoveToUniqueAvatarTreeNode()
        {
        }
    }
}
