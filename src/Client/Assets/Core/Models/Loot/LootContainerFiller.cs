// PORTED_CLASS: Assets.Core.Models.Loot.LootContainerFiller
using System;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Client.Models.References;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Loot
{
    public static class LootContainerFiller
    {
        private sealed class FillState
        {
            public readonly List<LootFillItem> Rolled = new List<LootFillItem>();
            public readonly LootCellCost CellCost = new LootCellCost();

            // PORTED_RVA: 0x5cd5c18
            public void Release()
            {
                CellCost.Release();
                Rolled.Clear();
            }

            // PORTED_RVA: 0x5cd4fe0
            public FillState()
            {
            }
        }

        private static readonly FillState _sharedState = new FillState();
        private static bool _isFilling;

        // PORTED_RVA: 0x5cd4978
        public static int Fill(IInventories inventories, LootPoolDescription pool, IClientReferences references, double budget, System.Random random, Action<LootFillItem, int> onRolled = default)
        {
            if (pool == null)
            {
                return 0;
            }

            return Fill(inventories, pool.Entries, references, budget, random, onRolled, pool.StopBelow);
        }

        // PORTED_RVA: 0x5cd4f1c
        public static int FillExtraBudget(IInventories inventories, LootPoolDescription pool, IClientReferences references, double budget, System.Random random, Action<LootFillItem, int> onRolled = default)
        {
            if (pool == null || pool.ExtraBudget == null)
            {
                return 0;
            }

            return Fill(inventories, pool.ExtraBudget.Entries, references, budget, random, onRolled, 0d);
        }

        // PORTED_RVA: 0x5cd4a38
        private static int Fill(IInventories inventories, IReadOnlyDictionary<string, DropEntryDescription> entries, IClientReferences references, double budget, System.Random random, Action<LootFillItem, int> onRolled, double stopBelow)
        {
            if (inventories == null || entries == null || references == null || random == null)
            {
                return 0;
            }

            FillState state = _isFilling ? new FillState() : _sharedState;
            bool wasFilling = _isFilling;
            _isFilling = true;
            try
            {
                state.CellCost.Prepare(references, inventories);
                int usableCells = state.CellCost.UsableCells;
                if (usableCells < 1)
                {
                    return 0;
                }

                LootFiller.Fill(entries, references.StackPrices, references.StackDropLists, budget, random, state.Rolled, state.CellCost, usableCells, null, stopBelow);

                int placedCount = 0;
                for (int i = 0; i < state.Rolled.Count; i++)
                {
                    LootFillItem item = state.Rolled[i];
                    int placed = TryPlace(inventories, references, item);
                    if (placed >= item.Amount)
                    {
                        placedCount++;
                    }

                    onRolled?.Invoke(item, placed);
                }

                return placedCount;
            }
            finally
            {
                state.Release();
                _isFilling = wasFilling;
            }
        }

        // PORTED_RVA: 0x5cd5394
        private static int TryPlace(IInventories inventories, IClientReferences references, LootFillItem item)
        {
            if (!references.InventoryStacks.TryGetValue(item.StackId, out InventoryStackDescription description))
            {
                return 0;
            }

            int totalPlaced = 0;
            foreach (IInventoryStack stack in description.BuildStacks(EmptyRaw.Default, item.Amount))
            {
                ApplyDurability(stack, item.Durability);
                int added = AddWithRemainder(inventories, stack);
                totalPlaced += added;
                if (added == 0)
                {
                    break;
                }
            }

            return totalPlaced;
        }

        // PORTED_RVA: 0x5cd598c
        private static int AddWithRemainder(IInventories inventories, IInventoryStack stack)
        {
            int totalAdded = 0;
            while (!stack.IsEmpty())
            {
                if (!inventories.CheckAddStack(stack, true))
                {
                    return totalAdded;
                }

                InventoriesAddInfo addInfo = inventories.Add(stack);
                totalAdded += addInfo.AddedCount;
                if (addInfo.Result || addInfo.AddedCount == 0)
                {
                    return totalAdded;
                }
            }

            return totalAdded;
        }

        // PORTED_RVA: 0x5cd57b4
        private static void ApplyDurability(IInventoryStack stack, float durability)
        {
            if (!(stack is IDurabilityInventoryStack durabilityStack))
            {
                return;
            }

            int maxDurability = durabilityStack.GetMaximumDurability();
            int targetDurability = Math.Max((int)Math.Round((double)(maxDurability * durability), MidpointRounding.AwayFromZero), 1);
            durabilityStack.SetDurability(targetDurability);
        }

        // PORTED_RVA: 0x5cd5b48
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _isFilling = false;
        }
    }
}
