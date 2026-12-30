// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.AttackPlayerBehaviour`1
using System;
using Assets.Core.Factory;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour
{
    public abstract class AttackPlayerBehaviour<T> : Behaviour<T> where T : AttackBehaviourDescription
    {
        protected Arguments.Arguments Arguments;
        protected CharacterModel _character;
        protected LocationModel _location;
        protected CharacterModel _playerCharacter;
        protected Player _player;
        protected ITargetSelector _targetSelector;
        private BattleContext _battleContext;

        // PORTED_RVA: 0x7b24be8
        protected bool IsSkip { get; private set; }

        // PORTED_RVA: 0x7b24bf8
        protected AttackPlayerBehaviour(T description)
            : base(description)
        {
            _targetSelector = FactoryManager.Factory.Build<ITargetSelector>(description.Target.Type, description.Target);
        }

        protected abstract bool CheckPlayerDetected(float distance, CharacterModel character);

        // PORTED_RVA: 0x7b24da8
        public override void Update(double dt, Player player, LocationModel location, CharacterModel character, BattleContext battleContext)
        {
            if (IsSkip)
            {
                return;
            }

            _targetSelector.Update(dt, player, location, character);
            CharacterModel target = _targetSelector.Target;
            if (target == null)
            {
                return;
            }

            if (Arguments == null)
            {
                Arguments = new Arguments.Arguments();
                Arguments.AddEntity("source", character);
                Arguments.AddEntity("target", target);
            }

            float distance = Vector3.Distance(target.Position, character.Position);
            var health = target.Stats["health"];
            float attackRange = player.Context.References.WeaponStatAmounts["attack_range"].Generate(player, character.Weapon, character.WeaponStack);

            _character = character;
            _location = location;
            _playerCharacter = target;
            _player = player;
            _battleContext = battleContext;

            float charTargetDist = Vector3.Distance(_character.Position, _playerCharacter.Position);
            if (CheckPlayerDetected(charTargetDist, _character) && health.GetAmount() > 0.0)
            {
                if (_character.States["default"].Activated)
                {
                    float rangeWithOffset = attackRange + 0.3f;
                    if (distance >= rangeWithOffset)
                    {
                        ActualProperty<Bounds> bounds = _playerCharacter.GetProperty<ActualProperty<Bounds>>("bounds");
                        Vector3 delta = _character.Position - _playerCharacter.Position;
                        float mag = delta.magnitude;
                        float t = (float)(((double)mag - rangeWithOffset) / mag);
                        Vector3 point = delta * t + _playerCharacter.Position;
                        if (!bounds.Value.Contains(point))
                        {
                            ILocationAction moveAction = GetMoveAction(player, battleContext);
                            moveAction.OnComplete += ActionOnCompleted;
                            location.Actions.AddAction(moveAction);
                            return;
                        }
                    }

                    MakeAttackAction(_character, _playerCharacter, _player);
                }

                return;
            }

            CharacterStateChangeLocationActionDescription cancelDescr = player.References.LocationActions.Get<CharacterStateChangeLocationActionDescription>("cancel_character_action");
            CharacterStateActivateLocationAction cancelAction = new CharacterStateActivateLocationAction(cancelDescr, battleContext, _character, null);
            location.Actions.AddAction(cancelAction);
        }

        // PORTED_RVA: 0x7b2570c
        private ILocationAction GetMoveAction(Player player, BattleContext battleContext)
        {
            FollowLocationActionDescription descr = player.References.LocationActions.Get<FollowLocationActionDescription>("follow_bounced_target");
            if (!Description.HiDefinition)
            {
                return new AIFollowTargetLocationAction(descr, battleContext, _character, _playerCharacter, Description.SpeedModifier, false);
            }
            return new HDAIFollowTargetLocationAction(descr, battleContext, _character, _playerCharacter, Description.SpeedModifier);
        }

        // PORTED_RVA: 0x7b25848
        private void ActionOnCompleted(ILocationAction action)
        {
            action.OnComplete -= ActionOnCompleted;
            bool followed = (action is FollowAbstractLocationAction follow && follow.Followed) ||
                            (action is HDFollowAbstractLocationAction hdFollow && hdFollow.Followed);
            if (followed)
            {
                MakeAttackAction(_character, _playerCharacter, _player);
            }
        }

        // PORTED_RVA: 0x7b259a4
        protected virtual void PostAttackAction()
        {
        }

        // PORTED_RVA: 0x7b259a8
        protected void MakeAttackAction(CharacterModel from, CharacterModel target, Player player)
        {
            if (target.Stats["health"].GetAmount() <= 0.0)
            {
                return;
            }

            LocationActionDescriptionBase descr = player.References.LocationActions[from.Weapon.AttackAction];
            ILocationAction action = FactoryManager.Factory.Build<ILocationAction>(descr.Type, descr, _battleContext, from, target);
            _location.Actions.AddAction(action);
            PostAttackAction();
        }

        // PORTED_RVA: 0x7b25cfc
        public override void Skip()
        {
            IsSkip = true;
        }

        // PORTED_RVA: 0x7b25d08
        public override void UnSkip()
        {
            IsSkip = false;
        }

        // PORTED_RVA: 0x7b25d10
        public override void Reset()
        {
            IsSkip = false;
        }

        // PORTED_RVA: 0x7b25d18
        protected override void OnDispose(CharacterModel characterModel)
        {
            base.OnDispose(characterModel);
            Arguments = null;
        }
    }
}
