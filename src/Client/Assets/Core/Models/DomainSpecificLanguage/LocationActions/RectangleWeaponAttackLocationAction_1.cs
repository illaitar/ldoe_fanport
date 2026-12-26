// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.RectangleWeaponAttackLocationAction`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class RectangleWeaponAttackLocationAction<TDescription> : AoeWeaponAttackLocationAction<TDescription>
        where TDescription : RectangleWeaponAttackLocationActionDescription
    {
        protected readonly HashSet<CharacterModel> _damagedCharacters;
        private readonly HashSet<CharacterModel> _charactersInDamageBounds;
        protected Vector3 _direction;
        protected Bounds _bounds;
        protected double _currentSpeed;
        protected bool _isReadyToComplete;
        private bool _isAttackStarted;

        // PORTED_RVA: 0x7a3dc04
        // PORTED_RVA: 0x7a3dca0
        public event Action OnStartAttack;

        // PORTED_RVA: 0x7a3dd3c
        protected RectangleWeaponAttackLocationAction(
            TDescription description,
            BattleContext context,
            ILocationObject owner,
            ILocationObject target)
            : base(description, context, owner, target)
        {
            _damagedCharacters = new HashSet<CharacterModel>();
            _charactersInDamageBounds = new HashSet<CharacterModel>();
        }

        // PORTED_RVA: 0x7a3de24
        protected override void OnInit()
        {
            _direction = GetAttackDirection();
            _bounds = GetAttackBounds();
            Character.SetRotation(_direction.normalized.RotationVector(), true);
            FillCharactersInsideBounds();
            base.OnInit();
            LookAtTarget();
            FollowRotation();
        }

        // PORTED_RVA: 0x7a3dfa0
        protected override void FollowRotation()
        {
            _isFollowTargetRotation = _weaponDescription.LookAtTarget;
        }

        // PORTED_RVA: 0x7a3dfbc
        public override void Update(double deltaTime)
        {
            if (_isReadyToComplete)
            {
                ProcessComplete();
                return;
            }

            UpdateElapsedTime(deltaTime);
            ProcessAttack(deltaTime);
            OnAttackUpdate();
        }

        // PORTED_RVA: 0x7a3e01c
        private void ProcessAttack(double deltaTime)
        {
            if (!ReadyToAttack())
            {
                return;
            }

            StartAttack();
            UpdatePositionAndComplete(deltaTime);
            ProcessHit();
        }

        // PORTED_RVA: 0x7a3e0ac
        protected void UpdatePositionAndComplete(double deltaTime)
        {
            UpdateSpeed(deltaTime);
            Vector3 nextFramePosition = GetNextFramePosition(deltaTime);
            _isReadyToComplete = GetReadyToComplete(nextFramePosition);
            if (_isReadyToComplete)
            {
                nextFramePosition = ClampPosition(nextFramePosition);
            }

            Character.SetPosition(nextFramePosition, true, false, true);
        }

        // PORTED_RVA: 0x7a3e16c
        private Vector3 ClampPosition(Vector3 position)
        {
            return _bounds.Contains(position) ? position : _bounds.ClosestPoint(position);
        }

        // PORTED_RVA: 0x7a3e1ec
        private void ProcessHit()
        {
            HitBehaviour(Character.Position, Weapon, HitState, false);
            CallHit(false, false);
        }

        // PORTED_RVA: 0x7a3e260
        private void UpdateElapsedTime(double deltaTime)
        {
            _elapsedTime += deltaTime;
        }

        // PORTED_RVA: 0x7a3e270
        private bool ReadyToAttack()
        {
            return _elapsedTime >= _weaponDescription.AttackDamageTime;
        }

        // PORTED_RVA: 0x7a3e2ac
        private void StartAttack()
        {
            if (!_isAttackStarted)
            {
                _isAttackStarted = true;
                OnStartAttack?.Invoke();
            }
        }

        // PORTED_RVA: 0x7a3e2d8
        private void FillCharactersInsideBounds()
        {
            _charactersInDamageBounds.Clear();
            _charactersInDamageBounds.Add(_player.Character);
            _charactersInDamageBounds.UnionWith(_location.Characters.Where(c => c.Bounds.Intersects(_bounds)));
        }

        // PORTED_RVA: 0x7a3e3f8
        protected override IEnumerable<CharacterModel> FindEnemies(Vector3 sourcePosition, WeaponDescription weaponDescription, int hitState)
        {
            if (Description.Avatars.Count > 0)
            {
                foreach (CharacterModel enemy in _charactersInDamageBounds)
                {
                    if (CheckEnemyTargetToAttack(enemy))
                    {
                        yield return enemy;
                        _damagedCharacters.Add(enemy);
                    }
                }
            }
        }

        // PORTED_RVA: 0x7a3e474
        private Bounds GetAttackBounds()
        {
            if (Description.UseLocationBounds)
            {
                return new Bounds(Vector3.zero, new Vector3(_location.Description.XRange, 0f, _location.Description.ZRange));
            }

            return Description.Bounds;
        }

        protected abstract bool CheckEnemyTargetToAttack(CharacterModel target);

        protected abstract Vector3 GetAttackDirection();

        protected abstract bool GetReadyToComplete(Vector3 position);

        protected abstract Vector3 GetNextFramePosition(double deltaTime);

        protected abstract void ProcessComplete();

        // PORTED_RVA: 0x7a3e528
        protected virtual void UpdateSpeed(double deltaTime)
        {
        }

        // PORTED_RVA: 0x7a3e52c
        protected virtual void OnAttackUpdate()
        {
        }
    }
}
