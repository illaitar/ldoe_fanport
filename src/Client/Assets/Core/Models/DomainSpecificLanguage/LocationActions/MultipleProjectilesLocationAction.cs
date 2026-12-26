// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.MultipleProjectilesLocationAction
using System;
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.States;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using Core.Models.LocationActions;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class MultipleProjectilesLocationAction : LocationObjectAction<MultipleProjectilesLocationActionDescription>
    {
        public readonly Dictionary<ThrowableItem, ValueTuple<Vector3, Vector3>> Projectiles = new Dictionary<ThrowableItem, ValueTuple<Vector3, Vector3>>();
        private readonly IStates _states;
        private double _elapsedTime;
        private bool _defaultStateActivated;

        // PORTED_RVA: 0x45758d8
        public event Action<ThrowableItem> ProjectileDestroyed;

        public CharacterModel CharacterModel
        {
            // PORTED_RVA: 0x4575a38
            get;
        }

        // PORTED_RVA: 0x4575a40
        public MultipleProjectilesLocationAction(MultipleProjectilesLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _states = owner.GetProperty<IStates>("states");
            CharacterModel = (CharacterModel)owner;
        }

        // PORTED_RVA: 0x4575c0c
        protected override void OnInit()
        {
            _defaultStateActivated = true;
            DeactivateDefaultState();
            LookAtTarget();
            GenerateProjectiles();
            Attach();
        }

        // PORTED_RVA: 0x4576624
        private void Attach()
        {
            foreach (ThrowableItem projectile in Projectiles.Keys)
            {
                projectile.OnEnterCollision += OnProjectileContacted;
                projectile.OnImpacted += OnProjectileImpacted;
            }
        }

        // PORTED_RVA: 0x4576830
        private void Detach()
        {
            foreach (ThrowableItem projectile in Projectiles.Keys)
            {
                projectile.OnEnterCollision -= OnProjectileContacted;
                projectile.OnImpacted -= OnProjectileImpacted;
            }
        }

        // PORTED_RVA: 0x4576a3c
        private void ActivateDefaultState()
        {
            if (Description.NeedControlDefaultState && !_defaultStateActivated)
            {
                _defaultStateActivated = true;
                _states.Activate("default");
                _states.Deactivate("busy");
            }
        }

        // PORTED_RVA: 0x4575c3c
        private void DeactivateDefaultState()
        {
            if (Description.NeedControlDefaultState && _defaultStateActivated)
            {
                _defaultStateActivated = false;
                _states.Deactivate("default");
                _states.Activate("busy");
            }
        }

        // PORTED_RVA: 0x4576bc0
        private void OnProjectileContacted(ThrowableItem projectile, int layer)
        {
            if (!Description.ContactExplosion)
            {
                return;
            }

            if (!Projectiles.ContainsKey(projectile))
            {
                return;
            }

            if (!Description.DestroyAfterContactProjectileLayers.Contains(LayerMask.LayerToName(layer)))
            {
                return;
            }

            DestroyProjectile(projectile);
        }

        // PORTED_RVA: 0x4576ddc
        private void OnProjectileImpacted(ThrowableItem projectile)
        {
            DestroyProjectile(projectile);
        }

        // PORTED_RVA: 0x4576ca4
        private void DestroyProjectile(ThrowableItem projectile)
        {
            Projectiles.Remove(projectile);
            projectile.OnEnterCollision -= OnProjectileContacted;
            projectile.OnImpacted -= OnProjectileImpacted;
            ProjectileDestroyed?.Invoke(projectile);
        }

        // PORTED_RVA: 0x4576de0
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            CallOnUpdate(deltaTime);
            if (Description.ActivateDefaultStateByTime && _elapsedTime >= Description.ActivateDefaultStateTime)
            {
                ActivateDefaultState();
            }

            if (_elapsedTime >= Description.LifeTime)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4575dbc
        private void LookAtTarget()
        {
            Vector3 targetPosition = _target.GetProperty<Vector3Property>("position").Value;
            Vector3 direction = (targetPosition - CharacterModel.Position).normalized;
            CharacterModel.SetRotation(direction.RotationVector());
        }

        // PORTED_RVA: 0x4575fc0
        private void GenerateProjectiles()
        {
            float segmentAngle = (float)Description.SegmentAngle.Generate(_context.Player, _context.StandardArguments);
            int count = (int)Description.ProjectilesCount.Generate(_context.Player, _context.StandardArguments);
            float startDistance = (float)Description.StartDistanceFromOwner.Generate(_context.Player, _context.StandardArguments);
            float startHeight = (float)Description.StartHeightFromOwner.Generate(_context.Player, _context.StandardArguments);
            float projectileSpeed = (float)Description.ProjectileSpeed.Generate(_context.Player, _context.StandardArguments);

            Vector3 ownerForward = Quaternion.AngleAxis(CharacterModel.Rotation.y, Vector3.up) * Vector3.forward;
            LocationObjectDescription objectDescription = _context.References.LocationObjectDescriptions[Description.LocationObjectId];
            float halfSegment = segmentAngle * 0.5f;

            for (int i = 0; i < count; i++)
            {
                ThrowableItem item = new ThrowableItem(Description.LocationObjectId, _context.Player.Context, CharacterModel, objectDescription);
                float angle = count != 1
                    ? Mathf.Clamp01((float)i / (count - 1)) * (halfSegment + halfSegment) - halfSegment
                    : 0f;
                Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * ownerForward;
                Vector3 startPos = CharacterModel.Position + direction * startDistance + new Vector3(0f, startHeight, 0f);
                Vector3 velocity = direction * projectileSpeed;
                Projectiles.Add(item, new ValueTuple<Vector3, Vector3>(startPos, velocity));
            }
        }

        // PORTED_RVA: 0x4576ecc
        protected override void Completed()
        {
            Detach();
            base.Completed();
        }

        // PORTED_RVA: 0x4576f1c
        protected override void Disposed()
        {
            Detach();
            ActivateDefaultState();
        }
    }
}
