// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.MoveToPointOfInterestTreeNodeBase`1
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;
using UnityEngine.AI;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public class MoveToPointOfInterestTreeNodeBase<T> : BehaviourTreeNode<T> where T : class, IMoveToPointOfInterestTreeNodeDescription
    {
        protected AIMovePathLocationAction _moveAction;

        // PORTED_RVA: 0x74730d0
        protected override void OnInit()
        {
            _moveAction = null;
        }

        // PORTED_RVA: 0x74730dc
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            if (!behaviourOwner.CheckPointOfInterest(_description.Key))
            {
                AnalyticsManager.TrackClientError("error_id_53_reason_owner_" + behaviourOwner.Id + "_point_" + _description.Key, string.Empty);
            }

            Vector3 sourcePos = behaviourOwner.Position;
            Vector3 targetPos = behaviourOwner.GetPointOfInterest(_description.Key);
            double sqrDist = (sourcePos.x - targetPos.x) * (sourcePos.x - targetPos.x) + (sourcePos.z - targetPos.z) * (sourcePos.z - targetPos.z);
            if (CheckComplete(sqrDist))
            {
                return EBehaviourTreeNodeResult.SUCCESS;
            }

            if (_moveAction == null || _moveAction.CurrentStatus == LocationActionStatus.Complete)
            {
                if (!behaviourOwner.States["default"].Activated)
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }

                Vector3[] path = FindPath(location, behaviourOwner, sourcePos, targetPos);
                if (path == null || path.Length == 0)
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }

                if (!CheckComplete((targetPos - path[path.Length - 1]).sqrMagnitude))
                {
                    return EBehaviourTreeNodeResult.FAIL;
                }

                behaviourOwner.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = path;
                MovePathLocationActionDescription descr = player.References.LocationActions.Get<MovePathLocationActionDescription>("move_path");
                _moveAction = new AIMovePathLocationAction(descr, context, behaviourOwner, null, _description.SpeedModifier, _description.AdjustSpeed, _description.StrictMoveConfirm, null);
                location.Actions.AddAction(_moveAction);
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (_description.AlwaysCheckPath && !CheckPath(location, behaviourOwner, sourcePos, targetPos))
            {
                behaviourOwner.States.Activate("cancel_action");
                _moveAction = null;
                return _description.FinishIfThereIsNoPath ? EBehaviourTreeNodeResult.SUCCESS : EBehaviourTreeNodeResult.FAIL;
            }

            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x74738a8
        protected virtual bool CheckComplete(double sqrDistance)
        {
            return sqrDistance - _description.Indent * _description.Indent <= 0.001f;
        }

        // PORTED_RVA: 0x74739e0
        protected virtual Vector3[] FindPath(LocationModel location, CharacterModel behaviourOwner, Vector3 sourcePosition, Vector3 targetPosition)
        {
            NavMeshPath navPath = new NavMeshPath();
            if (!NavMesh.CalculatePath(sourcePosition, targetPosition, behaviourOwner.AvatarDescription.AreaMask, navPath))
            {
                return null;
            }

            Vector3[] corners = navPath.corners;
            if (Vector3.Distance(corners[corners.Length - 1], targetPosition) > _description.Indent)
            {
                return null;
            }

            return navPath.corners;
        }

        // PORTED_RVA: 0x7473c04
        private bool CheckPath(LocationModel location, CharacterModel behaviourOwner, Vector3 sourcePosition, Vector3 targetPosition)
        {
            Vector3[] path = FindPath(location, behaviourOwner, sourcePosition, targetPosition);
            return path != null && path.Length > 0;
        }

        // PORTED_RVA: 0x7473c30
        public MoveToPointOfInterestTreeNodeBase()
        {
        }
    }
}
