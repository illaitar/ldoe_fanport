// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.HitArrowLocationAction
using System;
using Assets.Core.Manager;
using Assets.Core.Models.Avatar.View;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Users;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class HitArrowLocationAction : ArrowLocationAction
    {
        private readonly int _damage;
        private readonly bool _criticalHit;
        private readonly int _hitState;
        private readonly bool _isPlayer;
        private readonly Arguments.Arguments _arguments;
        private AnalyticsManager _analyticsManager;

        public int PartIndex
        {
            // PORTED_RVA: 0x45668fc
            get;
            // PORTED_RVA: 0x4566904
            private set;
        }

        public CharacterModel TargetCharacterModel
        {
            // PORTED_RVA: 0x456690c
            get;
            // PORTED_RVA: 0x4566914
            private set;
        }

        public WeaponDescription WeaponDescription
        {
            // PORTED_RVA: 0x456691c
            get;
            // PORTED_RVA: 0x4566924
            private set;
        }

        public bool Ricochet
        {
            // PORTED_RVA: 0x456692c
            get;
            // PORTED_RVA: 0x4566934
            private set;
        }

        public WeaponInventoryStack WeaponStack
        {
            // PORTED_RVA: 0x456693c
            get;
            // PORTED_RVA: 0x4566944
            private set;
        }

        // PORTED_RVA: 0x4566178
        public HitArrowLocationAction(ArrowLocationActionDescription description, Player player, LocationModel location, CharacterModel owner, CharacterModel targetCharacterModel, float speed, int damage, int hitState, bool isPlayer, WeaponDescription weaponDescription, WeaponInventoryStack weaponStack, AnalyticsManager analyticsManager)
            : base(description, player, location, owner, targetCharacterModel, speed)
        {
            _analyticsManager = analyticsManager;
            WeaponStack = weaponStack;
            TargetCharacterModel = targetCharacterModel;
            WeaponDescription = weaponDescription;
            _damage = damage;
            _hitState = hitState;
            _isPlayer = isPlayer;
            _arguments = new Arguments.Arguments();
            ResourceCollection resources = _player.Get<ResourceCollection>("resources");
            _arguments.AddDouble("fist_weapon_default_modifier_ts", resources.Get<StaticResource>("fist_weapon_default_modifier_ts").GetAmount());
            _arguments.AddDouble("melee_weapon_default_modifier_ts", resources.Get<StaticResource>("melee_weapon_default_modifier_ts").GetAmount());
            _arguments.AddDouble("range_weapon_default_modifier_ts", resources.Get<StaticResource>("range_weapon_default_modifier_ts").GetAmount());
            _arguments.AddEntity("player", _player);
            _arguments.AddEntity("location", _location);
            _arguments.AddObject("weapon_inventory_stack_prepared", WeaponStack);
            _arguments.AddEntity("character", OwnerCharacterModel);
            _arguments.AddEntity("target", TargetCharacterModel);
            Ricochet = IsTooArmored() || StatsCalculatorHelper.GetWeaponDamageWithModifier(targetCharacterModel, WeaponDescription, _damage, _arguments) < 1f;
        }

        // PORTED_RVA: 0x456694c
        private bool IsTooArmored()
        {
            if (TargetCharacterModel == null || OwnerCharacterModel == null)
            {
                return false;
            }

            return TargetCharacterModel.ElementalArmor.Value.CheckProtected(OwnerCharacterModel.ElementalAttack);
        }

        // PORTED_RVA: 0x4566a34
        protected override void OnInit()
        {
            base.OnInit();
            AvatarViewDescription avatarView = _player.Context.References.AvatarsView[TargetCharacterModel.AvatarDescription.Id];
            if (avatarView.TargetBodyParts.Count > 1)
            {
                int index = UnityEngine.Random.Range(1, avatarView.TargetBodyParts.Count);
                PartIndex = avatarView.TargetBodyParts[index];
            }

            TargetPosition = GetTargetPosition();
        }

        // PORTED_RVA: 0x4566b2c
        public Vector3 GetTargetPosition()
        {
            return TargetCharacterModel.PartPosition.GetValue(PartIndex);
        }

        // PORTED_RVA: 0x4566b88
        protected override void OnStart()
        {
        }

        // PORTED_RVA: 0x4566b8c
        protected override void Disposed()
        {
        }

        // PORTED_RVA: 0x4566b90
        protected override void TargetReached()
        {
            DamageTarget();
            Complete();
        }

        // PORTED_RVA: 0x4566be0
        private void DamageTarget()
        {
            HitTargetBehaviour(TargetCharacterModel, OwnerCharacterModel.Position, WeaponDescription);
        }

        // PORTED_RVA: 0x4566c24
        protected override void OnUpdate(double deltaTime)
        {
            TargetPosition = GetTargetPosition();
        }

        // PORTED_RVA: 0x4566c40
        protected void HitTargetBehaviour(CharacterModel target, Vector3 sourcePosition, WeaponDescription weaponDescription)
        {
            _arguments.Set("player", _player);
            _arguments.Set("location", _player.Context.Location);
            _arguments.Set("target", target);
            weaponDescription.TargetReward.Award(target, _arguments);
            target.AvatarDescription.TakeDamageReward.Award(target, _arguments);

            if (_isPlayer)
            {
                _analyticsManager.LocationsAnalyticsAggregatorController.TrackPlayerCustomDamageAndDealDamage(
                    "range_weapon",
                    (int)Math.Round((double)_damage));
            }

            IElementalAttackDescription attackType = _player.Context.References.ElementalDamageRules.GetAttackType(weaponDescription, WeaponStack);
            int realDamage = target.Hit(
                _damage,
                sourcePosition,
                attackType,
                weaponDescription,
                _hitState,
                OwnerCharacterModel,
                HitSource.None,
                false,
                WeaponStack);
            _arguments.Set("real_damage", realDamage);

            int durabilityPrice = (int)weaponDescription.TargetDurabilityPrice.Generate(_player, _arguments);
            target.ChangeArmorDurability(-durabilityPrice);
            weaponDescription.SelfReward.Award(OwnerCharacterModel, _arguments);
        }
    }
}
