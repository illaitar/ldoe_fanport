// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.MoveLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class MoveLocationActionView : LocationActionView<MoveLocationAction, SimpleLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;
        private readonly CharacterModel _model;
        private readonly CharacterContainer _characterContainer;

        // PORTED_RVA: 0x46341b0
        public MoveLocationActionView(GameManager manager, BattleController battleController, MoveLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.Character];
            _model = _characterController.Model;
            _characterContainer = _characterController.CharacterContainer;
            _characterContainer.AnimatorController.SetTool(null, null, null, null);
            _characterController.UpdateCurrentWeapon(false, true, false);
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x46343c0
        private void OnUpdate(double deltaTime)
        {
            if (Action.IsStartPhase)
            {
                StartPhase();
            }
            else
            {
                MovePhase(deltaTime);
            }
        }

        // PORTED_RVA: 0x463440c
        private void StartPhase()
        {
            Action.UpdateDpadSpeed();
            _model.SetRotation(new Vector3(0f, Action.Angle, 0f), true);
            _characterController.UpdateSpeed();
        }

        // PORTED_RVA: 0x4634464
        private void MovePhase(double deltaTime)
        {
            Action.UpdateDpadSpeed();
            float speed = _model.GetSpeed();
            Vector3 targetRotation = new Vector3(0f, Action.Angle, 0f);
            Vector3 direction = _model.RotationClamp.Clamp(targetRotation) == targetRotation
                ? Action.Direction
                : Vector3.zero;
            _characterContainer.SetCharacterMoveActive(true);
            _characterContainer.Move(direction * (speed * (float)deltaTime));
            Vector3 previousPosition = _model.Position;
            _characterController.UpdateSpeed();
            _model.SetPosition(_characterContainer.Transfrom.localPosition, false, false, true);
            _model.SetRotation(new Vector3(0f, Action.Angle, 0f), true);
            if ((previousPosition - _model.Position).sqrMagnitude < 1e-05f)
            {
                _model.ClearDpadSpeed();
            }
        }

        // PORTED_RVA: 0x46346d4
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.OnUpdate -= OnUpdate;
            _characterController.UpdateSpeed();
        }

        // PORTED_RVA: 0x4634788
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
