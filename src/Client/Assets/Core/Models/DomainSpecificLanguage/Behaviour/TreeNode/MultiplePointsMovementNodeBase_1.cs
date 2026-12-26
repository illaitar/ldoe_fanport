// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode.MultiplePointsMovementNodeBase`1
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.TreeNode
{
    public abstract class MultiplePointsMovementNodeBase<T> : BehaviourTreeNode<T> where T : class, IMultiplePointsMovementTreeNodeDescription, IBehaviourTreeNodeDescription
    {
        protected int _currentPointIndex;
        protected int _pointsCount;
        private AIMovePathLocationAction _moveAction;
        private Timer _untilStartMoveToNextPointTimer;
        private bool _firstRun;

        // PORTED_RVA: 0x7473e48
        protected override void OnInit()
        {
            _untilStartMoveToNextPointTimer = new Timer(0.0);
            _firstRun = true;
        }

        // PORTED_RVA: 0x7473eb8
        public override EBehaviourTreeNodeResult Run(Player player, LocationModel location, CharacterModel behaviourOwner, BattleContext context)
        {
            _pointsCount = _description.Points.Count(behaviourOwner);
            if (_pointsCount == 0)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            if (_firstRun)
            {
                _firstRun = false;
                _currentPointIndex = GetFirstPointIndex(player, location, behaviourOwner);
            }

            if (_description.WaitBetweenPoints && !_untilStartMoveToNextPointTimer.IsCompleted)
            {
                _untilStartMoveToNextPointTimer.Update((float)_behaviourContext.DeltaTime);
                return EBehaviourTreeNodeResult.RUNNING;
            }

            Vector3 pos = behaviourOwner.Position;
            Vector3 targetPos = _description.Points.Generate(_currentPointIndex, player, location, behaviourOwner, player.Context.Arguments);
            double sqrDist = (pos.x - targetPos.x) * (pos.x - targetPos.x) + (pos.z - targetPos.z) * (pos.z - targetPos.z);
            if (CheckCompleteMovement(sqrDist))
            {
                if (!CheckContinueTreeNodeRunning())
                {
                    return EBehaviourTreeNodeResult.SUCCESS;
                }

                _currentPointIndex = FindNextPointIndex();
                targetPos = _description.Points.Generate(_currentPointIndex, player, location, behaviourOwner, player.Context.Arguments);
                if (_description.WaitBetweenPoints)
                {
                    float pause = UnityEngine.Random.Range(_description.PauseBetweenPoints.Item1, _description.PauseBetweenPoints.Item2);
                    _untilStartMoveToNextPointTimer.Reset(pause);
                }
            }

            if (_moveAction != null && _moveAction.CurrentStatus != LocationActionStatus.Complete)
            {
                return EBehaviourTreeNodeResult.RUNNING;
            }

            if (!behaviourOwner.States["default"].Activated)
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            Vector3[] path = location.FindPath(pos, targetPos, _description.Indent, behaviourOwner.AvatarDescription.AreaMask);
            if (path == null || path.Length == 0 || !CheckCompleteMovement((targetPos - path[path.Length - 1]).sqrMagnitude))
            {
                return EBehaviourTreeNodeResult.FAIL;
            }

            behaviourOwner.GetProperty<IPrimitiveProperty<Vector3[]>>("path").Value = path;
            MovePathLocationActionDescription descr = player.References.LocationActions.Get<MovePathLocationActionDescription>("move_path");
            _moveAction = new AIMovePathLocationAction(descr, context, behaviourOwner, null, _description.SpeedModifier, _description.AdjustSpeed, _description.StrictMoveConfirm, null);
            location.Actions.AddAction(_moveAction);
            return EBehaviourTreeNodeResult.RUNNING;
        }

        // PORTED_RVA: 0x74748dc
        private bool CheckCompleteMovement(double sqrDistance)
        {
            return sqrDistance - _description.Indent * _description.Indent <= 0.001f;
        }

        protected abstract int GetFirstPointIndex(Player player, LocationModel location, CharacterModel behaviourOwner);

        protected abstract bool CheckContinueTreeNodeRunning();

        protected abstract int FindNextPointIndex();

        // PORTED_RVA: 0x7474a14
        protected MultiplePointsMovementNodeBase()
        {
        }
    }
}
