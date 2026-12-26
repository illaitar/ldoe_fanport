// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.ImpactToTransportLocationAction
using System;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Property;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions
{
    public abstract class ImpactToTransportLocationAction : LocationActionBase<ImpactReactionActionDescription>
    {
        protected TransportModel _target;
        protected IResourceCollection _targetResources;

        // PORTED_RVA: 0x4568944
        protected ImpactToTransportLocationAction(ImpactReactionActionDescription description, BattleContext context, ILocationObject owner, ILocationObject target)
            : base(description, context, owner, target)
        {
            _target = (TransportModel)target;
            _targetResources = _target.Get<IResourceCollection>("resources");
        }

        // PORTED_RVA: 0x4568a98
        protected override void OnInit()
        {
            var (damage, damageToArmor) = GetOwnerAttackDamage(GetOwnerVelocity(), GetOwnerImpactDamageModifier());
            HitTarget(damage, damageToArmor);
        }

        // PORTED_RVA: 0x45691a8
        protected override void OnStart()
        {
            Complete();
        }

        // PORTED_RVA: 0x4569118
        private void HitTarget(int damage, int damageToArmor)
        {
            if (!ArmorAbsorbsImpact() || !HasArmor())
            {
                _target.HitTransport(damage, Owner);
            }

            foreach (IInventoryCell cell in _target.ModuleBox.Cells)
            {
                if (cell.Stack is IDurabilityInventoryStack durabilityStack &&
                    durabilityStack.GetDescription().Tags.Contains("armor"))
                {
                    durabilityStack.ChangeDurability(-damageToArmor);
                    if (durabilityStack.Durability < 1)
                    {
                        cell.Clear();
                    }
                }
            }
        }

        // PORTED_RVA: 0x45691f0
        private bool ArmorAbsorbsImpact()
        {
            return _targetResources.TryGetValue("armor_absorbs_impact", out IResource resource) && resource.GetAmount() > 0.0;
        }

        // PORTED_RVA: 0x4569348
        private bool HasArmor()
        {
            foreach (IInventoryCell cell in _target.ModuleBox.Cells)
            {
                if (cell.Stack != null && cell.Stack.GetDescription().Tags.Contains("armor"))
                {
                    return true;
                }
            }

            return false;
        }

        // PORTED_RVA: 0x45693a4
        public override void Update(double deltaTime)
        {
        }

        // PORTED_RVA: 0x45693a8
        protected override void Disposed()
        {
        }

        // PORTED_RVA: 0x4568b0c
        private (int, int) GetOwnerAttackDamage(Vector3 ownerVelocity, double impactDamageModifier)
        {
            double damageReactionModifier = _targetResources["damage_reaction_modifier"].GetAmount();
            double armorDamageModifier = Description.DamageToArmorModifier.Generate(Context.Player, Context.Player.Context.Arguments);
            float angularVelocity = _target.GetProperty<ActualProperty<float>>("angular_velocity").Value;
            float speedExcess = (_target.Velocity - ownerVelocity).magnitude + angularVelocity / Description.AngularVelocityDamageDivider - Description.MinDamageSpeed;
            float maxSpeed = (int)_targetResources["max_damage_speed"].GetAmount();
            float clampedSpeed = Mathf.Clamp(speedExcess, 0f, maxSpeed);

            if (speedExcess <= 0f)
            {
                return (0, 0);
            }

            int damage = Math.Max(1, (int)Math.Round(clampedSpeed * (float)(damageReactionModifier * impactDamageModifier)));
            int damageToArmor = Math.Max(1, (int)Math.Round(clampedSpeed * (float)(armorDamageModifier * impactDamageModifier)));
            return (damage, damageToArmor);
        }

        protected abstract Vector3 GetOwnerVelocity();
        protected abstract double GetOwnerImpactDamageModifier();
    }
}
