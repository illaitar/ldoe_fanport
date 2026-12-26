// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DamageAreaStaticLocationAction
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Property;
using Assets.Core.Models.ThrowableItems;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class DamageAreaStaticLocationAction : TickLocationAction<DamageAreaStaticLocationActionDescription>
    {
        private readonly CharacterModel _owner;
        private readonly Vector3 _projectedOntoSurfacePosition;
        private readonly IElementalAttackDescription _elementalAttackDescription;
        private readonly int _maxTargets;
        private double _fallingOntoSurfaceSpeed;

        // PORTED_RVA: 0x4546050
        public event Action OnDamage = delegate { };

        public Vector3 Position
        {
            // PORTED_RVA: 0x4546188
            get;
            // PORTED_RVA: 0x4546194
            private set;
        }

        public TimeSpan FallingDuration
        {
            // PORTED_RVA: 0x45461a0
            get;
        }

        // PORTED_RVA: 0x45461a8
        public DamageAreaStaticLocationAction(DamageAreaStaticLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = (CharacterModel)owner;
            _elementalAttackDescription = _context.References.ElementalDamageRules.GetAttack(description.ElementalAttackId);
            _maxTargets = (int)description.MaxTargets.Generate(_context.Player);
            (Vector3 position, Vector3 projectedPosition) = GetAreaFallingTrajectory();
            Position = position;
            _projectedOntoSurfacePosition = projectedPosition;
            FallingDuration = TimeSpan.FromSeconds(Math.Sqrt(Vector3.Distance(position, projectedPosition) * 2f / 9.81));
        }

        // PORTED_RVA: 0x4546508
        private (Vector3, Vector3) GetAreaFallingTrajectory()
        {
            Vector3 position;
            if (Description.UsePointOfInterest)
            {
                global::Assets.Core.Models.Arguments.Arguments args = global::Assets.Core.Models.Arguments.Arguments.GetFromPool();
                args.AddObject("target", Target);
                position = Description.Point.Generate(_context.Player, _context.LocationModel, _owner, args);
                args.Release();
            }
            else
            {
                ILocationObject source = Description.GetPositionOnOwner ? Owner : Target;
                Vector3 sourcePos = source.GetProperty<Vector3Property>("position").Value;
                Vector3 sourceRot = source.GetProperty<Vector3Property>("rotation").Value;
                position = sourcePos + Quaternion.Euler(sourceRot) * Vector3.forward * Description.ShotLength;
            }
            return (position, ProjectOntoNearestSurface(position));
        }

        // PORTED_RVA: 0x4546950
        private Vector3 ProjectOntoNearestSurface(Vector3 position)
        {
            int mask = LayerMask.GetMask(Description.ObstacleMask);
            if (Physics.Raycast(position, Vector3.down, out RaycastHit hitInfo, 20f, mask))
            {
                return hitInfo.point;
            }
            return position;
        }

        // PORTED_RVA: 0x4546a8c
        public override void Update(double deltaTime)
        {
            UpdatePosition(deltaTime);
            base.Update(deltaTime);
        }

        // PORTED_RVA: 0x4546af0
        private void UpdatePosition(double deltaTime)
        {
            _fallingOntoSurfaceSpeed += deltaTime * 9.81f;
            Vector3 delta = _projectedOntoSurfacePosition - Position;
            float sqrDist = delta.sqrMagnitude;
            if (sqrDist == 0f)
            {
                Position = _projectedOntoSurfacePosition;
                return;
            }

            float step = (float)(_fallingOntoSurfaceSpeed * deltaTime);
            if (step >= 0f && step * step < sqrDist)
            {
                Position += delta.normalized * step;
                return;
            }

            Position = _projectedOntoSurfacePosition;
        }

        // PORTED_RVA: 0x4546c0c
        protected override void Tick()
        {
            int damageAmount = (int)Description.Damage.Generate(_context.Player);
            IEnumerable<CharacterModel> characters = Description.DamageAvatarsFilter
                .GetFilteredOutCharacters(AttackHelper.GetAllCharacters(_context.LocationModel))
                .Where(CheckDistance);
            if (_maxTargets > 0)
            {
                characters = characters.Where(c => !c.IsDead).Take(_maxTargets);
            }

            using (characters.ToListFromPool(out List<CharacterModel> targets))
            {
                foreach (CharacterModel character in targets)
                {
                    Damage(character, damageAmount);
                }
            }

            int healAmount = (int)Description.Heal.Generate(_context.Player);
            foreach (CharacterModel character in Description.HealAvatarsFilter
                .GetFilteredOutCharacters(AttackHelper.GetAllCharacters(_context.LocationModel))
                .Where(CheckDistance))
            {
                Heal(character, healAmount);
            }
        }

        // PORTED_RVA: 0x4547864
        protected override bool CheckComplete()
        {
            return _elapsedTime > Description.Time;
        }

        // PORTED_RVA: 0x45474d8
        protected void Damage(CharacterModel character, int damageAmount)
        {
            Description.DamageReward.Award(character, _context.StandardArguments);
            HitSource hitSource = _owner == _context.Player.Character ? HitSource.Player : HitSource.None;
            character.Hit(damageAmount, character.Position, _elementalAttackDescription, null, 0, _owner, hitSource);
            OnDamage?.Invoke();
            if (_owner != null && _context.Player.Character != null && _owner.UId == _context.Player.Character.UId && Target is ThrowableItem)
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("throwing_weapon", damageAmount, string.Empty);
            }
        }

        // PORTED_RVA: 0x4547720
        private void Heal(CharacterModel character, int healAmount)
        {
            if (healAmount <= 0 || _owner.IsDead || character.IsDead)
            {
                return;
            }

            Description.HealReward.Award(character, _context.StandardArguments);
            character.Heal(healAmount);
        }

        // PORTED_RVA: 0x45478bc
        protected bool CheckDistance(CharacterModel character)
        {
            return (Position - character.Position).sqrMagnitude <= Description.Distance;
        }
    }
}
