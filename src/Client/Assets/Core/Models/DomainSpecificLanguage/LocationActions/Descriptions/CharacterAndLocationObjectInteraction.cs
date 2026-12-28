// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions.CharacterAndLocationObjectInteraction
using System;
using Assets.Core.Any;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions
{
    public class CharacterAndLocationObjectInteraction : BaseCoreController
    {
        private readonly bool _activateLockState;
        private readonly IState _cancelState;
        private readonly IState _stealthState;

        // PORTED_RVA: 0x45d7f48
        // PORTED_RVA: 0x45d7fe4
        public event Action Cancelled = () => { };

        public bool IsCancelled
        {
            // PORTED_RVA: 0x45d8080
            get;
            // PORTED_RVA: 0x45d8088
            private set;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45d8090
            get;
        }

        public ILocationObject TargetLocationObject
        {
            // PORTED_RVA: 0x45d8098
            get;
        }

        // PORTED_RVA: 0x45d80a0
        public CharacterAndLocationObjectInteraction(CharacterModel character, ILocationObject targetLocationObject, bool activateLockState = false)
        {
            Character = character;
            TargetLocationObject = targetLocationObject;
            _activateLockState = activateLockState;
            _cancelState = character.States["cancel_action"];
            _stealthState = character.States["player_stealth"];
        }

        // PORTED_RVA: 0x45d8310
        protected override void OnActivate()
        {
            IsCancelled = false;
            Character.OnHit += OnCharacterHit;
            _cancelState.Changed += OnCancelTriggerChanged;
            _stealthState.Changed += OnStealthStateChanged;
        }

        // PORTED_RVA: 0x45d8540
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState, string avatarId)
        {
            CallCancelled();
        }

        // PORTED_RVA: 0x45d8590
        private void OnCancelTriggerChanged(IState state)
        {
            CallCancelled();
        }

        // PORTED_RVA: 0x45d85b8
        private void OnStealthStateChanged(IState state)
        {
            if (state.Activated)
            {
                CallCancelled();
            }
        }

        // PORTED_RVA: 0x45d8568
        private void CallCancelled()
        {
            IsCancelled = true;
            Cancelled();
        }

        // PORTED_RVA: 0x45d868c
        public void StartInteraction()
        {
            Vector3 targetPos = TargetLocationObject.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 rotation = (targetPos - Character.Position).normalized.RotationVector();
            Character.SetRotation(rotation);
            if (_activateLockState)
            {
                Character.States.Activate("soft_lock");
                Character.States.Deactivate("default");
            }
            Character.States.Deactivate("player_stealth");
        }

        // PORTED_RVA: 0x45d8aa8
        public void StopInteraction()
        {
            if (_activateLockState)
            {
                Character.States.Activate("default");
                Character.States.Deactivate("soft_lock");
            }
        }

        // PORTED_RVA: 0x45d8c18
        protected override void OnDeactivate()
        {
            Character.OnHit -= OnCharacterHit;
            _cancelState.Changed -= OnCancelTriggerChanged;
            _stealthState.Changed -= OnStealthStateChanged;
        }
    }
}
