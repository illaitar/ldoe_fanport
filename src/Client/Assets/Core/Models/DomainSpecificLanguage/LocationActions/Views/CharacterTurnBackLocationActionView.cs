// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterTurnBackLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterTurnBackLocationActionView : LocationActionView<CharacterTurnBackLocationAction, CharacterTurnBackLocationActionViewDescription>
    {
        private readonly CharacterController _characterController;

        // PORTED_RVA: 0x45f5430
        public CharacterTurnBackLocationActionView(GameManager manager, BattleController battleController, CharacterTurnBackLocationAction action)
            : base(manager, battleController, action)
        {
            _characterController = battleController.Characters[action.Character];
            Action.OnUpdate += OnUpdate;
        }

        // PORTED_RVA: 0x45f55b8
        private void OnUpdate(double deltaTime)
        {
            Vector3 position = _characterController.Model.Position;
            _characterController.Model.SetDpadSpeed(Action.SpeedProgress);
            _characterController.Model.Move(position + Action.Velocity * (float)deltaTime, Vector3.up * Action.Rotation);
        }

        // PORTED_RVA: 0x45f56c8
        private void UpdateCharacterSpeed()
        {
            _characterController.Model.SetDpadSpeed(Action.SpeedProgress);
            _characterController.UpdateSpeed();
        }

        // PORTED_RVA: 0x45f571c
        protected override void OnActionComplete(ILocationAction action)
        {
            Action.OnUpdate -= OnUpdate;
            if (Action.IsDpadCleared)
            {
                UpdateCharacterSpeed();
            }
        }

        // PORTED_RVA: 0x45f57e8
        protected override void OnDispose()
        {
            Action.OnUpdate -= OnUpdate;
            base.OnDispose();
        }
    }
}
