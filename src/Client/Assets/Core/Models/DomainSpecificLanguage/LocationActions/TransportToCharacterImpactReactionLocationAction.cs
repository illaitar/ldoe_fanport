// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TransportToCharacterImpactReactionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.ElementalDamageRules;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TransportToCharacterImpactReactionLocationAction : LocationActionBase<ImpactReactionActionDescription>
    {
        private TransportModel _owner;
        private CharacterModel _target;
        private BattleContext _battleContext;
        private IResourceCollection _ownerResources;
        private WeaponDescription _weaponDescription;

        public CharacterModel Target
        {
            // PORTED_RVA: 0x45bb4a4
            get => _target;
        }

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x45bb4ac
            get => _owner;
        }

        public bool HasMinDamageInMove
        {
            // PORTED_RVA: 0x45bb4b4
            get;
            // PORTED_RVA: 0x45bb4bc
            private set;
        }

        // PORTED_RVA: 0x45bb4c4
        public TransportToCharacterImpactReactionLocationAction(ImpactReactionActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = (CharacterModel)target;
            _owner = (TransportModel)owner;
            _battleContext = context;
            _ownerResources = _owner.GetProperty<IResourceCollection>("resources");
            HasMinDamageInMove = _ownerResources.ContainsKey("min_damage_in_move");
            _weaponDescription = _battleContext.References.Weapons[description.WeaponId];
        }

        // PORTED_RVA: 0x45bb778
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45bb77c
        protected override void OnStart()
        {
            int damage = GetOwnerAttackDamage();
            HitTargetBehaviour(_target, damage);
            Complete();
        }

        // PORTED_RVA: 0x45bbcfc
        private void HitTarget(int damage)
        {
            HitTargetBehaviour(_target, damage);
        }

        // PORTED_RVA: 0x45bbd0c
        private void HitTargetBehaviour(CharacterModel target, int damage)
        {
            int resultDamage = CalculateDamage(target, damage);
            Arguments.Arguments arguments = Arguments.Arguments.GetFromPool();
            arguments.AddDouble("damage", damage);
            arguments.AddDouble("result_damage", resultDamage);
            arguments.AddEntity("player", _battleContext.Player);
            arguments.AddEntity("location", _battleContext.LocationModel);
            arguments.AddEntity("character", _owner.Driver);
            arguments.AddEntity("target", target);
            arguments.AddDouble("cleanliness_penalty", 0.0);
            arguments.AddBool("impact_damage", true);
            _weaponDescription.TargetReward.Award(target, arguments);
            target.AvatarDescription.TakeDamageReward.Award(target, arguments);
            int delta = target.Hit(
                resultDamage,
                _owner.PositionProperty.Value,
                BaseElementalAttackDescription.Instance,
                _weaponDescription,
                0,
                _owner.Driver);
            TrackImpactDamageAnalytics(target, delta);
            target.ChangeArmorDurability(-1, true);
        }

        // PORTED_RVA: 0x45bc104
        private int CalculateDamage(CharacterModel target, int damage)
        {
            if (Description.InstanceKillAnimalWithStunResist
                && !Description.ExcludedAnimals.Contains(target.AvatarDescription.Id)
                && target.AvatarDescription.Tags.Contains("animal")
                && target.AvatarDescription.Tags.Contains("stun_resist"))
            {
                return target.Health;
            }
            double armorPenetration = _weaponDescription.ArmorPenetrationModifier.Generate(target);
            double targetArmor = target.Stats["armor"].GetAmount();
            double factor = (1.0 - armorPenetration) * targetArmor * 0.05999999865889549;
            float mitigation = (float)(factor / (factor + 1.0));
            return (int)Math.Round((1f - mitigation) * damage);
        }

        // PORTED_RVA: 0x45bb7dc
        private int GetOwnerAttackDamage()
        {
            Vector3 ownerSpeed = _owner.GetProperty<Vector3Property>("speed").Value;
            Vector3 targetSpeed = _target.GetProperty<Vector3Property>("speed").Value;
            float angularVelocity = _owner.GetProperty<ActualProperty<float>>("angular_velocity").Value;
            double impactAttackModifier = _ownerResources["impact_attack_modifier"].GetAmount();
            int maxDamageSpeed = (int)_ownerResources["max_damage_speed"].GetAmount();
            float relativeSpeed = ((ownerSpeed - targetSpeed).magnitude + angularVelocity / Description.AngularVelocityDamageDivider) - Description.MinDamageSpeed;
            float clampedSpeed = Math.Max(0f, Math.Min(maxDamageSpeed, relativeSpeed));
            int damage = (int)(impactAttackModifier * clampedSpeed);
            if (Description.UseMinDamage && _ownerResources.TryGetValue("min_damage_in_move", out IResource minDamageResource))
            {
                damage = Math.Max(damage, (int)minDamageResource.GetAmount());
            }
            return damage;
        }

        // PORTED_RVA: 0x45bc228
        private void TrackImpactDamageAnalytics(CharacterModel target, int delta)
        {
            if (delta <= 0)
            {
                return;
            }
            var controller = _battleContext.AnalyticsManager.LocationsAnalyticsAggregatorController;
            if (target.Id == _battleContext.Player.Character.Id)
            {
                controller.CustomTrack("damage_get", delta);
            }
            if (_owner.Driver == null || _owner.Driver.Id != _battleContext.Player.Character.Id)
            {
                return;
            }
            if (IsAtvOrRentAtv(_owner))
            {
                controller.CustomTrack("damage_deal", delta);
            }
        }

        // PORTED_RVA: 0x45bc37c
        private static bool IsAtvOrRentAtv(TransportModel transportModel)
        {
            return transportModel.TransportType == "atv"
                || transportModel.LocationObjectId == "atv"
                || transportModel.LocationObjectId == "rent_atv"
                || transportModel.Id == "atv"
                || transportModel.Id == "rent_atv";
        }

        // PORTED_RVA: 0x45bc44c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45bc450
        protected override void Disposed()
        {
        }
    }
}
