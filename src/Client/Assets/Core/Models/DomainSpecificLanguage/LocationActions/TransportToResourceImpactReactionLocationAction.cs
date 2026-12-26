// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TransportToResourceImpactReactionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.ResourceObjects;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class TransportToResourceImpactReactionLocationAction : LocationActionBase<ImpactReactionActionDescription>
    {
        private readonly IResourceCollection _ownerResources;

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x45bce94
            get;
        }

        public ResourceObjectModel Resource
        {
            // PORTED_RVA: 0x45bce9c
            get;
        }

        public int Damage
        {
            // PORTED_RVA: 0x45bcea4
            get;
        }

        // PORTED_RVA: 0x45bceac
        public TransportToResourceImpactReactionLocationAction(ImpactReactionActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            Resource = (ResourceObjectModel)target;
            TransportModel = (TransportModel)owner;
            _ownerResources = TransportModel.GetProperty<IResourceCollection>("resources");
            Damage = GetDamage();
        }

        // PORTED_RVA: 0x45bd52c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45bd530
        protected override void OnStart()
        {
            HitResource(Damage);
            Complete();
        }

        // PORTED_RVA: 0x45bd064
        private int GetDamage()
        {
            float speed = TransportModel.GetProperty<Vector3Property>("speed").Value.magnitude;
            float angularVelocity = TransportModel.GetProperty<ActualProperty<float>>("angular_velocity").Value;
            double impactAttackModifier = _ownerResources["impact_attack_modifier"].GetAmount();
            int maxDamageSpeed = (int)_ownerResources["max_damage_speed"].GetAmount();
            float relativeSpeed = (speed + angularVelocity / Description.AngularVelocityDamageDivider) - Description.MinDamageSpeed;
            float clampedSpeed = Math.Max(0f, Math.Min(maxDamageSpeed, relativeSpeed));
            int damage = (int)(impactAttackModifier * clampedSpeed);
            if (Description.UseMinDamage && _ownerResources.TryGetValue("min_damage_in_move", out IResource minDamageResource))
            {
                damage = Math.Max(damage, (int)minDamageResource.GetAmount());
            }
            return damage;
        }

        // PORTED_RVA: 0x45bd584
        private void HitResource(int damage)
        {
            int actualDamage = Math.Min(damage, Resource.Amount);
            Resource.Amount -= actualDamage;
        }

        // PORTED_RVA: 0x45bd62c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45bd630
        protected override void Disposed()
        {
        }
    }
}
