// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.CharacterRollLocationActionView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views
{
    public class CharacterRollLocationActionView : LocationActionView<CharacterRollLocationAction, CharacterRollLocationActionViewDescription>
    {
        private CharacterController _character;
        private CharacterRollLocationAction _characterRollLocationAction;
        private bool _requiredDpadDirection;

        // PORTED_RVA: 0x45f4f10
        public CharacterRollLocationActionView(GameManager manager, BattleController battleController, CharacterRollLocationAction action)
            : base(manager, battleController, action)
        {
            _characterRollLocationAction = action;
            _characterRollLocationAction.OnUpdate += Update;
            _character = battleController.Characters[action.Character];
            _character.CharacterContainer.AnimatorController.Roll();
        }

        // PORTED_RVA: 0x45f50d4
        private void Update(double deltaTime)
        {
            _character.CharacterContainer.SetCharacterMoveActive(true);
            _character.CharacterContainer.Move(_characterRollLocationAction.Shift * (float)deltaTime);
            _character.Model.SetPosition(_character.CharacterContainer.Transfrom.position, false, false, true);
            _character.Model.SetRotation(new Vector3(0f, _characterRollLocationAction.CurrentRotation, 0f));
            _character.Model.SetDpadSpeed(1f);
            _character.UpdateSpeed();
        }

        // PORTED_RVA: 0x45f51e8
        protected override void OnActionComplete(ILocationAction action)
        {
            _character.UpdateSpeed();
            _characterRollLocationAction.OnUpdate -= Update;
        }

        // PORTED_RVA: 0x45f529c
        protected override void OnDispose()
        {
            _characterRollLocationAction.OnUpdate -= Update;
        }
    }
}
