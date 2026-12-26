// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount.AvailableThrowingDamageInventoryAmount
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.LocationActions.Descriptions;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Effect;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount
{
    public sealed class AvailableThrowingDamageInventoryAmount : TypedDescription, ICommonInventoryAmount, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _molotovDamageAreaLocationAction;
        private readonly string _molotovBurningEffect;

        // PORTED_RVA: 0x47ed604
        public AvailableThrowingDamageInventoryAmount(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _molotovDamageAreaLocationAction = descrNode.GetString("molotov_damage_area_location_action", string.Empty);
            _molotovBurningEffect = descrNode.GetString("molotov_burning_effect", string.Empty);
        }

        // PORTED_RVA: 0x47ed6e8
        public double Generate(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            References references = entity.Context.References;
            double result = 0.0;
            foreach (InventoryStackContext context in stacks)
            {
                if (InventoryExtensions.TryGetWeapon(context.StackId, references, out WeaponDescription weaponDescription))
                {
                    InventoryStackDescription stackDescription = references.InventoryStacks[context.StackId];
                    IInventoryStack stack = GetOrCreateStack(references, context);
                    float collisionDamage = weaponDescription.GetStat("collision_damage", entity, entity.Context.Arguments);
                    bool isMolotov = stackDescription.Tags.Contains("molotov");
                    bool isGrenade = stackDescription.Tags.Contains("grenade");
                    double extraDamage = isMolotov
                        ? GetMolotovTotalDamage(entity, references)
                        : (isGrenade ? GetGrenadeTotalDamage(entity, references, stack, weaponDescription) : 0.0);
                    result += (extraDamage + collisionDamage) * stack.GetAmount();
                }
            }
            return result;
        }

        // PORTED_RVA: 0x47edd88
        private double GetMolotovTotalDamage(IEntity entity, References references)
        {
            bool TryGetDamageAreaTotalDamage(out double totalDamage)
            {
                totalDamage = 0.0;
                if (references.LocationActions.TryGetValue(_molotovDamageAreaLocationAction, out LocationActionDescriptionBase action)
                    && action is DamageAreaStaticLocationActionDescription damageArea)
                {
                    double damage = damageArea.Damage.Generate(entity, entity.Context.Arguments);
                    int ticks = (int)Math.Floor(damageArea.Time / damageArea.TickTime) - 1;
                    totalDamage = damage * ticks;
                    return true;
                }
                return false;
            }

            bool TryGetBurningEffectTotalDamage(out double totalDamage)
            {
                totalDamage = 0.0;
                if (references.Effects.TryGetValue(_molotovBurningEffect, out IEffectDescription effect)
                    && effect is TickEffectDescription tickEffect
                    && tickEffect.TickReward is DamageReward damageReward)
                {
                    double damage = damageReward.Amount.Generate(entity, entity.Context.Arguments);
                    double ticks = tickEffect.Ticks.Generate(entity, entity.Context.Arguments);
                    totalDamage = damage * ticks;
                    return true;
                }
                return false;
            }

            TryGetDamageAreaTotalDamage(out double areaDamage);
            TryGetBurningEffectTotalDamage(out double burningDamage);
            return areaDamage + burningDamage;
        }

        // PORTED_RVA: 0x47ede14
        private static double GetGrenadeTotalDamage(IEntity entity, References references, IInventoryStack stack, WeaponDescription weaponDescription)
        {
            return references.WeaponStatAmounts["damage"].Generate(entity, weaponDescription, stack);
        }

        // PORTED_RVA: 0x47edd20
        private static IInventoryStack GetOrCreateStack(References references, InventoryStackContext context)
        {
            return context.Stack ?? references.GetInventoryStack(context.StackId, context.StackAmount);
        }
    }
}
