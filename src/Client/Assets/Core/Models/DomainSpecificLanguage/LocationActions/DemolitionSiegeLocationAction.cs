// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DemolitionSiegeLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Extensions;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.State;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Core.Models.LocationActions.ObjectAttack;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DemolitionSiegeLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        private readonly BuildingAoeInteractor _buildingAoeInteractor;
        private readonly global::Assets.Core.Models.Arguments.Arguments _arguments;
        private readonly RadiusWeaponAttackLocationActionDescription _explosionDescription;
        private readonly AvatarViewDescription _avatarViewDescription;
        private readonly IState _cancelState;
        private float _attackDamageTime;
        private float _attackEndingTime;
        private double _elapsedTime;
        private bool _exploded;

        // PORTED_RVA: 0x454c7a8
        public event Action Attack;

        // PORTED_RVA: 0x454c8e0
        public event Action OnExplode;

        public IBuilding Building
        {
            // PORTED_RVA: 0x454ca18
            get;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x454ca20
            get;
        }

        public WeaponDescription Weapon
        {
            // PORTED_RVA: 0x454ca28
            get;
        }

        public Vector3 AttackStartPosition
        {
            // PORTED_RVA: 0x454ca30
            get;
            // PORTED_RVA: 0x454ca3c
            private set;
        }

        public float AttackDamageTime
        {
            // PORTED_RVA: 0x454ca48
            get => _attackDamageTime;
        }

        public float Radius
        {
            // PORTED_RVA: 0x454ca50
            get => _explosionDescription?.Radius ?? 0f;
        }

        // PORTED_RVA: 0x454ca68
        public DemolitionSiegeLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Building = (IBuilding)target;
            Character = (CharacterModel)owner;
            Weapon = Character.Weapon;
            _buildingAoeInteractor = new BuildingAoeInteractor(context);
            Context.References.LocationActions.TryGetValue(Weapon.AttackAction, out LocationActionDescriptionBase actionDescription);
            _explosionDescription = actionDescription as RadiusWeaponAttackLocationActionDescription;
            _avatarViewDescription = context.References.AvatarsView[Character.AvatarDescription.Id];
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
            _arguments.AddEntity("player", Context.Player);
            _arguments.AddEntity("location", Context.LocationModel);
            _cancelState = Character.States["cancel_action"];
        }

        // PORTED_RVA: 0x454ceb8
        protected override void OnInit()
        {
            double speedModifier = Character.Stats["attack_speed_modifier"].GetAmount();
            _attackDamageTime = Weapon.AttackDamageTime / (float)speedModifier;
            _attackEndingTime = Weapon.AttackEndingTime / (float)speedModifier;
            Character.States.Deactivate("default");
            Character.States.Deactivate("player_stealth");
            LookAtTarget();
            InitAttackStartPosition();
            _cancelState.Changed += OnCancelChanged;
        }

        // PORTED_RVA: 0x454d6d0
        protected override void OnStart()
        {
            CallAttack();
        }

        // PORTED_RVA: 0x454d708
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (!_exploded)
            {
                if (_elapsedTime < _attackDamageTime)
                {
                    CallOnUpdate(deltaTime);
                    return;
                }

                Explode();
                _exploded = true;
            }

            if (_elapsedTime >= _attackDamageTime + _attackEndingTime)
            {
                Complete();
            }

            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x454d7cc
        private void Explode()
        {
            CallOnExplode();
            if (_explosionDescription == null)
            {
                return;
            }

            Vector3 position = Character.Position;
            int damage = (int)Math.Round(StatsCalculatorHelper.GetWeaponDamage(Context.Player, Weapon, Character.WeaponStack as WeaponInventoryStack, _arguments));
            float sqrRadius = _explosionDescription.Radius * _explosionDescription.Radius;
            if (_explosionDescription.DamageBuildings)
            {
                _buildingAoeInteractor.Interact(Character, position, sqrRadius, _avatarViewDescription.WallDamage);
            }

            IEnumerable<CharacterModel> characters = _explosionDescription.AllCharacter
                ? AttackHelper.GetAllCharacters(Context.LocationModel)
                : new CharacterModel[] { Context.Player.Character };

            foreach (CharacterModel target in characters)
            {
                if (target != Character && !target.IsDead && (target.Position - position).sqrMagnitude <= sqrRadius)
                {
                    target.Hit(damage, AttackStartPosition, Character.ElementalAttack, Weapon, 0, Character, HitSource.Enemy);
                }
            }

            if (Weapon.WeaponFatigueReward is SelfHitReward selfHitReward)
            {
                damage = (int)Math.Round((float)selfHitReward.Amount.Generate(Character, _arguments));
            }

            Character.Hit(damage, AttackStartPosition, Character.ElementalAttack, Weapon, 0, Character, HitSource.Occasionally);
        }

        // PORTED_RVA: 0x454d230
        private void LookAtTarget()
        {
            Vector3 targetPosition = Building.GetProperty<IPrimitiveProperty<Vector3>>("position").Value;
            Vector3 direction = (targetPosition - Character.Position).normalized;
            Character.SetRotation(direction.RotationVector());
        }

        // PORTED_RVA: 0x454d498
        private void InitAttackStartPosition()
        {
            Vector3 shift = _explosionDescription == null
                ? Vector3.zero
                : new Vector3((float)_explosionDescription.ShiftX.Generate(Character, _arguments), 0f, (float)_explosionDescription.ShiftZ.Generate(Character, _arguments));
            AttackStartPosition = Character.Position + Quaternion.Euler(Character.Rotation) * shift;
        }

        // PORTED_RVA: 0x454d6ec
        private void CallAttack()
        {
            Attack?.Invoke();
        }

        // PORTED_RVA: 0x454df6c
        private void CallOnExplode()
        {
            OnExplode?.Invoke();
        }

        // PORTED_RVA: 0x454df88
        private void OnCancelChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x454dfd0
        protected override void Completed()
        {
            if (Building.IsBroken)
            {
                Character.FinishCurrentAttack();
            }
            Character.States.Activate("default");
        }

        // PORTED_RVA: 0x454e124
        protected override void Disposed()
        {
            _cancelState.Changed -= OnCancelChanged;
            _arguments.Clear();
        }
    }
}
