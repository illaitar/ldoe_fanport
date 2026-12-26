// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.SingleDpadProducer
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Extensions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class SingleDpadProducer : AbstractDpadProducer
    {
        private readonly GameManager _manager;
        private readonly CharacterController _characterController;
        private BattleController _battleController;
        private readonly MoveLocationActionDescription _moveActionDescription;
        private readonly CharacterStateChangeLocationActionDescription _interruptActionDescription;
        private readonly CharacterStateChangeLocationActionDescription _cancelMoveActionDescription;
        private readonly CharacterStateChangeLocationActionDescription _stopMovingActionDescription;
        private MoveLocationAction _moveAction;

        public Vector3 CurrentDirection
        {
            // PORTED_RVA: 0x4ce9318
            get;
            // PORTED_RVA: 0x4ce9324
            private set;
        }

        public float CurrentAngle
        {
            // PORTED_RVA: 0x4ce9330
            get;
            // PORTED_RVA: 0x4ce9338
            private set;
        }

        // PORTED_RVA: 0x4ce9340
        public SingleDpadProducer(GameManager manager, BattleController battleController)
        {
            _manager = manager;
            _characterController = battleController.Characters[battleController.Character];
            _battleController = battleController;
            _moveActionDescription = _manager.References.LocationActions.Get<MoveLocationActionDescription>("move");
            _interruptActionDescription = (CharacterStateChangeLocationActionDescription)_battleController.BattleContext.References.LocationActions["cancel_character_action"];
            _cancelMoveActionDescription = (CharacterStateChangeLocationActionDescription)_battleController.BattleContext.References.LocationActions["cancel_character_move_action"];
            _stopMovingActionDescription = (CharacterStateChangeLocationActionDescription)_battleController.BattleContext.References.LocationActions["stop_moving"];
            _moveAction = new MoveLocationAction(_moveActionDescription, _battleController.BattleContext, _manager.Player.Character, null);
            FillModelDirections(0f);
        }

        // PORTED_RVA: 0x4ce9814
        public override void Add(Vector2 dir, float speed)
        {
            if (_manager.Player == null)
            {
                return;
            }

            Vector3 direction = Quaternion.Euler(0f, 45f, 0f) * new Vector3(dir.x, 0f, dir.y);
            SetDirection(direction);
            CurrentAngle = new Vector2(direction.x, direction.z).Angle();
            FillModelDirections(speed);
            if (CheckPlayerIsNotBusy() && CheckToStartNewMoveAction())
            {
                StartNewMove();
            }
        }

        // PORTED_RVA: 0x4ce9aa8
        private void StartNewMove()
        {
            if (CheckToInterruptActions())
            {
                InterruptAction();
            }
            else
            {
                CancelMove();
            }

            SetNewMove();
        }

        // PORTED_RVA: 0x4ce98e4
        private bool CheckPlayerIsNotBusy()
        {
            return !_manager.Player.Character.States["busy"].Activated;
        }

        // PORTED_RVA: 0x4ce9a44
        private bool CheckToStartNewMoveAction()
        {
            if (_moveAction.CurrentStatus == LocationActionStatus.Running)
            {
                return _moveAction.IsStopping;
            }

            return true;
        }

        // PORTED_RVA: 0x4ce9ad8
        private bool CheckToInterruptActions()
        {
            return _moveAction.CurrentStatus != LocationActionStatus.Running;
        }

        // PORTED_RVA: 0x4ce9788
        private void FillModelDirections(float speed)
        {
            _manager.ModelView.DpadModelView.SetDpadDirection(CurrentDirection);
            _manager.ModelView.DpadModelView.SetDpadAngle(CurrentAngle);
            _manager.ModelView.DpadModelView.SetDpadSpeed(speed);
        }

        // PORTED_RVA: 0x4ce9c98
        private void SetNewMove()
        {
            _moveAction = new MoveLocationAction(_moveActionDescription, _battleController.BattleContext, _manager.Player.Character, null);
            _battleController.Location.Actions.AddAction(_moveAction);
        }

        // PORTED_RVA: 0x4ce9b28
        private void InterruptAction()
        {
            CharacterStateActivateLocationAction action = new CharacterStateActivateLocationAction(
                _interruptActionDescription,
                _battleController.BattleContext,
                _manager.Player.Character,
                null);
            _battleController.Location.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x4ce9be0
        private void CancelMove()
        {
            CharacterStateActivateLocationAction action = new CharacterStateActivateLocationAction(
                _cancelMoveActionDescription,
                _battleController.BattleContext,
                _manager.Player.Character,
                null);
            _battleController.Location.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x4ce9d60
        private void StopMovingAction()
        {
            CharacterStateActivateLocationAction action = new CharacterStateActivateLocationAction(
                _stopMovingActionDescription,
                _battleController.BattleContext,
                _manager.Player.Character,
                null);
            _battleController.Location.Actions.AddAction(action);
        }

        // PORTED_RVA: 0x4ce98d8
        private void SetDirection(Vector3 direction)
        {
            CurrentDirection = direction;
        }

        // PORTED_RVA: 0x4ce9e18
        public override void Reset()
        {
            CurrentDirection = Vector3.zero;
            if (!CheckPlayerIsNotBusy())
            {
                return;
            }

            _characterController.CharacterContainer.AnimatorController.StopActionStance();
        }

        // PORTED_RVA: 0x4ce9eac
        public override void Stop()
        {
            CurrentDirection = Vector3.zero;
            FillModelDirections(0f);
            StopMovingAction();
        }
    }
}
