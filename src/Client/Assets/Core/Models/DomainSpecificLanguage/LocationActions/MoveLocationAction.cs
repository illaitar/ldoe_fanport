// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MoveLocationAction
using System;
using Assets.Core.Manager.ModelViews;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MoveLocationAction : LocationActionBase<MoveLocationActionDescription>
    {
        private readonly IResourceCollection _ownerStats;
        private readonly DpadModelView _dpadModel;
        private readonly IState _cancelled;
        private readonly IState _auto;
        private readonly IState _cancelledMove;
        private readonly IState _stopMoving;
        private int _stopMoveFrames;
        private int _startMoveFrames;

        public Vector3 Direction
        {
            // PORTED_RVA: 0x45739f4
            get;
            // PORTED_RVA: 0x4573a00
            private set;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x4573a0c
            get;
            // PORTED_RVA: 0x4573a14
            private set;
        }

        public float NormalizedSpeed
        {
            // PORTED_RVA: 0x4573a1c
            get;
            // PORTED_RVA: 0x4573a24
            private set;
        }

        public float Angle
        {
            // PORTED_RVA: 0x4573a2c
            get;
            // PORTED_RVA: 0x4573a34
            private set;
        }

        public bool IsStopping
        {
            // PORTED_RVA: 0x4573a3c
            get;
            // PORTED_RVA: 0x4573a44
            private set;
        }

        public bool IsStartPhase
        {
            // PORTED_RVA: 0x4573a4c
            get => _startMoveFrames > 0;
        }

        // PORTED_RVA: 0x4573a5c
        public MoveLocationAction(MoveLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _dpadModel = context.ManagerModelView.DpadModelView;
            _ownerStats = owner.GetProperty<IResourceCollection>("stats");
            Character = (CharacterModel)owner;
            _cancelled = Character.States["cancel_action"];
            _cancelledMove = Character.States["cancel_move_action"];
            _stopMoving = Character.States["stop_moving"];
            _auto = Character.States["auto"];
        }

        // PORTED_RVA: 0x4573e68
        protected override void OnInit()
        {
            _cancelled.Changed += OnInterrrupted;
            _cancelledMove.Changed += OnSoftCancel;
            _stopMoving.Changed += OnStopMoving;
            FillDirections();
            IsStopping = Direction == Vector3.zero;
            _stopMoveFrames = Description.StopMoveFrames;
            _startMoveFrames = Character.CurrentDpadSpeed == 0f ? Description.StartMoveFrames : 0;
            _auto.Deactivate(Character);
            Character.States.Deactivate("default");
            Character.States.Activate("manual_move");
        }

        // PORTED_RVA: 0x4574300
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4574304
        public override void Update(double deltaTime)
        {
            if (!IsStopping)
            {
                FillDirections();
            }

            CallOnUpdate(deltaTime);
            StartMovementCalculation();
            StopMovementCalculation();
        }

        // PORTED_RVA: 0x4574380
        private void StartMovementCalculation()
        {
            _startMoveFrames--;
        }

        // PORTED_RVA: 0x4574390
        private void StopMovementCalculation()
        {
            if (IsStopping)
            {
                _stopMoveFrames--;
                if (_stopMoveFrames < 0)
                {
                    Character.ClearDpadSpeed();
                    Complete();
                }
            }
        }

        // PORTED_RVA: 0x45742d0
        private void FillDirections()
        {
            Direction = _dpadModel.Direction;
            Angle = _dpadModel.Rotation;
            NormalizedSpeed = _dpadModel.Speed;
        }

        // PORTED_RVA: 0x4574410
        public void UpdateDpadSpeed()
        {
            float speed = NormalizedSpeed;
            if (IsStopping && Description.StopMoveFrames != 0)
            {
                speed *= (float)_stopMoveFrames / Description.StopMoveFrames;
            }

            Character.SetDpadSpeed(Math.Max(0f, speed));
        }

        // PORTED_RVA: 0x45744c8
        private void OnInterrrupted(IState state)
        {
            Character.ClearDpadSpeed();
            Complete();
        }

        // PORTED_RVA: 0x4574524
        private void OnSoftCancel(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x457456c
        private void OnStopMoving(IState state)
        {
            IsStopping = true;
            Character.States.Deactivate("manual_move");
        }

        // PORTED_RVA: 0x457463c
        protected override void Completed()
        {
            _cancelled.Changed -= OnInterrrupted;
            _cancelledMove.Changed -= OnSoftCancel;
            _stopMoving.Changed -= OnStopMoving;
            Character.States.Activate("default");
            Character.States.Deactivate("manual_move");
        }

        // PORTED_RVA: 0x457498c
        protected override void Disposed()
        {
        }
    }
}
