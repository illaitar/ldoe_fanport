// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TransportToCustomDestroyableObjectImpactReactionLocationAction
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public sealed class TransportToCustomDestroyableObjectImpactReactionLocationAction : LocationActionBase<TransportToCustomDestroyableObjectImpactReactionLocationActionDescription>
    {
        private const string SwampAtvCategory = "swamp_atv";
        private const string SwampRegionCategory = "swamp_region";
        private const string SwampAtvLocationId = "swamp_atv_location";
        private const string MapObjectsAction = "map_objects";
        private const string GateRamAtvLabel = "gate_ram_atv";
        private const string DestructibleGateLocationObjectId = "swamp_atv_destructible_gate";
        private readonly IResourceCollection _ownerResources;

        // PORTED_RVA: 0x45bc454
        // PORTED_RVA: 0x45bc4f0
        public event Action TargetDestroyed;

        public TransportModel TransportModel
        {
            // PORTED_RVA: 0x45bc58c
            get;
        }

        public LocationObjectModel TargetLocationObjectModel
        {
            // PORTED_RVA: 0x45bc594
            get;
        }

        // PORTED_RVA: 0x45bc59c
        public TransportToCustomDestroyableObjectImpactReactionLocationAction(TransportToCustomDestroyableObjectImpactReactionLocationActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            TransportModel = (TransportModel)owner;
            TargetLocationObjectModel = (LocationObjectModel)target;
            _ownerResources = TransportModel.GetProperty<IResourceCollection>("resources");
        }

        // PORTED_RVA: 0x45bc778
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x45bc77c
        protected override void OnStart()
        {
            if (TargetLocationObjectModel.HasHealthComponent && !TargetLocationObjectModel.IsDead)
            {
                int damage = GetDamage();
                TargetLocationObjectModel.ApplyDamage(damage);
                if (TargetLocationObjectModel.IsDead)
                {
                    TrySendSwampAtvRamGateTrack(TargetLocationObjectModel);
                    TargetDestroyed?.Invoke();
                }
            }
            Complete();
        }

        // PORTED_RVA: 0x45bc8ac
        private int GetDamage()
        {
            float speed = TransportModel.GetProperty<Vector3Property>("speed").Value.magnitude;
            float angularVelocity = TransportModel.GetProperty<ActualProperty<float>>("angular_velocity").Value;
            double impactAttackModifier = _ownerResources["impact_attack_modifier"].GetAmount();
            int maxDamageSpeed = (int)_ownerResources["max_damage_speed"].GetAmount();
            float relativeSpeed = (speed + angularVelocity / Description.AngularVelocityDamageDivider) - Description.MinDamageSpeed;
            float clampedSpeed = Math.Max(0f, Math.Min(maxDamageSpeed, relativeSpeed));
            return (int)(impactAttackModifier * clampedSpeed);
        }

        // PORTED_RVA: 0x45bce8c
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45bce90
        protected override void Disposed()
        {
        }

        // PORTED_RVA: 0x45bcc50
        private void TrySendSwampAtvRamGateTrack(LocationObjectModel locationObjectModel)
        {
            string locationObjectId = locationObjectModel.LocationObjectId ?? string.Empty;
            if (!locationObjectId.Equals(DestructibleGateLocationObjectId, StringComparison.Ordinal))
            {
                return;
            }
            string category = Context.LocationModel.Id == SwampAtvLocationId ? SwampAtvCategory : SwampRegionCategory;
            Dictionary<string, object> customParams = new Dictionary<string, object>
            {
                { "sublabel_2", locationObjectId },
                { "sublabel_3", Context.AnalyticsManager.GetPointOfInterestId(locationObjectModel) }
            };
            Context.AnalyticsManager.CustomTrack(true, true, category, MapObjectsAction, GateRamAtvLabel, 1, Context.LocationsManager.GetCurrentLocationId(), customParams);
        }
    }
}
