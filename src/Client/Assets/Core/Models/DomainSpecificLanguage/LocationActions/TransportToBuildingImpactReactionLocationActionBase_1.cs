// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.TransportToBuildingImpactReactionLocationActionBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.Property;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public class TransportToBuildingImpactReactionLocationActionBase<T> : LocationActionBase<T>
        where T : BuildingImpactReactionActionDescription
    {
        protected IBuilding _target;
        protected TransportModel _owner;
        protected BattleContext _battleContext;

        // PORTED_RVA: 0x7c6c428
        public TransportToBuildingImpactReactionLocationActionBase(T description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = (IBuilding)target;
            _owner = (TransportModel)owner;
            _battleContext = context;
        }

        // PORTED_RVA: 0x7c6c5ac
        protected override void OnInit()
        {
            int damage = GetDamage();
            HitBuilding(damage);
        }

        // PORTED_RVA: 0x7c6c5d4
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x7c6c5f0
        private int GetDamage()
        {
            float speed = _owner.GetProperty<Vector3Property>("speed").Value.magnitude;
            float angularVelocity = _owner.GetProperty<ActualProperty<float>>("angular_velocity").Value;
            Arguments.Arguments arguments = new Arguments.Arguments();
            int maxDamageSpeed = (int)_owner.Resources["max_damage_speed"].GetAmount();
            float normalizedEnergy = ((speed + angularVelocity / Description.AngularVelocityDamageDivider) - Description.MinDamageSpeed)
                / (maxDamageSpeed - Description.MinDamageSpeed);
            float clampedEnergy = Math.Max(0f, Math.Min(1f, normalizedEnergy));
            arguments.AddDouble("energy", clampedEnergy);
            arguments.AddEntity("transport", _owner);
            arguments.AddEntity("building", _target);
            _battleContext.References.Rewards[Description.LocationRewardId].Reward.Award(_battleContext.LocationModel, arguments);
            return (int)_battleContext.References.Amounts[Description.DamageAmountId].Amount.Generate(_owner, arguments);
        }

        // PORTED_RVA: 0x7c6cbd8
        protected virtual void HitBuilding(int damage)
        {
            _target.DamageBuilding(_battleContext.Player, _battleContext.LocationModel, damage);
        }

        // PORTED_RVA: 0x7c6ccc8
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x7c6cccc
        protected override void Disposed()
        {
        }
    }
}
