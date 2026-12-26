// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.BunkerTerminalLocationAction
using System;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class BunkerTerminalLocationAction : LocationActionBase<BunkerTerminalLocationActionDescription>
    {
        private BattleContext _battleContext;
        private ILocationObject _target;
        private float _elapsedTime;
        private CharacterModel _character;
        private IState _cancelled;
        private IState _stealthState;
        private CharacterModel _ownerCharacter;

        // PORTED_RVA: 0x452dc8c
        // PORTED_RVA: 0x452dd24
        public event Action OnUnlockStarted;

        // PORTED_RVA: 0x452ddc0
        // PORTED_RVA: 0x452de5c
        public event Action OnSuccessUnlock;

        // PORTED_RVA: 0x452defc
        public CharacterModel CharacterModel => _character;

        // PORTED_RVA: 0x452df04
        public BunkerTerminalLocationAction(
            BunkerTerminalLocationActionDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _battleContext = context;
            _target = target;
            _character = (CharacterModel)owner;
            _ownerCharacter = (CharacterModel)owner;
            _stealthState = _character.States["player_stealth"];
            _stealthState.Changed += OnStealthStateChanged;
            _character.OnHit += OnCharacterHit;
            _cancelled = _character.States["cancel_action"];
            _cancelled.Changed += OnCancelled;
        }

        // PORTED_RVA: 0x452e184
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourceposition, WeaponDescription weapondescription, int hitstate, string avatarid)
        {
            Complete();
        }

        // PORTED_RVA: 0x452e1cc
        protected Vector3 GetTargetPosition(ILocationObject currentTarget)
        {
            if (currentTarget == null)
            {
                return _character.Position;
            }
            return currentTarget.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
        }

        // PORTED_RVA: 0x452e310
        protected override void OnInit()
        {
            _character.States.Activate("busy");
            _character.States.Deactivate("default");
            _character.States.Deactivate("player_stealth");
            _character.ClearDpadSpeed();
            _character.States.Activate("unlock_bunker_object");
            Vector3 direction = (GetTargetPosition(_target) - _character.Position).normalized;
            _character.SetRotation(direction.RotationVector());
            _elapsedTime = 0f;
        }

        // PORTED_RVA: 0x452e77c
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x452e780
        private void OnStealthStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x452e7c8
        private void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x452e810
        public override void Update(double deltaTime)
        {
            if (_elapsedTime == 0f)
            {
                OnUnlockStarted?.Invoke();
            }

            CallOnUpdate(deltaTime);
            _elapsedTime += (float)deltaTime;
            _ownerCharacter.ClearDpadSpeed();
            if (_elapsedTime >= Description.Duration)
            {
                string triggerId = _target.GetProperty<IPrimitiveProperty<string>>("trigger_id").Value;
                _battleContext.LocationModel.SetTrigger(triggerId, true);
                if (_battleContext.References.Actions.ContainsKey(triggerId))
                {
                    IActionDescription action = _battleContext.References.Actions[triggerId];
                    if (!action.Requirement.Check(_battleContext.Player))
                    {
                        return;
                    }
                    action.Make(_battleContext.Player);
                }
                CallSuccessUnlock();
                Complete();
            }
        }

        // PORTED_RVA: 0x452ebe0
        private void CallSuccessUnlock()
        {
            OnSuccessUnlock?.Invoke();
        }

        // PORTED_RVA: 0x452ebfc
        protected override void Disposed()
        {
            _stealthState.Changed -= OnStealthStateChanged;
            _character.OnHit -= OnCharacterHit;
            _cancelled.Changed -= OnCancelled;
            _character.States.Deactivate("busy");
            _character.States.Activate("default");
            _character.States.Deactivate("unlock_bunker_object");
        }
    }
}
