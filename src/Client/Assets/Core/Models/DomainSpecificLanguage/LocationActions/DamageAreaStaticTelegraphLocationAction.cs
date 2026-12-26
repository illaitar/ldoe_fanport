// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.DamageAreaStaticTelegraphLocationAction
using System;
using System.Linq;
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
    public class DamageAreaStaticTelegraphLocationAction : TickLocationAction<DamageAreaStaticTelegraphLocationActionDescription>
    {
        private readonly CharacterModel _owner;
        private readonly IElementalAttackDescription _elementalAttackDescription;

        // PORTED_RVA: 0x4548a18
        public event Action OnDamage = delegate { };

        // PORTED_RVA: 0x4548b50
        public event Action OnDamageAreaStarted = delegate { };

        public Vector3 Position
        {
            // PORTED_RVA: 0x4548c88
            get;
        }

        public bool IsDamageAreaStarted
        {
            // PORTED_RVA: 0x4548c94
            get;
            // PORTED_RVA: 0x4548c9c
            private set;
        }

        // PORTED_RVA: 0x4548ca4
        public DamageAreaStaticTelegraphLocationAction(DamageAreaStaticTelegraphLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _owner = (CharacterModel)owner;
            _elementalAttackDescription = _context.References.ElementalDamageRules.GetAttack(description.ElementalAttackId);
            Position = GetAreaPosition();
        }

        // PORTED_RVA: 0x4549308
        public override void Update(double deltaTime)
        {
            base.Update(deltaTime);
            if (CurrentStatus != LocationActionStatus.Complete)
            {
                TryStartDamageArea();
            }
        }

        // PORTED_RVA: 0x4548f14
        private Vector3 GetAreaPosition()
        {
            if (Description.UsePointOfInterest)
            {
                global::Assets.Core.Models.Arguments.Arguments args = global::Assets.Core.Models.Arguments.Arguments.GetFromPool();
                args.AddObject("target", Target);
                Vector3 result = Description.Point.Generate(_context.Player, _context.LocationModel, _owner, args);
                args.Release();
                return result;
            }

            ILocationObject source = Description.GetPositionOnOwner ? Owner : Target;
            Vector3 sourcePos = source.GetProperty<Vector3Property>("position").Value;
            Vector3 sourceRot = source.GetProperty<Vector3Property>("rotation").Value;
            return sourcePos + Quaternion.Euler(sourceRot) * Vector3.forward * Description.ShotLength;
        }

        // PORTED_RVA: 0x4549418
        protected override void Tick()
        {
            TryStartDamageArea();
            if (!IsDamageAreaStarted)
            {
                return;
            }

            int damageAmount = (int)Description.Damage.Generate(_context.Player);
            foreach (CharacterModel character in Description.DamageAvatarsFilter
                .GetFilteredOutCharacters(AttackHelper.GetAllCharacters(_context.LocationModel))
                .Where(CheckDistance))
            {
                Damage(character, damageAmount);
            }

            int healAmount = (int)Description.Heal.Generate(_context.Player);
            foreach (CharacterModel character in Description.HealAvatarsFilter
                .GetFilteredOutCharacters(AttackHelper.GetAllCharacters(_context.LocationModel))
                .Where(CheckDistance))
            {
                Heal(character, healAmount);
            }
        }

        // PORTED_RVA: 0x4549f88
        protected override bool CheckComplete()
        {
            return _elapsedTime > Description.Time;
        }

        // PORTED_RVA: 0x4549390
        private void TryStartDamageArea()
        {
            if (!IsDamageAreaStarted && _elapsedTime >= Description.TelegraphDuration)
            {
                IsDamageAreaStarted = true;
                OnDamageAreaStarted.Invoke();
            }
        }

        // PORTED_RVA: 0x4549c24
        private void Damage(CharacterModel character, int damageAmount)
        {
            Description.DamageReward.Award(character, _context.StandardArguments);
            HitSource hitSource = _owner == _context.Player.Character ? HitSource.Player : HitSource.None;
            character.Hit(damageAmount, character.Position, _elementalAttackDescription, null, 0, _owner, hitSource);
            OnDamage.Invoke();
            if (_owner != null && _context.Player.Character != null && _owner.UId == _context.Player.Character.UId && Target is ThrowableItem)
            {
                _context.AnalyticsManager.LocationsAnalyticsAggregatorController.CustomTrack("throwing_weapon", damageAmount, string.Empty);
            }
        }

        // PORTED_RVA: 0x4549e5c
        private void Heal(CharacterModel character, int healAmount)
        {
            if (healAmount <= 0 || _owner.IsDead)
            {
                return;
            }

            Description.HealReward.Award(character, _context.StandardArguments);
            character.Heal(healAmount);
        }

        // PORTED_RVA: 0x4549fe0
        private bool CheckDistance(CharacterModel character)
        {
            return (Position - character.Position).sqrMagnitude <= Description.Distance;
        }
    }
}
