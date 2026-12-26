// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.FollowTheRouteTreeNode
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Behaviour.PointOfInterest;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class FollowTheRouteTreeNode : BehaviourTreeNode<FollowTheRouteTreeNodeDescription>
    {
        private AIMovePathLocationAction _moveAction;

        // PORTED_RVA: 0x468b7d4
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (_moveAction != null && _moveAction.CurrentStatus != LocationActionStatus.Complete)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            Vector3[] path = GetPath(player, location, behaviourOwner, behaviourOwner.Position);
            if (path.Length == 0)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = path;
            MovePathLocationActionDescription descr = player.References.LocationActions.Get<MovePathLocationActionDescription>("move_path");
            _moveAction = new AIMovePathLocationAction(descr, context, behaviourOwner, null, _description.SpeedModifier, false, false, null);
            location.Actions.AddAction(_moveAction);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x468bb38
        private Vector3[] GetPath(Player player, LocationModel location, CharacterModel behaviourOwner, Vector3 sourcePosition)
        {
            List<Vector3> result = new List<Vector3>();
            result.Add(sourcePosition);
            foreach (IPointOfInterest point in _description.PathPoints)
            {
                result.Add(point.Generate(player, location, behaviourOwner, null));
            }

            return result.ToArray();
        }

        // PORTED_RVA: 0x468be80
        protected override void OnDispose()
        {
            base.OnDispose();
            _moveAction?.Dispose();
        }

        // PORTED_RVA: 0x468bef8
        public FollowTheRouteTreeNode()
        {
        }
    }
}
