// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount.AvailableWeaponDamageInventoryAmount
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Weapon;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount
{
    public sealed class AvailableWeaponDamageInventoryAmount : TypedDescription, ICommonInventoryAmount, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x47ee4a0
        public AvailableWeaponDamageInventoryAmount(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x47ee4c4
        public double Generate(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            References references = entity.Context.References;
            double result = 0.0;
            foreach (InventoryStackContext context in stacks)
            {
                if (references.Weapons.TryGetValue(context.StackId, out WeaponDescription weaponDescription))
                {
                    float damage = GetWeaponDamage(entity, references, context, weaponDescription);
                    int durability = GetDurabilityFromStack(references, context);
                    int durabilityPrice = durability > 1 ? weaponDescription.GetDurabilityPrice(entity) : 1;
                    int hits = durabilityPrice > 0 ? durability / durabilityPrice : 0;
                    result += damage * hits;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x47ee914
        private static float GetWeaponDamage(IEntity entity, References references, InventoryStackContext stackContext, WeaponDescription weaponDescription)
        {
            var damageStatAmount = references.WeaponStatAmounts["damage"];
            IInventoryStack stack = GetOrCreateStack(references, stackContext);
            int amount = stack.GetAmount();
            return damageStatAmount.Generate(entity, weaponDescription, stack) * amount;
        }

        // PORTED_RVA: 0x47eeac4
        private static int GetDurabilityFromStack(References references, InventoryStackContext context)
        {
            if (context.Stack is IDurabilityInventoryStack durabilityStack)
            {
                return durabilityStack.Durability;
            }
            if (references.InventoryStacks.TryGetValue(context.StackId, out InventoryStackDescription description)
                && description is DurabilityInventoryStackDescription durabilityDescription)
            {
                return durabilityDescription.MaxDurability;
            }
            return 1;
        }

        // PORTED_RVA: 0x47eec2c
        private static IInventoryStack GetOrCreateStack(References references, InventoryStackContext context)
        {
            return context.Stack ?? references.GetInventoryStack(context.StackId, context.StackAmount);
        }
    }
}
