// PORTED_CLASS: Assets.Core.Models.Builder.Workbench.ItemPerkBonusAwarder
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Extensions;
using Assets.Core.Models.Entity;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Resources;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Builder.Workbench
{
    public static class ItemPerkBonusAwarder
    {
        // PORTED_RVA: 0x5e7be8c
        public static void TryAward(Dictionary<string, List<ItemPerkBonusDescription>> bonuses, string sourceId, IEntity player, IInventories inventories)
        {
            if (player != null && bonuses.TryGetValue(sourceId, out List<ItemPerkBonusDescription> bonusList))
            {
                foreach (ItemPerkBonusDescription bonus in bonusList)
                {
                    TryAwardOne(bonus, player, inventories);
                }
            }
        }

        // PORTED_RVA: 0x5e8395c
        private static void TryAwardOne(ItemPerkBonusDescription bonus, IEntity player, IInventories inventories)
        {
            ResourceCollection resources = player.Get<ResourceCollection>("resources");
            if (resources.TryGetValue(bonus.WeightResource, out IResource resource))
            {
                List<IInventoryStack> stacks = InventoryExtensions.BuildStacks(bonus.Stack, EmptyRaw.Default, bonus.Amount).ToList();
                if (inventories.StackAmountFreeSpace(stacks[0]) >= bonus.Amount && Random.Range(0f, 1f) < resource.GetAmount())
                {
                    foreach (IInventoryStack stack in stacks)
                    {
                        inventories.Add(stack);
                    }
                }
            }
        }
    }
}
