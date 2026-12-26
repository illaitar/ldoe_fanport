// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount.AvailableEquipArmorInventoryAmount
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Equip;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount.InventoryAmount
{
    public sealed class AvailableEquipArmorInventoryAmount : TypedDescription, ICommonInventoryAmount, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x47ecfc4
        public AvailableEquipArmorInventoryAmount(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
        }

        // PORTED_RVA: 0x47ecfe8
        public double Generate(IEntity entity, IEnumerable<InventoryStackContext> stacks)
        {
            References references = entity.Context.References;
            double result = 0.0;
            foreach (InventoryStackContext context in stacks)
            {
                if (InventoryExtensions.TryGetEquip(context.StackId, references, out EquipItemDescription equip)
                    && equip.EquipBehaviour is StatesEquipBehaviour statesEquipBehaviour
                    && statesEquipBehaviour.AddModifiers.TryGetValue("armor", out float armor))
                {
                    int durability = GetDurabilityFromStack(references, context);
                    result += armor * durability;
                }
            }
            return result;
        }

        // PORTED_RVA: 0x47ed49c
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
    }
}
