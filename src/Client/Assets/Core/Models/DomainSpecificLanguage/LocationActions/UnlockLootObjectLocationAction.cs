// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.UnlockLootObjectLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.State;
using Assets.Core.Models.Unlock;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class UnlockLootObjectLocationAction : LocationActionBase<SimpleLocationActionDescription>
    {
        protected readonly CharacterModel _character;
        protected readonly ILocationObject _target;
        protected readonly BattleContext _context;
        protected readonly UnlockModel _unlockModel;
        protected double _elapsedTime;
        protected double _unlockDuration;
        private readonly Player _player;
        private readonly IState _cancelled;
        private readonly Arguments.Arguments _arguments;
        private IState _stealthState;
        private IResource _health;
        private SimpleLockDescription _currentLockDescription;

        public UnlockModel UnlockModel
        {
            // PORTED_RVA: 0x45bd7c0
            get => _unlockModel;
        }

        public CharacterModel Character
        {
            // PORTED_RVA: 0x45bd7c8
            get => _character;
        }

        public ILocationObject Target
        {
            // PORTED_RVA: 0x45bd7d0
            get => _target;
        }

        // PORTED_RVA: 0x45bd7d8
        public UnlockLootObjectLocationAction(SimpleLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _player = _context.Player;
            _character = (CharacterModel)owner;
            _target = target;
            _unlockModel = _target.GetProperty<UnlockModel>("unlock");
            _currentLockDescription = (SimpleLockDescription)_unlockModel.GetCurrentLockModel().Description;
            _cancelled = _character.States["cancel_action"];
            _arguments = new Arguments.Arguments();
            _arguments.AddEntity("loot", (IEntity)_target);
            _arguments.AddEntity("player", _player);
            _arguments.AddEntity("location", _context.LocationModel);
            _health = _character.Stats["health"];
        }

        // PORTED_RVA: 0x45bdd2c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45bdd30
        protected override void OnStart()
        {
            if (!_currentLockDescription.UnlockRequirement.Check(_context.LocationModel, _arguments))
            {
                Complete();
                return;
            }
            if (!_currentLockDescription.UnlockPrice.Pay(_context.LocationModel, _arguments).Success)
            {
                Complete();
                return;
            }
            Vector3 direction = _target.GetProperty<IPrimitiveProperty<Vector3>>("position").Value - _character.Position;
            _character.SetRotation(direction.normalized.RotationVector());
            _character.States.Deactivate("default");
            _character.States.Activate("soft_lock");
            _character.States.Deactivate("player_stealth");
            _stealthState = _character.States["player_stealth"];
            _stealthState.Changed += OnStealthStateChanged;
            _unlockDuration = _currentLockDescription.UnlockDuration.Generate(_player);
            _cancelled.Changed += OnCancelled;
            _character.OnHit += OnCharacterHit;
            _health.AmountChanged += OnHealthChanged;
        }

        // PORTED_RVA: 0x45be664
        private void OnHealthChanged(IResource resource, double oldvalue, double newvalue)
        {
            if (newvalue < oldvalue)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x45be6d4
        protected virtual void OnCancelled(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45be71c
        private void OnStealthStateChanged(IState state)
        {
            Complete();
        }

        // PORTED_RVA: 0x45be764
        private void OnCharacterHit(CharacterModel character, int damage, Vector3 sourceposition, WeaponDescription weapondescription, int hitstate, string avatarid)
        {
            Complete();
        }

        // PORTED_RVA: 0x45be7ac
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            _character.ClearDpadSpeed();
            if (_elapsedTime >= _unlockDuration)
            {
                if (_unlockModel.IsUnlocked)
                {
                    _unlockModel.Lock();
                }
                else
                {
                    _unlockModel.Unlock(_context.LocationModel, _arguments);
                }
                Complete();
            }
            CallOnUpdate(deltaTime);
        }

        // PORTED_RVA: 0x45be898
        protected override void Completed()
        {
            _character.States.Activate("default");
            _character.States.Deactivate("soft_lock");
            base.Completed();
        }

        // PORTED_RVA: 0x45be810
        protected override void Disposed()
        {
            if (_stealthState != null)
            {
                _stealthState.Changed -= OnStealthStateChanged;
            }
            _health.AmountChanged -= OnHealthChanged;
            _cancelled.Changed -= OnCancelled;
            _character.OnHit -= OnCharacterHit;
        }
    }
}
