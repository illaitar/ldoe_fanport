// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.DurabilityWorkbenchRecipeDescription
using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Models.Builder.Workbench
{
    public class DurabilityWorkbenchRecipeDescription : WorkbenchRecipeDescription
    {
        // PORTED_RVA: 0x5e7cb68
        public DurabilityWorkbenchRecipeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5e7cb6c
        public override void Make(IEntity player, IWorkbench workbench)
        {
            IDurabilityInventoryStack durabilityStack = GetDurabilityInventoryStack(player.Context.References, workbench);
            float durabilityModifier = (float)durabilityStack.Durability / durabilityStack.GetMaximumDurability();
            base.Make(player, workbench);
            DurabilityAwardRecipe(player, workbench, durabilityModifier);
        }

        // PORTED_RVA: 0x5e7cd48
        private IDurabilityInventoryStack GetDurabilityInventoryStack(global::Client.Models.References.References refs, IWorkbench workbench)
        {
            foreach ((string itemId, IntPrivate _) in Price)
            {
                if (refs.InventoryStacks[itemId] is DurabilityInventoryStackDescription)
                {
                    return workbench.InputInventories.GetStacksById<IDurabilityInventoryStack>(itemId).First();
                }
            }
            return null;
        }

        // PORTED_RVA: 0x5e7d05c
        private void DurabilityAwardRecipe(IEntity player, IWorkbench workbench, float durabilityModifier)
        {
            _reward.Award(workbench, player.Context.Arguments);
            if (!string.IsNullOrEmpty(RewardStack.Item1))
            {
                workbench.OutputInventories.Add(GetDurabilityRecipeRewardStack(player, durabilityModifier));
            }
        }

        // PORTED_RVA: 0x5e7d2c8
        private IInventoryStack GetDurabilityRecipeRewardStack(IEntity player, float durabilityModifier)
        {
            if (string.IsNullOrEmpty(RewardStack.Item1))
            {
                return null;
            }
            string stackId = RewardStack.Item1;
            InventoryStackDescription description = player.Context.References.InventoryStacks[stackId];
            IDurabilityInventoryStack stack = (IDurabilityInventoryStack)FactoryManager.Factory.Build<IInventoryStack>(description.Type, stackId, description, new Dictionary<string, object>());
            stack.ChangeAmount(RewardStack.Item2.GetValue());
            int targetDurability = Math.Max(1, (int)(stack.Durability * durabilityModifier));
            stack.ChangeDurability(targetDurability - stack.Durability);
            return stack;
        }
    }
}
