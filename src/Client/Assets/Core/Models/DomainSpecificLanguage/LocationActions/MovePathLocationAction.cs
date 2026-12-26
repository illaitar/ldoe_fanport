// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MovePathLocationAction
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MovePathLocationAction : LocationActionBase<MovePathLocationActionDescription>
    {
        protected Vector3[] Waypoints;
        private readonly IState _cancelled;
        private readonly IResource _startMovementTime;
        private readonly ILocationObject _target;
        private int _nextWaypointIndex;
        private bool _smoothMovementStarted;
        private double _elapsedTimeFromStart;
        private bool _isPause;

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4574990
            get;
        }

        // PORTED_RVA: 0x4574998
        public MovePathLocationAction(MovePathLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _startMovementTime = Character.Stats["smooth_start_movement_time"];
            _target = target;
        }

        // PORTED_RVA: 0x4574bd4
        protected override void OnInit()
        {
            _cancelled.Changed += OnCancelledChanged;
            Character.States.Deactivate("default");
            Waypoints = Character.GetProperty<PrimitiveProperty<Vector3[]>>("path").Value;
            _smoothMovementStarted = false;
            _elapsedTimeFromStart = 0.0;
            _nextWaypointIndex = 0;
        }

        // PORTED_RVA: 0x4574dcc
        protected override void OnStart()
        {
            if (Waypoints == null || Waypoints.Length <= _nextWaypointIndex)
            {
                return;
            }

            Vector3 currentPosition = Character.Position;
            Vector3 nextWaypoint = Waypoints[_nextWaypointIndex];
            float angle = Vector2Extension.Angle(new Vector2(nextWaypoint.x - currentPosition.x, nextWaypoint.z - currentPosition.z));
            Character.SetRotation(new Vector3(0f, angle, 0f));
        }

        // PORTED_RVA: 0x4574e70
        protected virtual float GetSpeedModifier()
        {
            return 1f;
        }

        // PORTED_RVA: 0x4574e78
        protected virtual float UpdateMovementSpeed(float dpadSpeed)
        {
            Character.SetDpadSpeed(dpadSpeed);
            return Character.GetSpeed();
        }

        // PORTED_RVA: 0x4574ea8
        protected virtual void OnAfterMove(Vector3 position, double deltaTime)
        {
        }

        // PORTED_RVA: 0x4574eac
        public override void Update(double deltaTime)
        {
            if (_isPause)
            {
                return;
            }

            if (Waypoints == null || Waypoints.Length <= _nextWaypointIndex)
            {
                Complete();
                return;
            }

            float dpadSpeed = GetDpadSpeed();
            float speed = UpdateMovementSpeed(dpadSpeed);
            Vector3 currentPosition = Character.Position;
            Vector3 targetPosition = Waypoints[_nextWaypointIndex];
            bool strictConfirm = Description.StrictConfirm;
            if (!strictConfirm)
            {
                currentPosition.y = 0f;
                targetPosition.y = 0f;
            }

            Vector3 nextPosition = Vector3.MoveTowards(currentPosition, targetPosition, speed * (float)deltaTime);
            float rotationY = Character.Rotation.y;
            bool finished = false;
            if (Vector3.Distance(nextPosition, targetPosition) <= 0f)
            {
                _nextWaypointIndex++;
                if (_nextWaypointIndex < Waypoints.Length)
                {
                    Vector3 nextWaypoint = Waypoints[_nextWaypointIndex];
                    rotationY = Vector2Extension.Angle(new Vector2(nextWaypoint.x - nextPosition.x, nextWaypoint.z - nextPosition.z));
                }
                else
                {
                    finished = true;
                }
            }

            Character.Move(nextPosition, new Vector3(0f, rotationY, 0f), true, GetStrictConfirm(), false);
            OnAfterMove(nextPosition, deltaTime);
            _elapsedTimeFromStart += deltaTime;
            CallOnUpdate(deltaTime);
            if (finished)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45753bc
        protected virtual bool GetStrictConfirm()
        {
            return Description.StrictConfirm;
        }

        // PORTED_RVA: 0x4575404
        private void OnCancelledChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x457544c
        public void Pause()
        {
            _isPause = true;
        }

        // PORTED_RVA: 0x4575458
        public void Resume()
        {
            _isPause = false;
        }

        // PORTED_RVA: 0x4575278
        private float GetDpadSpeed()
        {
            double startTime = _startMovementTime.GetAmount();
            float modifier = GetSpeedModifier();
            if (!_smoothMovementStarted)
            {
                if (_elapsedTimeFromStart < (float)startTime)
                {
                    return 0f;
                }

                _smoothMovementStarted = true;
            }

            return modifier;
        }

        // PORTED_RVA: 0x4575460
        private void LookAtTarget()
        {
            Character.ClearDpadSpeed();
            if (_target == null)
            {
                return;
            }

            Vector3 targetPosition = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPosition - Character.Position).normalized;
            Character.SetRotation(direction.RotationVector());
        }

        // PORTED_RVA: 0x45756f4
        protected override void Completed()
        {
            base.Completed();
            LookAtTarget();
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x45757e4
        protected override void Disposed()
        {
            _cancelled.Changed -= OnCancelledChanged;
        }
    }
}
