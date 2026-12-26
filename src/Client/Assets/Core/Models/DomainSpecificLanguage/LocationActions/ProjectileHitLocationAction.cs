// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ProjectileHitLocationAction
using System;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class ProjectileHitLocationAction : LocationActionBase<ProjectileHitLocationActionDescription>
    {
        private BattleContext _context;
        private CharacterModel _owner;
        private CharacterModel _target;
        private WeaponDescription _weaponDescription;
        private int _hitState;
        private Arguments.Arguments _arguments;
        private double _elapsedTime;

        public Vector3 Position
        {
            // PORTED_RVA: 0x4590b68
            get;
        }

        public Quaternion Rotation
        {
            // PORTED_RVA: 0x4590b74
            get;
        }

        // PORTED_RVA: 0x4590b80
        public ProjectileHitLocationAction(ProjectileHitLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _context = context;
            _owner = (CharacterModel)owner;
            _target = (CharacterModel)target;
            Position = _target.PartPosition.Value;
            Rotation = Quaternion.LookRotation(_owner.Position - _target.Position, Vector3.up);
            _weaponDescription = _context.References.Weapons[Description.Weapon];
            int hitStateIndex = _weaponDescription.HitStates.GetCurrentHitState();
            _hitState = _weaponDescription.HitStates.HitStates[hitStateIndex];

            Player player = context.Player;
            Arguments.Arguments arguments = new Arguments.Arguments();
            if (player != null)
            {
                ResourceCollection resources = player.Get<ResourceCollection>("resources");
                arguments.AddDouble("fist_weapon_default_modifier_ts", resources.Get<StaticResource>("fist_weapon_default_modifier_ts").GetAmount());
                arguments.AddDouble("melee_weapon_default_modifier_ts", resources.Get<StaticResource>("melee_weapon_default_modifier_ts").GetAmount());
                arguments.AddDouble("range_weapon_default_modifier_ts", resources.Get<StaticResource>("range_weapon_default_modifier_ts").GetAmount());
                arguments.AddEntity("player", player);
                arguments.AddEntity("location", context.LocationModel);
            }

            arguments.AddEntity("target", _target);
            arguments.AddEntity("character", _owner);
            _arguments = arguments;
        }

        // PORTED_RVA: 0x459106c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x4591070
        protected override void OnStart()
        {
            float damage = (float)Description.Damage.Generate(_context.Player, _arguments);
            HitTarget(damage);
        }

        // PORTED_RVA: 0x4591590
        private void HitOverTargetBehaviour()
        {
        }

        // PORTED_RVA: 0x4591150
        private void HitTarget(float damage)
        {
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
            arguments.AddEntity("player", _context.Player);
            arguments.AddEntity("location", _context.LocationModel);
            arguments.AddEntity("target", _target);
            arguments.AddDouble("cleanliness_penalty", _weaponDescription.CleanlinessPenalty.Generate(_context.Player));
            int finalDamage = CalculateDamage(damage);
            arguments.AddDouble("damage", finalDamage);
            _weaponDescription.TargetReward.Award(_target, arguments);
            _target.AvatarDescription.TakeDamageReward.Award(_target, arguments);
            _target.Hit(finalDamage, _owner.Position, _owner.ElementalAttack, _weaponDescription, _hitState, _owner, HitSource.Enemy);
            int armorLoss = (int)_weaponDescription.TargetDurabilityPrice.Generate(_context.Player, arguments);
            _target.ChangeArmorDurability(-armorLoss);
            arguments.Release();
        }

        // PORTED_RVA: 0x4591594
        private int CalculateDamage(float damage)
        {
            if (!Description.UseMercenaryFormula)
            {
                return (int)damage;
            }

            double penetration = _weaponDescription.ArmorPenetrationModifier.Generate(_target);
            float armor = GetTargetArmor(_target) * (1f - (float)penetration);
            damage = (1f - armor / (damage * 5f + armor)) * damage;
            if (HasCritical())
            {
                damage *= (float)_weaponDescription.CriticalModifier.Generate(_owner, _arguments);
            }

            return (int)Math.Round(damage);
        }

        // PORTED_RVA: 0x4591948
        private bool HasCritical()
        {
            return _weaponDescription.CriticalCharacterRequirement.Check(_owner, _arguments) &&
                   _weaponDescription.CriticalTargetRequirement.Check(_target, _arguments);
        }

        // PORTED_RVA: 0x4591808
        protected float GetTargetArmor(CharacterModel target)
        {
            return (float)target.Stats["armor"].GetAmount();
        }

        // PORTED_RVA: 0x4591a98
        public override void Update(double deltaTime)
        {
            _elapsedTime += deltaTime;
            if (_elapsedTime > Description.Delay)
            {
                Complete();
            }
        }

        // PORTED_RVA: 0x4591b30
        protected override void Disposed()
        {
        }
    }
}
